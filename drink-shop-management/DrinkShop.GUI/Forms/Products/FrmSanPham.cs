using DrinkShop.BLL;
using DrinkShop.DTO;

namespace DrinkShop.GUI.Forms;

/// <summary>
/// Màn hình quản lý sản phẩm đồ uống (Phụ trách: Lê Tuấn Anh)
/// </summary>
public partial class FrmSanPham : Form
{
    private readonly SanPhamBLL _sanPhamBLL = new();
    private readonly DanhMucBLL _danhMucBLL = new();

    public FrmSanPham()
    {
        InitializeComponent();
    }

    private void FrmSanPham_Load(object sender, EventArgs e)
    {
        LoadDanhMuc();
        LoadSanPham();
    }

    private void LoadDanhMuc()
    {
        try
        {
            cboDanhMuc.DataSource = _danhMucBLL.GetAllDanhMuc();
            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember = "MaDanhMuc";
            cboDanhMuc.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được danh sách danh mục. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSanPham(string tuKhoa = "")
    {
        try
        {
            dgvSanPham.DataSource = _sanPhamBLL.TimSanPham(tuKhoa);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được danh sách sản phẩm. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTimKiem_Click(object sender, EventArgs e)
    {
        LoadSanPham(txtTimKiem.Text.Trim());
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        txtTimKiem.Clear();
        XoaThongTin();
        LoadSanPham();
    }

    private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvSanPham.SelectedRows.Count == 0 ||
            dgvSanPham.SelectedRows[0].DataBoundItem is not SanPhamDTO sanPham)
        {
            return;
        }

        txtMaSanPham.Text = sanPham.MaSanPham.ToString();
        txtTenSanPham.Text = sanPham.TenSanPham;
        numDonGia.Value = sanPham.DonGia <= numDonGia.Maximum ? sanPham.DonGia : numDonGia.Maximum;
        chkTrangThai.Checked = sanPham.TrangThai;
        txtHinhAnh.Text = sanPham.HinhAnh ?? string.Empty;
        cboDanhMuc.SelectedValue = sanPham.MaDanhMuc;
        HienThiHinhAnh(txtHinhAnh.Text);
    }

    private void btnChonHinhAnh_Click(object sender, EventArgs e)
    {
        if (ofdHinhAnh.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        txtHinhAnh.Text = ofdHinhAnh.FileName;
        HienThiHinhAnh(txtHinhAnh.Text);
    }

    private void HienThiHinhAnh(string duongDan)
    {
        if (picHinhAnh.Image != null)
        {
            Image anhCu = picHinhAnh.Image;
            picHinhAnh.Image = null;
            anhCu.Dispose();
        }

        if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan))
        {
            return;
        }

        try
        {
            using Image anhGoc = Image.FromFile(duongDan);
            picHinhAnh.Image = new Bitmap(anhGoc);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không đọc được hình ảnh. Chi tiết: " + ex.Message,
                "Lỗi hình ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private bool LayThongTinSanPham(out SanPhamDTO sanPham)
    {
        sanPham = new SanPhamDTO();
        if (!int.TryParse(txtMaSanPham.Text, out int maSanPham))
        {
            maSanPham = 0;
        }

        if (cboDanhMuc.SelectedValue == null || !int.TryParse(cboDanhMuc.SelectedValue.ToString(), out int maDanhMuc))
        {
            MessageBox.Show("Vui lòng chọn danh mục sản phẩm.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        sanPham = new SanPhamDTO
        {
            MaSanPham = maSanPham,
            TenSanPham = txtTenSanPham.Text.Trim(),
            MaDanhMuc = maDanhMuc,
            DonGia = numDonGia.Value,
            HinhAnh = string.IsNullOrWhiteSpace(txtHinhAnh.Text) ? null : txtHinhAnh.Text.Trim(),
            TrangThai = chkTrangThai.Checked
        };
        return true;
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        if (!LayThongTinSanPham(out SanPhamDTO sanPham))
        {
            return;
        }

        try
        {
            if (!_sanPhamBLL.ThemSanPham(sanPham, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaThongTin();
            LoadSanPham(txtTimKiem.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thêm được sản phẩm. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (!LayThongTinSanPham(out SanPhamDTO sanPham))
        {
            return;
        }

        if (sanPham.MaSanPham <= 0)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần sửa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (!_sanPhamBLL.SuaSanPham(sanPham, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaThongTin();
            LoadSanPham(txtTimKiem.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không sửa được sản phẩm. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtMaSanPham.Text, out int maSanPham))
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult xacNhan = MessageBox.Show(
            "Bạn có chắc muốn xóa sản phẩm này? Sản phẩm đã có trong hóa đơn có thể không xóa được.",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        try
        {
            if (!_sanPhamBLL.XoaSanPham(maSanPham, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaThongTin();
            LoadSanPham(txtTimKiem.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể xóa sản phẩm. Sản phẩm có thể đã được ghi nhận trong hóa đơn. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void XoaThongTin()
    {
        txtMaSanPham.Clear();
        txtTenSanPham.Clear();
        numDonGia.Value = 0;
        txtHinhAnh.Clear();
        chkTrangThai.Checked = true;
        cboDanhMuc.SelectedIndex = -1;
        if (picHinhAnh.Image != null)
        {
            Image anhCu = picHinhAnh.Image;
            picHinhAnh.Image = null;
            anhCu.Dispose();
        }

        dgvSanPham.ClearSelection();
        dgvSanPham.CurrentCell = null;
    }
}
