using System.Data;
using DrinkShop.DAL.Database;
using DrinkShop.DTO;
using Microsoft.Data.SqlClient;

namespace DrinkShop.DAL;

/// <summary>
/// Data Access Layer cho Sản phẩm / Món nước (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class SanPhamDAL
{
    // TODO: Lê Tuấn Anh - Hiện thực các hàm truy vấn Sản phẩm
    // Ví dụ: GetAllSanPham(), GetSanPhamByDanhMuc(), InsertSanPham(), UpdateSanPham(), DeleteSanPham()

    public List<SanPhamDTO> GetAllSanPham()
    {
        var list = new List<SanPhamDTO>();
        string sql = """
            SELECT sp.MaSanPham, sp.TenSanPham, sp.MaDanhMuc, sp.DonGia,
                   sp.HinhAnh, sp.TrangThai, dm.TenDanhMuc
            FROM SanPham sp
            LEFT JOIN DanhMuc dm ON dm.MaDanhMuc = sp.MaDanhMuc
            ORDER BY sp.TenSanPham
            """;
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql);

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new SanPhamDTO
            {
                MaSanPham = Convert.ToInt32(row["MaSanPham"]),
                TenSanPham = row["TenSanPham"].ToString() ?? string.Empty,
                MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                DonGia = Convert.ToDecimal(row["DonGia"]),
                HinhAnh = row["HinhAnh"] == DBNull.Value ? null : row["HinhAnh"].ToString(),
                TrangThai = Convert.ToBoolean(row["TrangThai"]),
                TenDanhMuc = row["TenDanhMuc"] == DBNull.Value ? null : row["TenDanhMuc"].ToString()
            });
        }

        return list;
    }
}
