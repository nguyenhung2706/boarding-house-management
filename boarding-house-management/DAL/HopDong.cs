
using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.DAL
{
    internal class HopDongDAL
    {
        // =====================================================
        // 1. LẤY DANH SÁCH HỢP ĐỒNG
        // =====================================================
        public List<HopDongDTO> GetAllHopDong(
            string tuKhoa = "",
            string trangThai = "Tất cả")
        {
            var list = new List<HopDongDTO>();

            string query = @"
                SELECT
                    hd.MaHopDong AS MaHD,
                    hd.MaPhong,
                    COALESCE(p.TenPhong, '') AS TenPhong,
                    hd.MaKhachThue AS MaNguoiThue,
                    COALESCE(nt.HoTen, '') AS TenNguoiThue,
                    hd.NgayBatDau,
                    hd.NgayKetThuc,
                    hd.TienCoc,
                    hd.TrangThai
                FROM HopDong hd
                LEFT JOIN PhongTro p
                    ON hd.MaPhong = p.MaPhong
                LEFT JOIN KhachThue nt
                    ON hd.MaKhachThue = nt.MaKhachThue
                WHERE (@TrangThai = 'Tất cả'
                       OR hd.TrangThai = @TrangThai)
                  AND (
                       @TuKhoa = ''
                       OR CAST(hd.MaHopDong AS CHAR) LIKE @LikeTuKhoa
                       OR CAST(hd.MaPhong AS CHAR) LIKE @LikeTuKhoa
                       OR COALESCE(p.TenPhong, '') LIKE @LikeTuKhoa
                       OR CAST(hd.MaKhachThue AS CHAR) LIKE @LikeTuKhoa
                       OR COALESCE(nt.HoTen, '') LIKE @LikeTuKhoa
                  )
                ORDER BY hd.NgayBatDau DESC, hd.MaHopDong ASC";

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@TrangThai", trangThai);
            cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);
            cmd.Parameters.AddWithValue("@LikeTuKhoa", "%" + tuKhoa + "%");

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new HopDongDTO
                {
                    MaHD = reader["MaHD"].ToString() ?? "",
                    MaPhong = reader["MaPhong"].ToString() ?? "",
                    TenPhong = reader["TenPhong"].ToString() ?? "",
                    MaNguoiThue = reader["MaNguoiThue"].ToString() ?? "",
                    TenNguoiThue = reader["TenNguoiThue"].ToString() ?? "",

                    NgayBatDau = reader.GetDateTime("NgayBatDau"),

                    NgayKetThuc = reader.IsDBNull(
                        reader.GetOrdinal("NgayKetThuc"))
                        ? DateTime.MinValue
                        : reader.GetDateTime("NgayKetThuc"),

                    TienCoc = reader.IsDBNull(
                        reader.GetOrdinal("TienCoc"))
                        ? 0
                        : reader.GetDecimal("TienCoc"),

                    TrangThai = reader["TrangThai"].ToString() ?? ""
                });
            }

            return list;
        }

        // =====================================================
        // 2. LẤY DANH SÁCH PHÒNG TRỐNG
        // =====================================================
        public DataTable GetPhongTrong(string baoGomMaPhong = "")
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT MaPhong, TenPhong
                FROM PhongTro
                WHERE TrangThai IN ('Trống', 'Trong', '0')
                   OR (@BaoGomMaPhong <> ''
                       AND MaPhong = @BaoGomMaPhong)
                ORDER BY TenPhong";

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@BaoGomMaPhong", baoGomMaPhong);

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);

            return dt;
        }

        // =====================================================
        // 3. LẤY DANH SÁCH KHÁCH THUÊ
        // =====================================================
        public DataTable GetDanhSachNguoiThue()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT MaKhachThue, HoTen
                FROM KhachThue
                ORDER BY HoTen";

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            dt.Load(reader);

            return dt;
        }

        // =====================================================
        // 4. THÊM HỢP ĐỒNG
        // =====================================================
        public bool ThemHopDong(HopDongDTO hd)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var trans = conn.BeginTransaction();

            try
            {
                string sqlInsert = @"
                    INSERT INTO HopDong
                    (
                        MaPhong,
                        MaKhachThue,
                        NgayBatDau,
                        NgayKetThuc,
                        TienCoc,
                        TrangThai
                    )
                    VALUES
                    (
                        @MaPhong,
                        @MaKhachThue,
                        @NgayBatDau,
                        @NgayKetThuc,
                        @TienCoc,
                        @TrangThai
                    )";

                using (var cmd = new MySqlCommand(sqlInsert, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd.Parameters.AddWithValue("@MaKhachThue", hd.MaNguoiThue);
                    cmd.Parameters.AddWithValue("@NgayBatDau", hd.NgayBatDau);

                    cmd.Parameters.AddWithValue(
                        "@NgayKetThuc",
                        hd.NgayKetThuc == DateTime.MinValue
                            ? DBNull.Value
                            : hd.NgayKetThuc);

                    cmd.Parameters.AddWithValue("@TienCoc", hd.TienCoc);
                    cmd.Parameters.AddWithValue("@TrangThai", hd.TrangThai);

                    cmd.ExecuteNonQuery();
                }

                // Cập nhật trạng thái phòng
                string trangThaiPhong =
                    hd.TrangThai == "Đã thanh lý"
                        ? "Trống"
                        : "Đã thuê";

                string sqlPhong = @"
                    UPDATE PhongTro
                    SET TrangThai = @TrangThaiPhong
                    WHERE MaPhong = @MaPhong";

                using (var cmdPhong =
                    new MySqlCommand(sqlPhong, conn, trans))
                {
                    cmdPhong.Parameters.AddWithValue(
                        "@TrangThaiPhong", trangThaiPhong);

                    cmdPhong.Parameters.AddWithValue(
                        "@MaPhong", hd.MaPhong);

                    cmdPhong.ExecuteNonQuery();
                }

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        // =====================================================
        // 5. SỬA HỢP ĐỒNG
        // =====================================================
        public bool SuaHopDong(HopDongDTO hd, string maPhongCu)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var trans = conn.BeginTransaction();

            try
            {
                string sqlUpdate = @"
                    UPDATE HopDong
                    SET MaPhong = @MaPhong,
                        MaKhachThue = @MaKhachThue,
                        NgayBatDau = @NgayBatDau,
                        NgayKetThuc = @NgayKetThuc,
                        TienCoc = @TienCoc,
                        TrangThai = @TrangThai
                    WHERE MaHopDong = @MaHD";

                using (var cmd = new MySqlCommand(sqlUpdate, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@MaHD", hd.MaHD);
                    cmd.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd.Parameters.AddWithValue("@MaKhachThue", hd.MaNguoiThue);
                    cmd.Parameters.AddWithValue("@NgayBatDau", hd.NgayBatDau);

                    cmd.Parameters.AddWithValue(
                        "@NgayKetThuc",
                        hd.NgayKetThuc == DateTime.MinValue
                            ? DBNull.Value
                            : hd.NgayKetThuc);

                    cmd.Parameters.AddWithValue("@TienCoc", hd.TienCoc);
                    cmd.Parameters.AddWithValue("@TrangThai", hd.TrangThai);

                    cmd.ExecuteNonQuery();
                }

                // Trả phòng cũ nếu chuyển sang phòng khác
                if (!string.IsNullOrWhiteSpace(maPhongCu)
                    && maPhongCu != hd.MaPhong)
                {
                    string sqlTraPhongCu = @"
                        UPDATE PhongTro
                        SET TrangThai = 'Trống'
                        WHERE MaPhong = @MaPhongCu";

                    using var cmdCu =
                        new MySqlCommand(sqlTraPhongCu, conn, trans);

                    cmdCu.Parameters.AddWithValue("@MaPhongCu", maPhongCu);
                    cmdCu.ExecuteNonQuery();
                }

                // Cập nhật trạng thái phòng mới
                string trangThaiPhongMoi =
                    hd.TrangThai == "Đã thanh lý"
                        ? "Trống"
                        : "Đã thuê";

                string sqlPhongMoi = @"
                    UPDATE PhongTro
                    SET TrangThai = @TrangThaiPhong
                    WHERE MaPhong = @MaPhong";

                using (var cmdMoi =
                    new MySqlCommand(sqlPhongMoi, conn, trans))
                {
                    cmdMoi.Parameters.AddWithValue(
                        "@TrangThaiPhong", trangThaiPhongMoi);

                    cmdMoi.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmdMoi.ExecuteNonQuery();
                }

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        // =====================================================
        // 6. XÓA HỢP ĐỒNG
        // =====================================================
        public bool XoaHopDong(string maHD, string maPhong)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var trans = conn.BeginTransaction();

            try
            {
                string sqlDelete = @"
                    DELETE FROM HopDong
                    WHERE MaHopDong = @MaHD";

                using (var cmd = new MySqlCommand(sqlDelete, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.ExecuteNonQuery();
                }

                if (!string.IsNullOrWhiteSpace(maPhong))
                {
                    string sqlPhong = @"
                        UPDATE PhongTro
                        SET TrangThai = 'Trống'
                        WHERE MaPhong = @MaPhong";

                    using var cmdPhong =
                        new MySqlCommand(sqlPhong, conn, trans);

                    cmdPhong.Parameters.AddWithValue("@MaPhong", maPhong);
                    cmdPhong.ExecuteNonQuery();
                }

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
    }
}
