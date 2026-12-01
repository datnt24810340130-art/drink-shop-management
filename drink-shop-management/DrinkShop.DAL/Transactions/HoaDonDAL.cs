using DrinkShop.DAL.Database;
using DrinkShop.DTO;
using DrinkShop.DTO.Transactions;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DrinkShop.DAL.Transactions;

public class HoaDonDAL
{
    // 1. Lấy hóa đơn chưa thanh toán của một bàn
    public HoaDonDTO? GetHoaDonChuaThanhToan(int maBan)
    {
        string sql = "SELECT TOP 1 * FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = N'Chưa thanh toán'";
        SqlParameter[] parameters = { new("@MaBan", maBan) };
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);

        if (dt.Rows.Count == 0) return null;

        DataRow r = dt.Rows[0];
        return new HoaDonDTO
        {
            MaHoaDon = Convert.ToInt32(r["MaHoaDon"]),
            MaBan = Convert.ToInt32(r["MaBan"]),
            MaNV = Convert.ToInt32(r["MaNV"]),
            NgayTao = Convert.ToDateTime(r["NgayTao"]),
            TongTien = Convert.ToDecimal(r["TongTien"]),
            GiamGia = Convert.ToDecimal(r["GiamGia"]),
            TienKhachDua = Convert.ToDecimal(r["TienKhachDua"]),
            TienThoi = Convert.ToDecimal(r["TienThoi"]),
            TrangThai = r["TrangThai"].ToString() ?? ""
        };
    }

    // 2. Lấy danh sách món trong 1 hóa đơn
    public List<ChiTietHoaDonDTO> GetChiTietHoaDon(int maHoaDon)
    {
        var list = new List<ChiTietHoaDonDTO>();
        string sql = @"SELECT ct.MaCTHD, ct.MaHoaDon, ct.MaSanPham, sp.TenSanPham, ct.SoLuong, ct.DonGia, ct.GhiChu
                       FROM ChiTietHoaDon ct
                       INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                       WHERE ct.MaHoaDon = @MaHoaDon";
        SqlParameter[] parameters = { new("@MaHoaDon", maHoaDon) };
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);

        foreach (DataRow r in dt.Rows)
        {
            list.Add(new ChiTietHoaDonDTO
            {
                MaCTHD = Convert.ToInt32(r["MaCTHD"]),
                MaHoaDon = Convert.ToInt32(r["MaHoaDon"]),
                MaSanPham = Convert.ToInt32(r["MaSanPham"]),
                TenSanPham = r["TenSanPham"].ToString() ?? "",
                SoLuong = Convert.ToInt32(r["SoLuong"]),
                DonGia = Convert.ToDecimal(r["DonGia"]),
                GhiChu = r["GhiChu"]?.ToString() ?? ""
            });
        }
        return list;
    }

    // 3. Lưu Order (Tạo mới hoặc cập nhật chi tiết hóa đơn + đổi trạng thái bàn)
    public bool LuuOrder(int maBan, int maNV, List<ChiTietHoaDonDTO> danhSachMon)
    {
        HoaDonDTO? hdHienTai = GetHoaDonChuaThanhToan(maBan);

        // DatabaseHelper.GetConnection() đã mở sẵn kết nối
        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlTransaction trans = conn.BeginTransaction();
        try
        {
            int maHoaDon;
            decimal tongTien = 0;
            foreach (var item in danhSachMon) tongTien += item.ThanhTien;

            if (hdHienTai == null)
            {
                string insertHD = @"INSERT INTO HoaDon (MaBan, MaNV, NgayTao, TongTien, GiamGia, TienKhachDua, TienThoi, TrangThai)
                                    OUTPUT INSERTED.MaHoaDon
                                    VALUES (@MaBan, @MaNV, GETDATE(), @TongTien, 0, 0, 0, N'Chưa thanh toán')";
                using var cmd = new SqlCommand(insertHD, conn, trans);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@TongTien", tongTien);
                maHoaDon = Convert.ToInt32(cmd.ExecuteScalar());
            }
            else
            {
                maHoaDon = hdHienTai.MaHoaDon;
                string updateHD = "UPDATE HoaDon SET TongTien = @TongTien WHERE MaHoaDon = @MaHoaDon";
                using (var cmd = new SqlCommand(updateHD, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@TongTien", tongTien);
                    cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                    cmd.ExecuteNonQuery();
                }

                string delCT = "DELETE FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon";
                using (var cmd = new SqlCommand(delCT, conn, trans))
                {
                    cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                    cmd.ExecuteNonQuery();
                }
            }

            string insertCT = @"INSERT INTO ChiTietHoaDon (MaHoaDon, MaSanPham, SoLuong, DonGia, ThanhTien, GhiChu)
                                VALUES (@MaHoaDon, @MaSanPham, @SoLuong, @DonGia, @ThanhTien, @GhiChu)";
            foreach (var mon in danhSachMon)
            {
                using var cmd = new SqlCommand(insertCT, conn, trans);
                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                cmd.Parameters.AddWithValue("@MaSanPham", mon.MaSanPham);
                cmd.Parameters.AddWithValue("@SoLuong", mon.SoLuong);
                cmd.Parameters.AddWithValue("@DonGia", mon.DonGia);
                cmd.Parameters.AddWithValue("@ThanhTien", mon.ThanhTien);
                cmd.Parameters.AddWithValue("@GhiChu", mon.GhiChu ?? "");
                cmd.ExecuteNonQuery();
            }

            string updateBan = "UPDATE Ban SET TrangThai = N'Có khách' WHERE MaBan = @MaBan";
            using (var cmd = new SqlCommand(updateBan, conn, trans))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                cmd.ExecuteNonQuery();
            }

            trans.Commit();
            return true;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    // 4. Thanh toán & trả bàn bằng SqlTransaction
    public bool ThanhToanHoaDon(int maHoaDon, int maBan, decimal tongTien, decimal giamGia, decimal tienKhachDua, decimal tienThoi)
    {
        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlTransaction trans = conn.BeginTransaction();
        try
        {
            string sqlHD = @"UPDATE HoaDon 
                             SET TongTien = @TongTien, GiamGia = @GiamGia, 
                                 TienKhachDua = @TienKhachDua, TienThoi = @TienThoi, 
                                 TrangThai = N'Đã thanh toán'
                             WHERE MaHoaDon = @MaHoaDon";
            using (var cmd = new SqlCommand(sqlHD, conn, trans))
            {
                cmd.Parameters.AddWithValue("@TongTien", tongTien);
                cmd.Parameters.AddWithValue("@GiamGia", giamGia);
                cmd.Parameters.AddWithValue("@TienKhachDua", tienKhachDua);
                cmd.Parameters.AddWithValue("@TienThoi", tienThoi);
                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                cmd.ExecuteNonQuery();
            }

            string sqlBan = "UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
            using (var cmd = new SqlCommand(sqlBan, conn, trans))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                cmd.ExecuteNonQuery();
            }

            trans.Commit();
            return true;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    // 5. Chuyển bàn
    public bool ChuyenBan(int maHoaDon, int maBanCu, int maBanMoi)
    {
        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlTransaction trans = conn.BeginTransaction();
        try
        {
            using (var cmd1 = new SqlCommand("UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaHoaDon = @MaHD", conn, trans))
            {
                cmd1.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                cmd1.Parameters.AddWithValue("@MaHD", maHoaDon);
                cmd1.ExecuteNonQuery();
            }
            using (var cmd2 = new SqlCommand("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu", conn, trans))
            {
                cmd2.Parameters.AddWithValue("@MaBanCu", maBanCu);
                cmd2.ExecuteNonQuery();
            }
            using (var cmd3 = new SqlCommand("UPDATE Ban SET TrangThai = N'Có khách' WHERE MaBan = @MaBanMoi", conn, trans))
            {
                cmd3.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                cmd3.ExecuteNonQuery();
            }
            trans.Commit();
            return true;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    // 6. Gộp bàn (Chuyển toàn bộ món từ hóa đơn bàn nguồn sang hóa đơn bàn đích)
    public bool GopBan(int maHoaDonNguon, int maBanNguon, int maHoaDonDich)
    {
        using SqlConnection conn = DatabaseHelper.GetConnection();
        using SqlTransaction trans = conn.BeginTransaction();
        try
        {
            // Chuyển các chi tiết từ hóa đơn nguồn sang hóa đơn đích
            string moveCT = "UPDATE ChiTietHoaDon SET MaHoaDon = @MaHDDich WHERE MaHoaDon = @MaHDNguon";
            using (var cmd = new SqlCommand(moveCT, conn, trans))
            {
                cmd.Parameters.AddWithValue("@MaHDDich", maHoaDonDich);
                cmd.Parameters.AddWithValue("@MaHDNguon", maHoaDonNguon);
                cmd.ExecuteNonQuery();
            }

            // Cập nhật lại tổng tiền của hóa đơn đích
            string updateTongDich = @"UPDATE HoaDon 
                                      SET TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = @MaHDDich)
                                      WHERE MaHoaDon = @MaHDDich";
            using (var cmd = new SqlCommand(updateTongDich, conn, trans))
            {
                cmd.Parameters.AddWithValue("@MaHDDich", maHoaDonDich);
                cmd.ExecuteNonQuery();
            }

            // Hủy hóa đơn nguồn
            string cancelNguon = "UPDATE HoaDon SET TongTien = 0, TrangThai = N'Đã hủy' WHERE MaHoaDon = @MaHDNguon";
            using (var cmd = new SqlCommand(cancelNguon, conn, trans))
            {
                cmd.Parameters.AddWithValue("@MaHDNguon", maHoaDonNguon);
                cmd.ExecuteNonQuery();
            }

            // Trả bàn nguồn về trạng thái Trống
            string freeBanNguon = "UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBanNguon";
            using (var cmd = new SqlCommand(freeBanNguon, conn, trans))
            {
                cmd.Parameters.AddWithValue("@MaBanNguon", maBanNguon);
                cmd.ExecuteNonQuery();
            }

            trans.Commit();
            return true;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    // 7. Lấy danh sách hóa đơn cho Form FrmHoaDon (lọc theo ngày)
    public List<HoaDonDTO> GetDanhSachHoaDon(DateTime tuNgay, DateTime denNgay)
    {
        var list = new List<HoaDonDTO>();
        string sql = @"SELECT hd.*, b.TenBan, nv.HoTen AS TenNhanVien
                       FROM HoaDon hd
                       INNER JOIN Ban b ON hd.MaBan = b.MaBan
                       INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                       WHERE CAST(hd.NgayTao AS DATE) BETWEEN @TuNgay AND @DenNgay
                       ORDER BY hd.NgayTao DESC";
        SqlParameter[] parameters =
        {
            new("@TuNgay", tuNgay.Date),
            new("@DenNgay", denNgay.Date)
        };
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters);

        foreach (DataRow r in dt.Rows)
        {
            list.Add(new HoaDonDTO
            {
                MaHoaDon = Convert.ToInt32(r["MaHoaDon"]),
                MaBan = Convert.ToInt32(r["MaBan"]),
                TenBan = r["TenBan"].ToString() ?? "",
                MaNV = Convert.ToInt32(r["MaNV"]),
                TenNhanVien = r["TenNhanVien"].ToString() ?? "",
                NgayTao = Convert.ToDateTime(r["NgayTao"]),
                TongTien = Convert.ToDecimal(r["TongTien"]),
                GiamGia = Convert.ToDecimal(r["GiamGia"]),
                TienKhachDua = Convert.ToDecimal(r["TienKhachDua"]),
                TienThoi = Convert.ToDecimal(r["TienThoi"]),
                TrangThai = r["TrangThai"].ToString() ?? ""
            });
        }
        return list;
    }
}