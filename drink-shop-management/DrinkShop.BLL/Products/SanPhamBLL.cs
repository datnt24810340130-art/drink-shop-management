using System.Data;
using DrinkShop.DAL;
using DrinkShop.DTO;

namespace DrinkShop.BLL;

/// <summary>
/// Business Logic Layer cho Món nước / Sản phẩm (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class SanPhamBLL
{
    private readonly SanPhamDAL _sanPhamDAL = new();

    // TODO: Lê Tuấn Anh - Hiện thực kiểm tra nghiệp vụ cho Sản phẩm

    public List<SanPhamDTO> GetAllSanPham() => _sanPhamDAL.GetAllSanPham();
}
