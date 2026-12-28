using System;
using System.Windows.Forms;
using MySqlConnector;
using QuanLyNhaTro;

namespace QuanLyNhaTro.GUI
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();

            btnDangNhap.Click -= btnDangNhap_Click;
            btnDangNhap.Click += btnDangNhap_Click;

            btnThoat.Click -= btnThoat_Click;
            btnThoat.Click += btnThoat_Click;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập hệ thống";
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (taiKhoan == "" || matKhau == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Kiểm tra tài khoản trong MySQL
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT COUNT(*)
                                   FROM TaiKhoan
                                   WHERE TenDangNhap = @taiKhoan
                                   AND MatKhau = @matKhau";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@taiKhoan", taiKhoan);
                        cmd.Parameters.AddWithValue("@matKhau", matKhau);

                        int ketQua = Convert.ToInt32(cmd.ExecuteScalar());

                        if (ketQua > 0)
                        {
                            MessageBox.Show(
                                "Đăng nhập thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            MoTrangChu();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Sai tên đăng nhập hoặc mật khẩu!",
                                "Đăng nhập thất bại",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Không thể kết nối MySQL.\n\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi xảy ra:\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void MoTrangChu()
        {
            this.Hide();

            FrmTrangChu trangChu = new FrmTrangChu();

            trangChu.FormClosed += (s, args) =>
            {
                this.Close();
            };

            trangChu.Show();
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}