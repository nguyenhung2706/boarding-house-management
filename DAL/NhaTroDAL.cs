using MySqlConnector;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.DAL
{
    /// <summary>
    /// Lớp làm việc trực tiếp với bảng NhaTro trong MySQL.
    /// </summary>
    public class NhaTroDAL
    {
        // Lấy danh sách nhà trọ. tuKhoa = "" thì lấy tất cả.
        public List<NhaTroDTO> TimKiem(string tuKhoa)
        {
            var danhSach = new List<NhaTroDTO>();

            const string sql = @"
                SELECT MaNhaTro, TenNhaTro, DiaChi, TenChuNha, SoDienThoai, GhiChu
                FROM NhaTro
                WHERE TenNhaTro LIKE @kw
                   OR DiaChi LIKE @kw
                   OR TenChuNha LIKE @kw
                   OR SoDienThoai LIKE @kw
                ORDER BY MaNhaTro";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                danhSach.Add(new NhaTroDTO
                {
                    MaNhaTro = reader.GetInt32(reader.GetOrdinal("MaNhaTro")),
                    TenNhaTro = DbHelper.LayChuoi(reader, "TenNhaTro"),
                    DiaChi = DbHelper.LayChuoi(reader, "DiaChi"),
                    TenChuNha = DbHelper.LayChuoi(reader, "TenChuNha"),
                    SoDienThoai = DbHelper.LayChuoi(reader, "SoDienThoai"),
                    GhiChu = DbHelper.LayChuoi(reader, "GhiChu")
                });
            }
            return danhSach;
        }

        public bool Them(NhaTroDTO n)
        {
            const string sql = @"
                INSERT INTO NhaTro (TenNhaTro, DiaChi, TenChuNha, SoDienThoai, GhiChu)
                VALUES (@ten, @diachi, @chunha, @sdt, @ghichu)";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            GanThamSo(cmd, n);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Sua(NhaTroDTO n)
        {
            const string sql = @"
                UPDATE NhaTro
                SET TenNhaTro = @ten, DiaChi = @diachi, TenChuNha = @chunha,
                    SoDienThoai = @sdt, GhiChu = @ghichu
                WHERE MaNhaTro = @ma";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            GanThamSo(cmd, n);
            cmd.Parameters.AddWithValue("@ma", n.MaNhaTro);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Xoa(int maNhaTro)
        {
            const string sql = "DELETE FROM NhaTro WHERE MaNhaTro = @ma";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ma", maNhaTro);
            return cmd.ExecuteNonQuery() > 0;
        }

        // Đếm số phòng thuộc 1 nhà trọ (dùng để chặn xóa nhà trọ còn phòng)
        public int DemPhong(int maNhaTro)
        {
            const string sql = "SELECT COUNT(*) FROM PhongTro WHERE MaNhaTro = @ma";

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ma", maNhaTro);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void GanThamSo(MySqlCommand cmd, NhaTroDTO n)
        {
            cmd.Parameters.AddWithValue("@ten", n.TenNhaTro);
            cmd.Parameters.AddWithValue("@diachi", n.DiaChi);
            cmd.Parameters.AddWithValue("@chunha", n.TenChuNha);
            cmd.Parameters.AddWithValue("@sdt", n.SoDienThoai);
            cmd.Parameters.AddWithValue("@ghichu", n.GhiChu);
        }
    }
}
