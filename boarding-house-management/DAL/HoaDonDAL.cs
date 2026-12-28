
using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.DAL
{
    internal class HoaDonDAL
    {
        // ==========================================
        // 1. LẤY DANH SÁCH HỢP ĐỒNG ĐỂ LẬP HÓA ĐƠN
        // ==========================================
        public DataTable GetDanhSachHopDong()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    hd.MaHopDong,
                    hd.MaPhong,
                    p.TenPhong,
                    hd.MaKhachThue,
                    kt.HoTen,
                    p.GiaPhong,
                    p.DonGiaDien,
                    p.DonGiaNuoc,
                    p.PhiDichVu
                FROM hopdong hd
                INNER JOIN phongtro p
                    ON hd.MaPhong = p.MaPhong
                INNER JOIN khachthue kt
                    ON hd.MaKhachThue = kt.MaKhachThue
                WHERE hd.TrangThai NOT IN ('Đã thanh lý', 'Đã hủy')
                  AND (hd.NgayKetThuc IS NULL OR hd.NgayKetThuc >= CURDATE())
                ORDER BY hd.MaHopDong DESC";

            using (MySqlConnection conn = Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }

        // ==========================================
        // 2. LẤY CHỈ SỐ ĐIỆN, NƯỚC CỦA HÓA ĐƠN GẦN NHẤT
        // ==========================================
        public DataTable GetChiSoThangTruoc(int maHopDong)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    SoDienMoi,
                    SoNuocMoi
                FROM hoadon
                WHERE MaHopDong = @MaHopDong
                ORDER BY Nam DESC, Thang DESC
                LIMIT 1";

            using (MySqlConnection conn = Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaHopDong", maHopDong);

                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }

        // ==========================================
        // 3. LẤY DANH SÁCH HÓA ĐƠN
        // ==========================================
        public DataTable GetAllHoaDon(
            string tuKhoa = "",
            string trangThai = "Tất cả",
            int thang = 0,
            int nam = 0)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    hd.MaHoaDon,
                    hd.MaHopDong,
                    hd.Thang,
                    hd.Nam,
                    p.TenPhong,
                    kt.HoTen,
                    hd.TienPhong,
                    hd.TienDien,
                    hd.TienNuoc,
                    hd.PhiDichVu,
                    hd.ChiPhiKhac,
                    hd.TongTien,
                    hd.TrangThai,
                    hd.NgayLap
                FROM hoadon hd
                INNER JOIN hopdong h
                    ON hd.MaHopDong = h.MaHopDong
                INNER JOIN phongtro p
                    ON h.MaPhong = p.MaPhong
                INNER JOIN khachthue kt
                    ON h.MaKhachThue = kt.MaKhachThue
                WHERE
                    (@TuKhoa = ''
                     OR CAST(hd.MaHoaDon AS CHAR) LIKE @LikeTuKhoa
                     OR p.TenPhong LIKE @LikeTuKhoa
                     OR kt.HoTen LIKE @LikeTuKhoa)
                    AND (@TrangThai = 'Tất cả'
                         OR hd.TrangThai = @TrangThai)
                    AND (@Thang = 0 OR hd.Thang = @Thang)
                    AND (@Nam = 0 OR hd.Nam = @Nam)
                ORDER BY hd.Nam DESC, hd.Thang DESC, hd.MaHoaDon DESC";

            using (MySqlConnection conn = Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);
                cmd.Parameters.AddWithValue("@LikeTuKhoa", "%" + tuKhoa + "%");
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }

        // ==========================================
        // 4. THÊM HÓA ĐƠN
        // ==========================================
        public bool ThemHoaDon(HoaDonDTO hd)
        {
            string query = @"
                INSERT INTO hoadon
                (
                    MaHopDong, Thang, Nam, TienPhong,
                    SoDienCu, SoDienMoi, DonGiaDien, TienDien,
                    SoNuocCu, SoNuocMoi, DonGiaNuoc, TienNuoc,
                    PhiDichVu, ChiPhiKhac, TongTien,
                    TrangThai, NgayLap
                )
                VALUES
                (
                    @MaHopDong, @Thang, @Nam, @TienPhong,
                    @SoDienCu, @SoDienMoi, @DonGiaDien, @TienDien,
                    @SoNuocCu, @SoNuocMoi, @DonGiaNuoc, @TienNuoc,
                    @PhiDichVu, @ChiPhiKhac, @TongTien,
                    @TrangThai, @NgayLap
                )";

            using (MySqlConnection conn = Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                GanThamSo(cmd, hd);

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ==========================================
        // 5. SỬA HÓA ĐƠN
        // ==========================================
        public bool SuaHoaDon(HoaDonDTO hd)
        {
            string query = @"
                UPDATE hoadon SET
                    MaHopDong = @MaHopDong,
                    Thang = @Thang,
                    Nam = @Nam,
                    TienPhong = @TienPhong,
                    SoDienCu = @SoDienCu,
                    SoDienMoi = @SoDienMoi,
                    DonGiaDien = @DonGiaDien,
                    TienDien = @TienDien,
                    SoNuocCu = @SoNuocCu,
                    SoNuocMoi = @SoNuocMoi,
                    DonGiaNuoc = @DonGiaNuoc,
                    TienNuoc = @TienNuoc,
                    PhiDichVu = @PhiDichVu,
                    ChiPhiKhac = @ChiPhiKhac,
                    TongTien = @TongTien,
                    TrangThai = @TrangThai
                WHERE MaHoaDon = @MaHoaDon";

            using (MySqlConnection conn = Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                GanThamSo(cmd, hd);
                cmd.Parameters.AddWithValue("@MaHoaDon", hd.MaHoaDon);

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ==========================================
        // 6. XÓA HÓA ĐƠN
        // ==========================================
        public bool XoaHoaDon(int maHoaDon)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                // Kiểm tra hóa đơn đã có thanh toán chưa
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM thanhtoan
                    WHERE MaHoaDon = @MaHoaDon";

                using (MySqlCommand checkCmd =
                    new MySqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue(
                        "@MaHoaDon", maHoaDon);

                    int soThanhToan = Convert.ToInt32(
                        checkCmd.ExecuteScalar());

                    if (soThanhToan > 0)
                    {
                        throw new InvalidOperationException(
                            "Hóa đơn đã có lịch sử thanh toán, không thể xóa.");
                    }
                }

                string query = @"
                    DELETE FROM hoadon
                    WHERE MaHoaDon = @MaHoaDon";

                using (MySqlCommand cmd =
                    new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaHoaDon", maHoaDon);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ==========================================
        // 7. GHI NHẬN THANH TOÁN
        // ==========================================
        public bool ThanhToanHoaDon(
            int maHoaDon,
            decimal soTien,
            string phuongThuc)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = @"
                            INSERT INTO thanhtoan
                            (MaHoaDon, NgayThanhToan, SoTien, PhuongThuc)
                            VALUES
                            (@MaHoaDon, NOW(), @SoTien, @PhuongThuc)";

                        using (MySqlCommand cmd =
                            new MySqlCommand(insertQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@MaHoaDon", maHoaDon);
                            cmd.Parameters.AddWithValue(
                                "@SoTien", soTien);
                            cmd.Parameters.AddWithValue(
                                "@PhuongThuc", phuongThuc);

                            cmd.ExecuteNonQuery();
                        }

                        string updateQuery = @"
                            UPDATE hoadon
                            SET TrangThai = 'Đã thanh toán'
                            WHERE MaHoaDon = @MaHoaDon
                              AND (
                                  SELECT IFNULL(SUM(SoTien), 0)
                                  FROM thanhtoan
                                  WHERE MaHoaDon = @MaHoaDon
                              ) >= TongTien";

                        using (MySqlCommand cmd =
                            new MySqlCommand(updateQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@MaHoaDon", maHoaDon);

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // ==========================================
        // 8. HÀM GÁN THAM SỐ CHUNG
        // ==========================================
        private void GanThamSo(MySqlCommand cmd, HoaDonDTO hd)
        {
            cmd.Parameters.AddWithValue("@MaHopDong", hd.MaHopDong);
            cmd.Parameters.AddWithValue("@Thang", hd.Thang);
            cmd.Parameters.AddWithValue("@Nam", hd.Nam);
            cmd.Parameters.AddWithValue("@TienPhong", hd.TienPhong);

            cmd.Parameters.AddWithValue("@SoDienCu", hd.SoDienCu);
            cmd.Parameters.AddWithValue("@SoDienMoi", hd.SoDienMoi);
            cmd.Parameters.AddWithValue("@DonGiaDien", hd.DonGiaDien);
            cmd.Parameters.AddWithValue("@TienDien", hd.TienDien);

            cmd.Parameters.AddWithValue("@SoNuocCu", hd.SoNuocCu);
            cmd.Parameters.AddWithValue("@SoNuocMoi", hd.SoNuocMoi);
            cmd.Parameters.AddWithValue("@DonGiaNuoc", hd.DonGiaNuoc);
            cmd.Parameters.AddWithValue("@TienNuoc", hd.TienNuoc);

            cmd.Parameters.AddWithValue("@PhiDichVu", hd.PhiDichVu);
            cmd.Parameters.AddWithValue("@ChiPhiKhac", hd.ChiPhiKhac);
            cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);

            cmd.Parameters.AddWithValue("@TrangThai", hd.TrangThai);
            cmd.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
        }
    }
}
