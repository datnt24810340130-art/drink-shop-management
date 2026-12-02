using DrinkShop.BLL;
using DrinkShop.DTO;

namespace DrinkShop.GUI.Forms;

/// <summary>
/// Màn hình báo cáo thống kê doanh thu & KPI (Phụ trách: Lê Tuấn Anh)
/// </summary>
public partial class FrmThongKe : Form
{
    private readonly ThongKeBLL _thongKeBLL = new();
    private List<ThongKeDTO> _doanhThuTheoNgay = new();

    public FrmThongKe()
    {
        InitializeComponent();
    }

    private void FrmThongKe_Load(object sender, EventArgs e)
    {
        dtpDenNgay.Value = DateTime.Today;
        dtpTuNgay.Value = DateTime.Today.AddDays(-29);
        TaiDuLieuThongKe();
    }

    private void btnThongKe_Click(object sender, EventArgs e)
    {
        TaiDuLieuThongKe();
    }

    private void TaiDuLieuThongKe()
    {
        DateTime tuNgay = dtpTuNgay.Value.Date;
        DateTime denNgay = dtpDenNgay.Value.Date;

        if (tuNgay > denNgay)
        {
            MessageBox.Show("Ngày bắt đầu không được sau ngày kết thúc.", "Khoảng ngày không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            ThongKeDTO tongQuan = _thongKeBLL.GetTongQuan(tuNgay, denNgay);
            _doanhThuTheoNgay = _thongKeBLL.GetDoanhThuTheoNgay(tuNgay, denNgay);
            List<ThongKeDTO> topSanPham = _thongKeBLL.GetTopSanPhamBanChay(tuNgay, denNgay);

            lblTongDoanhThu.Text = tongQuan.DoanhThu.ToString("N0") + " đ";
            lblSoHoaDon.Text = tongQuan.TongSoHoaDon.ToString("N0");
            lblGiaTriTrungBinhHoaDon.Text = tongQuan.GiaTriTrungBinhHoaDon.ToString("N0") + " đ";
            dgvTopSanPham.DataSource = topSanPham;
            pnlBieuDo.Invalidate();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được dữ liệu thống kê. Chi tiết: " + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void pnlBieuDo_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Color.White);

        if (_doanhThuTheoNgay.Count == 0)
        {
            TextRenderer.DrawText(g, "Không có dữ liệu doanh thu trong khoảng ngày này.",
                Font, pnlBieuDo.ClientRectangle, Color.FromArgb(100, 112, 121),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int le = 55;
        int tren = 20;
        int phai = 20;
        int duoi = 40;
        int chieuRong = pnlBieuDo.ClientSize.Width - le - phai;
        int chieuCao = pnlBieuDo.ClientSize.Height - tren - duoi;
        if (chieuRong <= 0 || chieuCao <= 0)
        {
            return;
        }

        decimal doanhThuLonNhat = 0;
        foreach (ThongKeDTO item in _doanhThuTheoNgay)
        {
            if (item.DoanhThu > doanhThuLonNhat)
            {
                doanhThuLonNhat = item.DoanhThu;
            }
        }

        if (doanhThuLonNhat <= 0)
        {
            doanhThuLonNhat = 1;
        }

        using Pen truc = new(Color.FromArgb(190, 198, 205));
        using Pen luoi = new(Color.FromArgb(230, 234, 237));
        using Brush cot = new SolidBrush(Color.FromArgb(52, 152, 219));
        using Brush chu = new SolidBrush(Color.FromArgb(90, 100, 110));
        using Font fontNho = new(Font.FontFamily, 8.5F);

        g.DrawLine(truc, le, tren, le, tren + chieuCao);
        g.DrawLine(truc, le, tren + chieuCao, le + chieuRong, tren + chieuCao);
        for (int i = 1; i <= 3; i++)
        {
            int y = tren + chieuCao - (chieuCao * i / 4);
            g.DrawLine(luoi, le, y, le + chieuRong, y);
        }

        float buocCot = (float)chieuRong / _doanhThuTheoNgay.Count;
        float rongCot = Math.Max(2, buocCot * 0.6F);
        int buocNhan = Math.Max(1, (int)Math.Ceiling(_doanhThuTheoNgay.Count / 8.0));

        for (int i = 0; i < _doanhThuTheoNgay.Count; i++)
        {
            ThongKeDTO item = _doanhThuTheoNgay[i];
            float caoCot = (float)(item.DoanhThu / doanhThuLonNhat) * chieuCao;
            float x = le + i * buocCot + (buocCot - rongCot) / 2;
            float y = tren + chieuCao - caoCot;
            g.FillRectangle(cot, x, y, rongCot, caoCot);

            if (i % buocNhan == 0 || i == _doanhThuTheoNgay.Count - 1)
            {
                string nhanNgay = item.Ngay.ToString("dd/MM");
                SizeF kichThuoc = g.MeasureString(nhanNgay, fontNho);
                g.DrawString(nhanNgay, fontNho, chu,
                    x + rongCot / 2 - kichThuoc.Width / 2, tren + chieuCao + 7);
            }
        }

        string nhanDoanhThu = doanhThuLonNhat.ToString("N0") + " đ";
        g.DrawString(nhanDoanhThu, fontNho, chu, 2, tren - 4);
    }
}
