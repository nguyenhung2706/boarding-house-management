using MySqlConnector;

namespace QuanLyNhaTro
{
    internal class Database
    {
        public static MySqlConnection GetConnection()
        {
            var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Cần cấu hình biến môi trường DB_CONNECTION_STRING trước khi chạy.");
            return new MySqlConnection(connectionString);
        }
    }
}
