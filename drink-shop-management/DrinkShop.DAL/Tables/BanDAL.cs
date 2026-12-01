using DrinkShop.DAL.Database;
using DrinkShop.DTO;
using DrinkShop.DTO.Tables;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DrinkShop.DAL.Tables;

public class BanDAL
{
    public List<BanDTO> GetAllBan()
    {
        var list = new List<BanDTO>();
        string sql = "SELECT MaBan, TenBan, TrangThai FROM Ban";
        DataTable dt = DatabaseHelper.ExecuteDataTable(sql);

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new BanDTO
            {
                MaBan = Convert.ToInt32(row["MaBan"]),
                TenBan = row["TenBan"].ToString() ?? "",
                TrangThai = row["TrangThai"].ToString() ?? "Trống"
            });
        }
        return list;
    }

    public bool InsertBan(BanDTO ban)
    {
        string sql = "INSERT INTO Ban (TenBan, TrangThai) VALUES (@TenBan, @TrangThai)";
        SqlParameter[] parameters =
        {
            new("@TenBan", ban.TenBan),
            new("@TrangThai", ban.TrangThai)
        };
        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool UpdateBan(BanDTO ban)
    {
        string sql = "UPDATE Ban SET TenBan = @TenBan, TrangThai = @TrangThai WHERE MaBan = @MaBan";
        SqlParameter[] parameters =
        {
            new("@MaBan", ban.MaBan),
            new("@TenBan", ban.TenBan),
            new("@TrangThai", ban.TrangThai)
        };
        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool DeleteBan(int maBan)
    {
        // Chỉ cho xóa bàn đang Trống để tránh lỗi khóa ngoại với HoaDon
        string sql = "DELETE FROM Ban WHERE MaBan = @MaBan AND TrangThai = N'Trống'";
        SqlParameter[] parameters = { new("@MaBan", maBan) };
        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool KiemTraTrungTenBan(string tenBan, int maBanBoQua = 0)
    {
        string sql = "SELECT COUNT(*) FROM Ban WHERE TenBan = @TenBan AND MaBan <> @MaBan";
        SqlParameter[] parameters =
        {
            new("@TenBan", tenBan),
            new("@MaBan", maBanBoQua)
        };
        int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, parameters));
        return count > 0;
    }
}