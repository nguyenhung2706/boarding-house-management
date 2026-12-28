using QuanLyNhaTro.BLL;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.GUI
{
    // Form này được dựng hoàn toàn bằng code (không có file Designer),
    // nên gắn DesignerCategory("Code") để Visual Studio mở bằng trình soạn code khi bấm đúp.
    [System.ComponentModel.DesignerCategory("Code")]
    public class FrmQuanLyPhongTro : Form
    {
        private readonly PhongTroBLL bll = new PhongTroBLL();
        private readonly NhaTroBLL nhaTroBll = new NhaTroBLL();
        private int maDangChon = 0;   // Mã phòng đang chọn trong bảng (0 = chưa chọn)

        // ----- Thanh tìm kiếm / lọc -----
        private readonly TextBox txtTimKiem = new TextBox();
        private readonly ComboBox cboLocNhaTro = new ComboBox();
        private readonly ComboBox cboLocTrangThai = new ComboBox();
        private readonly Button btnTimKiem = new Button();
        private readonly Button btnHienTatCa = new Button();

        // ----- Bảng hiển thị -----
        private readonly DataGridView dgv = new DataGridView();

        // ----- Ô nhập liệu -----
        private readonly TextBox txtMa = new TextBox();
        private readonly ComboBox cboNhaTro = new ComboBox();
        private readonly TextBox txtTenPhong = new TextBox();
        private readonly NumericUpDown nudDienTich = new NumericUpDown();
        private readonly NumericUpDown nudGiaThue = new NumericUpDown();
        private readonly NumericUpDown nudSoNguoi = new NumericUpDown();
        private readonly ComboBox cboTrangThai = new ComboBox();
        private readonly TextBox txtGhiChu = new TextBox();

        // ----- Nút chức năng -----
        private readonly Button btnThem = new Button();
        private readonly Button btnSua = new Button();
        private readonly Button btnXoa = new Button();
        private readonly Button btnLamMoi = new Button();

        public FrmQuanLyPhongTro()
        {
            KhoiTaoGiaoDien();
            Load += (s, e) =>
            {
                NapDanhSachNhaTro();
                NapDuLieu();
            };
        }

        // =====================================================================
        //  DỰNG GIAO DIỆN
        // =====================================================================
        private void KhoiTaoGiaoDien()
        {
            Text = "Quản lý phòng trọ";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 620);
            MinimumSize = new Size(1000, 560);

            // --- Thanh tìm kiếm / lọc phía trên ---
            txtTimKiem.Width = 220;
            txtTimKiem.PlaceholderText = "Tên phòng, nhà trọ, ghi chú...";
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    NapDuLieu();
                }
            };

            cboLocNhaTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocNhaTro.Width = 190;
            cboLocNhaTro.SelectionChangeCommitted += (s, e) => NapDuLieu();

            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Width = 150;
            cboLocTrangThai.Items.Add("-- Tất cả trạng thái --");
            cboLocTrangThai.Items.AddRange(TrangThaiPhong.TatCa);
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectionChangeCommitted += (s, e) => NapDuLieu();

            CauHinhNut(btnTimKiem, "Tìm kiếm", 90, 27, (s, e) => NapDuLieu());
            CauHinhNut(btnHienTatCa, "Hiển thị tất cả", 120, 27, (s, e) => TaiLaiTatCa());

            var pnlTren = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10, 10, 10, 0)
            };
            pnlTren.Controls.Add(new Label { Text = "Tìm kiếm:", AutoSize = true, Margin = new Padding(3, 6, 3, 0) });
            pnlTren.Controls.Add(txtTimKiem);
            pnlTren.Controls.Add(cboLocNhaTro);
            pnlTren.Controls.Add(cboLocTrangThai);
            pnlTren.Controls.Add(btnTimKiem);
            pnlTren.Controls.Add(btnHienTatCa);

            // --- Bảng dữ liệu ---
            dgv.Dock = DockStyle.Fill;
            dgv.AutoGenerateColumns = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = SystemColors.Window;
            dgv.CellClick += Dgv_CellClick;

            ThemCot("MaPhong", "Mã", 7);
            ThemCot("TenNhaTro", "Nhà trọ", 20);
            ThemCot("TenPhong", "Phòng", 12);
            var cotDienTich = ThemCot("DienTich", "Diện tích (m²)", 12);
            cotDienTich.DefaultCellStyle.Format = "0.#";
            var cotGia = ThemCot("GiaThue", "Giá thuê (VNĐ)", 14);
            cotGia.DefaultCellStyle.Format = "N0";
            cotGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            ThemCot("SoNguoiToiDa", "Số người", 9);
            ThemCot("TrangThai", "Trạng thái", 12);
            ThemCot("GhiChu", "Ghi chú", 18);

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 10) };
            pnlGrid.Controls.Add(dgv);

            // --- Khu nhập liệu bên phải ---
            txtMa.ReadOnly = true;

            cboNhaTro.DropDownStyle = ComboBoxStyle.DropDownList;

            txtTenPhong.MaxLength = 50;

            nudDienTich.DecimalPlaces = 1;
            nudDienTich.Minimum = 0;
            nudDienTich.Maximum = 1000;
            nudDienTich.Increment = 0.5M;

            nudGiaThue.Minimum = 0;
            nudGiaThue.Maximum = 100000000;
            nudGiaThue.Increment = 50000;
            nudGiaThue.ThousandsSeparator = true;

            nudSoNguoi.Minimum = 1;
            nudSoNguoi.Maximum = 20;
            nudSoNguoi.Value = 1;

            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(TrangThaiPhong.TatCa);
            cboTrangThai.SelectedIndex = 0;

            txtGhiChu.MaxLength = 255;
            txtGhiChu.Multiline = true;
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.MinimumSize = new Size(0, 70);

            var bang = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ThemDong(bang, "Mã phòng", txtMa);
            ThemDong(bang, "Nhà trọ (*)", cboNhaTro);
            ThemDong(bang, "Tên phòng (*)", txtTenPhong);
            ThemDong(bang, "Diện tích m² (*)", nudDienTich);
            ThemDong(bang, "Giá thuê VNĐ (*)", nudGiaThue);
            ThemDong(bang, "Số người tối đa", nudSoNguoi);
            ThemDong(bang, "Trạng thái", cboTrangThai);
            ThemDong(bang, "Ghi chú", txtGhiChu);

            CauHinhNut(btnThem, "Thêm", 78, 32, BtnThem_Click);
            CauHinhNut(btnSua, "Sửa", 78, 32, BtnSua_Click);
            CauHinhNut(btnXoa, "Xóa", 78, 32, BtnXoa_Click);
            CauHinhNut(btnLamMoi, "Làm mới", 78, 32, (s, e) => XoaForm());

            var pnlNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(0, 10, 0, 0)
            };
            pnlNut.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            var grp = new GroupBox
            {
                Text = "Thông tin phòng trọ",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            // Control thêm sau sẽ nằm trên cùng => thêm nút trước, bảng nhập liệu sau
            grp.Controls.Add(pnlNut);
            grp.Controls.Add(bang);

            var pnlPhai = new Panel { Dock = DockStyle.Right, Width = 380, Padding = new Padding(10, 0, 10, 10) };
            pnlPhai.Controls.Add(grp);

            // Thứ tự thêm vào form: phần Fill thêm trước, phần Right rồi Top thêm sau
            Controls.Add(pnlGrid);
            Controls.Add(pnlPhai);
            Controls.Add(pnlTren);
        }

        private DataGridViewTextBoxColumn ThemCot(string tenThuocTinh, string tieuDe, float tyLe)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                DataPropertyName = tenThuocTinh,
                HeaderText = tieuDe,
                FillWeight = tyLe
            };
            dgv.Columns.Add(cot);
            return cot;
        }

        private static void ThemDong(TableLayoutPanel bang, string nhan, Control oNhap)
        {
            int dong = bang.Controls.Count / 2;   // mỗi dòng gồm 2 control: nhãn + ô nhập
            bang.RowCount = dong + 1;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            bang.Controls.Add(new Label
            {
                Text = nhan,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 8, 8, 8)
            }, 0, dong);

            oNhap.Dock = DockStyle.Fill;
            oNhap.Margin = new Padding(3, 5, 3, 5);
            bang.Controls.Add(oNhap, 1, dong);
        }

        private static void CauHinhNut(Button nut, string chu, int rong, int cao, EventHandler suKien)
        {
            nut.Text = chu;
            nut.Size = new Size(rong, cao);
            nut.Click += suKien;
        }

        // =====================================================================
        //  NẠP DỮ LIỆU, HIỂN THỊ & TÌM KIẾM
        // =====================================================================

        // Nạp danh sách nhà trọ vào 2 ô chọn: ô nhập liệu và ô lọc
        private void NapDanhSachNhaTro()
        {
            try
            {
                var dsNhaTro = nhaTroBll.LayTatCa();

                // Ô nhập liệu: chỉ gồm các nhà trọ thật
                // (đặt DisplayMember/ValueMember TRƯỚC rồi mới gán DataSource)
                cboNhaTro.DisplayMember = nameof(NhaTroDTO.TenNhaTro);
                cboNhaTro.ValueMember = nameof(NhaTroDTO.MaNhaTro);
                cboNhaTro.DataSource = new List<NhaTroDTO>(dsNhaTro);

                // Ô lọc: thêm mục "Tất cả" (MaNhaTro = 0) lên đầu danh sách
                var dsLoc = new List<NhaTroDTO>(dsNhaTro);
                dsLoc.Insert(0, new NhaTroDTO { MaNhaTro = 0, TenNhaTro = "-- Tất cả nhà trọ --" });
                cboLocNhaTro.DisplayMember = nameof(NhaTroDTO.TenNhaTro);
                cboLocNhaTro.ValueMember = nameof(NhaTroDTO.MaNhaTro);
                cboLocNhaTro.DataSource = dsLoc;
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // Đọc từ khóa + bộ lọc hiện tại rồi hiển thị kết quả lên bảng
        private void NapDuLieu()
        {
            try
            {
                int maNhaTro = cboLocNhaTro.SelectedValue is int ma ? ma : 0;
                string trangThai = cboLocTrangThai.SelectedIndex <= 0 ? "" : cboLocTrangThai.Text;

                dgv.DataSource = bll.TimKiem(txtTimKiem.Text, maNhaTro, trangThai);
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // Bỏ hết bộ lọc, xóa form nhập và hiển thị lại toàn bộ danh sách
        private void TaiLaiTatCa()
        {
            txtTimKiem.Clear();
            if (cboLocNhaTro.Items.Count > 0) cboLocNhaTro.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            XoaForm();
            NapDuLieu();
        }

        // Khi bấm vào 1 dòng trong bảng => đưa dữ liệu lên các ô nhập để sửa/xóa
        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;                                    // bấm vào tiêu đề cột
            if (dgv.Rows[e.RowIndex].DataBoundItem is not PhongTroDTO p) return;

            maDangChon = p.MaPhong;
            txtMa.Text = p.MaPhong.ToString();
            cboNhaTro.SelectedValue = p.MaNhaTro;
            txtTenPhong.Text = p.TenPhong;
            // Math.Clamp: tránh lỗi nếu dữ liệu trong DB vượt giới hạn của ô số
            nudDienTich.Value = Math.Clamp(p.DienTich, nudDienTich.Minimum, nudDienTich.Maximum);
            nudGiaThue.Value = Math.Clamp(p.GiaThue, nudGiaThue.Minimum, nudGiaThue.Maximum);
            nudSoNguoi.Value = Math.Clamp(p.SoNguoiToiDa, (int)nudSoNguoi.Minimum, (int)nudSoNguoi.Maximum);
            cboTrangThai.SelectedItem = p.TrangThai;
            txtGhiChu.Text = p.GhiChu;
        }

        // =====================================================================
        //  THÊM / SỬA / XÓA
        // =====================================================================
        private void BtnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                var (ok, msg) = bll.Them(LayDuLieuTuForm());
                HienThongBao(ok, msg);
                if (ok) TaiLaiTatCa();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (maDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần sửa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var (ok, msg) = bll.Sua(LayDuLieuTuForm());
                HienThongBao(ok, msg);
                if (ok) TaiLaiTatCa();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (maDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var hoi = MessageBox.Show($"Bạn có chắc muốn xóa phòng \"{txtTenPhong.Text}\" không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            try
            {
                var (ok, msg) = bll.Xoa(maDangChon);
                HienThongBao(ok, msg);
                if (ok) TaiLaiTatCa();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =====================================================================
        //  HÀM PHỤ
        // =====================================================================
        private PhongTroDTO LayDuLieuTuForm()
        {
            return new PhongTroDTO
            {
                MaPhong = maDangChon,
                MaNhaTro = cboNhaTro.SelectedValue is int ma ? ma : 0,
                TenPhong = txtTenPhong.Text,
                DienTich = nudDienTich.Value,
                GiaThue = nudGiaThue.Value,
                SoNguoiToiDa = (int)nudSoNguoi.Value,
                TrangThai = cboTrangThai.Text,
                GhiChu = txtGhiChu.Text
            };
        }

        private void XoaForm()
        {
            maDangChon = 0;
            txtMa.Clear();
            if (cboNhaTro.Items.Count > 0) cboNhaTro.SelectedIndex = 0;
            txtTenPhong.Clear();
            nudDienTich.Value = 0;
            nudGiaThue.Value = 0;
            nudSoNguoi.Value = 1;
            cboTrangThai.SelectedIndex = 0;
            txtGhiChu.Clear();
            dgv.ClearSelection();
            txtTenPhong.Focus();
        }

        private static void HienThongBao(bool thanhCong, string noiDung)
        {
            MessageBox.Show(noiDung,
                thanhCong ? "Thành công" : "Thông báo",
                MessageBoxButtons.OK,
                thanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private static void BaoLoi(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
