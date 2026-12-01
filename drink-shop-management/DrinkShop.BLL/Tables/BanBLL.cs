using DrinkShop.DAL.Tables;
using DrinkShop.DTO;
using DrinkShop.DTO.Tables;
using System;
using System.Collections.Generic;

namespace DrinkShop.BLL.Tables;

public class BanBLL
{
    private readonly BanDAL _banDAL = new();

    public List<BanDTO> GetAllBan() => _banDAL.GetAllBan();

    public bool ThemBan(BanDTO ban, out string message)
    {
        if (string.IsNullOrWhiteSpace(ban.TenBan))
        {
            message = "Tên bàn không được để trống!";
            return false;
        }
        if (_banDAL.KiemTraTrungTenBan(ban.TenBan.Trim()))
        {
            message = "Tên bàn này đã tồn tại!";
            return false;
        }

        ban.TenBan = ban.TenBan.Trim();
        bool kq = _banDAL.InsertBan(ban);
        message = kq ? "Thêm bàn thành công!" : "Thêm bàn thất bại!";
        return kq;
    }

    public bool SuaBan(BanDTO ban, out string message)
    {
        if (ban.MaBan <= 0)
        {
            message = "Vui lòng chọn bàn cần sửa!";
            return false;
        }
        if (string.IsNullOrWhiteSpace(ban.TenBan))
        {
            message = "Tên bàn không được để trống!";
            return false;
        }
        if (_banDAL.KiemTraTrungTenBan(ban.TenBan.Trim(), ban.MaBan))
        {
            message = "Tên bàn bị trùng với bàn khác!";
            return false;
        }

        ban.TenBan = ban.TenBan.Trim();
        bool kq = _banDAL.UpdateBan(ban);
        message = kq ? "Cập nhật bàn thành công!" : "Cập nhật thất bại!";
        return kq;
    }

    public bool XoaBan(int maBan, string trangThai, out string message)
    {
        if (trangThai != "Trống")
        {
            message = "Chỉ có thể xóa bàn đang ở trạng thái Trống!";
            return false;
        }

        try
        {
            bool kq = _banDAL.DeleteBan(maBan);
            message = kq ? "Xóa bàn thành công!" : "Không thể xóa bàn này!";
            return kq;
        }
        catch
        {
            message = "Bàn này đã phát sinh hóa đơn trong lịch sử nên không thể xóa!";
            return false;
        }
    }
}