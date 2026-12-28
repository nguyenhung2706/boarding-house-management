using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.BLL
{
    /// <summary>
    /// Xử lý nghiệp vụ cho phòng trọ: kiểm tra dữ liệu nhập, quy tắc trùng tên, quy tắc xóa...
    /// </summary>
    public class PhongTroBLL
    {
        private readonly PhongTroDAL dal = new PhongTroDAL();

        public List<PhongTroDTO> LayTatCa()
        {
            return dal.TimKiem("", 0, "");
        }

        public List<PhongTroDTO> TimKiem(string tuKhoa, int maNhaTro, string trangThai)
        {
            return dal.TimKiem(tuKhoa.Trim(), maNhaTro, trangThai);
        }

        public (bool ThanhCong, string ThongBao) Them(PhongTroDTO p)
        {
            string loi = KiemTra(p);
            if (loi != "") return (false, loi);

            if (dal.TonTaiTenPhong(p.MaNhaTro, p.TenPhong, 0))
                return (false, $"Nhà trọ này đã có phòng tên \"{p.TenPhong}\".");

            return dal.Them(p)
                ? (true, "Thêm phòng trọ thành công!")
                : (false, "Không thể thêm phòng trọ.");
        }

        public (bool ThanhCong, string ThongBao) Sua(PhongTroDTO p)
        {
            if (p.MaPhong <= 0) return (false, "Vui lòng chọn phòng cần sửa trong bảng.");

            string loi = KiemTra(p);
            if (loi != "") return (false, loi);

            if (dal.TonTaiTenPhong(p.MaNhaTro, p.TenPhong, p.MaPhong))
                return (false, $"Nhà trọ này đã có phòng tên \"{p.TenPhong}\".");

            return dal.Sua(p)
                ? (true, "Cập nhật phòng trọ thành công!")
                : (false, "Không tìm thấy phòng cần sửa.");
        }

        public (bool ThanhCong, string ThongBao) Xoa(int maPhong)
        {
            if (maPhong <= 0) return (false, "Vui lòng chọn phòng cần xóa trong bảng.");

            var phong = dal.LayTheoMa(maPhong);
            if (phong == null) return (false, "Không tìm thấy phòng cần xóa.");

            // Quy tắc: phòng đang có người thuê thì không cho xóa
            if (phong.TrangThai == TrangThaiPhong.DangThue)
                return (false, "Phòng đang có người thuê, không thể xóa. Hãy đổi trạng thái phòng trước.");

            return dal.Xoa(maPhong)
                ? (true, "Xóa phòng trọ thành công!")
                : (false, "Không tìm thấy phòng cần xóa.");
        }

        // Kiểm tra dữ liệu nhập. Trả về "" nếu hợp lệ, ngược lại trả về nội dung lỗi.
        private static string KiemTra(PhongTroDTO p)
        {
            p.TenPhong = p.TenPhong.Trim();
            p.GhiChu = p.GhiChu.Trim();

            if (p.MaNhaTro <= 0) return "Vui lòng chọn nhà trọ cho phòng.";
            if (p.TenPhong == "") return "Tên phòng không được để trống.";
            if (p.TenPhong.Length > 50) return "Tên phòng tối đa 50 ký tự.";
            if (p.DienTich <= 0) return "Diện tích phải lớn hơn 0.";
            if (p.GiaThue <= 0) return "Giá thuê phải lớn hơn 0.";
            if (p.SoNguoiToiDa < 1) return "Số người tối đa phải từ 1 trở lên.";
            if (!TrangThaiPhong.TatCa.Contains(p.TrangThai)) return "Trạng thái phòng không hợp lệ.";
            if (p.GhiChu.Length > 255) return "Ghi chú tối đa 255 ký tự.";

            return "";
        }
    }
}
