namespace QuanLyNhaTro.DTO
{
    public class NguoiThue
    {
        public string MaNguoiThue { get; set; }
        public string HoTen { get; set; }
        public string CCCD { get; set; }
        public string SoDienThoai { get; set; }
        public string QueQuan { get; set; }
        public string NgaySinh { get; set; }
        public string MaPhong { get; set; }

        public NguoiThue(
            string maNguoiThue,
            string hoTen,
            string cccd,
            string soDienThoai,
            string queQuan,
            string ngaySinh,
            string maPhong)
        {
            MaNguoiThue = maNguoiThue;
            HoTen = hoTen;
            CCCD = cccd;
            SoDienThoai = soDienThoai;
            QueQuan = queQuan;
            NgaySinh = ngaySinh;
            MaPhong = maPhong;
        }
    }
}