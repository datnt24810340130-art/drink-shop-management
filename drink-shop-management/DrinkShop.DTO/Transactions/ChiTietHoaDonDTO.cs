namespace DrinkShop.DTO.Transactions;

public class ChiTietHoaDonDTO
{
    public int MaCTHD { get; set; }
    public int MaHoaDon { get; set; }
    public int MaSanPham { get; set; }
    public string TenSanPham { get; set; } = string.Empty; // Dùng để hiển thị tên món lên lưới POS
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
    public string GhiChu { get; set; } = string.Empty;
}