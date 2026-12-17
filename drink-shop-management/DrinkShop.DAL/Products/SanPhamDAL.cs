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

    public List<SanPhamDTO> TimSanPham(string tuKhoa)
    {
        var list = new List<SanPhamDTO>();
        string sql = """
            SELECT sp.MaSanPham, sp.TenSanPham, sp.MaDanhMuc, sp.DonGia,
                   sp.HinhAnh, sp.TrangThai, dm.TenDanhMuc
            FROM SanPham sp
            INNER JOIN DanhMuc dm ON dm.MaDanhMuc = sp.MaDanhMuc
            WHERE sp.TenSanPham LIKE @TuKhoa OR dm.TenDanhMuc LIKE @TuKhoa
            ORDER BY sp.TenSanPham
            """;
        SqlParameter[] parameters =
        {
            new("@TuKhoa", "%" + tuKhoa + "%")
        };
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);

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

    public bool ThemSanPham(SanPhamDTO sanPham)
    {
        string sql = """
            INSERT INTO SanPham (TenSanPham, MaDanhMuc, DonGia, HinhAnh, TrangThai)
            VALUES (@TenSanPham, @MaDanhMuc, @DonGia, @HinhAnh, @TrangThai)
            """;
        SqlParameter[] parameters = TaoThamSo(sanPham);
        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool SuaSanPham(SanPhamDTO sanPham)
    {
        string sql = """
            UPDATE SanPham
            SET TenSanPham = @TenSanPham, MaDanhMuc = @MaDanhMuc,
                DonGia = @DonGia, HinhAnh = @HinhAnh, TrangThai = @TrangThai
            WHERE MaSanPham = @MaSanPham
            """;
        SqlParameter[] parameters = TaoThamSo(sanPham, true);
        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool XoaSanPham(int maSanPham)
    {
        string sql = "DELETE FROM SanPham WHERE MaSanPham = @MaSanPham";
        SqlParameter[] parameters =
        {
            new("@MaSanPham", maSanPham)
        };
        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    private static SqlParameter[] TaoThamSo(SanPhamDTO sanPham, bool coMaSanPham = false)
    {
        var parameters = new List<SqlParameter>
        {
            new("@TenSanPham", sanPham.TenSanPham),
            new("@MaDanhMuc", sanPham.MaDanhMuc),
            new("@DonGia", sanPham.DonGia),
            new("@HinhAnh", (object?)sanPham.HinhAnh ?? DBNull.Value),
            new("@TrangThai", sanPham.TrangThai)
        };

        if (coMaSanPham)
        {
            parameters.Add(new SqlParameter("@MaSanPham", sanPham.MaSanPham));
        }

        return parameters.ToArray();
    }
}
