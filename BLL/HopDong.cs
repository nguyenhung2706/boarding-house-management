
using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.BLL
{
    internal class HopDongBLL
    {
        private readonly HopDongDAL _dal = new HopDongDAL();

        // Lấy danh sách hợp đồng
        public List<HopDongDTO> LayDanhSachHopDong(
            string tuKhoa = "",
            string trangThai = "Tất cả")
        {
            return _dal.GetAllHopDong(tuKhoa, trangThai);
        }

        // Lấy danh sách phòng trống
        public DataTable LayPhongTrong(string baoGomMaPhong = "")
        {
            return _dal.GetPhongTrong(baoGomMaPhong);
        }

        // Lấy danh sách khách thuê
        public DataTable LayNguoiThue()
        {
            return _dal.GetDanhSachNguoiThue();
        }

        // Thêm hợp đồng
        public string ThemHopDong(HopDongDTO hd)
        {
            if (string.IsNullOrWhiteSpace(hd.MaPhong))
                return "Vui lòng chọn phòng trọ.";

            if (string.IsNullOrWhiteSpace(hd.MaNguoiThue))
                return "Vui lòng chọn khách thuê.";

            if (hd.NgayKetThuc <= hd.NgayBatDau)
                return "Ngày kết thúc phải sau ngày bắt đầu.";

            if (hd.TienCoc < 0)
                return "Tiền cọc không được nhỏ hơn 0.";

            try
            {
                return _dal.ThemHopDong(hd)
                    ? "OK"
                    : "Không thể thêm hợp đồng.";
            }
            catch (MySqlException ex)
            {
                return "Lỗi MySQL: " + ex.Message;
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }

        // Sửa hợp đồng
        public string SuaHopDong(HopDongDTO hd, string maPhongCu)
        {
            if (string.IsNullOrWhiteSpace(hd.MaHD))
                return "Vui lòng chọn hợp đồng cần sửa.";

            if (string.IsNullOrWhiteSpace(hd.MaPhong))
                return "Vui lòng chọn phòng trọ.";

            if (string.IsNullOrWhiteSpace(hd.MaNguoiThue))
                return "Vui lòng chọn khách thuê.";

            if (hd.NgayKetThuc <= hd.NgayBatDau)
                return "Ngày kết thúc phải sau ngày bắt đầu.";

            if (hd.TienCoc < 0)
                return "Tiền cọc không được nhỏ hơn 0.";

            try
            {
                return _dal.SuaHopDong(hd, maPhongCu)
                    ? "OK"
                    : "Không thể cập nhật hợp đồng.";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }

        // Xóa hợp đồng
        public string XoaHopDong(string maHD, string maPhong)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                return "Vui lòng chọn hợp đồng cần xóa.";

            try
            {
                return _dal.XoaHopDong(maHD, maPhong)
                    ? "OK"
                    : "Không thể xóa hợp đồng.";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }
    }
}
