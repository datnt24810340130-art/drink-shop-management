using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using DrinkShop.BLL.Transactions;
using DrinkShop.DTO.Transactions;
using DrinkShop.GUI.Helpers;

namespace DrinkShop.GUI.Forms.Transactions;

/// <summary>
/// Màn hình quản lý danh sách hóa đơn, xem chi tiết & in phiếu tính tiền (Phụ trách: Nguyễn Trọng Hiếu)
/// </summary>
public partial class FrmHoaDon : Form
{
    private readonly HoaDonBLL _hoaDonBLL = new();
    private HoaDonDTO? _hoaDonDangChon = null;
    private List<ChiTietHoaDonDTO> _chiTietDangChon = new();

    public FrmHoaDon()
    {
        InitializeComponent();
        FormTheme.Apply(this);
        ApplyInvoiceViewStyle();
    }

    private void ApplyInvoiceViewStyle()
    {
        StyleSectionHeader(label4);
        StyleSectionHeader(label3);
        StyleActionButton(btnLoc, FormTheme.AccentColor);
        StyleActionButton(btnInHoaDon, Color.FromArgb(52, 152, 219));
        StyleGrid(dgvHoaDon);
        StyleGrid(dgvChiTiet);
    }

    private static void StyleSectionHeader(Label label)
    {
        label.BackColor = FormTheme.HeadingColor;
        label.ForeColor = Color.White;
        label.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        label.TextAlign = ContentAlignment.MiddleLeft;
        label.Padding = new Padding(14, 0, 0, 0);
    }

    private static void StyleActionButton(Button button, Color backColor)
    {
        button.BackColor = backColor;
        button.Cursor = Cursors.Hand;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        button.ForeColor = Color.White;
        button.UseVisualStyleBackColor = false;
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = FormTheme.CardColor;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Color.FromArgb(224, 228, 231);
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 34;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = FormTheme.HeadingColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.DefaultCellStyle.BackColor = FormTheme.CardColor;
        grid.DefaultCellStyle.ForeColor = FormTheme.HeadingColor;
        grid.DefaultCellStyle.SelectionBackColor = FormTheme.AccentLightColor;
        grid.DefaultCellStyle.SelectionForeColor = FormTheme.HeadingColor;
        grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = FormTheme.InputColor;
    }

    private static void ConfigureHoaDonColumns(DataGridView grid)
    {
        HideColumn(grid, "MaBan");
        HideColumn(grid, "MaNV");

        ConfigureColumn(grid, "MaHoaDon", "Mã hóa đơn", 0, 10, DataGridViewContentAlignment.MiddleCenter);
        ConfigureColumn(grid, "TenBan", "Tên bàn", 1, 10, DataGridViewContentAlignment.MiddleCenter);
        ConfigureColumn(grid, "TenNhanVien", "Thu ngân", 2, 14, DataGridViewContentAlignment.MiddleLeft, 110);
        ConfigureColumn(grid, "NgayTao", "Ngày/giờ tạo", 3, 16, DataGridViewContentAlignment.MiddleCenter, 125);
        ConfigureColumn(grid, "TongTien", "Tổng tiền (VNĐ)", 4, 15, DataGridViewContentAlignment.MiddleRight, 110);
        ConfigureColumn(grid, "GiamGia", "Giảm giá (%)", 5, 10, DataGridViewContentAlignment.MiddleRight, 90);
        ConfigureColumn(grid, "TienKhachDua", "Khách đưa (VNĐ)", 6, 15, DataGridViewContentAlignment.MiddleRight, 115);
        ConfigureColumn(grid, "TienThoi", "Tiền thối (VNĐ)", 7, 15, DataGridViewContentAlignment.MiddleRight, 115);
        ConfigureColumn(grid, "TrangThai", "Trạng thái", 8, 12, DataGridViewContentAlignment.MiddleCenter, 105);

        SetColumnFormat(grid, "NgayTao", "dd/MM/yyyy HH:mm");
        SetColumnFormat(grid, "TongTien", "N0");
        SetColumnFormat(grid, "GiamGia", "0.##");
        SetColumnFormat(grid, "TienKhachDua", "N0");
        SetColumnFormat(grid, "TienThoi", "N0");
    }

    private static void ConfigureChiTietColumns(DataGridView grid)
    {
        HideColumn(grid, "MaCTHD");
        HideColumn(grid, "MaHoaDon");
        HideColumn(grid, "MaSanPham");

        ConfigureColumn(grid, "TenSanPham", "Tên đồ uống", 0, 28, DataGridViewContentAlignment.MiddleLeft, 150);
        ConfigureColumn(grid, "SoLuong", "Số lượng", 1, 14, DataGridViewContentAlignment.MiddleCenter, 85);
        ConfigureColumn(grid, "DonGia", "Đơn giá (VNĐ)", 2, 22, DataGridViewContentAlignment.MiddleRight, 110);
        ConfigureColumn(grid, "ThanhTien", "Thành tiền (VNĐ)", 3, 22, DataGridViewContentAlignment.MiddleRight, 125);
        ConfigureColumn(grid, "GhiChu", "Ghi chú (Đường/Đá)", 4, 24, DataGridViewContentAlignment.MiddleLeft, 150);

        SetColumnFormat(grid, "DonGia", "N0");
        SetColumnFormat(grid, "ThanhTien", "N0");
    }

    private static void ConfigureColumn(
        DataGridView grid,
        string columnName,
        string headerText,
        int displayIndex,
        float fillWeight,
        DataGridViewContentAlignment alignment,
        int minimumWidth = 80)
    {
        if (grid.Columns[columnName] is not DataGridViewColumn column)
        {
            return;
        }

        column.Visible = true;
        column.HeaderText = headerText;
        column.ToolTipText = headerText;
        column.DisplayIndex = displayIndex;
        column.FillWeight = fillWeight;
        column.MinimumWidth = minimumWidth;
        column.DefaultCellStyle.Alignment = alignment;
    }

    private static void HideColumn(DataGridView grid, string columnName)
    {
        if (grid.Columns[columnName] is DataGridViewColumn column)
        {
            column.Visible = false;
        }
    }

    private static void SetColumnFormat(DataGridView grid, string columnName, string format)
    {
        if (grid.Columns[columnName] is DataGridViewColumn column)
        {
            column.DefaultCellStyle.Format = format;
        }
    }

    private void FrmHoaDon_Load(object sender, EventArgs e)
    {
        dtpTuNgay.Value = DateTime.Today.AddDays(-7);
        dtpDenNgay.Value = DateTime.Today;
        LoadDanhSachHoaDon();
    }

    private void LoadDanhSachHoaDon()
    {
        DateTime tuNgay = dtpTuNgay.Value.Date;
        DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);

        dgvHoaDon.DataSource = null;
        dgvHoaDon.DataSource = _hoaDonBLL.GetDanhSachHoaDon(tuNgay, denNgay);
        ConfigureHoaDonColumns(dgvHoaDon);
    }

    private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvHoaDon.CurrentRow?.DataBoundItem is HoaDonDTO hd)
        {
            _hoaDonDangChon = hd;
            _chiTietDangChon = _hoaDonBLL.GetChiTietHoaDon(hd.MaHoaDon);

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _chiTietDangChon;
            ConfigureChiTietColumns(dgvChiTiet);
        }
    }

    private void btnLoc_Click(object sender, EventArgs e)
    {
        if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
        {
            MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        LoadDanhSachHoaDon();
    }

    private void btnInHoaDon_Click(object sender, EventArgs e)
    {
        if (_hoaDonDangChon == null)
        {
            MessageBox.Show("Vui lòng chọn một hóa đơn trong danh sách để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        printPreviewHoaDon.Document = printDocHoaDon;
        printPreviewHoaDon.WindowState = FormWindowState.Maximized;
        printPreviewHoaDon.ShowDialog();
    }

    private void printDocHoaDon_PrintPage(object sender, PrintPageEventArgs e)
    {
        if (_hoaDonDangChon == null || e.Graphics == null) return;

        Graphics g = e.Graphics;
        Font fontTieuDe = new("Segoe UI", 16, FontStyle.Bold);
        Font fontDam = new("Segoe UI", 10, FontStyle.Bold);
        Font fontThuong = new("Segoe UI", 10, FontStyle.Regular);
        Brush brush = Brushes.Black;

        int y = 40;
        int left = 60;

        g.DrawString("DRINK SHOP - TRÀ SỮA & CÀ PHÊ", fontTieuDe, brush, left, y); y += 32;
        g.DrawString("Địa chỉ: 235 Hoàng Quốc Việt, Bắc Từ Liêm, Hà Nội", fontThuong, brush, left, y); y += 25;
        g.DrawString("----------------------------------------------------------------------", fontThuong, brush, left, y); y += 25;

        g.DrawString($"PHIẾU TÍNH TIỀN - MÃ HĐ: #{_hoaDonDangChon.MaHoaDon}", fontDam, brush, left, y); y += 24;
        g.DrawString($"Bàn: {_hoaDonDangChon.TenBan}   |   Thu ngân: {_hoaDonDangChon.TenNhanVien}", fontThuong, brush, left, y); y += 22;
        g.DrawString($"Thời gian: {_hoaDonDangChon.NgayTao:dd/MM/yyyy HH:mm}", fontThuong, brush, left, y); y += 25;
        g.DrawString("----------------------------------------------------------------------", fontThuong, brush, left, y); y += 25;

        g.DrawString("Tên món", fontDam, brush, left, y);
        g.DrawString("SL", fontDam, brush, left + 260, y);
        g.DrawString("Đơn giá", fontDam, brush, left + 310, y);
        g.DrawString("Thành tiền", fontDam, brush, left + 410, y);
        y += 25;

        foreach (var item in _chiTietDangChon)
        {
            g.DrawString(item.TenSanPham, fontThuong, brush, left, y);
            g.DrawString(item.SoLuong.ToString(), fontThuong, brush, left + 265, y);
            g.DrawString($"{item.DonGia:N0}", fontThuong, brush, left + 310, y);
            g.DrawString($"{item.ThanhTien:N0}", fontThuong, brush, left + 410, y);
            y += 22;

            if (!string.IsNullOrWhiteSpace(item.GhiChu))
            {
                g.DrawString($"   ({item.GhiChu})", new Font("Segoe UI", 8.5F, FontStyle.Italic), Brushes.DimGray, left, y);
                y += 18;
            }
        }

        y += 10;
        g.DrawString("----------------------------------------------------------------------", fontThuong, brush, left, y); y += 25;

        decimal thanhToan = _hoaDonDangChon.TongTien * (100 - _hoaDonDangChon.GiamGia) / 100m;
        g.DrawString($"Tổng cộng: {_hoaDonDangChon.TongTien:N0} VNĐ", fontThuong, brush, left + 280, y); y += 22;
        g.DrawString($"Giảm giá ({_hoaDonDangChon.GiamGia}%): -{_hoaDonDangChon.TongTien - thanhToan:N0} VNĐ", fontThuong, brush, left + 280, y); y += 24;
        g.DrawString($"KHÁCH CẦN TRẢ: {thanhToan:N0} VNĐ", fontDam, brush, left + 280, y); y += 24;
        g.DrawString($"Tiền khách đưa: {_hoaDonDangChon.TienKhachDua:N0} VNĐ", fontThuong, brush, left + 280, y); y += 22;
        g.DrawString($"Tiền thừa trả lại: {_hoaDonDangChon.TienThoi:N0} VNĐ", fontThuong, brush, left + 280, y); y += 35;

        g.DrawString("Cảm ơn quý khách và hẹn gặp lại!", fontDam, brush, left + 120, y);
    }
}