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

- **Nhánh kiểm tra:** `origin/feature/pos-tables-hieu` (Commit: `6045888`)
- **Trạng thái Build:** Thành công (`0 Warning(s), 0 Error(s)`)
- **Kết luận duyệt Merge:** **Chưa thể merge vào `main`** — Cần sửa các lỗi bên dưới trước.

### 2.1. Phần đã hoàn thành tốt
- Hoàn thiện đầy đủ 3 màn hình được giao: `FrmBan`, `FrmBanHang` (POS), `FrmHoaDon` (lọc theo ngày, xem chi tiết, in phiếu tính tiền).
- Hoàn thiện các lớp `BanDTO`, `HoaDonDTO`, `ChiTietHoaDonDTO`, `BanDAL`, `HoaDonDAL`, `BanBLL`, `HoaDonBLL`.
- Áp dụng `SqlTransaction` đúng cho các nghiệp vụ quan trọng: Lưu order, Thanh toán, Chuyển bàn, Gộp bàn.
- Đã chủ động thêm `FormTheme.cs` để đồng bộ giao diện.

### 2.2. Các lỗi BẮT BUỘC phải sửa trước khi Merge

#### Sửa sai các file hệ thống & cấu hình chung
| File | Vấn đề Hiếu đã sửa | Cách khắc phục |
| :--- | :--- | :--- |
| `DrinkShop.GUI/Program.cs` | Đổi `Application.Run(new FrmLogin());` thành `FrmMain()`, làm **mất màn hình đăng nhập** và `UserSession.MaNV` bị bằng `0`. | Khôi phục lại `Application.Run(new FrmLogin());`. |
| `DrinkShop.GUI/App.config` | Đổi `Server=localhost` thành `Server=localhost\SQLEXPRESS` theo máy cá nhân. | Giữ nguyên `App.config` của `main` (hoặc không commit file cấu hình máy cá nhân). |
| `DrinkShop.GUI/DrinkShop.GUI.csproj` | Thêm tham chiếu trực tiếp `DrinkShop.DAL` vào `DrinkShop.GUI`. | Xóa dòng `<ProjectReference Include="..\DrinkShop.DAL\DrinkShop.DAL.csproj" />` để đảm bảo đúng kiến trúc 3 lớp (GUI chỉ gọi BLL và DTO). |
| `Database/DrinkShopDB.sql` | Tự thêm tạo user `drinkshop` (thiếu quyền) và chèn sẵn quyền `'Quản trị viên'`, `'Thu ngân'`, mật khẩu `'123456'`. | Hoàn tác file `DrinkShopDB.sql` về giống nhánh `main` vì dữ liệu mẫu chuẩn (`Admin`/`Cashier`, `admin123`) đã nằm trong `SampleData.sql`. |

#### Bug logic nghiêm trọng: Lệch cách tính `GiamGia` & `TongTien`
- **Hiện trạng:**
  - Trong `HoaDonBLL.ThanhToan()` và `HoaDonDAL.ThanhToanHoaDon()`: `GiamGia` đang lưu **số tiền được giảm (VNĐ)** (ví dụ `10.000`), còn `TongTien` lưu **tiền sau khi đã trừ giảm giá** (ví dụ `90.000`).
  - Trong `FrmHoaDon.cs`: Cột `GiamGia` trên bảng đặt tiêu đề là `"Giảm giá (%)"`, và hàm in hóa đơn (`printDocHoaDon_PrintPage`) lại tính:
    `decimal thanhToan = _hoaDonDangChon.TongTien * (100 - _hoaDonDangChon.GiamGia) / 100m;`
  - **Hậu quả:** Với đơn `100.000đ` giảm `10%`, khi in hóa đơn sẽ tính `90000 * (100 - 10000) / 100` → **ra số tiền âm (`-8.910.000 VNĐ`)**.
- **Cách khắc phục:** Thống nhất một quy ước duy nhất khớp với cột `GiamGia INT` trong `DrinkShopDB.sql` (nên lưu `GiamGia` là **phần trăm %** 0–100 và đồng nhất công thức ở cả `HoaDonBLL`, `HoaDonDAL` và `FrmHoaDon`).

### 2.3. Các điểm cần lưu ý & đồng bộ với nhóm
- Hiếu đã thêm `GetAllDanhMuc()` và `GetAllSanPham()` vào `DanhMucDAL/BLL` và `SanPhamDAL/BLL` (phần của **Lê Tuấn Anh**) để POS load thực đơn — cần báo Tuấn Anh biết để tránh viết trùng.
- Hiếu đã gắn `FormTheme.Apply(this);` vào `FrmNhanVien.cs`, `FrmDanhMuc.cs`, `FrmSanPham.cs`, `FrmThongKe.cs` — cần thống nhất cả nhóm sử dụng chung.
- Hiếu đổi `namespace` sang `DrinkShop.DTO.Tables`, `DrinkShop.BLL.Transactions`,... khác với quy ước namespace chung của các module còn lại.

### 2.4. Checklist việc Hiếu cần làm ngay
- [ ] Hoàn tác `DrinkShop.GUI/Program.cs` về chạy `FrmLogin()`.
- [ ] Hoàn tác `DrinkShop.GUI/App.config` và `DrinkShop.GUI/DrinkShop.GUI.csproj` (bỏ reference tới `DrinkShop.DAL`).
- [ ] Hoàn tác `Database/DrinkShopDB.sql` về bản gốc trên `main`.
- [ ] Sửa lại logic `GiamGia` và `TongTien` cho khớp giữa `HoaDonBLL.cs`, `HoaDonDAL.cs` và `FrmHoaDon.cs` (đặc biệt là công thức in hóa đơn).
- [ ] Test lại toàn bộ luồng: Đăng nhập → Chọn bàn → Lưu order → Thanh toán có giảm giá → Vào `FrmHoaDon` kiểm tra bảng và bấm In hóa đơn.
- [ ] Commit & push lại lên nhánh `feature/pos-tables-hieu`.

---

## 3. Thành viên 3: Lê Tuấn Anh (Thực đơn & Báo cáo Thống kê)

- **Phạm vi phụ trách:** `DanhMuc`, `SanPham` (`FrmDanhMuc`, `FrmSanPham`) và `ThongKe` (`FrmThongKe`).
- **Trạng thái:** **Chờ review sau** (khi thành viên đẩy code lên nhánh riêng).
