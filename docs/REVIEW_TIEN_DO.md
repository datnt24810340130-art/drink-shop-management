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

- **Nhánh kiểm tra:** `origin/feature/letuananh-review` (Commit: `6b316b9`)
- **Trạng thái Build:** Thành công (`0 Warning(s), 0 Error(s)`)
- **Kết luận duyệt Merge:** **Chưa thể merge vào `main`** — Hiện mới có khung giao diện (`.Designer.cs`), chưa có code xử lý chức năng và còn một số lỗi giao diện/DB cần sửa.

### 3.1. Phần đã làm tốt
- Kỷ luật Git tốt: Chỉ chỉnh sửa đúng 3 file thuộc phân hệ phụ trách (`FrmDanhMuc.Designer.cs`, `FrmSanPham.Designer.cs`, `FrmThongKe.Designer.cs`), không chạm nhầm vào file của thành viên khác hay file cấu hình chung.
- Bố cục tổng thể 3 màn hình rõ ràng, hợp lý, đã dùng `lblTitle` cho tiêu đề Form.

### 3.2. Các vấn đề BẮT BUỘC phải sửa & hoàn thiện trước khi Merge

| Hạng mục | File liên quan | Vấn đề hiện tại | Cách khắc phục |
| :--- | :--- | :--- | :--- |
| **1. Thiếu toàn bộ code chức năng** | `FrmDanhMuc.cs`, `FrmSanPham.cs`, `FrmThongKe.cs`, `DanhMucDAL/BLL`, `SanPhamDAL/BLL`, `ThongKeDTO/DAL/BLL` | Mới đẩy 3 file `.Designer.cs`, chưa có logic CRUD, tìm kiếm, upload ảnh, thống kê và chưa gắn sự kiện cho nút bấm. | Kéo `main` mới nhất về để kế thừa sẵn `GetAllDanhMuc()` và `GetAllSanPham()` (Hiếu đã viết cho POS), rồi hoàn thiện đầy đủ DAL/BLL/GUI cho cả 3 màn hình. |
| **2. Thừa trường `Số lượng tồn` (sai với DB)** | `FrmSanPham.Designer.cs` | Đang có ô nhập `txtSoLuongTon` (`lblSoLuongTon`) và cột `colSoLuongTon` ("Tồn kho") trên `dgvSanPham`, trong khi bảng `SanPham` trong `DrinkShopDB.sql` **không có cột `SoLuongTon`**. | Xóa `lblSoLuongTon`, `txtSoLuongTon` và cột `colSoLuongTon`. *(Bổ sung nút `btnChonAnh` + `PictureBox` xem trước ảnh đồ uống nếu có).* |
| **3. Quên gán `.Name` cho control** | Cả 3 file `.Designer.cs` | Hầu hết control (`lblTitle`, `btnThem`, `btnSua`, `dgvDanhMuc`...) chưa được gán thuộc tính `.Name = "..."` trong `InitializeComponent()`. Lúc chạy `control.Name` bị rỗng `""`, khiến hàm `FormTheme.Apply()` sau này không nhận diện được và dễ lỗi Designer. | Gán đầy đủ `.Name = "..."` cho toàn bộ control trên cả 3 Form. |
| **4. Chưa gỡ màu & gắn `SectionHeader`** | Cả 3 file `.Designer.cs` | Vẫn đang hardcode màu theo tông xanh teal cũ (`Color.FromArgb(44, 62, 80)`, `Color.FromArgb(26, 188, 156)`...) và chưa gắn `Tag = "SectionHeader"` cho các tiêu đề khu vực (`lblEditorTitle`, `lblDailyTitle`, `lblProductsTitle`). | Gỡ toàn bộ màu sắc thủ công về mặc định của WinForms (để trưởng nhóm đồng bộ bằng `FormTheme`) và gắn `Tag = "SectionHeader"` cho các nhãn tiêu đề khu vực. |
| **5. Lỗi bố cục bị cắt/lẹm nút** | `FrmThongKe.Designer.cs`, `FrmDanhMuc.Designer.cs`, `FrmSanPham.Designer.cs` | - `FrmThongKe`: `pnlFilter.Height = 70` nhưng `btnLoc` ở `Y = 29`, cao `45` (`29 + 45 = 74 > 70`) nên **bị cắt đáy nút**.<br>- `FrmDanhMuc` & `FrmSanPham`: `btnThem` có `Location = new Point(-2, 8)` bị lẹm mép trái. | Tăng `pnlFilter.Height` (hoặc chỉnh `Location`/`Size` của `btnLoc` cho lọt gọn trong `pnlFilter`) và sửa `X` của `btnThem` từ `-2` thành `0` hoặc dương. |

### 3.3. Checklist việc Tuấn Anh cần làm tiếp
- [ ] Cập nhật code mới nhất từ `main` (`git pull origin main`) để nhận sẵn `GetAllDanhMuc()` và `GetAllSanPham()` (lưu ý **không đổi tên hoặc xóa** 2 hàm này vì `FrmBanHang` đang gọi).
- [ ] Xóa `lblSoLuongTon`, `txtSoLuongTon`, cột `colSoLuongTon` khỏi `FrmSanPham.Designer.cs` cho khớp `DrinkShopDB.sql`.
- [ ] Gán đủ thuộc tính `.Name = "..."` cho mọi control, gỡ toàn bộ màu hardcode về mặc định WinForms và gắn `Tag = "SectionHeader"` cho các nhãn tiêu đề khu vực.
- [ ] Sửa lỗi bị cắt nút `btnLoc` trên `FrmThongKe` và tọa độ âm `(-2, 8)` của `btnThem` trên `FrmDanhMuc`/`FrmSanPham`.
- [ ] Viết đầy đủ code xử lý chức năng cho `FrmDanhMuc`, `FrmSanPham`, `FrmThongKe` và các lớp `DTO`/`DAL`/`BLL` tương ứng (không thêm reference `DrinkShop.DAL` vào `DrinkShop.GUI.csproj`).
- [ ] Build kiểm tra `0 Error(s)`, chạy test thực tế rồi commit & push lại lên nhánh `feature/letuananh-review`.
