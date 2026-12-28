using MySqlConnector;

namespace QuanLyNhaTro.DAL
{
    internal static class DbHelper
    {
        /// <summary>
        /// Đọc 1 cột kiểu chữ từ kết quả truy vấn. Nếu cột là NULL thì trả về chuỗi rỗng.
        /// </summary>
        public static string LayChuoi(MySqlDataReader reader, string tenCot)
        {
            int viTri = reader.GetOrdinal(tenCot);
            return reader.IsDBNull(viTri) ? "" : reader.GetString(viTri);
        }
    }
}
