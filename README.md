# Phần mềm Quản lý Tính tiền nước sạch (.NET 8.0 WinForms - Client/Server)

Hệ thống quản lý tuyến đọc, ghi chỉ số đồng hồ, tính tiền nước lũy tiến bậc thang, phát hành hóa đơn và thu ngân gạch nợ tập trung theo mô hình **Client – Server** sử dụng **C# (.NET 8.0 Windows Forms)** và **Microsoft SQL Server**.

---

## 1. Kiến trúc hệ thống (3-Layer Architecture)

Solution `QuanLyTienNuoc.sln` gồm 4 project tách biệt rõ ràng:
- **`QuanLyTienNuoc.DTO`**: Các lớp thực thể ánh xạ chuẩn 13 bảng dữ liệu, 2 View và mô hình kết quả tính toán.
- **`QuanLyTienNuoc.DAL`**: Truy xuất dữ liệu thuần ADO.NET với `Microsoft.Data.SqlClient`, hỗ trợ `SqlTransaction` và gọi Stored Procedure.
- **`QuanLyTienNuoc.BLL`**: Toàn bộ nghiệp vụ kiểm tra ràng buộc SRS, băm mật khẩu `SHA-256`, thuật toán tính sản lượng `Q` và bậc thang lũy tiến `TinhTienNuocBLL`.
- **`QuanLyTienNuoc.GUI`**: Giao diện WinForms tiếng Việt hiện đại (`Sidebar` phân quyền 4 vai trò + nhúng Form con), tích hợp in ấn bằng `PrintDocument` & `PrintPreviewDialog`.

---

## 2. Phân quyền 4 vai trò nghiệp vụ

| Vai trò | Tài khoản mẫu | Mật khẩu | Chức năng chính |
| :--- | :---: | :---: | :--- |
| **Quản trị viên (`Admin`)** | `admin` | `123456` | Quản lý Người dùng, Tuyến đọc, Bảng giá nước, Báo cáo thống kê, Nợ quá hạn, Nhật ký hệ thống & Kiểm thử bậc thang |
| **Ghi chỉ số (`GhiChiSo`)** | `ghiso1`, `ghiso2` | `123456` | Xem/In sổ ghi giấy theo tuyến phân công, nhập nhanh chỉ số nước bằng phím `Enter` nhảy dòng |
| **Kế toán (`KeToan`)** | `ketoan1` | `123456` | Quản lý Khách hàng, Đồng hồ nước, Thay đồng hồ giữa kỳ (`SqlTransaction`), Kỳ ghi số, Duyệt/Hiệu chỉnh chỉ số bất thường, Phát hành & Hủy hóa đơn |
| **Thu ngân (`ThuNgan`)** | `thungan1` | `123456` | Tra cứu công nợ (`vw_DanhSachCongNo`), thu tiền trọn gói qua `sp_ThuTienHoaDon` (chống gạch nợ trùng LAN), In biên nhận & Nhắc nợ quá hạn |

---

## 3. Hướng dẫn cài đặt & Chạy chương trình

1. **Khởi tạo Cơ sở dữ liệu**:
   - Mở **SQL Server Management Studio (SSMS)** và thực thi kịch bản `Database/QuanLyTienNuoc.sql`.
2. **Mở và biên dịch dự án**:
   - Mở `QuanLyTienNuoc.sln` bằng **Visual Studio 2022 / Community** (có workload *.NET Desktop Development*) hoặc chạy lệnh:
     ```powershell
     dotnet build QuanLyTienNuoc.sln
     ```
3. **Cấu hình kết nối mạng LAN (Client – Server)**:
   - Mặc định ứng dụng kết nối tới `Server=.\SQLEXPRESS;Database=QuanLyTienNuoc;Trusted_Connection=True;TrustServerCertificate=True;` trong `QuanLyTienNuoc.GUI/appsettings.json`.
   - Ngay tại màn hình Đăng nhập (`frmLogin`), nhấn nút **"⚙ Cấu hình Server"** để đổi nhanh địa chỉ IP máy chủ SQL Server trong mạng LAN.
