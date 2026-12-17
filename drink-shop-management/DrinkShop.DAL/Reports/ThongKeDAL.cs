using System.Data;
using DrinkShop.DAL.Database;
using DrinkShop.DTO;
using Microsoft.Data.SqlClient;

namespace DrinkShop.DAL;

/// <summary>
/// Data Access Layer cho Thống kê báo cáo doanh thu & sản phẩm bán chạy (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class ThongKeDAL
{
    public ThongKeDTO GetTongQuan(DateTime tuNgay, DateTime denNgay)
    {
        string sql = """
            SELECT COUNT(*) AS TongSoHoaDon,
                   ISNULL(SUM(TongTien), 0) AS DoanhThu,
                   ISNULL(AVG(CAST(TongTien AS DECIMAL(18, 2))), 0) AS GiaTriTrungBinhHoaDon
            FROM HoaDon
            WHERE TrangThai = N'Đã thanh toán'
              AND NgayTao >= @TuNgay AND NgayTao < @DenNgay
            """;
        SqlParameter[] parameters = TaoThamSoNgay(tuNgay, denNgay);
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);
        DataRow row = dt.Rows[0];

        return new ThongKeDTO
        {
            TongSoHoaDon = Convert.ToInt32(row["TongSoHoaDon"]),
            DoanhThu = Convert.ToDecimal(row["DoanhThu"]),
            GiaTriTrungBinhHoaDon = Convert.ToDecimal(row["GiaTriTrungBinhHoaDon"])
        };
    }

    public List<ThongKeDTO> GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
    {
        var danhSach = new List<ThongKeDTO>();
        string sql = """
            SELECT CAST(NgayTao AS DATE) AS Ngay,
                   COUNT(*) AS SoLuongDon,
                   SUM(TongTien) AS DoanhThu
            FROM HoaDon
            WHERE TrangThai = N'Đã thanh toán'
              AND NgayTao >= @TuNgay AND NgayTao < @DenNgay
            GROUP BY CAST(NgayTao AS DATE)
            ORDER BY CAST(NgayTao AS DATE)
            """;
        SqlParameter[] parameters = TaoThamSoNgay(tuNgay, denNgay);
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);

        foreach (DataRow row in dt.Rows)
        {
            danhSach.Add(new ThongKeDTO
            {
                Ngay = Convert.ToDateTime(row["Ngay"]),
                SoLuongDon = Convert.ToInt32(row["SoLuongDon"]),
                DoanhThu = Convert.ToDecimal(row["DoanhThu"])
            });
        }

        return danhSach;
    }

    public List<ThongKeDTO> GetTopSanPhamBanChay(DateTime tuNgay, DateTime denNgay)
    {
        var danhSach = new List<ThongKeDTO>();
        string sql = """
            SELECT TOP 10 sp.MaSanPham, sp.TenSanPham,
                   SUM(ct.SoLuong) AS SoLuongDaBan
            FROM HoaDon hd
            INNER JOIN ChiTietHoaDon ct ON ct.MaHoaDon = hd.MaHoaDon
            INNER JOIN SanPham sp ON sp.MaSanPham = ct.MaSanPham
            WHERE hd.TrangThai = N'Đã thanh toán'
              AND hd.NgayTao >= @TuNgay AND hd.NgayTao < @DenNgay
            GROUP BY sp.MaSanPham, sp.TenSanPham
            ORDER BY SUM(ct.SoLuong) DESC, sp.TenSanPham
            """;
        SqlParameter[] parameters = TaoThamSoNgay(tuNgay, denNgay);
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);

        foreach (DataRow row in dt.Rows)
        {
            danhSach.Add(new ThongKeDTO
            {
                MaSanPham = Convert.ToInt32(row["MaSanPham"]),
                TenSanPham = row["TenSanPham"].ToString() ?? string.Empty,
                SoLuongDaBan = Convert.ToInt32(row["SoLuongDaBan"])
            });
        }

        return danhSach;
    }

    private static SqlParameter[] TaoThamSoNgay(DateTime tuNgay, DateTime denNgay)
    {
        return new SqlParameter[]
        {
            new("@TuNgay", tuNgay.Date),
            new("@DenNgay", denNgay.Date.AddDays(1))
        };
    }
}
