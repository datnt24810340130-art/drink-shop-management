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

- **Nhánh kiểm tra mới nhất:** `origin/feature/letuananh` (Commit: `ec741a5` — *Implement category product and statistics forms*)
- **Trạng thái Build:** Thành công (`0 Warning(s), 0 Error(s)`)
- **Kết luận duyệt Merge:** **ĐẠT YÊU CẦU — Sẵn sàng Merge vào `main`**

### 3.1. Các hạng mục đã hoàn thành tốt
- **Kỷ luật Git tốt:** Chỉ chỉnh sửa đúng **13 file** thuộc phân hệ `Products` & `Reports` (`DTO`, `DAL`, `BLL`, `GUI`), không chạm nhầm vào file của thành viên khác hay các file cấu hình chung (`Program.cs`, `App.config`, `DrinkShop.GUI.csproj`, `Database/DrinkShopDB.sql`).
- **Tương thích tốt với code của Hiếu:** Giữ nguyên `GetAllDanhMuc()` và `GetAllSanPham()` phục vụ màn hình POS (`FrmBanHang`); câu lệnh SQL trong `ThongKeDAL` tính `SUM(TongTien)` theo `TrangThai = N'Đã thanh toán'` khớp 100% với cách lưu hóa đơn của Hiếu.
- **Hoàn thiện đầy đủ nghiệp vụ 3 màn hình:**
  - `FrmDanhMuc`: Đầy đủ CRUD, tìm kiếm, xử lý ngoại lệ ràng buộc khóa ngoại khi xóa danh mục đang dùng.
  - `FrmSanPham`: Đầy đủ CRUD, tìm kiếm, chọn & xem trước ảnh đồ uống (`PictureBox`), tự động giải phóng ảnh cũ tránh rò rỉ bộ nhớ.
  - `FrmThongKe`: Hiển thị 3 thẻ KPI (Tổng doanh thu, Số hóa đơn, Giá trị trung bình hóa đơn), biểu đồ cột doanh thu theo ngày (vẽ bằng GDI+) và bảng Top 10 sản phẩm bán chạy.

### 3.2. Các lỗi từ lần review trước (`feature/letuananh-review`) đã được khắc phục
- [x] Kéo `main` mới nhất về và hoàn thiện đầy đủ code `DTO`, `DAL`, `BLL`, `GUI` cho cả 3 phân hệ.
- [x] Xóa hoàn toàn trường thừa `SoLuongTon` khỏi `FrmSanPham` cho khớp `DrinkShopDB.sql`.
- [x] Gán đủ thuộc tính `.Name = "..."` cho toàn bộ control, loại bỏ các hàm helper tùy chỉnh trong `.Designer.cs` để mở được Visual Studio Designer bình thường.
- [x] Loại bỏ màu xanh teal hardcode cũ, chuyển sang nền sáng `WhiteSmoke` + thẻ `White` đồng bộ với giao diện mới của nhóm.
- [x] Sửa dứt điểm lỗi bố cục bị cắt nút `btnLoc` trên `FrmThongKe` và tọa độ âm `btnThem`.
- [x] Build Solution đạt `0 Warning(s), 0 Error(s)`.

### 3.3. Lưu ý nhỏ (không chặn Merge)
- **Email cấu hình Git:** Commit `ec741a5` vẫn đang ghi email `letuanah9206@gmail.com` (chưa khớp tài khoản GitHub nên chưa hiện avatar ở mục Contributors). Nhắc Tuấn Anh chạy `git config --global user.email "<email_github>"` cho các commit về sau.
- **Dọn Pull Request cũ:** Pull Request #1 trên GitHub đang mở từ nhánh cũ `feature/letuananh-review` (chưa có code chức năng) — cần đóng (**Close**) PR #1 cũ để tránh nhầm lẫn, và sử dụng nhánh mới `feature/letuananh` để gộp vào `main`.
