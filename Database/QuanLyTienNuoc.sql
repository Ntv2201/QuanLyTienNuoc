/* ============================================================================
   DỰ ÁN: PHẦN MỀM QUẢN LÝ TÍNH TIỀN NƯỚC SẠCH (CLIENT - SERVER)
   HỆ QUẢN TRỊ CSDL: Microsoft SQL Server
   CẤU TRÚC: 13 Bảng + Filtered Indexes + Views + Stored Procedures + Dữ liệu mẫu
   ============================================================================ */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE master;
GO

IF DB_ID(N'QuanLyTienNuoc') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyTienNuoc SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyTienNuoc;
END
GO

CREATE DATABASE QuanLyTienNuoc;
GO

USE QuanLyTienNuoc;
GO

/* ---------------- PHẦN 1: TẠO 13 BẢNG DỮ LIỆU ---------------- */

-- 1. Bảng Người dùng & Phân quyền
CREATE TABLE NguoiDung (
    MaND          INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap   VARCHAR(50)   NOT NULL UNIQUE,
    MatKhauHash   VARCHAR(256)  NOT NULL,
    HoTen         NVARCHAR(100) NOT NULL,
    SoDienThoai   VARCHAR(15)   NULL,
    Email         VARCHAR(100)  NULL,
    VaiTro        VARCHAR(20)   NOT NULL
        CONSTRAINT CK_NguoiDung_VaiTro CHECK (VaiTro IN ('Admin', 'GhiChiSo', 'KeToan', 'ThuNgan')),
    TrangThai     BIT           NOT NULL DEFAULT 1,
    NgayTao       DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- 2. Bảng Tuyến đọc
CREATE TABLE TuyenDoc (
    MaTuyen       VARCHAR(20)   PRIMARY KEY,
    TenTuyen      NVARCHAR(100) NOT NULL,
    KhuVuc        NVARCHAR(150) NULL,
    MaNVPhuTrach  INT           NULL
        CONSTRAINT FK_TuyenDoc_NguoiDung FOREIGN KEY REFERENCES NguoiDung(MaND),
    TrangThai     BIT           NOT NULL DEFAULT 1
);
GO

-- 3. Bảng Khách hàng
CREATE TABLE KhachHang (
    MaKH           VARCHAR(20)   PRIMARY KEY,
    HoTen          NVARCHAR(100) NOT NULL,
    DiaChi         NVARCHAR(200) NOT NULL,
    SoDienThoai    VARCHAR(15)   NULL,
    CCCD_MST       VARCHAR(20)   NULL,
    NhomDoiTuong   VARCHAR(20)   NOT NULL
        CONSTRAINT CK_KhachHang_NhomDoiTuong CHECK (NhomDoiTuong IN ('SinhHoat', 'HanhChinh', 'SanXuat', 'KinhDoanh')),
    SoHoDungChung  INT           NOT NULL DEFAULT 1
        CONSTRAINT CK_KhachHang_SoHo CHECK (SoHoDungChung >= 1),
    MaTuyen        VARCHAR(20)   NOT NULL
        CONSTRAINT FK_KhachHang_TuyenDoc FOREIGN KEY REFERENCES TuyenDoc(MaTuyen),
    NgayDangKy     DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    TrangThai      BIT           NOT NULL DEFAULT 1
);
GO

-- 4. Bảng Đồng hồ nước
CREATE TABLE DongHoNuoc (
    MaDongHo      INT IDENTITY(1,1) PRIMARY KEY,
    SoSeri        VARCHAR(30) NOT NULL UNIQUE,
    MaKH          VARCHAR(20) NOT NULL
        CONSTRAINT FK_DongHo_KhachHang FOREIGN KEY REFERENCES KhachHang(MaKH),
    SoChuSoBoDem  INT         NOT NULL DEFAULT 5
        CONSTRAINT CK_DongHo_SoChuSo CHECK (SoChuSoBoDem IN (4, 5, 6)),
    NgayLapDat    DATE        NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    ChiSoKhoiTao  INT         NOT NULL DEFAULT 0
        CONSTRAINT CK_DongHo_ChiSoKhoiTao CHECK (ChiSoKhoiTao >= 0),
    TrangThai     VARCHAR(20) NOT NULL DEFAULT 'DangDung'
        CONSTRAINT CK_DongHo_TrangThai CHECK (TrangThai IN ('DangDung', 'Hong', 'DaThay'))
);
GO

CREATE UNIQUE INDEX UX_DongHoNuoc_MaKH_DangDung
ON DongHoNuoc(MaKH) WHERE TrangThai = 'DangDung';
GO

-- 5. Bảng Giá nước
CREATE TABLE BangGiaNuoc (
    MaBangGia    INT IDENTITY(1,1) PRIMARY KEY,
    TenBangGia   NVARCHAR(150) NOT NULL,
    NgayHieuLuc  DATE          NOT NULL,
    TyLeVAT      DECIMAL(5,2)  NOT NULL DEFAULT 5.00
        CONSTRAINT CK_BangGia_VAT CHECK (TyLeVAT >= 0 AND TyLeVAT <= 100),
    TyLePhiBVMT  DECIMAL(5,2)  NOT NULL DEFAULT 10.00
        CONSTRAINT CK_BangGia_BVMT CHECK (TyLePhiBVMT >= 0 AND TyLePhiBVMT <= 100),
    DangApDung   BIT           NOT NULL DEFAULT 0,
    GhiChu       NVARCHAR(250) NULL
);
GO

CREATE UNIQUE INDEX UX_BangGiaNuoc_DangApDung
ON BangGiaNuoc(DangApDung) WHERE DangApDung = 1;
GO

-- 6. Bảng Chi tiết bậc giá
CREATE TABLE ChiTietBacGia (
    MaChiTiet     INT IDENTITY(1,1) PRIMARY KEY,
    MaBangGia     INT           NOT NULL
        CONSTRAINT FK_ChiTietBacGia_BangGia FOREIGN KEY REFERENCES BangGiaNuoc(MaBangGia),
    NhomDoiTuong  VARCHAR(20)   NOT NULL
        CONSTRAINT CK_ChiTietBacGia_Nhom CHECK (NhomDoiTuong IN ('SinhHoat', 'HanhChinh', 'SanXuat', 'KinhDoanh')),
    BacThu        INT           NOT NULL CONSTRAINT CK_ChiTietBacGia_Bac CHECK (BacThu >= 1),
    TuMuc         INT           NOT NULL CONSTRAINT CK_ChiTietBacGia_TuMuc CHECK (TuMuc >= 0),
    DenMuc        INT           NULL,
    DonGia        DECIMAL(18,0) NOT NULL CONSTRAINT CK_ChiTietBacGia_DonGia CHECK (DonGia > 0),
    CONSTRAINT CK_ChiTietBacGia_KhoangMuc CHECK (DenMuc IS NULL OR DenMuc > TuMuc),
    CONSTRAINT UQ_ChiTietBacGia_Bac UNIQUE (MaBangGia, NhomDoiTuong, BacThu)
);
GO

-- 7. Bảng Kỳ ghi chỉ số
CREATE TABLE KyGhiChiSo (
    MaKy          VARCHAR(10) PRIMARY KEY,
    Thang         INT         NOT NULL CONSTRAINT CK_KyGhi_Thang CHECK (Thang BETWEEN 1 AND 12),
    Nam           INT         NOT NULL CONSTRAINT CK_KyGhi_Nam CHECK (Nam >= 2020),
    NgayBatDau    DATE        NOT NULL,
    NgayKetThuc   DATE        NOT NULL,
    HanThanhToan  DATE        NOT NULL,
    TrangThaiKy   VARCHAR(20) NOT NULL DEFAULT 'DangMo'
        CONSTRAINT CK_KyGhi_TrangThai CHECK (TrangThaiKy IN ('DangMo', 'DaChot')),
    CONSTRAINT UQ_KyGhiChiSo_ThangNam UNIQUE (Thang, Nam),
    CONSTRAINT CK_KyGhi_Ngay CHECK (NgayKetThuc >= NgayBatDau AND HanThanhToan >= NgayKetThuc)
);
GO

-- 8. Bảng Lịch sử thay đồng hồ giữa kỳ
CREATE TABLE LichSuThayDongHo (
    MaThay         INT IDENTITY(1,1) PRIMARY KEY,
    MaKH           VARCHAR(20)   NOT NULL CONSTRAINT FK_ThayDH_KhachHang FOREIGN KEY REFERENCES KhachHang(MaKH),
    MaKy           VARCHAR(10)   NOT NULL CONSTRAINT FK_ThayDH_KyGhi FOREIGN KEY REFERENCES KyGhiChiSo(MaKy),
    MaDongHoCu     INT           NOT NULL CONSTRAINT FK_ThayDH_DongHoCu FOREIGN KEY REFERENCES DongHoNuoc(MaDongHo),
    ChiSoChotCu    INT           NOT NULL CONSTRAINT CK_ThayDH_ChiSoCu CHECK (ChiSoChotCu >= 0),
    MaDongHoMoi    INT           NOT NULL CONSTRAINT FK_ThayDH_DongHoMoi FOREIGN KEY REFERENCES DongHoNuoc(MaDongHo),
    ChiSoDauMoi    INT           NOT NULL CONSTRAINT CK_ThayDH_ChiSoMoi CHECK (ChiSoDauMoi >= 0),
    NgayThay       DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    LyDo           NVARCHAR(250) NOT NULL,
    MaNVThucHien   INT           NOT NULL CONSTRAINT FK_ThayDH_NguoiDung FOREIGN KEY REFERENCES NguoiDung(MaND),
    CONSTRAINT CK_ThayDH_KhacDongHo CHECK (MaDongHoCu <> MaDongHoMoi)
);
GO

-- 9. Bảng Chỉ số nước hàng tháng
CREATE TABLE ChiSoNuoc (
    MaChiSo          INT IDENTITY(1,1) PRIMARY KEY,
    MaKy             VARCHAR(10)   NOT NULL CONSTRAINT FK_ChiSo_KyGhi FOREIGN KEY REFERENCES KyGhiChiSo(MaKy),
    MaDongHo         INT           NOT NULL CONSTRAINT FK_ChiSo_DongHo FOREIGN KEY REFERENCES DongHoNuoc(MaDongHo),
    ChiSoCu          INT           NOT NULL CONSTRAINT CK_ChiSo_Cu CHECK (ChiSoCu >= 0),
    ChiSoMoi         INT           NOT NULL CONSTRAINT CK_ChiSo_Moi CHECK (ChiSoMoi >= 0),
    SanLuongTieuThu  INT           NOT NULL CONSTRAINT CK_ChiSo_SanLuong CHECK (SanLuongTieuThu >= 0),
    TinhTrangDongHo  VARCHAR(20)   NOT NULL DEFAULT 'BinhThuong'
        CONSTRAINT CK_ChiSo_TinhTrang CHECK (TinhTrangDongHo IN ('BinhThuong', 'Hong', 'TranVong', 'ThayMoi', 'VangNha')),
    CanhBaoBatThuong BIT           NOT NULL DEFAULT 0,
    TrangThaiDuyet   VARCHAR(20)   NOT NULL DEFAULT 'ChoDuyet'
        CONSTRAINT CK_ChiSo_Duyet CHECK (TrangThaiDuyet IN ('ChoDuyet', 'DaDuyet')),
    NgayGhi          DATETIME      NOT NULL DEFAULT GETDATE(),
    MaNVGhi          INT           NOT NULL CONSTRAINT FK_ChiSo_NVGhi FOREIGN KEY REFERENCES NguoiDung(MaND),
    MaNVDuyet        INT           NULL     CONSTRAINT FK_ChiSo_NVDuyet FOREIGN KEY REFERENCES NguoiDung(MaND),
    GhiChu           NVARCHAR(250) NULL,
    CONSTRAINT UQ_ChiSoNuoc_Ky_DongHo UNIQUE (MaKy, MaDongHo)
);
GO

-- 10. Bảng Hóa đơn tiền nước
CREATE TABLE HoaDon (
    MaHoaDon            VARCHAR(20)   PRIMARY KEY,
    MaChiSo             INT           NOT NULL CONSTRAINT FK_HoaDon_ChiSo FOREIGN KEY REFERENCES ChiSoNuoc(MaChiSo),
    MaKy                VARCHAR(10)   NOT NULL CONSTRAINT FK_HoaDon_KyGhi FOREIGN KEY REFERENCES KyGhiChiSo(MaKy),
    MaKH                VARCHAR(20)   NOT NULL CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY REFERENCES KhachHang(MaKH),
    MaBangGia           INT           NOT NULL CONSTRAINT FK_HoaDon_BangGia FOREIGN KEY REFERENCES BangGiaNuoc(MaBangGia),
    NhomDoiTuongTaiKy   VARCHAR(20)   NOT NULL,
    SoHoTaiKy           INT           NOT NULL DEFAULT 1,
    TongSanLuong        INT           NOT NULL CONSTRAINT CK_HoaDon_SanLuong CHECK (TongSanLuong >= 0),
    TienNuocChuaThue    DECIMAL(18,0) NOT NULL CONSTRAINT CK_HoaDon_TienNuoc CHECK (TienNuocChuaThue >= 0),
    TienVAT             DECIMAL(18,0) NOT NULL CONSTRAINT CK_HoaDon_VAT CHECK (TienVAT >= 0),
    TienPhiBVMT         DECIMAL(18,0) NOT NULL CONSTRAINT CK_HoaDon_BVMT CHECK (TienPhiBVMT >= 0),
    TongTien            DECIMAL(18,0) NOT NULL CONSTRAINT CK_HoaDon_TongTien CHECK (TongTien >= 0),
    TrangThaiThanhToan  VARCHAR(20)   NOT NULL DEFAULT 'ChuaThu'
        CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThaiThanhToan IN ('ChuaThu', 'DaThu', 'DaHuy')),
    NgayLap             DATETIME      NOT NULL DEFAULT GETDATE(),
    MaNVLap             INT           NOT NULL CONSTRAINT FK_HoaDon_NVLap FOREIGN KEY REFERENCES NguoiDung(MaND),
    LyDoHuy             NVARCHAR(250) NULL
);
GO

CREATE UNIQUE INDEX UX_HoaDon_MaChiSo_Active
ON HoaDon(MaChiSo) WHERE TrangThaiThanhToan <> 'DaHuy';
GO

-- 11. Bảng Chi tiết hóa đơn (từng bậc thang)
CREATE TABLE ChiTietHoaDon (
    MaCTHD        INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon      VARCHAR(20)   NOT NULL CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY REFERENCES HoaDon(MaHoaDon),
    BacThu        INT           NOT NULL,
    TuMuc         INT           NOT NULL,
    DenMuc        INT           NULL,
    SanLuongBac   INT           NOT NULL CONSTRAINT CK_CTHD_SanLuong CHECK (SanLuongBac >= 0),
    DonGiaApDung  DECIMAL(18,0) NOT NULL CONSTRAINT CK_CTHD_DonGia CHECK (DonGiaApDung > 0),
    ThanhTien     DECIMAL(18,0) NOT NULL CONSTRAINT CK_CTHD_ThanhTien CHECK (ThanhTien >= 0),
    CONSTRAINT UQ_ChiTietHoaDon_Bac UNIQUE (MaHoaDon, BacThu)
);
GO

-- 12. Bảng Thanh toán / Phiếu thu
CREATE TABLE ThanhToan (
    MaThanhToan   INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon      VARCHAR(20)   NOT NULL UNIQUE CONSTRAINT FK_ThanhToan_HoaDon FOREIGN KEY REFERENCES HoaDon(MaHoaDon),
    NgayThu       DATETIME      NOT NULL DEFAULT GETDATE(),
    SoTienThu     DECIMAL(18,0) NOT NULL CONSTRAINT CK_ThanhToan_SoTien CHECK (SoTienThu > 0),
    HinhThucThu   VARCHAR(20)   NOT NULL CONSTRAINT CK_ThanhToan_HinhThuc CHECK (HinhThucThu IN ('TienMat', 'ChuyenKhoan')),
    MaThuNgan     INT           NOT NULL CONSTRAINT FK_ThanhToan_ThuNgan FOREIGN KEY REFERENCES NguoiDung(MaND),
    GhiChu        NVARCHAR(200) NULL
);
GO

-- 13. Bảng Nhật ký hệ thống (Audit Log)
CREATE TABLE NhatKyHeThong (
    MaLog           BIGINT IDENTITY(1,1) PRIMARY KEY,
    MaND            INT           NOT NULL CONSTRAINT FK_NhatKy_NguoiDung FOREIGN KEY REFERENCES NguoiDung(MaND),
    ThoiGian        DATETIME      NOT NULL DEFAULT GETDATE(),
    HanhDong        VARCHAR(50)   NOT NULL,
    BangTacDong     VARCHAR(50)   NOT NULL,
    MaBanGhi        VARCHAR(50)   NULL,
    NoiDungChiTiet  NVARCHAR(500) NULL
);
GO

/* ---------------- PHẦN 2: INDEX, VIEWS & STORED PROCEDURES ---------------- */

CREATE INDEX IX_KhachHang_MaTuyen ON KhachHang(MaTuyen);
CREATE INDEX IX_KhachHang_SoDienThoai ON KhachHang(SoDienThoai);
CREATE INDEX IX_ChiSoNuoc_MaKy_TrangThai ON ChiSoNuoc(MaKy, TrangThaiDuyet);
CREATE INDEX IX_HoaDon_MaKH_TrangThai ON HoaDon(MaKH, TrangThaiThanhToan);
CREATE INDEX IX_HoaDon_MaKy ON HoaDon(MaKy);
CREATE INDEX IX_NhatKy_ThoiGian ON NhatKyHeThong(ThoiGian DESC);
GO

CREATE VIEW vw_DanhSachCongNo AS
SELECT hd.MaHoaDon, hd.MaKy, kh.MaKH, kh.HoTen AS TenKhachHang, kh.DiaChi,
       kh.SoDienThoai, kh.NhomDoiTuong, td.TenTuyen, hd.TongSanLuong, hd.TongTien,
       ky.HanThanhToan,
       CASE WHEN CAST(GETDATE() AS DATE) > ky.HanThanhToan
            THEN DATEDIFF(DAY, ky.HanThanhToan, CAST(GETDATE() AS DATE)) ELSE 0 END AS SoNgayQuaHan,
       CASE WHEN CAST(GETDATE() AS DATE) > ky.HanThanhToan THEN N'Quá hạn' ELSE N'Trong hạn' END AS TinhTrangNo
FROM HoaDon hd
JOIN KhachHang kh ON hd.MaKH = kh.MaKH
JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
JOIN KyGhiChiSo ky ON hd.MaKy = ky.MaKy
WHERE hd.TrangThaiThanhToan = 'ChuaThu';
GO

CREATE VIEW vw_ThongKeDoanhThuTheoKy AS
SELECT hd.MaKy, hd.NhomDoiTuongTaiKy AS NhomDoiTuong,
       COUNT(hd.MaHoaDon) AS SoHoaDon,
       SUM(hd.TongSanLuong) AS TongSanLuongM3,
       SUM(hd.TienNuocChuaThue) AS TongTienNuoc,
       SUM(hd.TienVAT) AS TongVAT,
       SUM(hd.TienPhiBVMT) AS TongPhiBVMT,
       SUM(hd.TongTien) AS TongDoanhThuPhatSinh,
       SUM(CASE WHEN hd.TrangThaiThanhToan = 'DaThu' THEN hd.TongTien ELSE 0 END) AS DoanhThuDaThu,
       SUM(CASE WHEN hd.TrangThaiThanhToan = 'ChuaThu' THEN hd.TongTien ELSE 0 END) AS CongNoTonDong
FROM HoaDon hd
WHERE hd.TrangThaiThanhToan <> 'DaHuy'
GROUP BY hd.MaKy, hd.NhomDoiTuongTaiKy;
GO

CREATE PROCEDURE sp_ThuTienHoaDon
    @MaHoaDon    VARCHAR(20),
    @HinhThucThu VARCHAR(20),
    @MaThuNgan   INT,
    @GhiChu      NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @TongTien DECIMAL(18,0), @TrangThai VARCHAR(20);

    BEGIN TRY
        BEGIN TRANSACTION;
        SELECT @TongTien = TongTien, @TrangThai = TrangThaiThanhToan
        FROM HoaDon WITH (UPDLOCK, ROWLOCK)
        WHERE MaHoaDon = @MaHoaDon;

        IF @TrangThai IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy mã hóa đơn cần thanh toán.', 16, 1);
            ROLLBACK TRANSACTION; RETURN;
        END

        IF @TrangThai <> 'ChuaThu'
        BEGIN
            RAISERROR(N'Hóa đơn này đã thanh toán hoặc đã bị hủy trước đó.', 16, 1);
            ROLLBACK TRANSACTION; RETURN;
        END

        INSERT INTO ThanhToan (MaHoaDon, SoTienThu, HinhThucThu, MaThuNgan, GhiChu)
        VALUES (@MaHoaDon, @TongTien, @HinhThucThu, @MaThuNgan, @GhiChu);

        UPDATE HoaDon SET TrangThaiThanhToan = 'DaThu' WHERE MaHoaDon = @MaHoaDon;

        INSERT INTO NhatKyHeThong (MaND, HanhDong, BangTacDong, MaBanGhi, NoiDungChiTiet)
        VALUES (@MaThuNgan, 'THU_TIEN', 'HoaDon', @MaHoaDon,
                N'Thu tiền hóa đơn ' + @MaHoaDon + N' số tiền ' + CAST(@TongTien AS NVARCHAR(30)) + N' đ (' + @HinhThucThu + N')');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE sp_TinhSanLuongBinhQuan3Ky
    @MaDongHo INT,
    @MaKyHienTai VARCHAR(10),
    @SanLuongAnDinh INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @SanLuongAnDinh = ISNULL(CAST(ROUND(AVG(CAST(t.SanLuongTieuThu AS FLOAT)), 0) AS INT), 0)
    FROM (
        SELECT TOP 3 SanLuongTieuThu
        FROM ChiSoNuoc
        WHERE MaDongHo = @MaDongHo AND MaKy < @MaKyHienTai AND TrangThaiDuyet = 'DaDuyet'
        ORDER BY MaKy DESC
    ) AS t;
END;
GO

/* ---------------- PHẦN 3: DỮ LIỆU MẪU KIỂM THỬ (MK mặc định: 123456) ---------------- */

INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro) VALUES
('admin',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Văn Quản Trị', '0901000001', 'admin@capnuoc.vn',   'Admin'),
('ghiso1',   '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Minh Ghi Số',    '0901000002', 'ghiso1@capnuoc.vn',  'GhiChiSo'),
('ghiso2',   '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Lê Hoàng Tuyến Hai',  '0901000003', 'ghiso2@capnuoc.vn',  'GhiChiSo'),
('ketoan1',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Phạm Thị Kế Toán',    '0901000004', 'ketoan1@capnuoc.vn', 'KeToan'),
('thungan1', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Hoàng Lan Thu Ngân',  '0901000005', 'thungan1@capnuoc.vn','ThuNgan');
GO

INSERT INTO TuyenDoc (MaTuyen, TenTuyen, KhuVuc, MaNVPhuTrach) VALUES
('T01', N'Tuyến 01 - Phố Cổ & Hoàn Kiếm',   N'Quận Hoàn Kiếm', 2),
('T02', N'Tuyến 02 - Cầu Giấy & Dịch Vọng', N'Quận Cầu Giấy',  3);
GO

INSERT INTO KhachHang (MaKH, HoTen, DiaChi, SoDienThoai, CCCD_MST, NhomDoiTuong, SoHoDungChung, MaTuyen) VALUES
('KH0001', N'Nguyễn Văn An',               N'12 Hàng Đào, Hoàn Kiếm',     '0912000001', '001090000001', 'SinhHoat',  1, 'T01'),
('KH0002', N'Trần Thị Bình (Nhà trọ)',     N'45 Cầu Giấy, Cầu Giấy',      '0912000002', '001085000002', 'SinhHoat',  3, 'T02'),
('KH0003', N'Lê Văn Cường',                N'88 Hàng Bông, Hoàn Kiếm',    '0912000003', '001088000003', 'SinhHoat',  1, 'T01'),
('KH0004', N'Phạm Minh Dũng',              N'19 Dịch Vọng, Cầu Giấy',     '0912000004', '001092000004', 'SinhHoat',  1, 'T02'),
('KH0005', N'Nhà hàng Sen Vàng',           N'102 Trần Duy Hưng, Cầu Giấy','0912000005', '0108888881',   'KinhDoanh', 1, 'T02'),
('KH0006', N'Trường Tiểu học Trưng Vương', N'25 Hàng Bài, Hoàn Kiếm',     '0912000006', '0109999992',   'HanhChinh', 1, 'T01'),
('KH0007', N'Xưởng Cơ khí Thăng Long',     N'KCN Cầu Diễn, Bắc Từ Liêm',  '0912000007', '0107777773',   'SanXuat',   1, 'T02');
GO

INSERT INTO DongHoNuoc (SoSeri, MaKH, SoChuSoBoDem, NgayLapDat, ChiSoKhoiTao, TrangThai) VALUES
('DH-0001', 'KH0001', 5, '2024-01-10', 0, 'DangDung'),
('DH-0002', 'KH0002', 5, '2024-01-15', 0, 'DangDung'),
('DH-0003', 'KH0003', 4, '2023-05-20', 0, 'DaThay'),
('DH-0004', 'KH0004', 4, '2023-06-01', 0, 'DangDung'),
('DH-0005', 'KH0005', 5, '2024-02-01', 0, 'DangDung'),
('DH-0006', 'KH0006', 5, '2024-02-10', 0, 'DangDung'),
('DH-0007', 'KH0007', 5, '2024-03-01', 0, 'DangDung'),
('DH-0008', 'KH0003', 5, '2026-12-01', 0, 'DangDung');
GO

INSERT INTO BangGiaNuoc (TenBangGia, NgayHieuLuc, TyLeVAT, TyLePhiBVMT, DangApDung, GhiChu) VALUES
(N'Biểu giá nước sạch áp dụng năm 2026 (Giả định minh họa)', '2026-01-01', 5.00, 10.00, 1, N'4 bậc sinh hoạt + 3 nhóm phi sinh hoạt, VAT 5%, BVMT 10%');
GO

INSERT INTO ChiTietBacGia (MaBangGia, NhomDoiTuong, BacThu, TuMuc, DenMuc, DonGia) VALUES
(1, 'SinhHoat',  1,  0,   10,  8500),
(1, 'SinhHoat',  2, 10,   20,  9900),
(1, 'SinhHoat',  3, 20,   30, 16000),
(1, 'SinhHoat',  4, 30, NULL, 27000),
(1, 'HanhChinh', 1,  0, NULL, 13500),
(1, 'SanXuat',   1,  0, NULL, 16000),
(1, 'KinhDoanh', 1,  0, NULL, 29000);
GO

INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy) VALUES
('2026-08',  8, 2026, '2026-08-01', '2026-08-31', '2026-09-15', 'DaChot'),
('2026-09',  9, 2026, '2026-09-01', '2026-09-30', '2026-10-15', 'DaChot'),
('2026-10', 10, 2026, '2026-10-01', '2026-10-31', '2026-11-15', 'DaChot'),
('2026-11', 11, 2026, '2026-11-01', '2026-11-30', '2026-12-15', 'DaChot'),
('2026-12', 12, 2026, '2026-12-01', '2026-12-31', '2027-01-15', 'DangMo');
GO

INSERT INTO LichSuThayDongHo (MaKH, MaKy, MaDongHoCu, ChiSoChotCu, MaDongHoMoi, ChiSoDauMoi, NgayThay, LyDo, MaNVThucHien) VALUES
('KH0003', '2026-12', 3, 510, 8, 0, '2026-12-01', N'Đồng hồ cũ kẹt kim kỳ 2026-11, thay đồng hồ 5 số mới', 4);
GO

INSERT INTO ChiSoNuoc (MaKy, MaDongHo, ChiSoCu, ChiSoMoi, SanLuongTieuThu, TinhTrangDongHo, CanhBaoBatThuong, TrangThaiDuyet, MaNVGhi, MaNVDuyet, GhiChu) VALUES
('2026-08', 3,  450,  468,  18, 'BinhThuong', 0, 'DaDuyet',  2, 4, NULL),
('2026-09', 3,  468,  490,  22, 'BinhThuong', 0, 'DaDuyet',  2, 4, NULL),
('2026-10', 3,  490,  510,  20, 'BinhThuong', 0, 'DaDuyet',  2, 4, NULL),
('2026-10', 2,  800,  840,  40, 'BinhThuong', 0, 'DaDuyet',  3, 4, NULL),
('2026-11', 1, 1240, 1266,  26, 'BinhThuong', 0, 'DaDuyet',  2, 4, N'Hoạt động bình thường'),
('2026-11', 2,  840,  888,  48, 'BinhThuong', 0, 'DaDuyet',  3, 4, N'Nhà trọ 3 hộ dùng chung'),
('2026-11', 3,  510,  510,  20, 'Hong',       1, 'DaDuyet',  2, 4, N'Kẹt kim - Ấn định BQ 3 kỳ = 20m3'),
('2026-11', 4, 9985,   12,  27, 'TranVong',   1, 'DaDuyet',  3, 4, N'Đồng hồ 4 số quay hết vòng 9999'),
('2026-11', 5, 3100, 3200, 100, 'BinhThuong', 0, 'DaDuyet',  3, 4, NULL),
('2026-11', 6, 4500, 4620, 120, 'BinhThuong', 0, 'DaDuyet',  2, 4, NULL),
('2026-11', 7, 8000, 8200, 200, 'BinhThuong', 0, 'DaDuyet',  3, 4, NULL),
('2026-12', 1, 1266, 1290,  24, 'BinhThuong', 0, 'ChoDuyet', 2, NULL, N'Chờ kế toán kiểm duyệt kỳ T12');
GO

INSERT INTO HoaDon (MaHoaDon, MaChiSo, MaKy, MaKH, MaBangGia, NhomDoiTuongTaiKy, SoHoTaiKy, TongSanLuong, TienNuocChuaThue, TienVAT, TienPhiBVMT, TongTien, TrangThaiThanhToan, MaNVLap) VALUES
('HD2026100001',  4, '2026-10', 'KH0002', 1, 'SinhHoat',  3,  40,  354000,  17700,  35400,  407100, 'ChuaThu', 4),
('HD2026110001',  5, '2026-11', 'KH0001', 1, 'SinhHoat',  1,  26,  280000,  14000,  28000,  322000, 'DaThu',   4),
('HD2026110002',  6, '2026-11', 'KH0002', 1, 'SinhHoat',  3,  48,  433200,  21660,  43320,  498180, 'ChuaThu', 4),
('HD2026110003',  7, '2026-11', 'KH0003', 1, 'SinhHoat',  1,  20,  184000,   9200,  18400,  211600, 'DaThu',   4),
('HD2026110004',  8, '2026-11', 'KH0004', 1, 'SinhHoat',  1,  27,  296000,  14800,  29600,  340400, 'ChuaThu', 4),
('HD2026110005',  9, '2026-11', 'KH0005', 1, 'KinhDoanh', 1, 100, 2900000, 145000, 290000, 3335000, 'DaThu',   4),
('HD2026110006', 10, '2026-11', 'KH0006', 1, 'HanhChinh', 1, 120, 1620000,  81000, 162000, 1863000, 'ChuaThu', 4),
('HD2026110007', 11, '2026-11', 'KH0007', 1, 'SanXuat',   1, 200, 3200000, 160000, 320000, 3680000, 'DaThu',   4);
GO

INSERT INTO ChiTietHoaDon (MaHoaDon, BacThu, TuMuc, DenMuc, SanLuongBac, DonGiaApDung, ThanhTien) VALUES
('HD2026100001', 1,  0,   30,  30,  8500,  255000),
('HD2026100001', 2, 30,   60,  10,  9900,   99000),
('HD2026110001', 1,  0,   10,  10,  8500,   85000),
('HD2026110001', 2, 10,   20,  10,  9900,   99000),
('HD2026110001', 3, 20,   30,   6, 16000,   96000),
('HD2026110002', 1,  0,   30,  30,  8500,  255000),
('HD2026110002', 2, 30,   60,  18,  9900,  178200),
('HD2026110003', 1,  0,   10,  10,  8500,   85000),
('HD2026110003', 2, 10,   20,  10,  9900,   99000),
('HD2026110004', 1,  0,   10,  10,  8500,   85000),
('HD2026110004', 2, 10,   20,  10,  9900,   99000),
('HD2026110004', 3, 20,   30,   7, 16000,  112000),
('HD2026110005', 1,  0, NULL, 100, 29000, 2900000),
('HD2026110006', 1,  0, NULL, 120, 13500, 1620000),
('HD2026110007', 1,  0, NULL, 200, 16000, 3200000);
GO

INSERT INTO ThanhToan (MaHoaDon, NgayThu, SoTienThu, HinhThucThu, MaThuNgan, GhiChu) VALUES
('HD2026110001', '2026-12-01 09:15:00',  322000, 'TienMat',     5, N'Khách nộp tiền mặt tại quầy'),
('HD2026110003', '2026-12-01 10:30:00',  211600, 'ChuyenKhoan', 5, N'Chuyển khoản Vietcombank'),
('HD2026110005', '2026-12-01 14:20:00', 3335000, 'ChuyenKhoan', 5, N'Nhà hàng chuyển khoản công ty'),
('HD2026110007', '2026-12-02 08:45:00', 3680000, 'ChuyenKhoan', 5, N'Xưởng cơ khí thanh toán UNC');
GO

INSERT INTO NhatKyHeThong (MaND, HanhDong, BangTacDong, MaBanGhi, NoiDungChiTiet) VALUES
(1, 'THEM_BANGGIA', 'BangGiaNuoc', '1',            N'Kích hoạt biểu giá nước sạch năm 2026'),
(4, 'PHAT_HANH_HD', 'KyGhiChiSo',  '2026-11',      N'Phát hành 7 hóa đơn kỳ 2026-11'),
(5, 'THU_TIEN',     'HoaDon',      'HD2026110001', N'Thu tiền mặt 322,000 đ cho hóa đơn HD2026110001');
GO
