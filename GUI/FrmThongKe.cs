
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyNhaTro.DAL;

namespace QuanLyNhaTro.GUI
{
    public partial class FrmThongKe : Form
    {
        private Label lblTongPhong = null!;
        private Label lblPhongThue = null!;
        private Label lblPhongTrong = null!;
        private Label lblDoanhThu = null!;

        private Label lblSoDaThanhToan = null!;
        private Label lblSoChuaThanhToan = null!;

        private ComboBox cboNam = null!;
        private DataGridView dgvThongKe = null!;
        private Panel pnlBieuDo = null!;

        private readonly ThongKeDAL thongKeDAL = new ThongKeDAL();

        private DataTable doanhThuTheoThang = new DataTable();

        private Color xanhChuDao = Color.FromArgb(37, 99, 235);
        private Color mauNen = Color.FromArgb(245, 247, 251);

        public FrmThongKe()
        {
            InitializeComponent();

            TaoGiaoDien();

            // Nạp dữ liệu khi mở form
            this.Load += FrmThongKe_Load;

            // Cập nhật khi chọn năm khác
            cboNam.SelectedIndexChanged += CboNam_SelectedIndexChanged;
        }

        private void FrmThongKe_Load(object? sender, EventArgs e)
        {
            LoadThongKeTongQuan();
            LoadThongKeTheoThang();
        }

        // ==============================
        // GIAO DIỆN
        // ==============================

        private void TaoGiaoDien()
        {
            this.Text = "Thống kê quản lý nhà trọ";
            this.Size = new Size(1150, 780);
            this.MinimumSize = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = mauNen;
            this.Font = new Font("Segoe UI", 10);

            TableLayoutPanel main = new TableLayoutPanel();
            main.Dock = DockStyle.Fill;
            main.Padding = new Padding(22);
            main.ColumnCount = 1;
            main.RowCount = 4;

            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            this.Controls.Add(main);

            // TIÊU ĐỀ
            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Fill;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "THỐNG KÊ TỔNG QUAN";
            lblTieuDe.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(0, 0);

            Label lblMoTa = new Label();
            lblMoTa.Text = "Theo dõi tình hình hoạt động và doanh thu nhà trọ";
            lblMoTa.Font = new Font("Segoe UI", 9);
            lblMoTa.ForeColor = Color.Gray;
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(2, 39);

            cboNam = new ComboBox();
            cboNam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNam.Font = new Font("Segoe UI", 10);
            cboNam.Width = 120;

            for (int i = DateTime.Now.Year; i >= DateTime.Now.Year - 5; i--)
            {
                cboNam.Items.Add(i);
            }

            cboNam.SelectedIndex = 0;

            Label lblNam = new Label();
            lblNam.Text = "Năm thống kê:";
            lblNam.AutoSize = true;
            lblNam.ForeColor = Color.FromArgb(71, 85, 105);
            lblNam.Location = new Point(0, 7);

            Panel pnlLoc = new Panel();
            pnlLoc.Size = new Size(245, 35);
            pnlLoc.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            pnlLoc.Controls.Add(lblNam);
            pnlLoc.Controls.Add(cboNam);

            cboNam.Location = new Point(110, 2);

            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Controls.Add(lblMoTa);
            pnlHeader.Controls.Add(pnlLoc);

            pnlHeader.Resize += (s, e) =>
            {
                pnlLoc.Location = new Point(
                    pnlHeader.Width - pnlLoc.Width, 5);
            };

            main.Controls.Add(pnlHeader, 0, 0);

            // 4 THẺ THỐNG KÊ
            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Dock = DockStyle.Fill;
            cards.ColumnCount = 4;
            cards.RowCount = 1;

            for (int i = 0; i < 4; i++)
            {
                cards.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            cards.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            cards.Controls.Add(
                TaoTheThongKe(
                    "TỔNG SỐ PHÒNG",
                    "—",
                    "Tổng số phòng trong hệ thống",
                    Color.FromArgb(37, 99, 235)),
                0, 0);

            cards.Controls.Add(
                TaoTheThongKe(
                    "PHÒNG ĐANG THUÊ",
                    "—",
                    "Phòng có người thuê",
                    Color.FromArgb(22, 163, 74)),
                1, 0);

            cards.Controls.Add(
                TaoTheThongKe(
                    "PHÒNG CÒN TRỐNG",
                    "—",
                    "Phòng chưa có người thuê",
                    Color.FromArgb(217, 119, 6)),
                2, 0);

            cards.Controls.Add(
                TaoTheThongKe(
                    "DOANH THU ĐÃ THU",
                    "—",
                    "Tổng tiền đã thanh toán",
                    Color.FromArgb(124, 58, 237)),
                3, 0);

            main.Controls.Add(cards, 0, 1);

            // KHU VỰC BIỂU ĐỒ VÀ HÓA ĐƠN
            TableLayoutPanel khuVucGiua = new TableLayoutPanel();
            khuVucGiua.Dock = DockStyle.Fill;
            khuVucGiua.ColumnCount = 2;
            khuVucGiua.RowCount = 1;

            khuVucGiua.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 68));

            khuVucGiua.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 32));

            // KHUNG BIỂU ĐỒ
            Panel pnlBieuDoKhung = TaoKhung();
            pnlBieuDoKhung.Dock = DockStyle.Fill;
            pnlBieuDoKhung.Margin = new Padding(0, 12, 10, 12);

            Label lblBieuDo = new Label();
            lblBieuDo.Text = "DOANH THU THEO THÁNG";
            lblBieuDo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblBieuDo.ForeColor = Color.FromArgb(30, 41, 59);
            lblBieuDo.Location = new Point(18, 15);
            lblBieuDo.AutoSize = true;

            pnlBieuDo = new Panel();
            pnlBieuDo.Location = new Point(15, 55);
            pnlBieuDo.Size = new Size(600, 240);

            pnlBieuDo.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlBieuDo.BackColor = Color.White;
            pnlBieuDo.Paint += VeBieuDo;

            pnlBieuDoKhung.Controls.Add(lblBieuDo);
            pnlBieuDoKhung.Controls.Add(pnlBieuDo);

            // KHUNG TÌNH TRẠNG HÓA ĐƠN
            Panel pnlHoaDon = TaoKhung();
            pnlHoaDon.Dock = DockStyle.Fill;
            pnlHoaDon.Margin = new Padding(10, 12, 0, 12);

            Label lblHoaDon = new Label();
            lblHoaDon.Text = "TÌNH TRẠNG HÓA ĐƠN";
            lblHoaDon.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblHoaDon.ForeColor = Color.FromArgb(30, 41, 59);
            lblHoaDon.Location = new Point(18, 15);
            lblHoaDon.AutoSize = true;

            Label lblDaThanhToan = new Label();
            lblDaThanhToan.Text = "Đã thanh toán";
            lblDaThanhToan.Location = new Point(20, 85);
            lblDaThanhToan.AutoSize = true;
            lblDaThanhToan.ForeColor = Color.FromArgb(71, 85, 105);

            lblSoDaThanhToan = new Label();
            lblSoDaThanhToan.Text = "—";
            lblSoDaThanhToan.Location = new Point(20, 115);
            lblSoDaThanhToan.Font =
                new Font("Segoe UI", 21, FontStyle.Bold);
            lblSoDaThanhToan.ForeColor =
                Color.FromArgb(22, 163, 74);
            lblSoDaThanhToan.AutoSize = true;

            Label lblChuaThanhToan = new Label();
            lblChuaThanhToan.Text = "Chưa thanh toán";
            lblChuaThanhToan.Location = new Point(20, 180);
            lblChuaThanhToan.AutoSize = true;
            lblChuaThanhToan.ForeColor =
                Color.FromArgb(71, 85, 105);

            lblSoChuaThanhToan = new Label();
            lblSoChuaThanhToan.Text = "—";
            lblSoChuaThanhToan.Location = new Point(20, 210);
            lblSoChuaThanhToan.Font =
                new Font("Segoe UI", 21, FontStyle.Bold);
            lblSoChuaThanhToan.ForeColor =
                Color.FromArgb(220, 38, 38);
            lblSoChuaThanhToan.AutoSize = true;

            pnlHoaDon.Controls.Add(lblHoaDon);
            pnlHoaDon.Controls.Add(lblDaThanhToan);
            pnlHoaDon.Controls.Add(lblSoDaThanhToan);
            pnlHoaDon.Controls.Add(lblChuaThanhToan);
            pnlHoaDon.Controls.Add(lblSoChuaThanhToan);

            khuVucGiua.Controls.Add(pnlBieuDoKhung, 0, 0);
            khuVucGiua.Controls.Add(pnlHoaDon, 1, 0);

            main.Controls.Add(khuVucGiua, 0, 2);

            // BẢNG DOANH THU
            Panel pnlBang = TaoKhung();
            pnlBang.Dock = DockStyle.Fill;
            pnlBang.Margin = new Padding(0, 5, 0, 0);

            Label lblBang = new Label();
            lblBang.Text = "CHI TIẾT DOANH THU THEO THÁNG";
            lblBang.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblBang.ForeColor = Color.FromArgb(30, 41, 59);
            lblBang.Location = new Point(18, 12);
            lblBang.AutoSize = true;

            dgvThongKe = new DataGridView();
            dgvThongKe.Location = new Point(15, 48);
            dgvThongKe.Size = new Size(900, 190);

            dgvThongKe.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvThongKe.BackgroundColor = Color.White;
            dgvThongKe.BorderStyle = BorderStyle.None;
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.AllowUserToDeleteRows = false;
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersVisible = false;

            dgvThongKe.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvThongKe.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvThongKe.EnableHeadersVisualStyles = false;

            dgvThongKe.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(239, 246, 255);

            dgvThongKe.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(30, 64, 175);

            dgvThongKe.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvThongKe.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvThongKe.RowTemplate.Height = 35;

            dgvThongKe.Columns.Add("Thang", "Tháng");
            dgvThongKe.Columns.Add("SoHoaDon", "Số hóa đơn");
            dgvThongKe.Columns.Add("DaThanhToan", "Đã thanh toán");
            dgvThongKe.Columns.Add("ChuaThanhToan", "Chưa thanh toán");
            dgvThongKe.Columns.Add("DoanhThu", "Doanh thu");

            pnlBang.Controls.Add(lblBang);
            pnlBang.Controls.Add(dgvThongKe);

            main.Controls.Add(pnlBang, 0, 3);
        }

        // ==============================
        // TẠO THẺ THỐNG KÊ
        // ==============================

        private Panel TaoTheThongKe(
            string tieuDe,
            string giaTri,
            string moTa,
            Color mau)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 5, 12, 5);
            card.BackColor = Color.White;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = tieuDe;
            lblTieuDe.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            lblTieuDe.ForeColor =
                Color.FromArgb(71, 85, 105);
            lblTieuDe.Location = new Point(15, 12);
            lblTieuDe.AutoSize = true;

            Label lblGiaTri = new Label();
            lblGiaTri.Text = giaTri;
            lblGiaTri.Font =
                new Font("Segoe UI", 21, FontStyle.Bold);
            lblGiaTri.ForeColor = mau;
            lblGiaTri.Location = new Point(15, 38);
            lblGiaTri.AutoSize = true;

            Label lblMoTa = new Label();
            lblMoTa.Text = moTa;
            lblMoTa.Font = new Font("Segoe UI", 8);
            lblMoTa.ForeColor = Color.Gray;
            lblMoTa.Location = new Point(15, 85);
            lblMoTa.AutoSize = true;

            card.Controls.Add(lblTieuDe);
            card.Controls.Add(lblGiaTri);
            card.Controls.Add(lblMoTa);

            if (tieuDe == "TỔNG SỐ PHÒNG")
                lblTongPhong = lblGiaTri;
            else if (tieuDe == "PHÒNG ĐANG THUÊ")
                lblPhongThue = lblGiaTri;
            else if (tieuDe == "PHÒNG CÒN TRỐNG")
                lblPhongTrong = lblGiaTri;
            else if (tieuDe == "DOANH THU ĐÃ THU")
                lblDoanhThu = lblGiaTri;

            return card;
        }

        private Panel TaoKhung()
        {
            Panel pnl = new Panel();
            pnl.BackColor = Color.White;
            pnl.BorderStyle = BorderStyle.FixedSingle;

            return pnl;
        }

        // ==============================
        // LẤY DỮ LIỆU TỔNG QUAN
        // ==============================

        private void LoadThongKeTongQuan()
        {
            try
            {
                DataTable dt = thongKeDAL.GetThongKeTongQuan();

                if (dt.Rows.Count == 0)
                    return;

                DataRow row = dt.Rows[0];

                lblTongPhong.Text =
                    Convert.ToInt32(row["TongPhong"]).ToString();

                lblPhongThue.Text =
                    Convert.ToInt32(row["PhongDangThue"]).ToString();

                lblPhongTrong.Text =
                    Convert.ToInt32(row["PhongTrong"]).ToString();

                decimal doanhThu =
                    Convert.ToDecimal(row["DoanhThuDaThu"]);

                lblDoanhThu.Text =
                    doanhThu.ToString("N0") + " đ";

                lblSoDaThanhToan.Text =
                    Convert.ToInt32(row["HoaDonDaThanhToan"]).ToString();

                lblSoChuaThanhToan.Text =
                    Convert.ToInt32(row["HoaDonChuaThanhToan"]).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải thống kê tổng quan!\n" + ex.Message,
                    "Lỗi thống kê",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==============================
        // LẤY DOANH THU THEO THÁNG
        // ==============================

        private void CboNam_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadThongKeTheoThang();
        }

        private void LoadThongKeTheoThang()
        {
            try
            {
                if (cboNam.SelectedItem == null)
                    return;

                int nam = Convert.ToInt32(cboNam.SelectedItem);

                doanhThuTheoThang =
                    thongKeDAL.GetThongKeDoanhThuTheoThang(nam);

                dgvThongKe.Rows.Clear();

                foreach (DataRow row in doanhThuTheoThang.Rows)
                {
                    int thang = Convert.ToInt32(row["Thang"]);
                    int soHoaDon = Convert.ToInt32(row["SoHoaDon"]);
                    int daThanhToan = Convert.ToInt32(row["DaThanhToan"]);
                    int chuaThanhToan = Convert.ToInt32(row["ChuaThanhToan"]);

                    decimal doanhThu =
                        Convert.ToDecimal(row["DoanhThu"]);

                    dgvThongKe.Rows.Add(
                        "Tháng " + thang,
                        soHoaDon,
                        daThanhToan,
                        chuaThanhToan,
                        doanhThu.ToString("N0") + " đ"
                    );
                }

                pnlBieuDo.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải doanh thu theo tháng!\n" + ex.Message,
                    "Lỗi thống kê",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==============================
        // VẼ BIỂU ĐỒ DOANH THU
        // ==============================

        private void VeBieuDo(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int trai = 45;
            int tren = 20;
            int phai = pnlBieuDo.Width - 15;
            int duoi = pnlBieuDo.Height - 35;

            if (phai <= trai || duoi <= tren)
                return;

            decimal maxDoanhThu = 0;

            foreach (DataRow row in doanhThuTheoThang.Rows)
            {
                decimal giaTri = Convert.ToDecimal(row["DoanhThu"]);

                if (giaTri > maxDoanhThu)
                    maxDoanhThu = giaTri;
            }

            using (Pen penLuoi =
                   new Pen(Color.FromArgb(226, 232, 240)))
            using (Brush brushChu =
                   new SolidBrush(Color.Gray))
            using (Brush brushCot =
                   new SolidBrush(xanhChuDao))
            using (Font font =
                   new Font("Segoe UI", 8))
            {
                // Vẽ các đường kẻ ngang
                for (int i = 0; i < 5; i++)
                {
                    int y = tren + i * (duoi - tren) / 4;

                    g.DrawLine(
                        penLuoi,
                        trai,
                        y,
                        phai,
                        y);
                }

                if (maxDoanhThu <= 0)
                {
                    string thongBao =
                        "Chưa có dữ liệu doanh thu trong năm này";

                    SizeF size =
                        g.MeasureString(thongBao, font);

                    g.DrawString(
                        thongBao,
                        font,
                        brushChu,
                        (pnlBieuDo.Width - size.Width) / 2,
                        (pnlBieuDo.Height - size.Height) / 2);

                    return;
                }

                int khoangCach =
                    (phai - trai) / 12;

                int chieuRongCot =
                    Math.Max(8, khoangCach - 8);

                // Vẽ 12 cột doanh thu
                foreach (DataRow row in doanhThuTheoThang.Rows)
                {
                    int thang = Convert.ToInt32(row["Thang"]);

                    decimal doanhThu =
                        Convert.ToDecimal(row["DoanhThu"]);

                    int chieuCao =
                        (int)((doanhThu / maxDoanhThu) * (duoi - tren));

                    int x =
                        trai + (thang - 1) * khoangCach
                        + (khoangCach - chieuRongCot) / 2;

                    int y = duoi - chieuCao;

                    if (chieuCao > 0)
                    {
                        g.FillRectangle(
                            brushCot,
                            x,
                            y,
                            chieuRongCot,
                            chieuCao);
                    }

                    g.DrawString(
                        thang.ToString(),
                        font,
                        brushChu,
                        x + chieuRongCot / 2 - 4,
                        duoi + 7);
                }
            }
        }
    }
}
