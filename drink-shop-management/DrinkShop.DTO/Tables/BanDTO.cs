namespace DrinkShop.DTO.Tables;

public class BanDTO
{
    public int MaBan { get; set; }
    public string TenBan { get; set; } = string.Empty;
    public string TrangThai { get; set; } = "Trống"; // Trống, Có khách, Đã đặt
}