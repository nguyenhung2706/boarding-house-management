using QuanLyNhaTro.BLL;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.GUI
{
    // Form này được dựng hoàn toàn bằng code (không có file Designer),
    // nên gắn DesignerCategory("Code") để Visual Studio mở bằng trình soạn code khi bấm đúp.
    [System.ComponentModel.DesignerCategory("Code")]
    public class FrmQuanLyNhaTro : Form
    {
        private readonly NhaTroBLL bll = new NhaTroBLL();
        private int maDangChon = 0;   // Mã nhà trọ đang chọn trong bảng (0 = chưa chọn)

        // ----- Thanh tìm kiếm -----
        private readonly TextBox txtTimKiem = new TextBox();
        private readonly Button btnTimKiem = new Button();
        private readonly Button btnHienTatCa = new Button();

        // ----- Bảng hiển thị -----
        private readonly DataGridView dgv = new DataGridView();

        // ----- Ô nhập liệu -----
        private readonly TextBox txtMa = new TextBox();
        private readonly TextBox txtTen = new TextBox();
        private readonly TextBox txtDiaChi = new TextBox();
        private readonly TextBox txtChuNha = new TextBox();
        private readonly TextBox txtSdt = new TextBox();
        private readonly TextBox txtGhiChu = new TextBox();

        // ----- Nút chức năng -----
        private readonly Button btnThem = new Button();
        private readonly Button btnSua = new Button();
        private readonly Button btnXoa = new Button();
        private readonly Button btnLamMoi = new Button();

        public FrmQuanLyNhaTro()
        {
            KhoiTaoGiaoDien();
            Load += (s, e) => NapDuLieu();
        }

        // =====================================================================
        //  DỰNG GIAO DIỆN
        // =====================================================================
        private void KhoiTaoGiaoDien()
        {
            Text = "Quản lý nhà trọ";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 580);
            MinimumSize = new Size(900, 520);

            // --- Thanh tìm kiếm phía trên ---
            txtTimKiem.Width = 320;
            txtTimKiem.PlaceholderText = "Nhập tên, địa chỉ, chủ nhà hoặc số điện thoại...";
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    NapDuLieu(txtTimKiem.Text);
                }
            };
            CauHinhNut(btnTimKiem, "Tìm kiếm", 90, 27, (s, e) => NapDuLieu(txtTimKiem.Text));
            CauHinhNut(btnHienTatCa, "Hiển thị tất cả", 120, 27, (s, e) => TaiLaiTatCa());

            var pnlTren = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10, 10, 10, 0)
            };
            pnlTren.Controls.Add(new Label { Text = "Tìm kiếm:", AutoSize = true, Margin = new Padding(3, 6, 3, 0) });
            pnlTren.Controls.Add(txtTimKiem);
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

            ThemCot("MaNhaTro", "Mã", 8);
            ThemCot("TenNhaTro", "Tên nhà trọ", 22);
            ThemCot("DiaChi", "Địa chỉ", 30);
            ThemCot("TenChuNha", "Chủ nhà", 18);
            ThemCot("SoDienThoai", "Số điện thoại", 14);
            ThemCot("GhiChu", "Ghi chú", 20);

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 10) };
            pnlGrid.Controls.Add(dgv);

            // --- Khu nhập liệu bên phải ---
            txtMa.ReadOnly = true;
            txtTen.MaxLength = 100;
            txtDiaChi.MaxLength = 255;
            txtChuNha.MaxLength = 100;
            txtSdt.MaxLength = 15;
            txtGhiChu.MaxLength = 255;
            txtGhiChu.Multiline = true;
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.MinimumSize = new Size(0, 70);

            var bang = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ThemDong(bang, "Mã nhà trọ", txtMa);
            ThemDong(bang, "Tên nhà trọ (*)", txtTen);
            ThemDong(bang, "Địa chỉ (*)", txtDiaChi);
            ThemDong(bang, "Chủ nhà", txtChuNha);
            ThemDong(bang, "Số điện thoại", txtSdt);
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
                Text = "Thông tin nhà trọ",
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

        private void ThemCot(string tenThuocTinh, string tieuDe, float tyLe)
        {
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = tenThuocTinh,
                HeaderText = tieuDe,
                FillWeight = tyLe
            });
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
        //  HIỂN THỊ & TÌM KIẾM
        // =====================================================================
        private void NapDuLieu(string tuKhoa = "")
        {
            try
            {
                dgv.DataSource = bll.TimKiem(tuKhoa);
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // Xóa ô tìm kiếm, xóa form nhập và hiển thị lại toàn bộ danh sách
        private void TaiLaiTatCa()
        {
            txtTimKiem.Clear();
            XoaForm();
            NapDuLieu();
        }

        // Khi bấm vào 1 dòng trong bảng => đưa dữ liệu lên các ô nhập để sửa/xóa
        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;                                   // bấm vào tiêu đề cột
            if (dgv.Rows[e.RowIndex].DataBoundItem is not NhaTroDTO n) return;

            maDangChon = n.MaNhaTro;
            txtMa.Text = n.MaNhaTro.ToString();
            txtTen.Text = n.TenNhaTro;
            txtDiaChi.Text = n.DiaChi;
            txtChuNha.Text = n.TenChuNha;
            txtSdt.Text = n.SoDienThoai;
            txtGhiChu.Text = n.GhiChu;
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
                MessageBox.Show("Vui lòng chọn nhà trọ cần sửa trong bảng.", "Thông báo",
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
                MessageBox.Show("Vui lòng chọn nhà trọ cần xóa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var hoi = MessageBox.Show($"Bạn có chắc muốn xóa nhà trọ \"{txtTen.Text}\" không?",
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
        private NhaTroDTO LayDuLieuTuForm()
        {
            return new NhaTroDTO
            {
                MaNhaTro = maDangChon,
                TenNhaTro = txtTen.Text,
                DiaChi = txtDiaChi.Text,
                TenChuNha = txtChuNha.Text,
                SoDienThoai = txtSdt.Text,
                GhiChu = txtGhiChu.Text
            };
        }

        private void XoaForm()
        {
            maDangChon = 0;
            txtMa.Clear();
            txtTen.Clear();
            txtDiaChi.Clear();
            txtChuNha.Clear();
            txtSdt.Clear();
            txtGhiChu.Clear();
            dgv.ClearSelection();
            txtTen.Focus();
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
