namespace QuanLyNhaTro.DTO
{
    public class HopDongDTO
    {
        public string MaHD { get; set; } = string.Empty;
        public string MaPhong { get; set; } = string.Empty;
        public string TenPhong { get; set; } = string.Empty;
        public string MaNguoiThue { get; set; } = string.Empty;
        public string TenNguoiThue { get; set; } = string.Empty;
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public decimal TienCoc { get; set; }
        public string TrangThai { get; set; } = "Hiệu lực";
    }
}