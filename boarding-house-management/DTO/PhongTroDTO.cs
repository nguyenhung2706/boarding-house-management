namespace QuanLyNhaTro.DTO
{
    /// <summary>
    /// Đối tượng chứa dữ liệu của 1 phòng trọ (tương ứng 1 dòng trong bảng PhongTro).
    /// </summary>
    public class PhongTroDTO
    {
        public int MaPhong { get; set; }
        public int MaNhaTro { get; set; }

        // Chỉ dùng để hiển thị trên bảng (lấy từ bảng NhaTro), không lưu vào bảng PhongTro
        public string TenNhaTro { get; set; } = "";

        public string TenPhong { get; set; } = "";
        public decimal DienTich { get; set; }
        public decimal GiaThue { get; set; }
        public int SoNguoiToiDa { get; set; } = 1;
        public string TrangThai { get; set; } = TrangThaiPhong.Trong;
        public string GhiChu { get; set; } = "";
    }

    /// <summary>
    /// Các trạng thái hợp lệ của phòng trọ.
    /// </summary>
    public static class TrangThaiPhong
    {
        public const string Trong = "Trống";
        public const string DangThue = "Đang thuê";
        public const string BaoTri = "Bảo trì";

        public static readonly string[] TatCa = { Trong, DangThue, BaoTri };
    }
}
