
using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace QuanLyNhaTro.GUI
{
    public partial class FrmNguoiThue : Form
    {
        public FrmNguoiThue()
        {
            InitializeComponent();

            // Mã khách thuê do MySQL tự động sinh
            txtMaNguoiThue.ReadOnly = true;

            HienThiDanhSach();
        }

        // =========================================
        // 1. HIỂN THỊ DANH SÁCH KHÁCH THUÊ
        // =========================================
        private void HienThiDanhSach()
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT
                            MaKhachThue AS MaNguoiThue,
                            HoTen,
                            CCCD,
                            SoDienThoai,
                            DiaChi AS QueQuan,
                            NULL AS NgaySinh,
                            NULL AS MaPhong
                        FROM khachthue
                        ORDER BY MaKhachThue DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvNguoiThue.DataSource = dt;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "KHÔNG TẢI ĐƯỢC DANH SÁCH KHÁCH THUÊ!\n\n" +
                    "Mã lỗi MySQL: " + ex.Number + "\n\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi MySQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 2. THÊM KHÁCH THUÊ
        // =========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();
            string diaChi = txtQueQuan.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show(
                    "Vui lòng nhập họ tên khách thuê!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtHoTen.Focus();
                return;
            }

            if (cccd.Length > 20 || soDienThoai.Length > 15 ||
                diaChi.Length > 255 || hoTen.Length > 100)
            {
                MessageBox.Show(
                    "Thông tin nhập vượt quá độ dài cho phép!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        INSERT INTO khachthue
                        (HoTen, CCCD, SoDienThoai, DiaChi)
                        VALUES
                        (@HoTen, @CCCD, @SoDienThoai, @DiaChi)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@HoTen", hoTen);

                        cmd.Parameters.AddWithValue(
                            "@CCCD",
                            string.IsNullOrWhiteSpace(cccd)
                                ? DBNull.Value : cccd);

                        cmd.Parameters.AddWithValue(
                            "@SoDienThoai",
                            string.IsNullOrWhiteSpace(soDienThoai)
                                ? DBNull.Value : soDienThoai);

                        cmd.Parameters.AddWithValue(
                            "@DiaChi",
                            string.IsNullOrWhiteSpace(diaChi)
                                ? DBNull.Value : diaChi);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Thêm khách thuê thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                XoaDuLieuNhap();
                HienThiDanhSach();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "KHÔNG THỂ THÊM KHÁCH THUÊ!\n\n" +
                    "Mã lỗi MySQL: " + ex.Number + "\n\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi MySQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 3. SỬA THÔNG TIN KHÁCH THUÊ
        // =========================================
        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaNguoiThue.Text.Trim();

            if (!int.TryParse(ma, out int maKhachThue))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách thuê cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string hoTen = txtHoTen.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();
            string diaChi = txtQueQuan.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Họ tên không được để trống!");
                txtHoTen.Focus();
                return;
            }

            if (hoTen.Length > 100 || cccd.Length > 20 ||
                soDienThoai.Length > 15 || diaChi.Length > 255)
            {
                MessageBox.Show("Thông tin nhập vượt quá độ dài cho phép!");
                return;
            }

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        UPDATE khachthue
                        SET
                            HoTen = @HoTen,
                            CCCD = @CCCD,
                            SoDienThoai = @SoDienThoai,
                            DiaChi = @DiaChi
                        WHERE MaKhachThue = @MaKhachThue";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKhachThue", maKhachThue);
                        cmd.Parameters.AddWithValue("@HoTen", hoTen);

                        cmd.Parameters.AddWithValue(
                            "@CCCD",
                            string.IsNullOrWhiteSpace(cccd)
                                ? DBNull.Value : cccd);

                        cmd.Parameters.AddWithValue(
                            "@SoDienThoai",
                            string.IsNullOrWhiteSpace(soDienThoai)
                                ? DBNull.Value : soDienThoai);

                        cmd.Parameters.AddWithValue(
                            "@DiaChi",
                            string.IsNullOrWhiteSpace(diaChi)
                                ? DBNull.Value : diaChi);

                        int soDong = cmd.ExecuteNonQuery();

                        if (soDong == 0)
                        {
                            MessageBox.Show("Không tìm thấy khách thuê cần sửa!");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Cập nhật thông tin khách thuê thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                XoaDuLieuNhap();
                HienThiDanhSach();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "KHÔNG THỂ SỬA KHÁCH THUÊ!\n\n" +
                    "Mã lỗi: " + ex.Number + "\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi MySQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 4. XÓA KHÁCH THUÊ
        // =========================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(
                txtMaNguoiThue.Text.Trim(),
                out int maKhachThue))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách thuê cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách thuê này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        DELETE FROM khachthue
                        WHERE MaKhachThue = @MaKhachThue";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaKhachThue", maKhachThue);

                        int soDong = cmd.ExecuteNonQuery();

                        if (soDong == 0)
                        {
                            MessageBox.Show("Không tìm thấy khách thuê cần xóa!");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Xóa khách thuê thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                XoaDuLieuNhap();
                HienThiDanhSach();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "KHÔNG THỂ XÓA KHÁCH THUÊ!\n\n" +
                    "Có thể khách thuê đang được liên kết với hợp đồng.\n\n" +
                    "Mã lỗi: " + ex.Number + "\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi MySQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 5. LÀM MỚI
        // =========================================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaDuLieuNhap();
            HienThiDanhSach();
        }

        // =========================================
        // 6. CHỌN KHÁCH THUÊ TRÊN DATAGRIDVIEW
        // =========================================
        private string LayGiaTriO(
            DataGridViewRow row,
            string tenCot,
            string tenDuLieu)
        {
            foreach (DataGridViewColumn col in dgvNguoiThue.Columns)
            {
                if (col.Name == tenCot ||
                    col.DataPropertyName == tenDuLieu)
                {
                    return row.Cells[col.Index].Value?.ToString() ?? "";
                }
            }

            return "";
        }

        private void dgvNguoiThue_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvNguoiThue.Rows[e.RowIndex];

            txtMaNguoiThue.Text =
                LayGiaTriO(row, "colMaNguoiThue", "MaNguoiThue");

            txtHoTen.Text =
                LayGiaTriO(row, "colHoTen", "HoTen");

            txtCCCD.Text =
                LayGiaTriO(row, "colCCCD", "CCCD");

            txtSoDienThoai.Text =
                LayGiaTriO(row, "colSoDienThoai", "SoDienThoai");

            txtQueQuan.Text =
                LayGiaTriO(row, "colQueQuan", "QueQuan");

            txtNgaySinh.Clear();
            txtMaPhong.Clear();
        }

        // =========================================
        // 7. XÓA DỮ LIỆU NHẬP
        // =========================================
        private void XoaDuLieuNhap()
        {
            txtMaNguoiThue.Clear();
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtSoDienThoai.Clear();
            txtQueQuan.Clear();
            txtNgaySinh.Clear();
            txtMaPhong.Clear();
            txtTimKiem.Clear();

            txtHoTen.Focus();
        }

        // =========================================
        // 8. TÌM KIẾM KHÁCH THUÊ
        // =========================================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                HienThiDanhSach();
                return;
            }

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT
                            MaKhachThue AS MaNguoiThue,
                            HoTen,
                            CCCD,
                            SoDienThoai,
                            DiaChi AS QueQuan,
                            NULL AS NgaySinh,
                            NULL AS MaPhong
                        FROM khachthue
                        WHERE CAST(MaKhachThue AS CHAR) LIKE @TuKhoa
                           OR HoTen LIKE @TuKhoa
                           OR CCCD LIKE @TuKhoa
                           OR SoDienThoai LIKE @TuKhoa
                           OR DiaChi LIKE @TuKhoa
                        ORDER BY MaKhachThue DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@TuKhoa", "%" + tuKhoa + "%");

                        using (MySqlDataAdapter adapter =
                               new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            dgvNguoiThue.DataSource = dt;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "KHÔNG THỂ TÌM KIẾM KHÁCH THUÊ!\n\n" +
                    "Mã lỗi: " + ex.Number + "\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi MySQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
