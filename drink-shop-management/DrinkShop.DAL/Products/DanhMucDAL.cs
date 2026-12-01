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
    // TODO: Lê Tuấn Anh - Hiện thực các hàm truy vấn Danh mục
    // Ví dụ: GetAllDanhMuc(), InsertDanhMuc(), UpdateDanhMuc(), DeleteDanhMuc()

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
}
