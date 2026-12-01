using System;

namespace DrinkShop.DTO.Transactions;

public class HoaDonDTO
{
    public int MaHoaDon { get; set; }
    public int MaBan { get; set; }
    public int MaNV { get; set; }
    public DateTime NgayTao { get; set; }
    public decimal TongTien { get; set; }
    public decimal GiamGia { get; set; }
    public decimal TienKhachDua { get; set; }
    public decimal TienThoi { get; set; }
    public string TrangThai { get; set; } = "Chưa thanh toán";

    // Thuộc tính mở rộng để hiển thị tên lên bảng DataGridView (FrmHoaDon)
    public string TenBan { get; set; } = string.Empty;
    public string TenNhanVien { get; set; } = string.Empty;
}