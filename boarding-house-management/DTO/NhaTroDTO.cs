namespace QuanLyNhaTro.DTO
{
    /// <summary>
    /// Đối tượng chứa dữ liệu của 1 nhà trọ (tương ứng 1 dòng trong bảng NhaTro).
    /// </summary>
    public class NhaTroDTO
    {
        public int MaNhaTro { get; set; }
        public string TenNhaTro { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string TenChuNha { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        public string GhiChu { get; set; } = "";
    }
}
