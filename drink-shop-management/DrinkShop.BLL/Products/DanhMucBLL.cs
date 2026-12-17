using DrinkShop.DAL;
using DrinkShop.DTO;

namespace DrinkShop.BLL;

/// <summary>
/// Business Logic Layer cho Danh mục đồ uống (Phụ trách: Lê Tuấn Anh)
/// </summary>
public class DanhMucBLL
{
    private readonly DanhMucDAL _danhMucDAL = new();

    public List<DanhMucDTO> GetAllDanhMuc() => _danhMucDAL.GetAllDanhMuc();

    public List<DanhMucDTO> TimDanhMuc(string tuKhoa)
    {
        return _danhMucDAL.TimDanhMuc(tuKhoa.Trim());
    }

    public bool ThemDanhMuc(DanhMucDTO danhMuc, out string thongBao)
    {
        if (string.IsNullOrWhiteSpace(danhMuc.TenDanhMuc))
        {
            thongBao = "Vui lòng nhập tên danh mục.";
            return false;
        }

        if (danhMuc.TenDanhMuc.Trim().Length > 100)
        {
            thongBao = "Tên danh mục không được vượt quá 100 ký tự.";
            return false;
        }

        danhMuc.TenDanhMuc = danhMuc.TenDanhMuc.Trim();
        bool ketQua = _danhMucDAL.ThemDanhMuc(danhMuc);
        thongBao = ketQua ? "Thêm danh mục thành công." : "Không thể thêm danh mục.";
        return ketQua;
    }

    public bool SuaDanhMuc(DanhMucDTO danhMuc, out string thongBao)
    {
        if (danhMuc.MaDanhMuc <= 0)
        {
            thongBao = "Mã danh mục không hợp lệ.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(danhMuc.TenDanhMuc))
        {
            thongBao = "Vui lòng nhập tên danh mục.";
            return false;
        }

        if (danhMuc.TenDanhMuc.Trim().Length > 100)
        {
            thongBao = "Tên danh mục không được vượt quá 100 ký tự.";
            return false;
        }

        danhMuc.TenDanhMuc = danhMuc.TenDanhMuc.Trim();
        bool ketQua = _danhMucDAL.SuaDanhMuc(danhMuc);
        thongBao = ketQua ? "Cập nhật danh mục thành công." : "Không tìm thấy danh mục cần sửa.";
        return ketQua;
    }

    public bool XoaDanhMuc(int maDanhMuc, out string thongBao)
    {
        if (maDanhMuc <= 0)
        {
            thongBao = "Mã danh mục không hợp lệ.";
            return false;
        }

        bool ketQua = _danhMucDAL.XoaDanhMuc(maDanhMuc);
        thongBao = ketQua ? "Xóa danh mục thành công." : "Không tìm thấy danh mục cần xóa.";
        return ketQua;
    }
}
