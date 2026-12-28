
using System;
using System.Data;
using MySqlConnector;

namespace QuanLyNhaTro.DAL
{
    internal class ThongKeDAL
    {
        // Lấy số liệu thống kê tổng quan
        public DataTable GetThongKeTongQuan()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    (SELECT COUNT(*)
                     FROM phongtro) AS TongPhong,

                    (SELECT COUNT(DISTINCT hd.MaPhong)
                     FROM hopdong hd
                     WHERE hd.NgayBatDau <= CURDATE()
                       AND (hd.NgayKetThuc IS NULL
                            OR hd.NgayKetThuc >= CURDATE())
                       AND hd.TrangThai NOT IN ('Đã thanh lý', 'Đã hủy')
                    ) AS PhongDangThue,

                    (SELECT COUNT(*)
                     FROM hoadon
                     WHERE TrangThai = 'Đã thanh toán'
                    ) AS HoaDonDaThanhToan,

                    (SELECT COUNT(*)
                     FROM hoadon
                     WHERE TrangThai <> 'Đã thanh toán'
                    ) AS HoaDonChuaThanhToan,

                    (SELECT IFNULL(SUM(SoTien), 0)
                     FROM thanhtoan
                    ) AS DoanhThuDaThu;
                    
                    
            ";

            using (MySqlConnection conn = Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                conn.Open();

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                int tongPhong = Convert.ToInt32(dt.Rows[0]["TongPhong"]);
                int phongThue = Convert.ToInt32(dt.Rows[0]["PhongDangThue"]);

                dt.Columns.Add("PhongTrong", typeof(int));

                dt.Rows[0]["PhongTrong"] =
                    Math.Max(0, tongPhong - phongThue);
            }

            return dt;
        }

        // Lấy số liệu doanh thu theo từng tháng của năm được chọn
        public DataTable GetThongKeDoanhThuTheoThang(int nam)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    t.Thang,

                    COUNT(hd.MaHoaDon) AS SoHoaDon,

                    SUM(
                        CASE
                            WHEN hd.MaHoaDon IS NOT NULL
                             AND hd.TrangThai = 'Đã thanh toán'
                            THEN 1
                            ELSE 0
                        END
                    ) AS DaThanhToan,

                    SUM(
                        CASE
                            WHEN hd.MaHoaDon IS NOT NULL
                             AND hd.TrangThai <> 'Đã thanh toán'
                            THEN 1
                            ELSE 0
                        END
                    ) AS ChuaThanhToan,

                    IFNULL(SUM(tt.TienDaThu), 0) AS DoanhThu

                FROM
                (
                    SELECT 1 AS Thang
                    UNION SELECT 2
                    UNION SELECT 3
                    UNION SELECT 4
                    UNION SELECT 5
                    UNION SELECT 6
                    UNION SELECT 7
                    UNION SELECT 8
                    UNION SELECT 9
                    UNION SELECT 10
                    UNION SELECT 11
                    UNION SELECT 12
                ) t

                LEFT JOIN hoadon hd
                    ON hd.Thang = t.Thang
                   AND hd.Nam = @Nam

                LEFT JOIN
                (
                    SELECT
                        MaHoaDon,
                        SUM(SoTien) AS TienDaThu
                    FROM thanhtoan
                    GROUP BY MaHoaDon
                ) tt
                    ON tt.MaHoaDon = hd.MaHoaDon

                GROUP BY t.Thang
                ORDER BY t.Thang;
            ";

            using (MySqlConnection conn = Database.GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Nam", nam);

                conn.Open();

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        // Phương thức tương thích với FrmTrangChu nếu đang gọi GetThongKe()
        public DataTable GetThongKe()
        {
            return GetThongKeTongQuan();
        }
    }
}
