using System.Text.RegularExpressions;
using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.BLL
{
    /// <summary>
    /// Xử lý nghiệp vụ cho nhà trọ: kiểm tra dữ liệu nhập, quy tắc xóa... rồi mới gọi xuống DAL.
    /// Các hàm Them/Sua/Xoa trả về (ThanhCong, ThongBao) để giao diện hiện thông báo.
    /// </summary>
    public class NhaTroBLL
    {
        private readonly NhaTroDAL dal = new NhaTroDAL();

        public List<NhaTroDTO> LayTatCa()
        {
            return dal.TimKiem("");
        }

        public List<NhaTroDTO> TimKiem(string tuKhoa)
        {
            return dal.TimKiem(tuKhoa.Trim());
        }

        public (bool ThanhCong, string ThongBao) Them(NhaTroDTO n)
        {
            string loi = KiemTra(n);
            if (loi != "") return (false, loi);

            return dal.Them(n)
                ? (true, "Thêm nhà trọ thành công!")
                : (false, "Không thể thêm nhà trọ.");
        }

        public (bool ThanhCong, string ThongBao) Sua(NhaTroDTO n)
        {
            if (n.MaNhaTro <= 0) return (false, "Vui lòng chọn nhà trọ cần sửa trong bảng.");

            string loi = KiemTra(n);
            if (loi != "") return (false, loi);

            return dal.Sua(n)
                ? (true, "Cập nhật nhà trọ thành công!")
                : (false, "Không tìm thấy nhà trọ cần sửa.");
        }

        public (bool ThanhCong, string ThongBao) Xoa(int maNhaTro)
        {
            if (maNhaTro <= 0) return (false, "Vui lòng chọn nhà trọ cần xóa trong bảng.");

            // Quy tắc: nhà trọ còn phòng thì không cho xóa
            int soPhong = dal.DemPhong(maNhaTro);
            if (soPhong > 0)
                return (false, $"Nhà trọ này đang có {soPhong} phòng. Hãy xóa hết phòng trước khi xóa nhà trọ.");

            return dal.Xoa(maNhaTro)
                ? (true, "Xóa nhà trọ thành công!")
                : (false, "Không tìm thấy nhà trọ cần xóa.");
        }

        // Kiểm tra dữ liệu nhập. Trả về "" nếu hợp lệ, ngược lại trả về nội dung lỗi.
        private static string KiemTra(NhaTroDTO n)
        {
            // Cắt khoảng trắng thừa 2 đầu
            n.TenNhaTro = n.TenNhaTro.Trim();
            n.DiaChi = n.DiaChi.Trim();
            n.TenChuNha = n.TenChuNha.Trim();
            n.SoDienThoai = n.SoDienThoai.Trim();
            n.GhiChu = n.GhiChu.Trim();

            if (n.TenNhaTro == "") return "Tên nhà trọ không được để trống.";
            if (n.TenNhaTro.Length > 100) return "Tên nhà trọ tối đa 100 ký tự.";
            if (n.DiaChi == "") return "Địa chỉ không được để trống.";
            if (n.DiaChi.Length > 255) return "Địa chỉ tối đa 255 ký tự.";
            if (n.TenChuNha.Length > 100) return "Tên chủ nhà tối đa 100 ký tự.";

            // Số điện thoại có thể để trống; nếu nhập thì phải bắt đầu bằng 0 và có 10-11 số
            if (n.SoDienThoai != "" && !Regex.IsMatch(n.SoDienThoai, @"^0\d{9,10}$"))
                return "Số điện thoại không hợp lệ (bắt đầu bằng 0 và gồm 10-11 chữ số).";

            if (n.GhiChu.Length > 255) return "Ghi chú tối đa 255 ký tự.";

            return "";
        }
    }
}
