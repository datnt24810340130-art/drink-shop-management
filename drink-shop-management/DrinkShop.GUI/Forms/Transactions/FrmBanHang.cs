using DrinkShop.BLL;
using DrinkShop.BLL.Tables;
using DrinkShop.BLL.Transactions;
using DrinkShop.DTO;
using DrinkShop.DTO.Tables;
using DrinkShop.DTO.Transactions;
using DrinkShop.GUI.Forms.Tables;
using DrinkShop.GUI.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DrinkShop.GUI.Forms.Transactions;

public partial class FrmBanHang : Form
{
    private readonly BanBLL _banBLL = new();
    private readonly HoaDonBLL _hoaDonBLL = new();
    private readonly DanhMucBLL _danhMucBLL = new();
    private readonly SanPhamBLL _sanPhamBLL = new();

    private BanDTO? _banDangChon = null;
    private HoaDonDTO? _hoaDonHienTai = null;
    private List<ChiTietHoaDonDTO> _gioHang = new();
    private List<SanPhamDTO> _tatCaSanPham = new();

    public FrmBanHang()
    {
        InitializeComponent();
    }

    private void FrmBanHang_Load(object sender, EventArgs e)
    {
        LoadDanhMuc();
        LoadSoDoBan();
        _tatCaSanPham = _sanPhamBLL.GetAllSanPham();
        HienThiThucDon(_tatCaSanPham);
    }

    private void LoadDanhMuc()
    {
        var dsDanhMuc = _danhMucBLL.GetAllDanhMuc();
        dsDanhMuc.Insert(0, new DanhMucDTO { MaDanhMuc = 0, TenDanhMuc = "-- Tất cả món --" });

        cboDanhMuc.DataSource = dsDanhMuc;
        cboDanhMuc.DisplayMember = "TenDanhMuc";
        cboDanhMuc.ValueMember = "MaDanhMuc";
    }

    private void LoadSoDoBan()
    {
        flpBan.Controls.Clear();
        var danhSachBan = _banBLL.GetAllBan();

        cboBanChuyenGop.DataSource = danhSachBan.ToList();
        cboBanChuyenGop.DisplayMember = "TenBan";
        cboBanChuyenGop.ValueMember = "MaBan";

        foreach (var ban in danhSachBan)
        {
            Button btn = new()
            {
                Width = 92,
                Height = 92,
                Margin = new Padding(6),
                Text = $"{ban.TenBan}\n({ban.TrangThai})",
                Tag = ban,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            if (ban.TrangThai == "Có khách")
            {
                btn.BackColor = Color.FromArgb(250, 219, 216);
                btn.ForeColor = Color.FromArgb(120, 40, 31);
            }
            else if (ban.TrangThai == "Đã đặt")
            {
                btn.BackColor = Color.FromArgb(252, 243, 207);
                btn.ForeColor = Color.FromArgb(125, 102, 8);
            }
            else
            {
                btn.BackColor = Color.FromArgb(212, 239, 223);
                btn.ForeColor = Color.FromArgb(20, 90, 50);
            }

            btn.Click += BtnBan_Click;
            flpBan.Controls.Add(btn);
        }
    }

    private void BtnBan_Click(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.Tag is BanDTO ban)
        {
            _banDangChon = ban;
            lblBanDangChon.Text = $"Đang phục vụ: {ban.TenBan} ({ban.TrangThai})";

            _hoaDonHienTai = _hoaDonBLL.GetHoaDonChuaThanhToan(ban.MaBan);
            _gioHang = _hoaDonHienTai != null
                ? _hoaDonBLL.GetChiTietHoaDon(_hoaDonHienTai.MaHoaDon)
                : new List<ChiTietHoaDonDTO>();

            HienThiGioHang();
        }
    }

    private void HienThiThucDon(List<SanPhamDTO> dsMon)
    {
        flpThucDon.Controls.Clear();
        foreach (var sp in dsMon.Where(x => x.TrangThai))
        {
            Button btnMon = new()
            {
                Width = 122,
                Height = 82,
                Margin = new Padding(6),
                Text = $"{sp.TenSanPham}\n{sp.DonGia:N0} đ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(244, 246, 249),
                ForeColor = Color.FromArgb(44, 62, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMon.FlatAppearance.BorderColor = Color.LightGray;

            btnMon.Click += (s, ev) => ThemMonVaoGio(sp);
            flpThucDon.Controls.Add(btnMon);
        }
    }

    private void LocThucDon()
    {
        string tuKhoa = txtTimMon.Text.Trim().ToLower();
        int maDM = cboDanhMuc.SelectedValue is int id ? id : 0;

        var ketQua = _tatCaSanPham.Where(sp =>
            (maDM == 0 || sp.MaDanhMuc == maDM) &&
            (string.IsNullOrEmpty(tuKhoa) || sp.TenSanPham.ToLower().Contains(tuKhoa))
        ).ToList();

        HienThiThucDon(ketQua);
    }

    private void ThemMonVaoGio(SanPhamDTO sp)
    {
        if (_banDangChon == null)
        {
            MessageBox.Show("Vui lòng chọn bàn trước khi gọi món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var monDaCo = _gioHang.FirstOrDefault(x => x.MaSanPham == sp.MaSanPham && string.IsNullOrEmpty(x.GhiChu));
        if (monDaCo != null)
            monDaCo.SoLuong++;
        else
            _gioHang.Add(new ChiTietHoaDonDTO
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                SoLuong = 1,
                DonGia = sp.DonGia,
                GhiChu = ""
            });

        HienThiGioHang();
    }

    private void HienThiGioHang()
    {
        dgvGioHang.DataSource = null;
        dgvGioHang.DataSource = _gioHang.ToList();

        if (dgvGioHang.Columns["MaCTHD"] != null) dgvGioHang.Columns["MaCTHD"].Visible = false;
        if (dgvGioHang.Columns["MaHoaDon"] != null) dgvGioHang.Columns["MaHoaDon"].Visible = false;
        if (dgvGioHang.Columns["MaSanPham"] != null) dgvGioHang.Columns["MaSanPham"].Visible = false;

        if (dgvGioHang.Columns["TenSanPham"] != null) dgvGioHang.Columns["TenSanPham"].HeaderText = "Tên món";
        if (dgvGioHang.Columns["SoLuong"] != null) dgvGioHang.Columns["SoLuong"].HeaderText = "SL";
        if (dgvGioHang.Columns["DonGia"] != null) dgvGioHang.Columns["DonGia"].HeaderText = "Đơn giá";
        if (dgvGioHang.Columns["ThanhTien"] != null) dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";
        if (dgvGioHang.Columns["GhiChu"] != null) dgvGioHang.Columns["GhiChu"].HeaderText = "Ghi chú";

        TinhTienTuDong();
    }

    private void TinhTienTuDong()
    {
        decimal tongTien = _gioHang.Sum(x => x.ThanhTien);
        decimal khachCanTra = tongTien - (tongTien * numGiamGia.Value / 100m);

        txtTongTien.Text = tongTien.ToString("N0");
        txtKhachCanTra.Text = khachCanTra.ToString("N0");

        if (decimal.TryParse(txtTienKhachDua.Text.Replace(",", ""), out decimal khachDua))
            txtTienThoi.Text = Math.Max(0, khachDua - khachCanTra).ToString("N0");
        else
            txtTienThoi.Text = "0";
    }

    private void btnCapNhatGhiChu_Click(object sender, EventArgs e)
    {
        if (dgvGioHang.CurrentRow?.DataBoundItem is ChiTietHoaDonDTO mon)
        {
            mon.GhiChu = txtGhiChuMon.Text.Trim();
            txtGhiChuMon.Clear();
            HienThiGioHang();
        }
    }

    private void btnXoaMon_Click(object sender, EventArgs e)
    {
        if (dgvGioHang.CurrentRow?.DataBoundItem is ChiTietHoaDonDTO mon)
        {
            _gioHang.Remove(mon);
            HienThiGioHang();
        }
    }

    private void btnLuuOrder_Click(object sender, EventArgs e)
    {
        if (_banDangChon == null)
        {
            MessageBox.Show("Vui lòng chọn bàn!", "Thông báo");
            return;
        }

        int maNV = UserSession.MaNV > 0 ? UserSession.MaNV : 1;
        if (_hoaDonBLL.LuuOrder(_banDangChon.MaBan, maNV, _gioHang, out string msg))
        {
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadSoDoBan();
            _hoaDonHienTai = _hoaDonBLL.GetHoaDonChuaThanhToan(_banDangChon.MaBan);
        }
        else
        {
            MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnThanhToan_Click(object sender, EventArgs e)
    {
        if (_banDangChon == null || _hoaDonHienTai == null)
        {
            MessageBox.Show("Vui lòng Lưu Order trước khi thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal tongTien = _gioHang.Sum(x => x.ThanhTien);
        decimal.TryParse(txtTienKhachDua.Text.Replace(",", ""), out decimal tienKhachDua);

        if (_hoaDonBLL.ThanhToan(_hoaDonHienTai.MaHoaDon, _banDangChon.MaBan, tongTien, numGiamGia.Value, tienKhachDua, out decimal tienThoi, out string msg))
        {
            MessageBox.Show($"{msg}\nTiền thừa trả khách: {tienThoi:N0} VNĐ", "Thanh toán thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _gioHang.Clear();
            _hoaDonHienTai = null;
            _banDangChon = null;
            lblBanDangChon.Text = "Chưa chọn bàn";
            txtTienKhachDua.Clear();
            numGiamGia.Value = 0;
            HienThiGioHang();
            LoadSoDoBan();
        }
        else
        {
            MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnChuyenBan_Click(object sender, EventArgs e)
    {
        if (_banDangChon == null || cboBanChuyenGop.SelectedItem is not BanDTO banDich) return;

        if (_hoaDonBLL.ChuyenBan(_banDangChon.MaBan, banDich.MaBan, banDich.TrangThai, out string msg))
        {
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _banDangChon = null;
            _gioHang.Clear();
            lblBanDangChon.Text = "Chưa chọn bàn";
            HienThiGioHang();
            LoadSoDoBan();
        }
        else
        {
            MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGopBan_Click(object sender, EventArgs e)
    {
        if (_banDangChon == null || cboBanChuyenGop.SelectedItem is not BanDTO banDich) return;

        if (_hoaDonBLL.GopBan(_banDangChon.MaBan, banDich.MaBan, out string msg))
        {
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _banDangChon = null;
            _gioHang.Clear();
            lblBanDangChon.Text = "Chưa chọn bàn";
            HienThiGioHang();
            LoadSoDoBan();
        }
        else
        {
            MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void cboDanhMuc_SelectedIndexChanged(object sender, EventArgs e) => LocThucDon();
    private void txtTimMon_TextChanged(object sender, EventArgs e) => LocThucDon();
    private void numGiamGia_ValueChanged(object sender, EventArgs e) => TinhTienTuDong();
    private void txtTienKhachDua_TextChanged(object sender, EventArgs e) => TinhTienTuDong();
}