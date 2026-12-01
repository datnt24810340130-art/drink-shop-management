using System.Data;
using DrinkShop.DAL;
using DrinkShop.DTO;

namespace DrinkShop.BLL;

/// <summary>
/// Business Logic Layer cho Danh mục đồ uống (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class DanhMucBLL
{
    private readonly DanhMucDAL _danhMucDAL = new();

    // TODO: Lê Tuấn Anh - Hiện thực kiểm tra nghiệp vụ cho Danh mục

    public List<DanhMucDTO> GetAllDanhMuc() => _danhMucDAL.GetAllDanhMuc();
}
