
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyNhaTro.DAL;

namespace QuanLyNhaTro.GUI
{
    public partial class FrmTrangChu : Form
    {
        private Form? formDangMo = null;
        private Button? btnPhongTro;

        // Panel biểu đồ tỷ lệ lấp đầy
        private Panel? pnlTyLeLapDay;

        // Dữ liệu thống kê
        private int tongPhong = 0;
        private int phongTrong = 0;
        private int phongDaThue = 0;
        private decimal doanhThu = 0;

        private double tyLeLapDay = 0;

        // =========================================
        // KHỞI TẠO TRANG CHỦ
        // =========================================

        public FrmTrangChu()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            MinimumSize = new Size(1000, 700);

            // Nối các sự kiện
            btnTrangChu.Click += btnTrangChu_Click;
            button4.Click += button4_Click;
            button6.Click += button6_Click;

            // Tạo nút Phòng Trọ
            TaoNutPhongTro();

            // Tạo biểu đồ tỷ lệ lấp đầy
            TaoBieuDoTyLeLapDay();

            // Thiết lập giao diện
            CaiDatGiaoDien();

            // Bố trí menu
            BoTriMenu();

            // Bố trí các thẻ thống kê
            BoTriTheThongKe();

            // Đánh dấu nút Trang Chủ
            ChonNutMenu(btnTrangChu);

            // Tự động căn chỉnh khi thay đổi kích thước
            pnlMenu.Resize += (s, e) => BoTriMenu();

            pnlNoiDung.Resize +=
                (s, e) => BoTriTheThongKe();

            // Tải dữ liệu
            Load += FrmTrangChu_Load;
        }

        // =========================================
        // TẠO NÚT PHÒNG TRỌ
        // =========================================

        private void TaoNutPhongTro()
        {
            btnPhongTro = new Button();

            btnPhongTro.Name = "btnPhongTro";
            btnPhongTro.Text = "Phòng Trọ";

            btnPhongTro.Click += btnPhongTro_Click;

            pnlMenu.Controls.Add(btnPhongTro);

            CaiDatNut(btnPhongTro);
        }

        // =========================================
        // DANH SÁCH NÚT MENU
        // =========================================

        private Button[] LayDanhSachNut()
        {
            if (btnPhongTro == null)
            {
                return new Button[]
                {
                    btnTrangChu,
                    button2,
                    button3,
                    button4,
                    button5,
                    button6
                };
            }

            return new Button[]
            {
                btnTrangChu,
                button2,
                btnPhongTro,
                button3,
                button4,
                button5,
                button6
            };
        }

        // =========================================
        // BỐ TRÍ MENU CÂN ĐỐI
        // =========================================

        private void BoTriMenu()
        {
            Button[] danhSachNut = LayDanhSachNut();

            int chieuCao = 46;

            int leTrai = 20;
            int leTren = 40;
            int leDuoi = 40;

            int chieuRong = Math.Max(
                1,
                pnlMenu.ClientSize.Width - 40
            );

            int tongChieuCaoNut =
                danhSachNut.Length * chieuCao;

            // Tính khoảng cách tự động
            int khoangCach = Math.Max(
                10,
                (pnlMenu.ClientSize.Height
                - leTren
                - leDuoi
                - tongChieuCaoNut)
                / (danhSachNut.Length - 1)
            );

            int viTriY = leTren;

            pnlMenu.SuspendLayout();

            foreach (Button btn in danhSachNut)
            {
                btn.Dock = DockStyle.None;

                btn.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                btn.AutoSize = false;

                btn.SetBounds(
                    leTrai,
                    viTriY,
                    chieuRong,
                    chieuCao
                );

                viTriY += chieuCao + khoangCach;
            }

            pnlMenu.AutoScroll = true;

            pnlMenu.ResumeLayout();
        }

        // =========================================
        // THIẾT LẬP GIAO DIỆN
        // =========================================

        private void CaiDatGiaoDien()
        {
            pnlMenu.BackColor = Color.White;

            pnlNoiDung.BackColor =
                Color.FromArgb(245, 247, 251);

            // Tiêu đề trang chủ
            lblChaoMung.AutoSize = false;

            lblChaoMung.ForeColor =
                Color.FromArgb(30, 58, 95);

            lblChaoMung.Font = new Font(
                "Segoe UI",
                18,
                FontStyle.Bold
            );

            lblChaoMung.TextAlign =
                ContentAlignment.MiddleCenter;

            // Thiết kế các nút
            foreach (Button btn in LayDanhSachNut())
            {
                CaiDatNut(btn);
            }

            // Màu nền các thẻ thống kê
            CaiDatThe(
                pnlTongPhong,
                Color.FromArgb(232, 241, 255)
            );

            CaiDatThe(
                pnlPhongTrong,
                Color.FromArgb(232, 248, 239)
            );

            CaiDatThe(
                pnlPhongDaThue,
                Color.FromArgb(255, 244, 229)
            );

            CaiDatThe(
                pnlDoanhThu,
                Color.FromArgb(241, 234, 254)
            );

            // Tiêu đề các thẻ
            CaiDatTieuDe(label1);
            CaiDatTieuDe(label3);
            CaiDatTieuDe(label5);
            CaiDatTieuDe(label7);

            // Màu số liệu
            CaiDatSoLieu(
                label2,
                Color.FromArgb(37, 99, 235)
            );

            CaiDatSoLieu(
                label4,
                Color.FromArgb(22, 163, 74)
            );

            CaiDatSoLieu(
                label6,
                Color.FromArgb(217, 119, 6)
            );

            CaiDatSoLieu(
                label8,
                Color.FromArgb(124, 58, 237)
            );
        }

        // =========================================
        // THIẾT KẾ NÚT MENU
        // =========================================

        private void CaiDatNut(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;

            btn.FlatAppearance.BorderSize = 0;

            btn.BackColor =
                Color.FromArgb(239, 246, 255);

            btn.ForeColor =
                Color.FromArgb(30, 64, 100);

            btn.Font = new Font(
                "Segoe UI",
                11,
                FontStyle.Bold
            );

            btn.Cursor = Cursors.Hand;

            btn.TextAlign =
                ContentAlignment.MiddleCenter;

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(219, 234, 254);

            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(191, 219, 254);
        }

        // =========================================
        // ĐÁNH DẤU NÚT ĐANG ĐƯỢC CHỌN
        // =========================================

        private void ChonNutMenu(Button nutDuocChon)
        {
            foreach (Button btn in LayDanhSachNut())
            {
                btn.BackColor =
                    Color.FromArgb(239, 246, 255);

                btn.ForeColor =
                    Color.FromArgb(30, 64, 100);

                btn.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(219, 234, 254);

                btn.FlatAppearance.MouseDownBackColor =
                    Color.FromArgb(191, 219, 254);
            }

            nutDuocChon.BackColor =
                Color.FromArgb(37, 99, 235);

            nutDuocChon.ForeColor = Color.White;

            nutDuocChon.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(29, 78, 216);

            nutDuocChon.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(30, 64, 175);
        }

        // =========================================
        // THIẾT KẾ THẺ THỐNG KÊ
        // =========================================

        private void CaiDatThe(Panel pnl, Color mauNen)
        {
            pnl.BackColor = mauNen;

            pnl.BorderStyle = BorderStyle.None;

            pnl.Padding = new Padding(5);

            pnl.Dock = DockStyle.None;

            pnl.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left;
        }

        private void CaiDatTieuDe(Label lbl)
        {
            lbl.ForeColor =
                Color.FromArgb(71, 85, 105);

            lbl.Font = new Font(
                "Segoe UI",
                12,
                FontStyle.Bold
            );
        }

        private void CaiDatSoLieu(Label lbl, Color mau)
        {
            lbl.ForeColor = mau;

            lbl.Font = new Font(
                "Segoe UI",
                27,
                FontStyle.Bold
            );
        }

        // =========================================
        // BỐ TRÍ CÁC THẺ THỐNG KÊ
        // =========================================

        private void BoTriTheThongKe()
        {
            if (pnlNoiDung == null)
                return;

            int rongNoiDung =
                pnlNoiDung.ClientSize.Width;

            int caoNoiDung =
                pnlNoiDung.ClientSize.Height;

            if (rongNoiDung <= 0 || caoNoiDung <= 0)
                return;

            // Căn giữa tiêu đề
            lblChaoMung.SetBounds(
                10,
                15,
                Math.Max(1, rongNoiDung - 20),
                60
            );

            // Kích thước tự động của các thẻ
            int gapX = 30;
            int gapY = 20;

            int cardWidth = Math.Min(
                480,
                Math.Max(
                    100,
                    (rongNoiDung - 100 - gapX) / 2
                )
            );

            int cardHeight = Math.Min(
                150,
                Math.Max(
                    100,
                    caoNoiDung / 6
                )
            );

            int totalWidth =
                cardWidth * 2 + gapX;

            int startX = Math.Max(
                10,
                (rongNoiDung - totalWidth) / 2
            );

            int startY = 95;

            // Tổng số phòng
            pnlTongPhong.SetBounds(
                startX,
                startY,
                cardWidth,
                cardHeight
            );

            // Phòng trống
            pnlPhongTrong.SetBounds(
                startX + cardWidth + gapX,
                startY,
                cardWidth,
                cardHeight
            );

            // Phòng đã thuê
            pnlPhongDaThue.SetBounds(
                startX,
                startY + cardHeight + gapY,
                cardWidth,
                cardHeight
            );

            // Doanh thu
            pnlDoanhThu.SetBounds(
                startX + cardWidth + gapX,
                startY + cardHeight + gapY,
                cardWidth,
                cardHeight
            );

            // Căn chỉnh các label
            DatViTriLabel(
                label1, 15, 10,
                cardWidth - 30, 30
            );

            DatViTriLabel(
                label2, 15, 42,
                cardWidth - 30,
                cardHeight - 47
            );

            DatViTriLabel(
                label3, 15, 10,
                cardWidth - 30, 30
            );

            DatViTriLabel(
                label4, 15, 42,
                cardWidth - 30,
                cardHeight - 47
            );

            DatViTriLabel(
                label5, 15, 10,
                cardWidth - 30, 30
            );

            DatViTriLabel(
                label6, 15, 42,
                cardWidth - 30,
                cardHeight - 47
            );

            DatViTriLabel(
                label7, 15, 10,
                cardWidth - 30, 30
            );

            DatViTriLabel(
                label8, 15, 42,
                cardWidth - 30,
                cardHeight - 47
            );

            // Bố trí biểu đồ tỷ lệ lấp đầy
            if (pnlTyLeLapDay != null)
            {
                int chartY =
                    startY + cardHeight * 2 + gapY + 25;

                int chartHeight = Math.Max(
                    100,
                    caoNoiDung - chartY - 25
                );

                pnlTyLeLapDay.SetBounds(
                    startX,
                    chartY,
                    totalWidth,
                    chartHeight
                );

                pnlTyLeLapDay.Invalidate();
            }
        }

        private void DatViTriLabel(
            Label lbl,
            int x,
            int y,
            int width,
            int height)
        {
            lbl.AutoSize = false;

            lbl.SetBounds(
                x,
                y,
                Math.Max(1, width),
                Math.Max(1, height)
            );

            lbl.TextAlign =
                ContentAlignment.MiddleLeft;
        }

        // =========================================
        // TẠO PANEL BIỂU ĐỒ
        // =========================================

        private void TaoBieuDoTyLeLapDay()
        {
            pnlTyLeLapDay = new Panel();

            pnlTyLeLapDay.Name = "pnlTyLeLapDay";

            pnlTyLeLapDay.BackColor = Color.White;

            pnlTyLeLapDay.BorderStyle =
                BorderStyle.None;

            pnlTyLeLapDay.Paint +=
                PnlTyLeLapDay_Paint;

            pnlTyLeLapDay.Resize += (s, e) =>
            {
                pnlTyLeLapDay?.Invalidate();
            };

            pnlNoiDung.Controls.Add(pnlTyLeLapDay);
        }

        // =========================================
        // VẼ BIỂU ĐỒ TỶ LỆ LẤP ĐẦY
        // =========================================

        private void PnlTyLeLapDay_Paint(
            object? sender,
            PaintEventArgs e)
        {
            if (pnlTyLeLapDay == null)
                return;

            Graphics g = e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            int width =
                pnlTyLeLapDay.ClientSize.Width;

            int height =
                pnlTyLeLapDay.ClientSize.Height;

            if (width < 250 || height < 100)
                return;

            // Font chữ
            using Font fontTieuDe = new Font(
                "Segoe UI",
                14,
                FontStyle.Bold
            );

            using Font fontPhanTram = new Font(
                "Segoe UI",
                23,
                FontStyle.Bold
            );

            using Font fontChu = new Font(
                "Segoe UI",
                11,
                FontStyle.Regular
            );

            using Font fontNho = new Font(
                "Segoe UI",
                9,
                FontStyle.Regular
            );

            // Màu sắc
            using SolidBrush mauTieuDe =
                new SolidBrush(
                    Color.FromArgb(30, 58, 95)
                );

            using SolidBrush mauChu =
                new SolidBrush(
                    Color.FromArgb(71, 85, 105)
                );

            using SolidBrush mauDaThue =
                new SolidBrush(
                    Color.FromArgb(37, 99, 235)
                );

            using SolidBrush mauTrong =
                new SolidBrush(
                    Color.FromArgb(22, 163, 74)
                );

            using SolidBrush mauNen =
                new SolidBrush(
                    Color.FromArgb(226, 232, 240)
                );

            using SolidBrush mauTrang =
                new SolidBrush(Color.White);

            using StringFormat canGiua =
                new StringFormat();

            canGiua.Alignment =
                StringAlignment.Center;

            canGiua.LineAlignment =
                StringAlignment.Center;

            // Tiêu đề biểu đồ
            g.DrawString(
                "TỶ LỆ LẤP ĐẦY PHÒNG TRỌ",
                fontTieuDe,
                mauTieuDe,
                new RectangleF(
                    0, 5, width, 35
                ),
                canGiua
            );

            // Kích thước hình tròn
            int size = Math.Min(
                200,
                Math.Min(
                    height - 55,
                    width / 3
                )
            );

            if (size < 40)
                return;

            int chartX = Math.Max(
                15,
                width / 4 - size / 2
            );

            int chartY =
                40 + Math.Max(
                    0,
                    (height - 45 - size) / 2
                );

            Rectangle rect =
                new Rectangle(
                    chartX,
                    chartY,
                    size,
                    size
                );

            // Tính góc biểu đồ
            float gocDaThue = (float)(
                tyLeLapDay / 100.0 * 360.0
            );

            gocDaThue = Math.Clamp(
                gocDaThue,
                0f,
                360f
            );

            // Nếu chưa có phòng
            if (tongPhong <= 0)
            {
                g.FillEllipse(
                    mauNen,
                    rect
                );
            }
            else
            {
                // Vẽ nền phòng chưa thuê
                g.FillEllipse(
                    mauTrong,
                    rect
                );

                // Vẽ phần phòng đã thuê
                if (gocDaThue >= 360f)
                {
                    g.FillEllipse(
                        mauDaThue,
                        rect
                    );
                }
                else if (gocDaThue > 0f)
                {
                    g.FillPie(
                        mauDaThue,
                        rect,
                        -90,
                        gocDaThue
                    );
                }
            }

            // Tạo lỗ giữa biểu đồ
            int doDay = Math.Max(
                10,
                size / 7
            );

            Rectangle rectTrong =
                new Rectangle(
                    chartX + doDay,
                    chartY + doDay,
                    size - doDay * 2,
                    size - doDay * 2
                );

            g.FillEllipse(
                mauTrang,
                rectTrong
            );

            // Hiển thị phần trăm ở giữa
            if (size >= 100)
            {
                g.DrawString(
                    tyLeLapDay.ToString("0.#") + "%",
                    fontPhanTram,
                    mauDaThue,
                    new RectangleF(
                        chartX,
                        chartY + size / 2 - 27,
                        size,
                        35
                    ),
                    canGiua
                );

                g.DrawString(
                    "Đã thuê",
                    fontNho,
                    mauChu,
                    new RectangleF(
                        chartX,
                        chartY + size / 2 + 8,
                        size,
                        22
                    ),
                    canGiua
                );
            }
            else
            {
                g.DrawString(
                    tyLeLapDay.ToString("0.#") + "%",
                    fontNho,
                    mauDaThue,
                    rectTrong,
                    canGiua
                );
            }

            // =====================================
            // CHÚ THÍCH BIỂU ĐỒ
            // =====================================

            int chuX = width / 2;

            int chuY = Math.Max(
                45,
                height / 2 - 30
            );

            // Phòng đã thuê
            g.FillRectangle(
                mauDaThue,
                chuX,
                chuY,
                15,
                15
            );

            g.DrawString(
                "Phòng đã thuê: " + phongDaThue,
                fontChu,
                mauChu,
                chuX + 25,
                chuY - 3
            );

            // Phòng trống
            g.FillRectangle(
                mauTrong,
                chuX,
                chuY + 30,
                15,
                15
            );

            g.DrawString(
                "Phòng trống: " + phongTrong,
                fontChu,
                mauChu,
                chuX + 25,
                chuY + 27
            );

            // Tổng số phòng
            g.DrawString(
                "Tổng số phòng: " + tongPhong,
                fontChu,
                mauChu,
                chuX + 25,
                chuY + 57
            );
        }

        // =========================================
        // TẢI TRANG CHỦ
        // =========================================

        private void FrmTrangChu_Load(
            object? sender,
            EventArgs e)
        {
            BoTriMenu();

            BoTriTheThongKe();

            LoadThongKe();
        }

        // =========================================
        // TẢI DỮ LIỆU THỐNG KÊ TỪ MYSQL
        // =========================================

        private void LoadThongKe()
        {
            try
            {
                ThongKeDAL dal = new ThongKeDAL();

                DataTable dt = dal.GetThongKe();

                if (dt == null || dt.Rows.Count == 0)
                    return;

                DataRow row = dt.Rows[0];

                tongPhong = row.IsNull("TongPhong")
                    ? 0
                    : Convert.ToInt32(
                        row["TongPhong"]
                    );

                phongTrong = row.IsNull("PhongTrong")
                    ? 0
                    : Convert.ToInt32(
                        row["PhongTrong"]
                    );

                phongDaThue = row.IsNull("PhongDangThue")
                    ? 0
                    : Convert.ToInt32(
                        row["PhongDangThue"]
                    );

                doanhThu = row.IsNull("DoanhThuDaThu")
                    ? 0
                    : Convert.ToDecimal(
                        row["DoanhThuDaThu"]
                    );

                // Hiển thị số liệu
                label2.Text =
                    tongPhong.ToString();

                label4.Text =
                    phongTrong.ToString();

                label6.Text =
                    phongDaThue.ToString();

                label8.Text =
                    doanhThu.ToString("N0") + " đ";

                // Tính tỷ lệ lấp đầy
                if (tongPhong > 0)
                {
                    tyLeLapDay =
                        (double)phongDaThue
                        / tongPhong
                        * 100.0;
                }
                else
                {
                    tyLeLapDay = 0;
                }

                tyLeLapDay = Math.Clamp(
                    tyLeLapDay,
                    0.0,
                    100.0
                );

                // Cập nhật lại biểu đồ
                pnlTyLeLapDay?.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải thống kê trang chủ!\n"
                    + ex.Message,
                    "Lỗi thống kê",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // ĐÓNG FORM CON
        // =========================================

        private void DongFormCon()
        {
            Form? frm = formDangMo;

            if (frm == null)
                return;

            pnlNoiDung.Controls.Remove(frm);

            frm.Dispose();

            formDangMo = null;
        }

        // =========================================
        // MỞ FORM CON
        // =========================================

        private void MoFormCon(Form frm)
        {
            DongFormCon();

            foreach (Control control
                     in pnlNoiDung.Controls)
            {
                control.Visible = false;
            }

            frm.TopLevel = false;

            frm.FormBorderStyle =
                FormBorderStyle.None;

            frm.Dock = DockStyle.Fill;

            pnlNoiDung.Controls.Add(frm);

            formDangMo = frm;

            frm.Show();

            frm.BringToFront();
        }

        // =========================================
        // TRANG CHỦ
        // =========================================

        private void btnTrangChu_Click(
            object? sender,
            EventArgs e)
        {
            ChonNutMenu(btnTrangChu);

            DongFormCon();

            foreach (Control control
                     in pnlNoiDung.Controls)
            {
                control.Visible = true;
            }

            BoTriTheThongKe();

            LoadThongKe();
        }

        // =========================================
        // QUẢN LÝ NHÀ TRỌ
        // =========================================

        private void button2_Click_1(
            object? sender,
            EventArgs e)
        {
            ChonNutMenu(button2);

            MoFormCon(
                new FrmQuanLyNhaTro()
            );
        }

        // =========================================
        // QUẢN LÝ PHÒNG TRỌ
        // =========================================

        private void btnPhongTro_Click(
            object? sender,
            EventArgs e)
        {
            if (btnPhongTro != null)
            {
                ChonNutMenu(btnPhongTro);
            }

            MoFormCon(
                new FrmQuanLyPhongTro()
            );
        }

        // =========================================
        // QUẢN LÝ KHÁCH THUÊ
        // =========================================

        private void button3_Click(
            object? sender,
            EventArgs e)
        {
            ChonNutMenu(button3);

            MoFormCon(
                new FrmNguoiThue()
            );
        }

        // =========================================
        // QUẢN LÝ HỢP ĐỒNG
        // =========================================

        private void button4_Click(
            object? sender,
            EventArgs e)
        {
            ChonNutMenu(button4);

            MoFormCon(
                new FrmHopDong()
            );
        }

        // =========================================
        // QUẢN LÝ HÓA ĐƠN
        // =========================================

        private void button5_Click(
            object? sender,
            EventArgs e)
        {
            ChonNutMenu(button5);

            MoFormCon(
                new FrmHoaDon()
            );
        }

        // =========================================
        // THỐNG KÊ
        // =========================================

        private void button6_Click(
            object? sender,
            EventArgs e)
        {
            ChonNutMenu(button6);

            MoFormCon(
                new FrmThongKe()
            );
        }

        // =========================================
        // GIỮ NGUYÊN SỰ KIỆN DESIGNER
        // =========================================

        private void label1_Click(
            object? sender,
            EventArgs e)
        {
        }

        private void label8_Click(
            object? sender,
            EventArgs e)
        {
        }
    }
}
