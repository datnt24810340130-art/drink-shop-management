using DrinkShop.DAL;
using DrinkShop.DTO;

namespace DrinkShop.BLL;

/// <summary>
/// Business Logic Layer cho Thống kê báo cáo doanh thu & sản phẩm bán chạy (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class ThongKeBLL
{
    private readonly ThongKeDAL _thongKeDAL = new();

    public ThongKeDTO GetTongQuan(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return _thongKeDAL.GetTongQuan(tuNgay, denNgay);
    }

    public List<ThongKeDTO> GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return _thongKeDAL.GetDoanhThuTheoNgay(tuNgay, denNgay);
    }

    public List<ThongKeDTO> GetTopSanPhamBanChay(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return _thongKeDAL.GetTopSanPhamBanChay(tuNgay, denNgay);
    }

    private static void KiemTraKhoangNgay(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
        {
            throw new ArgumentException("Ngày bắt đầu không được sau ngày kết thúc.");
        }
    }
}
