using DrinkShop.DAL;
using DrinkShop.DTO;

namespace DrinkShop.BLL;

/// <summary>
/// Business Logic Layer cho Món nước / Sản phẩm (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class SanPhamBLL
{
    private readonly SanPhamDAL _sanPhamDAL = new();

    public List<SanPhamDTO> GetAllSanPham() => _sanPhamDAL.GetAllSanPham();

    public List<SanPhamDTO> TimSanPham(string tuKhoa)
    {
        return _sanPhamDAL.TimSanPham(tuKhoa.Trim());
    }

    public bool ThemSanPham(SanPhamDTO sanPham, out string thongBao)
    {
        if (!KiemTraSanPham(sanPham, out thongBao))
        {
            return false;
        }

        bool ketQua = _sanPhamDAL.ThemSanPham(sanPham);
        thongBao = ketQua ? "Thêm sản phẩm thành công." : "Không thể thêm sản phẩm.";
        return ketQua;
    }

    public bool SuaSanPham(SanPhamDTO sanPham, out string thongBao)
    {
        if (sanPham.MaSanPham <= 0)
        {
            thongBao = "Mã sản phẩm không hợp lệ.";
            return false;
        }

        if (!KiemTraSanPham(sanPham, out thongBao))
        {
            return false;
        }

        bool ketQua = _sanPhamDAL.SuaSanPham(sanPham);
        thongBao = ketQua ? "Cập nhật sản phẩm thành công." : "Không tìm thấy sản phẩm cần sửa.";
        return ketQua;
    }

    public bool XoaSanPham(int maSanPham, out string thongBao)
    {
        if (maSanPham <= 0)
        {
            thongBao = "Mã sản phẩm không hợp lệ.";
            return false;
        }

        bool ketQua = _sanPhamDAL.XoaSanPham(maSanPham);
        thongBao = ketQua ? "Xóa sản phẩm thành công." : "Không tìm thấy sản phẩm cần xóa.";
        return ketQua;
    }

    private bool KiemTraSanPham(SanPhamDTO sanPham, out string thongBao)
    {
        if (string.IsNullOrWhiteSpace(sanPham.TenSanPham))
        {
            thongBao = "Vui lòng nhập tên sản phẩm.";
            return false;
        }

        if (sanPham.TenSanPham.Trim().Length > 150)
        {
            thongBao = "Tên sản phẩm không được vượt quá 150 ký tự.";
            return false;
        }

        if (sanPham.MaDanhMuc <= 0)
        {
            thongBao = "Vui lòng chọn danh mục sản phẩm.";
            return false;
        }

        if (sanPham.DonGia < 0)
        {
            thongBao = "Giá bán không được nhỏ hơn 0.";
            return false;
        }

        if (sanPham.HinhAnh != null && sanPham.HinhAnh.Length > 255)
        {
            thongBao = "Đường dẫn hình ảnh không được vượt quá 255 ký tự.";
            return false;
        }

        sanPham.TenSanPham = sanPham.TenSanPham.Trim();
        thongBao = string.Empty;
        return true;
    }
}
