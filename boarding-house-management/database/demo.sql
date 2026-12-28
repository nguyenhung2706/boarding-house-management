-- Chỉ chạy trên cơ sở dữ liệu demo mới. Tất cả tên và thông tin đều hư cấu.
USE QuanLyNhaTro;
INSERT INTO NhaTro (MaNhaTro, TenNhaTro, DiaChi, TenChuNha)
VALUES (1, 'Nhà trọ Demo', 'Địa chỉ giả lập', 'Chủ nhà Demo');
INSERT INTO PhongTro (MaPhong, MaNhaTro, TenPhong, DienTich, GiaPhong, TrangThai)
VALUES (1, 1, 'P101', 22, 2500000, 'Đang thuê'),
       (2, 1, 'P102', 25, 2800000, 'Trống');
INSERT INTO KhachThue (MaKhachThue, HoTen, DiaChi)
VALUES (1, 'Khách thuê Demo', 'Địa chỉ giả lập');
INSERT INTO HopDong (MaHopDong, MaPhong, MaKhachThue, NgayBatDau, NgayKetThuc, TienCoc, TrangThai)
VALUES (1, 1, 1, CURRENT_DATE(), DATE_ADD(CURRENT_DATE(), INTERVAL 12 MONTH), 2500000, 'Hiệu lực');
-- Tự tạo tài khoản demo theo README; không có mật khẩu lưu sẵn trong repository.
