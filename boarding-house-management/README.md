# Boarding House Management System – C# WinForms

Phần mềm quản lý nhà trọ, đồ án nhóm ngành Công nghệ phần mềm – Trường Đại học Điện lực.
Nguyễn Đức Hưng – trưởng nhóm. Sản phẩm học tập, chưa sẵn sàng cho môi trường vận hành thực tế.

## Chức năng

- Đăng nhập và trang chủ tổng quan.
- Quản lý nhà trọ, phòng trọ và khách thuê.
- Hợp đồng thuê và trạng thái phòng.
- Lập hóa đơn, tính tiền phòng, điện nước, dịch vụ và ghi nhận thanh toán.
- Thống kê doanh thu, hóa đơn và biểu đồ tỷ lệ lấp đầy.

## Công nghệ

- C# / .NET 10, Windows Forms.
- MySQL và MySqlConnector.
- Các thư mục GUI (giao diện), BLL (nghiệp vụ), DAL (truy cập dữ liệu), DTO (mô hình dữ liệu).

## Cài đặt (Windows)

1. Cài .NET 10 SDK, Visual Studio có workload .NET desktop development và MySQL. Mở `QuanLyNhaTro.csproj` hoặc `QuanLyNhaTro.slnx`.
2. Dùng một MySQL instance **dành riêng cho demo**, có cấu hình tên bảng không phân biệt hoa/thường như mặc định Windows. Không chạy các script trên database thật. Trong MySQL Workbench, chạy `database/schema.sql` rồi `database/demo.sql` một lần.
3. Tạo tài khoản **chỉ để thử nghiệm** trong Workbench; thay placeholder bằng mật khẩu riêng của demo (không dùng mật khẩu thật). Cơ chế xác thực gốc so sánh mật khẩu trực tiếp trong database; đây là hạn chế bảo mật cần khắc phục trước khi triển khai thực tế.

```sql
USE QuanLyNhaTro;
INSERT INTO TaiKhoan (TenDangNhap, MatKhau)
VALUES ('demo_admin', 'THAY_BANG_MAT_KHAU_DEMO_RIENG');
```

4. Trong PowerShell, mở thư mục project và đặt chuỗi kết nối cho phiên làm việc. Điền thông tin MySQL của môi trường thử nghiệm khi được hỏi; không đưa giá trị thật lên GitHub.

```powershell
$env:DB_CONNECTION_STRING = Read-Host "Nhap chuoi ket noi MySQL cua database demo"
dotnet restore
dotnet build
dotnet run
```

Cấu trúc chuỗi kết nối (ví dụ, thay user và password của bạn):

`Server=localhost;Port=3306;Database=QuanLyNhaTro;User ID=appuser;Password=YOUR_LOCAL_PASSWORD;`

5. Đăng nhập bằng tài khoản demo đã tạo ở bước 3. Nếu chạy qua Visual Studio, cấu hình biến môi trường `DB_CONNECTION_STRING` trong môi trường khởi chạy.

## Ghi chú về bản portfolio

- Mã nguồn nghiệp vụ và giao diện đã được giữ lại từ đồ án.
- Mật khẩu kết nối MySQL và tài khoản đăng nhập bypass hard-code đã được loại bỏ khỏi mã nguồn.
- File SQL gốc chỉ tạo database. Schema và dữ liệu mẫu trong thư mục database được dựng lại từ truy vấn của mã nguồn; đây không phải bản sao database cuối kỳ, cần kiểm thử tương thích.
- Không có dữ liệu cư dân thật. Không sử dụng tài khoản demo cho hệ thống thực tế.
- Cần build và kiểm thử với Windows, .NET 10 và MySQL trước khi sử dụng.
