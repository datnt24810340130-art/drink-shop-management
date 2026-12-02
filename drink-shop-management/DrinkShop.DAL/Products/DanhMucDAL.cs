using System.Data;
using DrinkShop.DAL.Database;
using DrinkShop.DTO;
using Microsoft.Data.SqlClient;

namespace DrinkShop.DAL;

/// <summary>
/// Data Access Layer cho Danh mục đồ uống (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class DanhMucDAL
{
    public List<DanhMucDTO> GetAllDanhMuc()
    {
        var list = new List<DanhMucDTO>();
        string sql = "SELECT MaDanhMuc, TenDanhMuc, TrangThai FROM DanhMuc ORDER BY TenDanhMuc";
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql);

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new DanhMucDTO
            {
                MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                TenDanhMuc = row["TenDanhMuc"].ToString() ?? string.Empty,
                TrangThai = Convert.ToBoolean(row["TrangThai"])
            });
        }

        return list;
    }

    public List<DanhMucDTO> TimDanhMuc(string tuKhoa)
    {
        var list = new List<DanhMucDTO>();
        string sql = "SELECT MaDanhMuc, TenDanhMuc, TrangThai FROM DanhMuc WHERE TenDanhMuc LIKE @TuKhoa ORDER BY TenDanhMuc";
        SqlParameter[] parameters =
        {
            new("@TuKhoa", "%" + tuKhoa + "%")
        };
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new DanhMucDTO
            {
                MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                TenDanhMuc = row["TenDanhMuc"].ToString() ?? string.Empty,
                TrangThai = Convert.ToBoolean(row["TrangThai"])
            });
        }

        return list;
    }

    public bool ThemDanhMuc(DanhMucDTO danhMuc)
    {
        string sql = "INSERT INTO DanhMuc (TenDanhMuc, TrangThai) VALUES (@TenDanhMuc, @TrangThai)";
        SqlParameter[] parameters =
        {
            new("@TenDanhMuc", danhMuc.TenDanhMuc),
            new("@TrangThai", danhMuc.TrangThai)
        };

        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool SuaDanhMuc(DanhMucDTO danhMuc)
    {
        string sql = "UPDATE DanhMuc SET TenDanhMuc = @TenDanhMuc, TrangThai = @TrangThai WHERE MaDanhMuc = @MaDanhMuc";
        SqlParameter[] parameters =
        {
            new("@TenDanhMuc", danhMuc.TenDanhMuc),
            new("@TrangThai", danhMuc.TrangThai),
            new("@MaDanhMuc", danhMuc.MaDanhMuc)
        };

        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool XoaDanhMuc(int maDanhMuc)
    {
        string sql = "DELETE FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc";
        SqlParameter[] parameters =
        {
            new("@MaDanhMuc", maDanhMuc)
        };

        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }
}
