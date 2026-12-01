# Review Tiến Độ Dự Án — Drink Shop Management System

Tài liệu tổng hợp tình hình thực hiện và đánh giá chất lượng code của các thành viên trong nhóm.

---

## 1. Thành viên 1: Nguyễn Thành Đạt (Trưởng nhóm — Hệ thống & Nền tảng)

- **Nhánh:** `main` / `feature/system-management`
- **Trạng thái:** **Hoàn thành 100%** các hạng mục được phân công
- **Kiểm tra Build:** Thành công (`0 Warning(s), 0 Error(s)` trên .NET 8.0)

### Các hạng mục đã hoàn thành
1. **Kiến trúc Solution 3 lớp + DTO:** Thiết lập `DrinkShop.DTO`, `DrinkShop.DAL`, `DrinkShop.BLL`, `DrinkShop.GUI` và phân chia đồng bộ theo 6 module (`Authentication`, `Main`, `Employees`, `Products`, `Tables`, `Transactions`, `Reports`).
2. **Cơ sở dữ liệu SQL Server (`Database/`):**
   - `DrinkShopDB.sql`: Tạo 8 bảng cốt lõi (`Quyen`, `TaiKhoan`, `NhanVien`, `DanhMuc`, `SanPham`, `Ban`, `HoaDon`, `ChiTietHoaDon`) kèm khóa chính, khóa ngoại, ràng buộc và index.
   - `SampleData.sql`: Nạp quyền (`Admin`, `Cashier`), tài khoản mẫu (`admin`/`admin123`, `cashier01`/`123456`), 6 danh mục, 15 sản phẩm và 10 bàn mẫu.
   - Tài liệu DB & sơ đồ quan hệ: `DrinkShop-Database-README.md`, `ERD.png`.
3. **Tầng kết nối lõi:** Xây dựng `DatabaseHelper.cs` (dùng ADO.NET, `SqlParameter` chống SQL Injection) và cấu hình `App.config`.
4. **Phân hệ Đăng nhập & Phiên làm việc:** `TaiKhoanDTO`, `QuyenDTO`, `TaiKhoanDAL`, `TaiKhoanBLL`, `UserSession.cs`, `FrmLogin`.
5. **Khung giao diện chính (`FrmMain` & `FormHelper.cs`):** Sidebar điều hướng, Header hiển thị thời gian thực & người dùng đăng nhập, phân quyền ẩn/hiện menu theo vai trò, nhúng Form con vào Panel nội dung.
6. **Phân hệ Quản lý Nhân viên (`FrmNhanVien`):** CRUD đầy đủ, dùng `SqlTransaction` khi thêm nhân viên + tài khoản, tìm kiếm thời gian thực, khóa/mở khóa tài khoản và validate dữ liệu.

---

## 2. Thành viên 2: Nguyễn Trọng Hiếu (Quản lý Bàn, POS Bán hàng & Hóa đơn)

- **Nhánh kiểm tra:** `origin/feature/pos-tables-hieu` (Commit: `9a2d2c2`)
- **Trạng thái Build:** Thành công (`0 Warning(s), 0 Error(s)`)
- **Kết luận duyệt Merge:** **ĐÃ DUYỆT & MERGE VÀO `main`**

### 2.1. Các hạng mục đã hoàn thành
- Hoàn thiện đầy đủ 3 màn hình được giao: `FrmBan`, `FrmBanHang` (POS), `FrmHoaDon` (lọc theo ngày, xem chi tiết, in phiếu tính tiền).
- Hoàn thiện các lớp `BanDTO`, `HoaDonDTO`, `ChiTietHoaDonDTO`, `BanDAL`, `HoaDonDAL`, `BanBLL`, `HoaDonBLL`.
- Áp dụng `SqlTransaction` chuẩn cho các nghiệp vụ quan trọng: Lưu order, Thanh toán, Chuyển bàn, Gộp bàn.
- Hỗ trợ sẵn `GetAllDanhMuc()` và `GetAllSanPham()` trong `DanhMucDAL/BLL` và `SanPhamDAL/BLL` để POS load thực đơn (Tuấn Anh kế thừa dùng lại).

### 2.2. Các lỗi đã khắc phục trước khi Merge
- [x] Khôi phục `DrinkShop.GUI/Program.cs` về khởi chạy `FrmLogin()`.
- [x] Xóa tham chiếu `DrinkShop.DAL` khỏi `DrinkShop.GUI/DrinkShop.GUI.csproj` (đảm bảo đúng kiến trúc 3 lớp).
- [x] Hoàn tác `Database/DrinkShopDB.sql` về bản chuẩn trên `main`.
- [x] Gỡ toàn bộ màu hardcode trên `FrmBan`, `FrmBanHang`, `FrmHoaDon`, đặt chuẩn `lblTitle` và `Tag = "SectionHeader"` để sẵn sàng đồng bộ theme chung.
- [x] Sửa dứt điểm bug logic `GiamGia` (kiểu `int` lưu `%`) và công thức in hóa đơn trên `HoaDonDTO`, `HoaDonDAL`, `HoaDonBLL`, `FrmHoaDon` (đã bổ sung đủ 2 dòng in tiền khách đưa & tiền thừa).

---

## 3. Thành viên 3: Lê Tuấn Anh (Thực đơn & Báo cáo Thống kê)

- **Phạm vi phụ trách:** `DanhMuc`, `SanPham` (`FrmDanhMuc`, `FrmSanPham`) và `ThongKe` (`FrmThongKe`).
- **Trạng thái:** **Chờ review sau** (khi thành viên đẩy code lên nhánh riêng).
