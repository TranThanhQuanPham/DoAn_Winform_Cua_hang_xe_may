CREATE DATABASE QLSHOPBANXE;
GO
USE QLSHOPBANXE;
GO

----------------------------------------------------------
-- 1) BẢNG NHÀ CUNG CẤP
----------------------------------------------------------
CREATE TABLE NHACUNGCAP (
    MaNCC INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(255),
    SDT VARCHAR(15),
    Email VARCHAR(100)
);

----------------------------------------------------------
-- 2) BẢNG XE
----------------------------------------------------------
CREATE TABLE XE (
    MaXe INT IDENTITY(1,1) PRIMARY KEY,
    TenXe NVARCHAR(100) NOT NULL,
    LoaiXe NVARCHAR(50) NOT NULL,
    SoLuong INT NOT NULL DEFAULT 0,
    GiaBan DECIMAL(18,2) NOT NULL,
    MaNCC INT,
    FOREIGN KEY (MaNCC) REFERENCES NHACUNGCAP(MaNCC)
);
ALTER TABLE XE
ADD MauSac NVARCHAR(50) NULL;


----------------------------------------------------------
-- 3) BẢNG LINH KIỆN
----------------------------------------------------------
CREATE TABLE LINH_KIEN (
    MaLK INT IDENTITY(1,1) PRIMARY KEY,
    TenLK NVARCHAR(100) NOT NULL,
    XuatXu NVARCHAR(100),
    SoLuong INT NOT NULL DEFAULT 0,
    GiaBan DECIMAL(18,2) NOT NULL,
    MaNCC INT,
    FOREIGN KEY (MaNCC) REFERENCES NHACUNGCAP(MaNCC)
);

----------------------------------------------------------
-- 4) BẢNG KHÁCH HÀNG
----------------------------------------------------------
CREATE TABLE KHACHHANG (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    TenKH NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15),
    DiaChi NVARCHAR(255),
    NgaySinh DATE,
    Email VARCHAR(100)
);

----------------------------------------------------------
-- 5) BẢNG NHÂN VIÊN
----------------------------------------------------------
CREATE TABLE NHANVIEN (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50),
    TaiKhoan VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL,
    PhanQuyen NVARCHAR(50) NOT NULL,
    Luong DECIMAL(18,2),
    TrangThai NVARCHAR(50)
);

----------------------------------------------------------
-- 6) BẢNG HÓA ĐƠN BÁN HÀNG
----------------------------------------------------------
CREATE TABLE HOADONBANHANG (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL,
    MaKH INT,
    MaNV INT NOT NULL,
    TongTien DECIMAL(18,2) NOT NULL,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    ThanhToan DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH),
    FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV)
);

----------------------------------------------------------
-- 7) BẢNG CHI TIẾT HÓA ĐƠN
----------------------------------------------------------
CREATE TABLE CHITIETHOADON (
    ID_ChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL,
    MaXe INT NULL,
    MaLK INT NULL,
    SoLuong INT NOT NULL,
    DonGiaBan DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,

    FOREIGN KEY (MaHD) REFERENCES HOADONBANHANG(MaHD),
    FOREIGN KEY (MaXe) REFERENCES XE(MaXe),
    FOREIGN KEY (MaLK) REFERENCES LINH_KIEN(MaLK),

    CHECK ((MaXe IS NOT NULL) OR (MaLK IS NOT NULL))
);

----------------------------------------------------------
-- 8) BẢNG TÀI CHÍNH
----------------------------------------------------------
CREATE TABLE TAICHINH (
    MaPhieu INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL,
    LoaiPhieu VARCHAR(10) NOT NULL,
    NoiDung NVARCHAR(255) NOT NULL,
    SoTien DECIMAL(18,2) NOT NULL,
    MaNV INT,
    FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV)
);

----------------------------------------------------------
-- 9) BẢNG PHIẾU SỬA
----------------------------------------------------------
CREATE TABLE PHIEUSUA (
    MaPhieu INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL,
    
    TenKH NVARCHAR(100) NOT NULL,  
    SDT VARCHAR(15) NULL,        
    	BienSo NVARCHAR(20) NOT NULL, 
    MaNV INT,                     
    MoTa NVARCHAR(255),            

    FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV)
);

----------------------------------------------------------
-- 10) BẢNG CHI TIẾT PHIẾU SỮA CHỮA
----------------------------------------------------------
CREATE TABLE PHIEU_LOI_LK (
	STT INT IDENTITY(1,1) PRIMARY KEY,
	MaPhieu INT NOT NULL,          
	BienSo NVARCHAR(20) NOT NULL, 
	Loi NVARCHAR(255) NOT NULL,  
	MaLK INT NULL,                
	SoLuong INT DEFAULT 1,       
	ChiPhi DECIMAL(18,2) DEFAULT 0, 
		
	TienCong DECIMAL(18,2) DEFAULT 0,
	FOREIGN KEY (MaPhieu) REFERENCES PHIEUSUA(MaPhieu),
	FOREIGN KEY (MaLK) REFERENCES LINH_KIEN(MaLK)
);

----------------------------------------------------------
-- DỮ LIỆU BẢNG NHÀ CUNG CẤP
----------------------------------------------------------
INSERT INTO NHACUNGCAP (TenNCC, DiaChi, SDT, Email) VALUES
(N'Honda Việt Nam', N'Hà Nội', '0901234567', 'contact@honda.com'),
(N'Yamaha Motor VN', N'Hồ Chí Minh', '0902345678', 'info@yamaha.com'),
(N'Suzuki VN', N'Đồng Nai', '0903456789', 'support@suzuki.com'),
(N'Piaggio VN', N'Vĩnh Phúc', '0904567890', 'sales@piaggio.com'),
(N'Kawasaki VN', N'Hồ Chí Minh', '0905678901', 'contact@kawasaki.com'),
(N'Phụ tùng Thành Đạt', N'Đà Nẵng', '0932123456', 'td@phutung.com'),
(N'Phụ tùng Minh Tâm', N'Hà Nội', '0933456789', 'mt@phutung.com'),
(N'Nhà cung cấp Hòa Bình', N'Hòa Bình', '0934567890', 'hb@supplier.com'),
(N'NCC Trường Hải', N'HCM', '0912123456', 'th@trg.com'),
(N'NCC Long Khánh', N'Đồng Nai', '0913344556', 'lk@supplier.com');

----------------------------------------------------------
-- DỮ LIỆU XE
----------------------------------------------------------
INSERT INTO XE (TenXe, LoaiXe, SoLuong, GiaBan, MaNCC) VALUES
(N'Honda SH 150i', N'Xe ga', 15, 115000000, 1),
(N'Honda Air Blade', N'Xe ga', 20, 45000000, 1),
(N'Yamaha Grande', N'Xe ga', 12, 42000000, 2),
(N'Piaggio Liberty', N'Xe ga', 8, 56000000, 4),
(N'Piaggio Vespa Sprint', N'Xe ga', 7, 90000000, 4),

(N'Honda Wave Alpha', N'Xe số', 40, 20000000, 1),
(N'Honda Future', N'Xe số', 18, 31000000, 1),

(N'Yamaha Exciter 155', N'Xe tay côn', 25, 52000000, 2),
(N'Honda Winner X', N'Xe tay côn', 30, 50000000, 1),
(N'Suzuki Raider 150', N'Xe tay côn', 18, 48000000, 3);


UPDATE XE SET MauSac = N'Đen' WHERE MaXe = 1;
UPDATE XE SET MauSac = N'Đỏ đen' WHERE MaXe = 2;
UPDATE XE SET MauSac = N'Xanh GP' WHERE MaXe = 3;
UPDATE XE SET MauSac = N'Trắng' WHERE MaXe = 4;
UPDATE XE SET MauSac = N'Xanh đen' WHERE MaXe = 5;
UPDATE XE SET MauSac = N'Nâu' WHERE MaXe = 6;
UPDATE XE SET MauSac = N'Xanh lá' WHERE MaXe = 7;
UPDATE XE SET MauSac = N'Đỏ' WHERE MaXe = 8;
UPDATE XE SET MauSac = N'Đen đỏ'  WHERE MaXe = 9;
UPDATE XE SET MauSac = N'Vàng' WHERE MaXe = 10;


----------------------------------------------------------
-- DỮ LIỆU LINH KIỆN 
----------------------------------------------------------
INSERT INTO LINH_KIEN (TenLK, XuatXu, SoLuong, GiaBan, MaNCC) VALUES
(N'Nhớt tổng hợp Repsol', N'Tây Ban Nha', 100, 180000, 6),
(N'Lốp Michelin 120/70', N'Pháp', 40, 950000, 7),
(N'Ắc quy GS', N'Indonesia', 50, 550000, 6),
(N'Dây curoa Honda', N'Việt Nam', 70, 250000, 1),
(N'Bugi NGK', N'Nhật Bản', 120, 90000, 7),
(N'Phanh đĩa Brembo', N'Ý', 25, 2200000, 8),
(N'Nhông sên DID', N'Nhật Bản', 80, 350000, 7),
(N'Lọc gió Yamaha', N'Thái Lan', 60, 150000, 2),
(N'Dây ga Vespa', N'Ý', 30, 300000, 4),
(N'Lốp Dunlop 80/90', N'Nhật Bản', 55, 650000, 9);

----------------------------------------------------------
-- DỮ LIỆU KHÁCH HÀNG
----------------------------------------------------------
INSERT INTO KHACHHANG (TenKH, SDT, DiaChi, NgaySinh, Email) VALUES
(N'Nguyễn Văn A', '0911111111', N'Hà Nội', '1990-02-10', 'a@gmail.com'),
(N'Trần Thị B', '0922222222', N'HCM', '1988-06-21', 'b@gmail.com'),
(N'Lê Văn C', '0933333333', N'Đà Nẵng', '1995-11-15', 'c@gmail.com'),
(N'Phạm Thị D', '0944444444', N'Hải Phòng', '1993-03-18', 'd@gmail.com'),
(N'Hoàng Văn E', '0955555555', N'Nam Định', '1997-09-09', 'e@gmail.com'),
(N'Đinh Thị F', '0966666666', N'Nghệ An', '1992-12-01', 'f@gmail.com'),
(N'Bùi Văn G', '0977777777', N'Bắc Ninh', '1998-04-04', 'g@gmail.com'),
(N'Vũ Thị H', '0988888888', N'Quảng Ninh', '1991-10-12', 'h@gmail.com'),
(N'Ngô Văn I', '0999999999', N'Hà Nội', '1987-01-05', 'i@gmail.com'),
(N'Phan Thị K', '0900000001', N'HCM', '1999-07-07', 'k@gmail.com');

----------------------------------------------------------
-- DỮ LIỆU NHÂN VIÊN
----------------------------------------------------------
INSERT INTO NHANVIEN (HoTen, ChucVu, TaiKhoan, MatKhau, PhanQuyen, Luong, TrangThai) VALUES
(N'Nguyễn Văn Minh',  N'Quản lý',  'minh_admin', '238efc11e19d3272f0319749dd456d96b9e8f71771660e20d9095289707a7672',  'Admin',  15000000, N'Đang làm'),  --ad001
(N'Trần Thu Hà',      N'Bán hàng','ha_bh',      'aad415a73c4cef1ef94a5c00b2642b571a3e5494536328ad960db61889bd9368', 'User',    8000000,  N'Đang làm'),  --user01
(N'Lê Quốc Huy',      N'Kế toán', 'huy_kt',     'c63bc08bbac0fbd1c71f38380bc16686e60cab10e936538815eb46846f81043f', 'Ketoan', 12000000,  N'Đang làm'),  --kt2024
(N'Phạm Đức Long',    N'Kỹ thuật','long_kt',    '76431fac8a187241af8f3f37156deb94732f52fb45eb07ec4f462051bd82f183', 'User',    9000000,  N'Đang làm'),  --user02
(N'Vũ Thị Hoa',       N'Bán hàng','hoa_bh',     'd64243e8519cce2304fffb92d31acaca622585011b40439c97e9274fae146189', 'User',    7800000,  N'Đang làm'),  --user03
(N'Nguyễn Thanh Tú',  N'Kho',     'tu_kho',     '863ca262716f28a61713ea11a48f3b2c7b9664f016da581a3fe6b31068fa0c23',  'User',    7000000,  N'Đang làm'),  --kho88
(N'Phan Xuân Trí',    N'Bảo vệ',  'tri_bv',     '1586de493a591eee180123bf8719965575d958615073f40cddbf8f3748f5ea97',  'User',    6000000,  N'Nghỉ làm'),  --bv001
(N'Lê Kim Chi',       N'Kế toán','chi_kt',      '857d678d443e57212bbe3d5b2c52e5bfb558d8b422fc629c85037249adba59ac', 'Ketoan',  11800000,  N'Đang làm'),  --kt002
(N'Đặng Quốc Bảo',    N'Kỹ thuật','bao_kt',     'e12f9df2347fbce1fde80e9034e96b90eb3a593de0e02f348e40a932e15ffb17', 'User',    9500000,  N'Đang làm'),  --user04
(N'Hoàng Minh Tâm',   N'Thu ngân','tam_tn',     '37d94a8521cbc7a6fd9a23dbd516af77364c7bbf3bae688a5a4437d27cbfb214',  'User',    8500000,  N'Đang làm');  --tn123


----------------------------------------------------------
-- DỮ LIỆU HÓA ĐƠN BÁN HÀNG
----------------------------------------------------------
INSERT INTO HOADONBANHANG (NgayLap, MaKH, MaNV, TongTien, GiamGia, ThanhToan) VALUES
('2025-01-10', 1, 1, 115000000, 0, 115000000),
('2025-01-12', 2, 2, 45000000, 5000000, 40000000),
('2025-01-15', 3, 3, 52000000, 2000000, 50000000),
('2025-01-18', 4, 1, 78000000, 0, 78000000),
('2025-01-20', 5, 5, 56000000, 1000000, 55000000),
('2025-01-22', 6, 4, 150000000, 0, 150000000),
('2025-01-25', 7, 2, 50000000, 3000000, 47000000),
('2025-01-28', 8, 9, 48000000, 0, 48000000),
('2025-01-30', 9, 10, 90000000, 5000000, 85000000),
('2025-02-01', 10, 6, 42000000, 2000000, 40000000);

----------------------------------------------------------
-- DỮ LIỆU CHI TIẾT HÓA ĐƠN
----------------------------------------------------------
INSERT INTO CHITIETHOADON (MaHD, MaXe, MaLK, SoLuong, DonGiaBan, ThanhTien) VALUES
(1, 1, NULL, 1, 115000000, 115000000),
(2, 2, NULL, 1, 45000000, 45000000),
(3, 3, NULL, 1, 52000000, 52000000),
(4, 5, NULL, 1, 78000000, 78000000),
(5, 6, NULL, 1, 56000000, 56000000),
(6, 7, NULL, 1, 150000000, 150000000),
(7, 8, NULL, 1, 50000000, 50000000),
(8, 9, NULL, 1, 48000000, 48000000),
(9, 10, NULL, 1, 90000000, 90000000),
(10, 4, NULL, 1, 42000000, 42000000);

----------------------------------------------------------
-- DỮ LIỆU TÀI CHÍNH 
----------------------------------------------------------
INSERT INTO TAICHINH (NgayLap, LoaiPhieu, NoiDung, SoTien, MaNV) VALUES
('2025-01-02', 'Thu', N'Thu tiền bán xe SH', 115000000, 1),
('2025-01-03', 'Chi', N'Nhập nhớt Repsol', 18000000, 6),
('2025-01-05', 'Thu', N'Thu tiền Exciter 155', 52000000, 2),
('2025-01-06', 'Chi', N'Chi lương nhân viên', 30000000, 3),
('2025-01-08', 'Thu', N'Thu tiền Vespa Sprint', 90000000, 10),
('2025-01-09', 'Chi', N'Nhập phanh Brembo', 44000000, 8),
('2025-01-11', 'Thu', N'Thu tiền Winner X', 50000000, 2),
('2025-01-13', 'Chi', N'Thanh toán điện nước', 5000000, 1),
('2025-01-14', 'Thu', N'Thu tiền Raider 150', 48000000, 9),
('2025-01-15', 'Chi', N'Bảo trì cửa hàng', 7000000, 4);



----------------------------------------------------------
-- DỮ LIỆU PHIEUSUA
----------------------------------------------------------
INSERT INTO PHIEUSUA (NgayLap, TenKH, SDT, BienSo, MaNV, MoTa ) VALUES
('2025-02-01', N'Nguyễn Văn A', '0901111111', N'29A-11111', 4, N'Sửa định kỳ Honda SH - thay nhớt và kiểm tra phanh'),
('2025-02-02', N'Trần Thị B', '0902222222', N'59B-22222', 4, N'Sửa phanh Air Blade'),
('2025-02-03', N'Lê Văn C', '0903333333', N'43C-33333', 4, N'Sửa lốp trước Exciter 155'),
('2025-02-04', N'Phạm Thị D', '0904444444', N'15D-44444', 4, N'Sửa bugi Yamaha Grande'),
('2025-02-05', N'Lê Văn E', '0905555555', N'70E-55555', 4, N'Sửa thay nhớt Suzuki GSX'),
('2025-02-06', N'Trần Văn F', '0906666666', N'38F-66666', 4, N'Sửa dây ga Piaggio Liberty'),
('2025-02-07', N'Hoàng Văn G', '0907777777', N'29G-77777', 4, N'Sửa nhông sên Kawasaki Ninja'),
('2025-02-08', N'Nguyễn Thị H', '0908888888', N'59H-88888', 4, N'Sửa lọc gió Honda Winner X'),
('2025-02-09', N'Lê Văn I', '0909999999', N'43I-99999', 4, N'Sửa ắc quy Suzuki Raider'),
('2025-02-10', N'Đinh Văn K', '0910000000', N'15K-00001', 4, N'Sửa phanh Piaggio Vespa Sprint');

----------------------------------------------------------
-- DỮ LIỆU PHIEU_LOI_LK
----------------------------------------------------------
INSERT INTO PHIEU_LOI_LK (MaPhieu, BienSo, Loi, MaLK, SoLuong, ChiPhi, TienCong) VALUES
(1, N'29A-11111', N'Hết nhớt', 1, 1, 180000, 50000),
(2, N'59B-22222', N'Hỏng phanh', 6, 1, 2200000, 150000),
(3, N'43C-33333', N'Hết nhớt', 1, 1, 180000, 50000),
(3, N'43C-33333', N'Lốp mòn', 9, 1, 650000, 80000),
(4, N'15D-44444', N'Hỏng bugi', 5, 2, 180000, 40000),
(5, N'70E-55555', N'Hết nhớt', 1, 1, 180000, 50000),
(6, N'38F-66666', N'Dây ga hỏng', 8, 1, 300000, 70000),
(7, N'29G-77777', N'Nhông sên mòn', 7, 1, 350000, 60000),
(8, N'59H-88888', N'Lọc gió bẩn', 8, 1, 150000, 40000),
(9, N'43I-99999', N'Hết ắc quy', 3, 1, 550000, 50000),
(10, N'15K-00001', N'Hỏng phanh', 6, 1, 220000, 120000);

--Lịch sử tổng quát
SELECT h.MaHD, h.NgayLap, k.TenKH, n.HoTen AS NhanVien, h.TongTien, h.GiamGia, h.ThanhToan
FROM HOADONBANHANG h
LEFT JOIN KHACHHANG k ON h.MaKH = k.MaKH
LEFT JOIN NHANVIEN n ON h.MaNV = n.MaNV
ORDER BY h.NgayLap DESC;


--Chi tiết hóa đơn 
SELECT c.MaHD, 
       x.TenXe, l.TenLK, 
       c.SoLuong, c.DonGiaBan, c.ThanhTien
FROM CHITIETHOADON c
LEFT JOIN XE x ON c.MaXe = x.MaXe
LEFT JOIN LINH_KIEN l ON c.MaLK = l.MaLK
ORDER BY c.MaHD;


--Lịch sử mua bán theo khách hàng 
SELECT k.TenKH, h.NgayLap, x.TenXe, l.TenLK, c.SoLuong, c.ThanhTien
FROM CHITIETHOADON c
INNER JOIN HOADONBANHANG h ON c.MaHD = h.MaHD
INNER JOIN KHACHHANG k ON h.MaKH = k.MaKH
LEFT JOIN XE x ON c.MaXe = x.MaXe
LEFT JOIN LINH_KIEN l ON c.MaLK = l.MaLK


--WHERE k.MaKH = 1
ORDER BY h.NgayLap DESC;

SELECT MaLK, TenLK, XuatXu, SoLuong, GiaBan, MaNCC
FROM LINH_KIEN
WHERE
    (1 <> -1 AND MaLK = 1)
    OR (1 <> -1 AND MaNCC = 1)
    OR ('1' <> '' AND TenLK LIKE '%' + '1' + '%')
    OR ('1' <> '' AND XuatXu LIKE '%' + '1' + '%')


CREATE VIEW VW_PHIEU_LOI_DAYDU AS
SELECT 
    L.STT, 
    L.MaPhieu, 
    P.NgayLap, 
    L.BienSo, 
    L.Loi, 
    L.MaLK, 
    L.SoLuong, 
    L.ChiPhi, 
    L.TienCong
FROM PHIEU_LOI_LK L
JOIN PHIEUSUA P ON P.MaPhieu = L.MaPhieu;


