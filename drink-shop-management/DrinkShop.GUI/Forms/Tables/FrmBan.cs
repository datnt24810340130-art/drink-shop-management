using System;
using System.Windows.Forms;
using DrinkShop.BLL.Tables;
using DrinkShop.DTO.Tables;
using DrinkShop.GUI.Helpers;

namespace DrinkShop.GUI.Forms.Tables;

/// <summary>
/// Màn hình quản lý danh sách & sơ đồ bàn (Phụ trách: Nguyễn Trọng Hiếu)
/// </summary>
public partial class FrmBan : Form
{
    private readonly BanBLL _banBLL = new();

    public FrmBan()
    {
        InitializeComponent();
        FormTheme.Apply(this);
    }

    private void FrmBan_Load(object sender, EventArgs e)
    {
        LoadDanhSachBan();
        ResetForm();
    }

    private void LoadDanhSachBan()
    {
        dgvBan.DataSource = null;
        dgvBan.DataSource = _banBLL.GetAllBan();

        if (dgvBan.Columns["MaBan"] != null) dgvBan.Columns["MaBan"].HeaderText = "Mã Bàn";
        if (dgvBan.Columns["TenBan"] != null) dgvBan.Columns["TenBan"].HeaderText = "Tên Bàn";
        if (dgvBan.Columns["TrangThai"] != null) dgvBan.Columns["TrangThai"].HeaderText = "Trạng Thái";
    }

    private void ResetForm()
    {
        txtMaBan.Clear();
        txtTenBan.Clear();
        if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;
        txtTenBan.Focus();
    }

    private void dgvBan_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvBan.CurrentRow != null)
        {
            txtMaBan.Text = dgvBan.CurrentRow.Cells["MaBan"].Value?.ToString();
            txtTenBan.Text = dgvBan.CurrentRow.Cells["TenBan"].Value?.ToString();
            cboTrangThai.Text = dgvBan.CurrentRow.Cells["TrangThai"].Value?.ToString();
        }
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        var ban = new BanDTO
        {
            TenBan = txtTenBan.Text,
            TrangThai = cboTrangThai.Text
        };

        if (_banBLL.ThemBan(ban, out string msg))
        {
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachBan();
            ResetForm();
        }
        else
        {
            MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtMaBan.Text, out int maBan))
        {
            MessageBox.Show("Vui lòng chọn bàn cần sửa ở bảng bên trái!", "Thông báo");
            return;
        }

        var ban = new BanDTO
        {
            MaBan = maBan,
            TenBan = txtTenBan.Text,
            TrangThai = cboTrangThai.Text
        };

        if (_banBLL.SuaBan(ban, out string msg))
        {
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachBan();
            ResetForm();
        }
        else
        {
            MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtMaBan.Text, out int maBan))
        {
            MessageBox.Show("Vui lòng chọn bàn cần xóa!", "Thông báo");
            return;
        }

        if (MessageBox.Show($"Bạn có chắc muốn xóa {txtTenBan.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            if (_banBLL.XoaBan(maBan, cboTrangThai.Text, out string msg))
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachBan();
                ResetForm();
            }
            else
            {
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e) => ResetForm();
}