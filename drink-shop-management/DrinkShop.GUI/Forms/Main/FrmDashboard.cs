using DrinkShop.BLL;
using DrinkShop.BLL.Tables;
using DrinkShop.BLL.Transactions;
using DrinkShop.DTO;
using DrinkShop.DTO.Tables;
using DrinkShop.DTO.Transactions;
using Microsoft.Data.SqlClient;

namespace DrinkShop.GUI.Forms;

public partial class FrmDashboard : Form
{
    private readonly Action? _openBanHangAction;
    private readonly BanBLL _banBLL = new();
    private readonly HoaDonBLL _hoaDonBLL = new();
    private readonly SanPhamBLL _sanPhamBLL = new();
    private readonly ThongKeBLL _thongKeBLL = new();

    public FrmDashboard()
    {
        InitializeComponent();
        ConfigureHoaDonGrid();
        Resize += FrmDashboard_Resize;
    }

    public FrmDashboard(Action? openBanHangAction) : this()
    {
        _openBanHangAction = openBanHangAction;
    }

    private void FrmDashboard_Load(object? sender, EventArgs e)
    {
        LayoutDashboard();
        LoadDashboardData();
    }

    private void FrmDashboard_Resize(object? sender, EventArgs e)
    {
        LayoutDashboard();
    }

    private void LayoutDashboard()
    {
        int w = ClientSize.Width;
        int h = ClientSize.Height;
        if (w < 400 || h < 300)
        {
            return;
        }

        const int margin = 20;
        const int gap = 16;
        int usableW = w - margin * 2;

        // Top row: Title + 2 action buttons right-aligned
        lblTieuDe.Location = new Point(margin, 18);
        btnLamMoi.Size = new Size(96, 34);
        btnBanHangNhanh.Size = new Size(96, 34);
        btnLamMoi.Location = new Point(w - margin - btnLamMoi.Width, 16);
        btnBanHangNhanh.Location = new Point(btnLamMoi.Left - 10 - btnBanHangNhanh.Width, 16);

        // 4 KPI cards evenly spaced across usable width
        int cardY = 66;
        int cardH = 96;
        int cardW = Math.Max(140, (usableW - gap * 3) / 4);
        Panel[] cards = { pnlDoanhThu, pnlHoaDon, panel2, panel3 };
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].Location = new Point(margin + i * (cardW + gap), cardY);
            cards[i].Size = new Size(i == cards.Length - 1 ? usableW - i * (cardW + gap) : cardW, cardH);
        }

        lblDoanhThu.Location = new Point(16, 42);
        label2.Location = new Point(16, 42);
        lblBanCoKhach.Location = new Point(16, 42);
        lblSoSanPham.Location = new Point(16, 42);

        // Bottom 2 panels: Left (Tables 48%) & Right (Recent Invoices 52%)
        int botY = cardY + cardH + 18;
        int botH = Math.Max(220, h - botY - margin);
        int leftW = (int)((usableW - gap) * 0.48);
        int rightW = usableW - gap - leftW;

        pnlSoDoBan.Location = new Point(margin, botY);
        pnlSoDoBan.Size = new Size(leftW, botH);

        // Keep 3-color legend aligned neatly on top-right of pnlSoDoBan
        int legX = leftW - 14;
        label10.Location = new Point(legX - label10.Width, 15);
        panel4.Location = new Point(label10.Left - 18, 19);
        label9.Location = new Point(panel4.Left - 12 - label9.Width, 15);
        panel5.Location = new Point(label9.Left - 18, 19);
        label4.Location = new Point(panel5.Left - 12 - label4.Width, 15);
        panel1.Location = new Point(label4.Left - 18, 19);

        lblThongKeBan.Location = new Point(16, botH - 30);
        flpBan.Location = new Point(16, 48);
        flpBan.Size = new Size(Math.Max(120, leftW - 32), Math.Max(100, botH - 88));

        pnlHoaDonGanDay.Location = new Point(margin + leftW + gap, botY);
        pnlHoaDonGanDay.Size = new Size(rightW, botH);
        label11.Location = new Point(16, 14);
        dgvHoaDonGanDay.Location = new Point(16, 48);
        dgvHoaDonGanDay.Size = new Size(Math.Max(120, rightW - 32), Math.Max(100, botH - 66));
    }

    private void ConfigureHoaDonGrid()
    {
        dgvHoaDonGanDay.AutoGenerateColumns = false;
        dgvHoaDonGanDay.Columns.Clear();

        dgvHoaDonGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMaHoaDon",
            HeaderText = "Mã HĐ",
            DataPropertyName = nameof(HoaDonDTO.MaHoaDon),
            FillWeight = 14
        });
        dgvHoaDonGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTenBan",
            HeaderText = "Bàn",
            DataPropertyName = nameof(HoaDonDTO.TenBan),
            FillWeight = 18
        });
        dgvHoaDonGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colNgayTao",
            HeaderText = "Giờ tạo",
            DataPropertyName = nameof(HoaDonDTO.NgayTao),
            FillWeight = 22,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM HH:mm" }
        });
        dgvHoaDonGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTongTien",
            HeaderText = "Tổng tiền",
            DataPropertyName = nameof(HoaDonDTO.TongTien),
            FillWeight = 22,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "#,##0 đ",
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });
        dgvHoaDonGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTrangThai",
            HeaderText = "Trạng thái",
            DataPropertyName = nameof(HoaDonDTO.TrangThai),
            FillWeight = 24
        });

        dgvHoaDonGanDay.CellFormatting += DgvHoaDonGanDay_CellFormatting;
    }

    private void LoadDashboardData()
    {
        try
        {
            DateTime today = DateTime.Today;

            // 1. Doanh thu & số hóa đơn hôm nay
            ThongKeDTO tongQuanHomNay = _thongKeBLL.GetTongQuan(today, today);
            List<HoaDonDTO> hoaDonHomNay = _hoaDonBLL.GetDanhSachHoaDon(today, today);

            lblDoanhThu.Text = $"{tongQuanHomNay.DoanhThu:N0} đ";
            label2.Text = hoaDonHomNay.Count.ToString();

            // 2. Sản phẩm đang bán
            List<SanPhamDTO> danhSachSanPham = _sanPhamBLL.GetAllSanPham();
            int soSanPhamDangBan = danhSachSanPham.Count(sp => sp.TrangThai);
            lblSoSanPham.Text = soSanPhamDangBan.ToString();

            // 3. Sơ đồ bàn hiện tại (đồng bộ 3 màu của FrmBanHang)
            List<BanDTO> danhSachBan = _banBLL.GetAllBan();
            RenderDanhSachBan(danhSachBan);

            // 4. Hóa đơn gần đây (10 đơn mới nhất trong 30 ngày gần đây)
            List<HoaDonDTO> hoaDonGanDay = _hoaDonBLL
                .GetDanhSachHoaDon(today.AddDays(-30), today)
                .Take(10)
                .ToList();
            dgvHoaDonGanDay.DataSource = null;
            dgvHoaDonGanDay.DataSource = hoaDonGanDay;
        }
        catch (SqlException)
        {
            MessageBox.Show(
                "Không thể tải dữ liệu Dashboard từ SQL Server. Vui lòng kiểm tra kết nối cơ sở dữ liệu.",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Lỗi khi tải dữ liệu Dashboard: {ex.Message}",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void RenderDanhSachBan(List<BanDTO> danhSachBan)
    {
        flpBan.SuspendLayout();
        flpBan.Controls.Clear();

        int soTrong = 0;
        int soCoKhach = 0;
        int soDaDat = 0;

        foreach (BanDTO ban in danhSachBan)
        {
            Button btnBan = new()
            {
                Width = 86,
                Height = 88,
                Margin = new Padding(5),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = $"{ban.TenBan}\n({ban.TrangThai})",
                Tag = ban
            };
            btnBan.FlatAppearance.BorderSize = 1;
            btnBan.FlatAppearance.BorderColor = Color.FromArgb(204, 204, 204);

            if (ban.TrangThai == "Có khách")
            {
                soCoKhach++;
                btnBan.BackColor = Color.FromArgb(250, 219, 216);
                btnBan.ForeColor = Color.FromArgb(120, 40, 31);
            }
            else if (ban.TrangThai == "Đã đặt")
            {
                soDaDat++;
                btnBan.BackColor = Color.FromArgb(252, 243, 207);
                btnBan.ForeColor = Color.FromArgb(125, 102, 8);
            }
            else
            {
                soTrong++;
                btnBan.BackColor = Color.FromArgb(212, 239, 223);
                btnBan.ForeColor = Color.FromArgb(20, 90, 50);
            }

            btnBan.Click += (_, _) => _openBanHangAction?.Invoke();
            flpBan.Controls.Add(btnBan);
        }

        flpBan.ResumeLayout();

        lblBanCoKhach.Text = $"{soCoKhach} / {danhSachBan.Count}";
        lblThongKeBan.Text = $"Tổng: {danhSachBan.Count} bàn — {soTrong} Trống, {soCoKhach} Có khách, {soDaDat} Đã đặt";
    }

    private void DgvHoaDonGanDay_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvHoaDonGanDay.Columns[e.ColumnIndex].Name == "colTrangThai"
            && e.Value is string trangThai
            && e.CellStyle is not null)
        {
            e.CellStyle.ForeColor = trangThai == "Đã thanh toán"
                ? Color.FromArgb(20, 90, 50)
                : Color.FromArgb(120, 40, 31);
        }
    }

    private void BtnBanHangNhanh_Click(object? sender, EventArgs e)
    {
        _openBanHangAction?.Invoke();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        LoadDashboardData();
    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private void label9_Click(object sender, EventArgs e)
    {

    }

    private void label10_Click(object sender, EventArgs e)
    {

    }

    private void pnlHoaDon_Paint(object sender, PaintEventArgs e)
    {

    }
}
