
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.GUI
{
    public partial class FrmHoaDon : Form
    {
        private readonly HoaDonDAL hoaDonDAL = new HoaDonDAL();

        private ComboBox cboHopDong = new ComboBox();
        private ComboBox cboTrangThai = new ComboBox();
        private ComboBox cboLocTrangThai = new ComboBox();
        private ComboBox cboLocThang = new ComboBox();
        private ComboBox cboLocNam = new ComboBox();

        private NumericUpDown numThang = new NumericUpDown();
        private NumericUpDown numNam = new NumericUpDown();
        private NumericUpDown numDienCu = new NumericUpDown();
        private NumericUpDown numDienMoi = new NumericUpDown();
        private NumericUpDown numDonGiaDien = new NumericUpDown();
        private NumericUpDown numNuocCu = new NumericUpDown();
        private NumericUpDown numNuocMoi = new NumericUpDown();
        private NumericUpDown numDonGiaNuoc = new NumericUpDown();
        private NumericUpDown numPhiDichVu = new NumericUpDown();
        private NumericUpDown numChiPhiKhac = new NumericUpDown();

        private Label lblTienPhong = new Label();
        private Label lblTienDien = new Label();
        private Label lblTienNuoc = new Label();
        private Label lblTongTien = new Label();

        private TextBox txtTimKiem = new TextBox();
        private DataGridView dgvHoaDon = new DataGridView();

        private int maHoaDonDangChon = 0;

        public FrmHoaDon()
        {
            InitializeComponent();

            TaoGiaoDien();
            LoadDanhSachHopDong();
            LoadDanhSachHoaDon();
        }

        // ==========================================
        // TẠO GIAO DIỆN
        // ==========================================

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý hóa đơn";
            this.BackColor = Color.White;
            this.Size = new Size(1100, 750);
            this.MinimumSize = new Size(900, 650);

            Panel pnlNhap = new Panel();
            pnlNhap.Dock = DockStyle.Top;
            pnlNhap.Height = 300;
            pnlNhap.BackColor = Color.WhiteSmoke;
            this.Controls.Add(pnlNhap);

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ HÓA ĐƠN";
            lblTieuDe.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(20, 10);
            lblTieuDe.AutoSize = true;
            pnlNhap.Controls.Add(lblTieuDe);

            // Hợp đồng
            ThemLabel(pnlNhap, "Hợp đồng:", 20, 55);
            cboHopDong.Location = new Point(20, 80);
            cboHopDong.Size = new Size(350, 30);
            cboHopDong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHopDong.SelectedIndexChanged += cboHopDong_SelectedIndexChanged;
            pnlNhap.Controls.Add(cboHopDong);

            // Tháng
            ThemLabel(pnlNhap, "Tháng:", 390, 55);
            CauHinhSo(numThang, 1, 12, 12);
            numThang.Location = new Point(390, 80);
            pnlNhap.Controls.Add(numThang);

            // Năm
            ThemLabel(pnlNhap, "Năm:", 500, 55);
            CauHinhSo(numNam, 2020, 2100, DateTime.Now.Year);
            numNam.Location = new Point(500, 80);
            pnlNhap.Controls.Add(numNam);

            // Tiền phòng
            ThemLabel(pnlNhap, "Tiền phòng:", 630, 55);
            lblTienPhong.Location = new Point(630, 82);
            lblTienPhong.AutoSize = true;
            lblTienPhong.Font = new Font("Arial", 10, FontStyle.Bold);
            pnlNhap.Controls.Add(lblTienPhong);

            // Điện
            ThemLabel(pnlNhap, "Số điện cũ:", 20, 125);
            CauHinhSo(numDienCu, 0, 10000000, 0);
            numDienCu.Location = new Point(20, 150);
            pnlNhap.Controls.Add(numDienCu);

            ThemLabel(pnlNhap, "Số điện mới:", 160, 125);
            CauHinhSo(numDienMoi, 0, 10000000, 0);
            numDienMoi.Location = new Point(160, 150);
            pnlNhap.Controls.Add(numDienMoi);

            ThemLabel(pnlNhap, "Đơn giá điện:", 300, 125);
            CauHinhTien(numDonGiaDien, 3500);
            numDonGiaDien.Location = new Point(300, 150);
            pnlNhap.Controls.Add(numDonGiaDien);

            ThemLabel(pnlNhap, "Tiền điện:", 450, 125);
            lblTienDien.Location = new Point(450, 152);
            lblTienDien.AutoSize = true;
            pnlNhap.Controls.Add(lblTienDien);

            // Nước
            ThemLabel(pnlNhap, "Số nước cũ:", 20, 190);
            CauHinhSo(numNuocCu, 0, 10000000, 0);
            numNuocCu.Location = new Point(20, 215);
            pnlNhap.Controls.Add(numNuocCu);

            ThemLabel(pnlNhap, "Số nước mới:", 160, 190);
            CauHinhSo(numNuocMoi, 0, 10000000, 0);
            numNuocMoi.Location = new Point(160, 215);
            pnlNhap.Controls.Add(numNuocMoi);

            ThemLabel(pnlNhap, "Đơn giá nước:", 300, 190);
            CauHinhTien(numDonGiaNuoc, 15000);
            numDonGiaNuoc.Location = new Point(300, 215);
            pnlNhap.Controls.Add(numDonGiaNuoc);

            ThemLabel(pnlNhap, "Tiền nước:", 450, 190);
            lblTienNuoc.Location = new Point(450, 217);
            lblTienNuoc.AutoSize = true;
            pnlNhap.Controls.Add(lblTienNuoc);

            // Dịch vụ và chi phí khác
            ThemLabel(pnlNhap, "Phí dịch vụ:", 630, 125);
            CauHinhTien(numPhiDichVu, 100000);
            numPhiDichVu.Location = new Point(630, 150);
            pnlNhap.Controls.Add(numPhiDichVu);

            ThemLabel(pnlNhap, "Chi phí khác:", 630, 190);
            CauHinhTien(numChiPhiKhac, 0);
            numChiPhiKhac.Location = new Point(630, 215);
            pnlNhap.Controls.Add(numChiPhiKhac);

            // Tổng tiền
            ThemLabel(pnlNhap, "TỔNG TIỀN:", 830, 125);
            lblTongTien.Text = "0 đ";
            lblTongTien.Location = new Point(830, 155);
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTongTien.ForeColor = Color.DarkRed;
            pnlNhap.Controls.Add(lblTongTien);

            // Trạng thái
            ThemLabel(pnlNhap, "Trạng thái:", 830, 190);
            cboTrangThai.Location = new Point(830, 215);
            cboTrangThai.Size = new Size(180, 30);
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.Add("Chưa thanh toán");
            cboTrangThai.Items.Add("Đã thanh toán");
            cboTrangThai.SelectedIndex = 0;
            pnlNhap.Controls.Add(cboTrangThai);

            // Các nút chức năng
            TaoButton(pnlNhap, "Thêm", 20, 260, ThemHoaDon_Click);
            TaoButton(pnlNhap, "Sửa", 120, 260, SuaHoaDon_Click);
            TaoButton(pnlNhap, "Xóa", 220, 260, XoaHoaDon_Click);
            TaoButton(pnlNhap, "Làm mới", 320, 260, LamMoi_Click);
            TaoButton(pnlNhap, "Tính tiền", 420, 260, (s, e) => TinhTien());

            // Bộ lọc danh sách
            Panel pnlLoc = new Panel();
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Height = 55;
            pnlLoc.BackColor = Color.White;
            this.Controls.Add(pnlLoc);

            ThemLabel(pnlLoc, "Tìm kiếm:", 15, 5);
            txtTimKiem.Location = new Point(15, 27);
            txtTimKiem.Size = new Size(220, 25);
            pnlLoc.Controls.Add(txtTimKiem);

            ThemLabel(pnlLoc, "Trạng thái:", 250, 5);
            cboLocTrangThai.Location = new Point(250, 27);
            cboLocTrangThai.Size = new Size(150, 25);
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Items.AddRange(
                new object[] { "Tất cả", "Chưa thanh toán", "Đã thanh toán" });
            cboLocTrangThai.SelectedIndex = 0;
            pnlLoc.Controls.Add(cboLocTrangThai);

            ThemLabel(pnlLoc, "Tháng:", 420, 5);
            cboLocThang.Location = new Point(420, 27);
            cboLocThang.Size = new Size(80, 25);
            cboLocThang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocThang.Items.Add("Tất cả");
            for (int i = 1; i <= 12; i++)
                cboLocThang.Items.Add(i.ToString());
            cboLocThang.SelectedIndex = 0;
            pnlLoc.Controls.Add(cboLocThang);

            ThemLabel(pnlLoc, "Năm:", 520, 5);
            cboLocNam.Location = new Point(520, 27);
            cboLocNam.Size = new Size(100, 25);
            cboLocNam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocNam.Items.Add("Tất cả");
            for (int i = DateTime.Now.Year; i >= 2020; i--)
                cboLocNam.Items.Add(i.ToString());
            cboLocNam.SelectedIndex = 0;
            pnlLoc.Controls.Add(cboLocNam);

            Button btnTim = new Button();
            btnTim.Text = "Tìm kiếm";
            btnTim.Location = new Point(650, 25);
            btnTim.Size = new Size(100, 30);
            btnTim.Click += (s, e) => LoadDanhSachHoaDon();
            pnlLoc.Controls.Add(btnTim);

            // Bảng hóa đơn
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
            this.Controls.Add(dgvHoaDon);

            // Đảm bảo bảng nằm dưới các vùng nhập và lọc
            dgvHoaDon.BringToFront();
            pnlLoc.BringToFront();
            pnlNhap.BringToFront();

            // Tự tính lại tiền khi thay đổi chỉ số
            numDienCu.ValueChanged += (s, e) => TinhTien();
            numDienMoi.ValueChanged += (s, e) => TinhTien();
            numNuocCu.ValueChanged += (s, e) => TinhTien();
            numNuocMoi.ValueChanged += (s, e) => TinhTien();
            numDonGiaDien.ValueChanged += (s, e) => TinhTien();
            numDonGiaNuoc.ValueChanged += (s, e) => TinhTien();
            numPhiDichVu.ValueChanged += (s, e) => TinhTien();
            numChiPhiKhac.ValueChanged += (s, e) => TinhTien();
        }

        // ==========================================
        // HÀM TẠO CONTROL
        // ==========================================

        private void ThemLabel(Control parent, string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            parent.Controls.Add(lbl);
        }

        private void TaoButton(
            Control parent, string text, int x, int y, EventHandler suKien)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(90, 30);
            btn.Click += suKien;
            parent.Controls.Add(btn);
        }

        private void CauHinhSo(
            NumericUpDown control, int min, int max, int value)
        {
            control.Minimum = min;
            control.Maximum = max;
            control.Value = value;
            control.Size = new Size(110, 25);
            control.DecimalPlaces = 0;
            control.ThousandsSeparator = true;
        }

        private void CauHinhTien(NumericUpDown control, decimal value)
        {
            control.Minimum = 0;
            control.Maximum = 1000000000;
            control.Value = value;
            control.Size = new Size(120, 25);
            control.DecimalPlaces = 0;
            control.ThousandsSeparator = true;
        }

        // ==========================================
        // TẢI DANH SÁCH HỢP ĐỒNG
        // ==========================================

        private void LoadDanhSachHopDong()
        {
            try
            {
                DataTable dt = hoaDonDAL.GetDanhSachHopDong();

                if (!dt.Columns.Contains("ThongTinHopDong"))
                    dt.Columns.Add("ThongTinHopDong", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    row["ThongTinHopDong"] =
                        "HĐ " + row["MaHopDong"] +
                        " - Phòng " + row["TenPhong"] +
                        " - " + row["HoTen"];
                }

                cboHopDong.DataSource = dt;
                cboHopDong.DisplayMember = "ThongTinHopDong";
                cboHopDong.ValueMember = "MaHopDong";

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Chưa có hợp đồng phù hợp để lập hóa đơn.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hợp đồng: " + ex.Message);
            }
        }

        private void cboHopDong_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboHopDong.SelectedItem is not DataRowView row)
                return;

            lblTienPhong.Text =
                Convert.ToDecimal(row["GiaPhong"]).ToString("N0") + " đ";

            numDonGiaDien.Value =
                Convert.ToDecimal(row["DonGiaDien"]);

            numDonGiaNuoc.Value =
                Convert.ToDecimal(row["DonGiaNuoc"]);

            numPhiDichVu.Value =
                Convert.ToDecimal(row["PhiDichVu"]);

            int maHopDong = Convert.ToInt32(row["MaHopDong"]);

            try
            {
                DataTable dt = hoaDonDAL.GetChiSoThangTruoc(maHopDong);

                if (dt.Rows.Count > 0)
                {
                    numDienCu.Value = Convert.ToDecimal(dt.Rows[0]["SoDienMoi"]);
                    numDienMoi.Value = numDienCu.Value;

                    numNuocCu.Value = Convert.ToDecimal(dt.Rows[0]["SoNuocMoi"]);
                    numNuocMoi.Value = numNuocCu.Value;
                }
                else
                {
                    numDienCu.Value = 0;
                    numDienMoi.Value = 0;
                    numNuocCu.Value = 0;
                    numNuocMoi.Value = 0;
                }

                TinhTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy chỉ số tháng trước: " + ex.Message);
            }
        }

        // ==========================================
        // TÍNH TIỀN
        // ==========================================

        private void TinhTien()
        {
            decimal tienPhong = 0;

            if (cboHopDong.SelectedItem is DataRowView row)
                tienPhong = Convert.ToDecimal(row["GiaPhong"]);

            decimal tienDien =
                (numDienMoi.Value - numDienCu.Value) * numDonGiaDien.Value;

            decimal tienNuoc =
                (numNuocMoi.Value - numNuocCu.Value) * numDonGiaNuoc.Value;

            if (tienDien < 0) tienDien = 0;
            if (tienNuoc < 0) tienNuoc = 0;

            decimal tongTien =
                tienPhong +
                tienDien +
                tienNuoc +
                numPhiDichVu.Value +
                numChiPhiKhac.Value;

            lblTienDien.Text = tienDien.ToString("N0") + " đ";
            lblTienNuoc.Text = tienNuoc.ToString("N0") + " đ";
            lblTongTien.Text = tongTien.ToString("N0") + " đ";
        }

        // ==========================================
        // LẤY DỮ LIỆU TỪ FORM
        // ==========================================

        private HoaDonDTO LayHoaDonTuForm()
        {
            if (cboHopDong.SelectedItem is not DataRowView row)
                throw new Exception("Bạn chưa chọn hợp đồng.");

            if (numDienMoi.Value < numDienCu.Value)
                throw new Exception("Chỉ số điện mới không được nhỏ hơn chỉ số cũ.");

            if (numNuocMoi.Value < numNuocCu.Value)
                throw new Exception("Chỉ số nước mới không được nhỏ hơn chỉ số cũ.");

            decimal tienPhong = Convert.ToDecimal(row["GiaPhong"]);
            decimal tienDien =
                (numDienMoi.Value - numDienCu.Value) * numDonGiaDien.Value;
            decimal tienNuoc =
                (numNuocMoi.Value - numNuocCu.Value) * numDonGiaNuoc.Value;

            return new HoaDonDTO
            {
                MaHopDong = Convert.ToInt32(row["MaHopDong"]),
                Thang = (int)numThang.Value,
                Nam = (int)numNam.Value,

                TienPhong = tienPhong,

                SoDienCu = (int)numDienCu.Value,
                SoDienMoi = (int)numDienMoi.Value,
                DonGiaDien = numDonGiaDien.Value,
                TienDien = tienDien,

                SoNuocCu = (int)numNuocCu.Value,
                SoNuocMoi = (int)numNuocMoi.Value,
                DonGiaNuoc = numDonGiaNuoc.Value,
                TienNuoc = tienNuoc,

                PhiDichVu = numPhiDichVu.Value,
                ChiPhiKhac = numChiPhiKhac.Value,

                TongTien = tienPhong + tienDien + tienNuoc
                           + numPhiDichVu.Value + numChiPhiKhac.Value,

                TrangThai = cboTrangThai.Text,
                NgayLap = DateTime.Now
            };
        }

        // ==========================================
        // THÊM HÓA ĐƠN
        // ==========================================

        private void ThemHoaDon_Click(object? sender, EventArgs e)
        {
            try
            {
                HoaDonDTO hd = LayHoaDonTuForm();

                if (hoaDonDAL.ThemHoaDon(hd))
                {
                    MessageBox.Show("Thêm hóa đơn thành công.");
                    LoadDanhSachHoaDon();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm hóa đơn: " + ex.Message);
            }
        }

        // ==========================================
        // SỬA HÓA ĐƠN
        // ==========================================

        private void SuaHoaDon_Click(object? sender, EventArgs e)
        {
            try
            {
                if (maHoaDonDangChon == 0)
                {
                    MessageBox.Show("Bạn hãy chọn hóa đơn cần sửa.");
                    return;
                }

                HoaDonDTO hd = LayHoaDonTuForm();
                hd.MaHoaDon = maHoaDonDangChon;

                if (hoaDonDAL.SuaHoaDon(hd))
                {
                    MessageBox.Show("Cập nhật hóa đơn thành công.");
                    LoadDanhSachHoaDon();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể sửa hóa đơn: " + ex.Message);
            }
        }

        // ==========================================
        // XÓA HÓA ĐƠN
        // ==========================================

        private void XoaHoaDon_Click(object? sender, EventArgs e)
        {
            if (maHoaDonDangChon == 0)
            {
                MessageBox.Show("Bạn hãy chọn hóa đơn cần xóa.");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa hóa đơn này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
                return;

            try
            {
                if (hoaDonDAL.XoaHoaDon(maHoaDonDangChon))
                {
                    MessageBox.Show("Xóa hóa đơn thành công.");
                    LoadDanhSachHoaDon();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa hóa đơn: " + ex.Message);
            }
        }

        // ==========================================
        // TẢI DANH SÁCH HÓA ĐƠN
        // ==========================================

        private void LoadDanhSachHoaDon()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                string trangThai = cboLocTrangThai.Text;

                int thang = 0;
                int nam = 0;

                if (int.TryParse(cboLocThang.Text, out int t))
                    thang = t;

                if (int.TryParse(cboLocNam.Text, out int n))
                    nam = n;

                DataTable dt = hoaDonDAL.GetAllHoaDon(
                    tuKhoa, trangThai, thang, nam);

                dgvHoaDon.DataSource = dt;

                if (dgvHoaDon.Columns.Contains("MaHoaDon"))
                    dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";

                if (dgvHoaDon.Columns.Contains("MaHopDong"))
                    dgvHoaDon.Columns["MaHopDong"].HeaderText = "Mã hợp đồng";

                if (dgvHoaDon.Columns.Contains("Thang"))
                    dgvHoaDon.Columns["Thang"].HeaderText = "Tháng";

                if (dgvHoaDon.Columns.Contains("Nam"))
                    dgvHoaDon.Columns["Nam"].HeaderText = "Năm";

                if (dgvHoaDon.Columns.Contains("TenPhong"))
                    dgvHoaDon.Columns["TenPhong"].HeaderText = "Phòng";

                if (dgvHoaDon.Columns.Contains("HoTen"))
                    dgvHoaDon.Columns["HoTen"].HeaderText = "Khách thuê";

                if (dgvHoaDon.Columns.Contains("TongTien"))
                    dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                if (dgvHoaDon.Columns.Contains("TienPhong"))
                    dgvHoaDon.Columns["TienPhong"].DefaultCellStyle.Format = "N0";

                if (dgvHoaDon.Columns.Contains("TienDien"))
                    dgvHoaDon.Columns["TienDien"].DefaultCellStyle.Format = "N0";

                if (dgvHoaDon.Columns.Contains("TienNuoc"))
                    dgvHoaDon.Columns["TienNuoc"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message);
            }
        }

        // ==========================================
        // CHỌN HÓA ĐƠN TRÊN BẢNG
        // ==========================================

        private void dgvHoaDon_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null ||
                dgvHoaDon.CurrentRow.DataBoundItem is not DataRowView row)
                return;

            try
            {
                maHoaDonDangChon = Convert.ToInt32(row["MaHoaDon"]);

                int maHopDong = Convert.ToInt32(row["MaHopDong"]);

                cboHopDong.SelectedValue = maHopDong;

                numThang.Value = Convert.ToDecimal(row["Thang"]);
                numNam.Value = Convert.ToDecimal(row["Nam"]);

                numDienCu.Value = Convert.ToDecimal(row["SoDienCu"]);
                numDienMoi.Value = Convert.ToDecimal(row["SoDienMoi"]);

                numNuocCu.Value = Convert.ToDecimal(row["SoNuocCu"]);
                numNuocMoi.Value = Convert.ToDecimal(row["SoNuocMoi"]);

                numDonGiaDien.Value = Convert.ToDecimal(row["DonGiaDien"]);
                numDonGiaNuoc.Value = Convert.ToDecimal(row["DonGiaNuoc"]);

                numPhiDichVu.Value = Convert.ToDecimal(row["PhiDichVu"]);
                numChiPhiKhac.Value = Convert.ToDecimal(row["ChiPhiKhac"]);

                cboTrangThai.Text = row["TrangThai"].ToString();

                TinhTien();
            }
            catch
            {
                // Bỏ qua khi bảng chưa có dòng dữ liệu hợp lệ
            }
        }

        // ==========================================
        // LÀM MỚI FORM
        // ==========================================

        private void LamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            maHoaDonDangChon = 0;

            if (cboHopDong.Items.Count > 0)
                cboHopDong.SelectedIndex = 0;

            numThang.Value = DateTime.Now.Month;
            numNam.Value = DateTime.Now.Year;

            numDienCu.Value = 0;
            numDienMoi.Value = 0;
            numNuocCu.Value = 0;
            numNuocMoi.Value = 0;

            numChiPhiKhac.Value = 0;
            cboTrangThai.SelectedIndex = 0;

            TinhTien();
            dgvHoaDon.ClearSelection();
        }
    }
}
