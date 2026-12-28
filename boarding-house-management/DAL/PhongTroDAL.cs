using MySqlConnector;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.DAL
{
    /// <summary>
    /// Lớp làm việc trực tiếp với bảng PhongTro trong MySQL.
    /// </summary>
    public class PhongTroDAL
    {
        // Câu SELECT dùng chung: ghép với bảng NhaTro để lấy luôn tên nhà trọ
        // (cột GiaPhong trong database được đặt lại tên GiaThue để khớp với DTO)
        private const string SqlChon = @"
            SELECT p.MaPhong, p.MaNhaTro, n.TenNhaTro, p.TenPhong, p.DienTich,
                   p.GiaPhong AS GiaThue, p.SoNguoiToiDa, p.TrangThai, p.GhiChu
            FROM PhongTro p
            INNER JOIN NhaTro n ON p.MaNhaTro = n.MaNhaTro ";

        // tuKhoa = "" : không lọc theo từ khóa
        // maNhaTro = 0 : tất cả nhà trọ
        // trangThai = "" : tất cả trạng thái
        public List<PhongTroDTO> TimKiem(string tuKhoa, int maNhaTro, string trangThai)
        {
            var danhSach = new List<PhongTroDTO>();

            const string sql = SqlChon + @"
                WHERE (p.TenPhong LIKE @kw OR n.TenNhaTro LIKE @kw OR p.GhiChu LIKE @kw)
                  AND (@maNhaTro = 0 OR p.MaNhaTro = @maNhaTro)
                  AND (@trangThai = '' OR p.TrangThai = @trangThai)
                ORDER BY n.TenNhaTro, p.TenPhong";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");
            cmd.Parameters.AddWithValue("@maNhaTro", maNhaTro);
            cmd.Parameters.AddWithValue("@trangThai", trangThai);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                danhSach.Add(DocPhong(reader));
            }
            return danhSach;
        }

        public PhongTroDTO? LayTheoMa(int maPhong)
        {
            const string sql = SqlChon + "WHERE p.MaPhong = @ma";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ma", maPhong);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? DocPhong(reader) : null;
        }

        public bool Them(PhongTroDTO p)
        {
            const string sql = @"
                INSERT INTO PhongTro (MaNhaTro, TenPhong, DienTich, GiaPhong, SoNguoiToiDa, TrangThai, GhiChu)
                VALUES (@maNhaTro, @tenPhong, @dienTich, @giaThue, @soNguoi, @trangThai, @ghiChu)";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            GanThamSo(cmd, p);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Sua(PhongTroDTO p)
        {
            const string sql = @"
                UPDATE PhongTro
                SET MaNhaTro = @maNhaTro, TenPhong = @tenPhong, DienTich = @dienTich,
                    GiaPhong = @giaThue, SoNguoiToiDa = @soNguoi, TrangThai = @trangThai,
                    GhiChu = @ghiChu
                WHERE MaPhong = @maPhong";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            GanThamSo(cmd, p);
            cmd.Parameters.AddWithValue("@maPhong", p.MaPhong);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Xoa(int maPhong)
        {
            const string sql = "DELETE FROM PhongTro WHERE MaPhong = @ma";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ma", maPhong);
            return cmd.ExecuteNonQuery() > 0;
        }

        // Kiểm tra trong cùng 1 nhà trọ đã có phòng trùng tên chưa.
        // boQuaMaPhong: khi sửa thì truyền mã phòng đang sửa (để không tự trùng với chính nó); khi thêm truyền 0.
        public bool TonTaiTenPhong(int maNhaTro, string tenPhong, int boQuaMaPhong)
        {
            const string sql = @"
                SELECT COUNT(*) FROM PhongTro
                WHERE MaNhaTro = @maNhaTro AND TenPhong = @tenPhong AND MaPhong <> @boQua";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@maNhaTro", maNhaTro);
            cmd.Parameters.AddWithValue("@tenPhong", tenPhong);
            cmd.Parameters.AddWithValue("@boQua", boQuaMaPhong);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static PhongTroDTO DocPhong(MySqlDataReader r)
        {
            return new PhongTroDTO
            {
                MaPhong = r.GetInt32(r.GetOrdinal("MaPhong")),
                MaNhaTro = r.GetInt32(r.GetOrdinal("MaNhaTro")),
                TenNhaTro = DbHelper.LayChuoi(r, "TenNhaTro"),
                TenPhong = DbHelper.LayChuoi(r, "TenPhong"),
                DienTich = r.GetDecimal(r.GetOrdinal("DienTich")),
                GiaThue = r.GetDecimal(r.GetOrdinal("GiaThue")),
                SoNguoiToiDa = r.GetInt32(r.GetOrdinal("SoNguoiToiDa")),
                TrangThai = DbHelper.LayChuoi(r, "TrangThai"),
                GhiChu = DbHelper.LayChuoi(r, "GhiChu")
            };
        }

        private static void GanThamSo(MySqlCommand cmd, PhongTroDTO p)
        {
            cmd.Parameters.AddWithValue("@maNhaTro", p.MaNhaTro);
            cmd.Parameters.AddWithValue("@tenPhong", p.TenPhong);
            cmd.Parameters.AddWithValue("@dienTich", p.DienTich);
            cmd.Parameters.AddWithValue("@giaThue", p.GiaThue);
            cmd.Parameters.AddWithValue("@soNguoi", p.SoNguoiToiDa);
            cmd.Parameters.AddWithValue("@trangThai", p.TrangThai);
            cmd.Parameters.AddWithValue("@ghiChu", p.GhiChu);
        }
    }
}