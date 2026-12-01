using DrinkShop.DAL.Transactions;
using DrinkShop.DTO;
using DrinkShop.DTO.Transactions;
using System;
using System.Collections.Generic;

namespace DrinkShop.BLL.Transactions;

public class HoaDonBLL
{
    private readonly HoaDonDAL _hoaDonDAL = new();

    public HoaDonDTO? GetHoaDonChuaThanhToan(int maBan) => _hoaDonDAL.GetHoaDonChuaThanhToan(maBan);

    public List<ChiTietHoaDonDTO> GetChiTietHoaDon(int maHoaDon) => _hoaDonDAL.GetChiTietHoaDon(maHoaDon);

    public List<HoaDonDTO> GetDanhSachHoaDon(DateTime tuNgay, DateTime denNgay) => _hoaDonDAL.GetDanhSachHoaDon(tuNgay, denNgay);

    public bool LuuOrder(int maBan, int maNV, List<ChiTietHoaDonDTO> danhSachMon, out string message)
    {
        if (maBan <= 0)
        {
            message = "Vui lòng chọn bàn trước khi gọi món!";
            return false;
        }
        if (danhSachMon == null || danhSachMon.Count == 0)
        {
            message = "Giỏ hàng đang trống, vui lòng chọn ít nhất 1 món!";
            return false;
        }

        bool kq = _hoaDonDAL.LuuOrder(maBan, maNV, danhSachMon);
        message = kq ? "Đã lưu order thành công!" : "Lỗi khi lưu order!";
        return kq;
    }

    public bool ThanhToan(int maHoaDon, int maBan, decimal tongTienGoc, decimal phanTramGiamGia, decimal tienKhachDua, out decimal tienThoi, out string message)
    {
        tienThoi = 0;
        if (maHoaDon <= 0)
        {
            message = "Bàn chưa có hóa đơn để thanh toán!";
            return false;
        }
        if (phanTramGiamGia < 0 || phanTramGiamGia > 100)
        {
            message = "Phần trăm giảm giá phải từ 0 đến 100%!";
            return false;
        }

        decimal tienGiam = tongTienGoc * (phanTramGiamGia / 100m);
        decimal tongThanhToan = tongTienGoc - tienGiam;

        if (tienKhachDua < tongThanhToan)
        {
            message = $"Tiền khách đưa chưa đủ! Cần thanh toán: {tongThanhToan:N0} đ";
            return false;
        }

        tienThoi = tienKhachDua - tongThanhToan;
        bool kq = _hoaDonDAL.ThanhToanHoaDon(maHoaDon, maBan, tongThanhToan, (int)phanTramGiamGia, tienKhachDua, tienThoi);
        message = kq ? "Thanh toán thành công!" : "Thanh toán thất bại!";
        return kq;
    }

    public bool ChuyenBan(int maBanCu, int maBanMoi, string trangThaiBanMoi, out string message)
    {
        if (trangThaiBanMoi != "Trống")
        {
            message = "Chỉ được chuyển sang bàn đang Trống!";
            return false;
        }

        var hd = _hoaDonDAL.GetHoaDonChuaThanhToan(maBanCu);
        if (hd == null)
        {
            message = "Bàn hiện tại không có hóa đơn để chuyển!";
            return false;
        }

        bool kq = _hoaDonDAL.ChuyenBan(hd.MaHoaDon, maBanCu, maBanMoi);
        message = kq ? "Chuyển bàn thành công!" : "Chuyển bàn thất bại!";
        return kq;
    }

    public bool GopBan(int maBanNguon, int maBanDich, out string message)
    {
        if (maBanNguon == maBanDich)
        {
            message = "Không thể gộp trùng một bàn!";
            return false;
        }

        var hdNguon = _hoaDonDAL.GetHoaDonChuaThanhToan(maBanNguon);
        var hdDich = _hoaDonDAL.GetHoaDonChuaThanhToan(maBanDich);

        if (hdNguon == null || hdDich == null)
        {
            message = "Cả hai bàn cần gộp đều phải đang có khách!";
            return false;
        }

        bool kq = _hoaDonDAL.GopBan(hdNguon.MaHoaDon, maBanNguon, hdDich.MaHoaDon);
        message = kq ? "Gộp bàn thành công!" : "Gộp bàn thất bại!";
        return kq;
    }
}