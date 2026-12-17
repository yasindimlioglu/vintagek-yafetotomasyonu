using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace VintageMagazaOtomasyonu.Theme
{
    public enum VintageButtonKind
    {
        PrimaryOlive,     // Adaçayı / Soft Zeytin (#4F6354) - Ekle / Güncelle / Listele / Pozitif
        DangerBurgundy,   // Modern Vintage Terracotta (#9A4C38) - Sil / Arşiv / Ana Vurgu
        MenuEspresso,     // Sidebar Antrasit-Kahve (#1F1C19)
        SecondaryBrass    // Nötr Krem-Beyaz Buton (#FFFFFF, ince #E2DCD0 kenarlık)
    }

    /// <summary>
    /// Modern Vintage / Editorial tasarım sistemi:
    /// Ferah sıcak krem zemin (#F7F4EE), saf beyaz kartlar (#FFFFFF),
    /// antrasit-kahve sidebar (#1F1C19), terracotta (#9A4C38) ve adaçayı (#4F6354) vurgular.
    /// </summary>
    public static class VintageTheme
    {
        // Modern Vintage / Editorial Renk Paleti
        public static readonly Color BgCanvas = ColorTranslator.FromHtml("#F7F4EE");        // Ana zemin (ferah sıcak krem)
        public static readonly Color BgStone = BgCanvas;                                    // Uyumlu alias
        public static readonly Color SidebarBg = ColorTranslator.FromHtml("#1F1C19");       // Sol menü (yumuşak mat antrasit-kahve)
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#2E2924");    // Sidebar hover
        public static readonly Color CardBg = ColorTranslator.FromHtml("#FFFFFF");          // Kartlar ve tablo zemini
        public static readonly Color BgCream = CardBg;                                      // Uyumlu alias
        public static readonly Color GridAltRow = ColorTranslator.FromHtml("#FAF8F4");      // Hafif alternatif satır
        public static readonly Color BgCreamAlt = GridAltRow;                               // Uyumlu alias
        public static readonly Color GridHeaderBg = ColorTranslator.FromHtml("#F0EBE1");    // Sade başlık zemini
        public static readonly Color GridSelectionBg = ColorTranslator.FromHtml("#EFE6D8"); // Mavi seçim yerine sıcak bej
        public static readonly Color BorderSubtle = ColorTranslator.FromHtml("#E2DCD0");    // İnce 1px taş grisi kenarlık
        public static readonly Color AntiqueBrass = BorderSubtle;                           // Uyumlu alias
        public static readonly Color Terracotta = ColorTranslator.FromHtml("#9A4C38");      // Ana vurgu (Modern Vintage Terracotta)
        public static readonly Color Burgundy = Terracotta;                                 // Uyumlu alias
        public static readonly Color Sage = ColorTranslator.FromHtml("#4F6354");            // İkincil vurgu (Adaçayı / Soft Zeytin)
        public static readonly Color OliveGreen = Sage;                                     // Uyumlu alias
        public static readonly Color Espresso = ColorTranslator.FromHtml("#1E1B18");        // Koyu füme başlıklar
        public static readonly Color TextDark = ColorTranslator.FromHtml("#1E1B18");        // Ana koyu metin
        public static readonly Color TextMuted = ColorTranslator.FromHtml("#6E655E");       // Alt açıklamalar (yumuşak gri-kahve)
        public static readonly Color TextLight = ColorTranslator.FromHtml("#FAF8F5");       // Koyu zemin üstü açık metin

        // Tipografi
        public static readonly Font LogoFont = new Font("Georgia", 13.5f, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Georgia", 15.5f, FontStyle.Bold);
        public static readonly Font SubTitleFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font SectionFont = new Font("Segoe UI Semibold", 10.5f, FontStyle.Regular);
        public static readonly Font KpiValueFont = new Font("Georgia", 20f, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font BodyBoldFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Regular);
        public static readonly Font GridHeaderFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Regular);

        public static void EnableDoubleBuffer(Control ctrl)
        {
            if (ctrl == null) return;
            try
            {
                typeof(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.NonPublic | BindingFlags.Instance)
                    ?.SetValue(ctrl, true, null);
            }
            catch
            {
                // Yoksay
            }
        }

        public static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            if (radius <= 0 || bounds.Width <= d || bounds.Height <= d)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// GDI+ GraphicsPath ile 10px yuvarlatılmış köşeli, 1px #E2DCD0 kenarlıklı modern beyaz kart.
        /// </summary>
        public static void ApplyRoundedCard(Control card, int radius = 10, Color? leftStripeColor = null)
        {
            if (card == null) return;
            EnableDoubleBuffer(card);
            card.BackColor = BgCanvas;

            card.Paint += (s, e) =>
            {
                var c = s as Control;
                if (c == null || c.Width <= 4 || c.Height <= 4) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, c.Width - 1, c.Height - 1);

                using (var path = CreateRoundedRectPath(rect, radius))
                using (var fillBrush = new SolidBrush(CardBg))
                using (var borderPen = new Pen(BorderSubtle, 1f))
                {
                    e.Graphics.FillPath(fillBrush, path);

                    if (leftStripeColor.HasValue)
                    {
                        var oldClip = e.Graphics.Clip;
                        e.Graphics.SetClip(path);
                        using (var stripeBrush = new SolidBrush(leftStripeColor.Value))
                        {
                            e.Graphics.FillRectangle(stripeBrush, 0, 0, 5, c.Height);
                        }
                        e.Graphics.Clip = oldClip;
                    }

                    e.Graphics.DrawPath(borderPen, path);
                }
            };
        }

        /// <summary>
        /// Alt formlar için tek başına açıldığında görünen, gömülü modda gizlenen sade üst şerit.
        /// </summary>
        public static Panel CreateHeader(Form form, string title, string subtitle)
        {
            EnableDoubleBuffer(form);
            var headerPanel = new Panel
            {
                Tag = "FormHeader",
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = CardBg,
                Padding = new Padding(20, 10, 20, 10)
            };

            var bottomBorder = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = BorderSubtle
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = TitleFont,
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(20, 10)
            };

            var lblSub = new Label
            {
                Text = subtitle,
                Font = SubTitleFont,
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(22, 39)
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSub);
            headerPanel.Controls.Add(bottomBorder);

            form.BackColor = BgCanvas;
            form.ForeColor = TextDark;
            form.Font = BodyFont;
            form.StartPosition = FormStartPosition.CenterScreen;

            return headerPanel;
        }

        /// <summary>
        /// Alt formu Form1 içindeki pnlContent'e gömerken iç başlığı gizler ve yerleşimi yukarı taşır.
        /// </summary>
        public static void PrepareForEmbeddedHost(Form child, int hostWidth, int hostHeight)
        {
            if (child == null) return;
            EnableDoubleBuffer(child);

            Panel headerToHide = null;
            foreach (Control c in child.Controls)
            {
                if (Equals(c.Tag, "FormHeader"))
                {
                    headerToHide = c as Panel;
                    break;
                }
            }

            int shiftUp = 66;
            if (headerToHide != null)
            {
                shiftUp = Math.Max(0, headerToHide.Height - 16);
                headerToHide.Visible = false;
            }

            child.SuspendLayout();
            child.BackColor = BgCanvas;
            child.AutoScroll = true;

            foreach (Control c in child.Controls)
            {
                if (c == headerToHide) continue;

                c.Top = Math.Max(14, c.Top - shiftUp);

                if (c is DataGridView || c is TabControl)
                {
                    c.Height += shiftUp;
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                }
                else if (c is GroupBox)
                {
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                }
            }

            if (hostWidth > 200 && hostHeight > 200)
            {
                child.Size = new Size(hostWidth, hostHeight);
            }

            child.ResumeLayout(true);
        }

        public static void StyleButton(Button btn, VintageButtonKind kind)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
            btn.AutoEllipsis = true;
            btn.FlatAppearance.BorderSize = 0;

            switch (kind)
            {
                case VintageButtonKind.PrimaryOlive:
                    btn.BackColor = Sage;
                    btn.ForeColor = TextLight;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 118, 101);
                    ApplyRoundedRegion(btn, 8);
                    break;
                case VintageButtonKind.DangerBurgundy:
                    btn.BackColor = Terracotta;
                    btn.ForeColor = TextLight;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(176, 94, 72);
                    ApplyRoundedRegion(btn, 8);
                    break;
                case VintageButtonKind.MenuEspresso:
                    btn.BackColor = SidebarBg;
                    btn.ForeColor = ColorTranslator.FromHtml("#DDD5C7");
                    btn.FlatAppearance.MouseOverBackColor = SidebarHover;
                    break;
                case VintageButtonKind.SecondaryBrass:
                    btn.BackColor = CardBg;
                    btn.ForeColor = TextDark;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = BorderSubtle;
                    btn.FlatAppearance.MouseOverBackColor = GridHeaderBg;
                    ApplyRoundedRegion(btn, 8);
                    break;
            }
        }

        private static void ApplyRoundedRegion(Button btn, int radius)
        {
            EventHandler updateRegion = (s, e) =>
            {
                if (btn.Width <= radius * 2 || btn.Height <= radius * 2) return;
                using (var path = CreateRoundedRectPath(new Rectangle(0, 0, btn.Width, btn.Height), radius))
                {
                    btn.Region = new Region(path);
                }
            };
            btn.Resize += updateRegion;
            updateRegion(btn, EventArgs.Empty);
        }

        public static void StyleGrid(DataGridView grid, bool fillColumns = false)
        {
            EnableDoubleBuffer(grid);
            grid.BackgroundColor = CardBg;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.GridColor = BorderSubtle;
            grid.EnableHeadersVisualStyles = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = fillColumns
                ? DataGridViewAutoSizeColumnsMode.Fill
                : DataGridViewAutoSizeColumnsMode.DisplayedCells;

            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextDark;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextDark;
            grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = CardBg;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = GridSelectionBg;
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
            grid.DefaultCellStyle.Padding = new Padding(8, 3, 8, 3);

            grid.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = GridSelectionBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextDark;

            grid.RowTemplate.Height = 34;
        }

        public static void StyleGroupBox(GroupBox grp)
        {
            EnableDoubleBuffer(grp);
            grp.BackColor = CardBg;
            grp.ForeColor = TextDark;
            grp.Font = SectionFont;
        }

        public static void StyleInputControls(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                var lbl = ctrl as Label;
                if (lbl != null)
                {
                    lbl.Font = BodyBoldFont;
                    lbl.ForeColor = TextDark;
                    lbl.AutoEllipsis = true;
                }
                else if (ctrl is TextBox || ctrl is ComboBox || ctrl is DateTimePicker || ctrl is NumericUpDown)
                {
                    ctrl.Font = BodyFont;
                    ctrl.ForeColor = TextDark;
                    if (!(ctrl is DateTimePicker))
                    {
                        ctrl.BackColor = ColorTranslator.FromHtml("#FCFBF8");
                    }
                }
                else if (ctrl is CheckBox)
                {
                    ctrl.Font = BodyBoldFont;
                    ctrl.ForeColor = TextDark;
                }

                if (ctrl.HasChildren)
                {
                    StyleInputControls(ctrl);
                }
            }
        }

        /// <summary>
        /// Gömülü tek-pencere modunda Trigger loglarına geçişi Form1 üzerinden yapar;
        /// bağımsız açılışta modal diyalog kullanır.
        /// </summary>
        public static void OpenLogsForTable(Form caller, string tableName)
        {
            var main = Application.OpenForms["Form1"] as Form1;
            if (main != null && caller != null && !caller.TopLevel)
            {
                main.NavigateToLogs(tableName);
                return;
            }

            using (var frm = new Forms.FrmIslemLoglari(tableName))
            {
                frm.ShowDialog(caller);
            }
        }

        public static void ShowInfo(string message, string title = "Bilgi")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowError(string message, string title = "İşlem Hatası")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool ConfirmAction(string message, string title = "Onay")
        {
            return MessageBox.Show(
                message,
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
        }
    }
}
