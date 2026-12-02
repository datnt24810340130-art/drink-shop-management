using DrinkShop.BLL;
using DrinkShop.DTO;

namespace DrinkShop.GUI.Forms;

/// <summary>
/// Màn hình quản lý danh mục đồ uống (Phụ trách: Lê Tuấn Anh)
/// </summary>
public partial class FrmDanhMuc : Form
{
    private readonly DanhMucBLL _danhMucBLL = new();

    public FrmDanhMuc()
    {
        InitializeComponent();
    }

    private void FrmDanhMuc_Load(object sender, EventArgs e)
    {
        LoadDanhMuc();
    }

    private void LoadDanhMuc(string tuKhoa = "")
    {
        try
        {
            dgvDanhMuc.DataSource = _danhMucBLL.TimDanhMuc(tuKhoa);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được danh sách danh mục. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTimKiem_Click(object sender, EventArgs e)
    {
        LoadDanhMuc(txtTimKiem.Text.Trim());
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        txtTimKiem.Clear();
        XoaThongTin();
        LoadDanhMuc();
    }

    private void dgvDanhMuc_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvDanhMuc.CurrentRow?.DataBoundItem is DanhMucDTO danhMuc)
        {
            txtMaDanhMuc.Text = danhMuc.MaDanhMuc.ToString();
            txtTenDanhMuc.Text = danhMuc.TenDanhMuc;
            chkTrangThai.Checked = danhMuc.TrangThai;
        }
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        DanhMucDTO danhMuc = new()
        {
            TenDanhMuc = txtTenDanhMuc.Text.Trim(),
            TrangThai = chkTrangThai.Checked
        };

        try
        {
            if (!_danhMucBLL.ThemDanhMuc(danhMuc, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaThongTin();
            LoadDanhMuc(txtTimKiem.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thêm được danh mục. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtMaDanhMuc.Text, out int maDanhMuc))
        {
            MessageBox.Show("Vui lòng chọn danh mục cần sửa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DanhMucDTO danhMuc = new()
        {
            MaDanhMuc = maDanhMuc,
            TenDanhMuc = txtTenDanhMuc.Text.Trim(),
            TrangThai = chkTrangThai.Checked
        };

        try
        {
            if (!_danhMucBLL.SuaDanhMuc(danhMuc, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaThongTin();
            LoadDanhMuc(txtTimKiem.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không sửa được danh mục. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtMaDanhMuc.Text, out int maDanhMuc))
        {
            MessageBox.Show("Vui lòng chọn danh mục cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult xacNhan = MessageBox.Show(
            "Bạn có chắc muốn xóa danh mục này? Danh mục đang được sản phẩm sử dụng sẽ không thể xóa.",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        try
        {
            if (!_danhMucBLL.XoaDanhMuc(maDanhMuc, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaThongTin();
            LoadDanhMuc(txtTimKiem.Text.Trim());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể xóa danh mục. Danh mục có thể đang được sản phẩm sử dụng. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void XoaThongTin()
    {
        txtMaDanhMuc.Clear();
        txtTenDanhMuc.Clear();
        chkTrangThai.Checked = true;
        dgvDanhMuc.ClearSelection();
    }
}
