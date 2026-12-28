
namespace QuanLyNhaTro.DTO
{
    public class HoaDonDTO
    {
        public int MaHoaDon { get; set; }

        public int MaHopDong { get; set; }

        public int Thang { get; set; }

        public int Nam { get; set; }

        public decimal TienPhong { get; set; }

        public int SoDienCu { get; set; }

        public int SoDienMoi { get; set; }

        public decimal DonGiaDien { get; set; }

        public decimal TienDien { get; set; }

        public int SoNuocCu { get; set; }

        public int SoNuocMoi { get; set; }

        public decimal DonGiaNuoc { get; set; }

        public decimal TienNuoc { get; set; }

        public decimal PhiDichVu { get; set; }

        public decimal ChiPhiKhac { get; set; }

        public decimal TongTien { get; set; }

        public string TrangThai { get; set; } = "Chưa thanh toán";

        public DateTime NgayLap { get; set; }
    }
}
