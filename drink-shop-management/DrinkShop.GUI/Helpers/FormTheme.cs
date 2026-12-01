namespace DrinkShop.GUI.Helpers;

public static class FormTheme
{
    public static readonly Color SurfaceColor = Color.FromArgb(245, 247, 248);
    public static readonly Color CardColor = Color.White;
    public static readonly Color SidebarColor = Color.FromArgb(30, 39, 44);
    public static readonly Color HeadingColor = Color.FromArgb(44, 62, 80);
    public static readonly Color TextColor = Color.FromArgb(70, 83, 92);
    public static readonly Color AccentColor = Color.FromArgb(26, 188, 156);
    public static readonly Color AccentLightColor = Color.FromArgb(204, 239, 232);
    public static readonly Color InputColor = Color.FromArgb(248, 249, 250);
    public static readonly Color PosSurfaceColor = Color.FromArgb(244, 246, 249);

    public static void Apply(Form form)
    {
        form.BackColor = form.Name.Equals("FrmBanHang", StringComparison.OrdinalIgnoreCase)
            ? PosSurfaceColor
            : SurfaceColor;
        form.Font = new Font("Segoe UI", 9.5F);

        foreach (Control control in form.Controls)
        {
            ApplyToControl(control);
        }
    }

    private static void ApplyToControl(Control control)
    {
        switch (control)
        {
            case Button button:
                StyleButton(button);
                break;
            case Label label:
                StyleLabel(label);
                break;
            case TextBox textBox:
                textBox.BackColor = textBox.ReadOnly
                    ? Color.FromArgb(238, 242, 244)
                    : InputColor;
                textBox.ForeColor = HeadingColor;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                break;
            case ComboBox comboBox:
                comboBox.BackColor = InputColor;
                comboBox.ForeColor = HeadingColor;
                comboBox.FlatStyle = FlatStyle.Flat;
                break;
            case NumericUpDown numericUpDown:
                numericUpDown.BackColor = InputColor;
                numericUpDown.ForeColor = HeadingColor;
                numericUpDown.BorderStyle = BorderStyle.FixedSingle;
                break;
            case DataGridView grid:
                StyleGrid(grid);
                break;
            case Panel panel when panel != control.Parent:
                panel.BackColor = CardColor;
                break;
        }

        foreach (Control child in control.Controls)
        {
            ApplyToControl(child);
        }
    }

    private static void StyleButton(Button button)
    {
        button.Cursor = Cursors.Hand;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.UseVisualStyleBackColor = false;
        button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        button.ForeColor = Color.White;
        button.BackColor = AccentColor;

        string key = $"{button.Name} {button.Text}".ToLowerInvariant();
        if (button.Name.Equals("btnLuuOrder", StringComparison.OrdinalIgnoreCase))
        {
            button.BackColor = Color.FromArgb(230, 126, 34);
        }
        else if (button.Name.Equals("btnThanhToan", StringComparison.OrdinalIgnoreCase))
        {
            button.BackColor = Color.FromArgb(39, 174, 96);
        }
        else if (button.Name.Equals("btnChuyenBan", StringComparison.OrdinalIgnoreCase))
        {
            button.BackColor = Color.FromArgb(41, 128, 185);
        }
        else if (button.Name.Equals("btnGopBan", StringComparison.OrdinalIgnoreCase))
        {
            button.BackColor = Color.FromArgb(142, 68, 173);
        }
        else if (key.Contains("xóa") || key.Contains("xoa"))
        {
            button.BackColor = Color.FromArgb(192, 57, 43);
        }
        else if (key.Contains("sửa") || key.Contains("sua"))
        {
            button.BackColor = Color.FromArgb(52, 152, 219);
        }
        else if (key.Contains("khóa") || key.Contains("khoa"))
        {
            button.BackColor = Color.FromArgb(230, 126, 34);
        }
        else if (key.Contains("hủy") || key.Contains("huy") || key.Contains("làm mới") || key.Contains("lam moi"))
        {
            button.BackColor = Color.FromArgb(92, 107, 115);
        }
    }

    private static void StyleLabel(Label label)
    {
        if (label.Name.Equals("lblSoDoBan", StringComparison.OrdinalIgnoreCase)
            || label.Name.Equals("lblThucDon", StringComparison.OrdinalIgnoreCase)
            || label.Name.Equals("lblBanDangChon", StringComparison.OrdinalIgnoreCase))
        {
            label.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label.ForeColor = Color.White;
        }
        else if (label.Name.Equals("lblTitle", StringComparison.OrdinalIgnoreCase))
        {
            label.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            label.ForeColor = HeadingColor;
        }
        else
        {
            label.ForeColor = TextColor;
        }
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = CardColor;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(224, 228, 231);
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = HeadingColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = HeadingColor;
        grid.DefaultCellStyle.SelectionBackColor = AccentLightColor;
        grid.DefaultCellStyle.SelectionForeColor = HeadingColor;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
    }
}
