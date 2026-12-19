using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace VintageMagazaOtomasyonu.Theme
{
    public enum VintageButtonKind
    {
        PrimaryOlive,     // Koyu Ahşap / Deri Kahvesi (#3D2C22) - Ekle / Güncelle / Listele
        DangerBurgundy,   // Kiremit-Bordo (#6E2C23) - Sil / Arşive Çek / Aktif Menü
        MenuEspresso,     // Sidebar Koyu Ahşap/Deri (#3D2C22)
        SecondaryBrass    // Eskitme Parşömen Kağıdı Buton (#EFE6D8)
    }

    /// <summary>
    /// Scrapbook / Kolaj Vintage Tasarım Sistemi:
    /// Yırtık parşömen kağıdı (#EFE6D8), koyu deri/denim sidebar (#1F1C19 / #29201A),
    /// koyu ahşap butonlar (#3D2C22), kiremit-bordo vurgular (#6E2C23 / #9A4C38),
    /// Georgia Bold Italic başlıklar ve Segoe UI Semibold veriler.
    /// </summary>
    public static class VintageTheme
    {
        private static readonly Dictionary<string, Image> _imageCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);

        // Scrapbook / Kolaj Vintage Renk Paleti
        public static readonly Color BgCanvas = ColorTranslator.FromHtml("#DDD0BC");        // Eskitme sıcak kraft-parşömen ana zemin
        public static readonly Color BgStone = BgCanvas;
        public static readonly Color SidebarBg = ColorTranslator.FromHtml("#1F1C19");       // Koyu deri / denim tabanı
        public static readonly Color SidebarWood = ColorTranslator.FromHtml("#29201A");     // Koyu ahşap alt ton
        public static readonly Color SidebarBtn = ColorTranslator.FromHtml("#3D2C22");      // Menü butonu koyu ahşap/deri
        public static readonly Color SidebarBtnHover = ColorTranslator.FromHtml("#4F392C"); // Menü hover
        public static readonly Color StatusBg = ColorTranslator.FromHtml("#231A13");        // StatusStrip koyu ahşap
        public static readonly Color CardBg = ColorTranslator.FromHtml("#EFE6D8");          // Eskitme parşömen kart zemini
        public static readonly Color BgCream = CardBg;
        public static readonly Color CardLight = ColorTranslator.FromHtml("#F7F1E6");       // Açık parşömen tablo/grafik zemini
        public static readonly Color GridAltRow = ColorTranslator.FromHtml("#EFE6D8");      // Alternatif satır parşömen
        public static readonly Color BgCreamAlt = GridAltRow;
        public static readonly Color GridHeaderBg = ColorTranslator.FromHtml("#3D261C");    // Koyu deri kahvesi sütun başlığı
        public static readonly Color GridSelectionBg = ColorTranslator.FromHtml("#E2D5C0"); // Açık bej seçim rengi (mavi yok)
        public static readonly Color BorderSubtle = ColorTranslator.FromHtml("#C4B39B");    // Eskitme kağıt kenar çizgisi
        public static readonly Color AntiqueBrass = ColorTranslator.FromHtml("#B08D42");    // Antik pirinç / hardal detay
        public static readonly Color Terracotta = ColorTranslator.FromHtml("#9A4C38");      // Grafik ve kiremit vurgu
        public static readonly Color Burgundy = ColorTranslator.FromHtml("#6E2C23");        // Aktif buton / kiremit-bordo
        public static readonly Color Sage = ColorTranslator.FromHtml("#4F6354");            // Pozitif durum vurgu
        public static readonly Color Espresso = ColorTranslator.FromHtml("#2B1A10");        // Eskitme koyu kahve başlık
        public static readonly Color TextDark = ColorTranslator.FromHtml("#2B1A10");        // Ana koyu kahve metin
        public static readonly Color TextMuted = ColorTranslator.FromHtml("#5E4B3C");       // Alt açıklama metni
        public static readonly Color TextLight = ColorTranslator.FromHtml("#FAF3E0");       // Koyu zemin üstü kırık beyaz

        // Tipografi
        public static readonly Font LogoFont = new Font("Georgia", 12.5f, FontStyle.Bold | FontStyle.Italic);
        public static readonly Font BannerTitleFont = new Font("Georgia", 20f, FontStyle.Bold | FontStyle.Italic);
        public static readonly Font TitleFont = new Font("Georgia", 14.5f, FontStyle.Bold | FontStyle.Italic);
        public static readonly Font SubTitleFont = new Font("Segoe UI Semibold", 9f, FontStyle.Regular);
        public static readonly Font SectionFont = new Font("Georgia", 11.5f, FontStyle.Bold | FontStyle.Italic);
        public static readonly Font KpiValueFont = new Font("Georgia", 19.5f, FontStyle.Bold);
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

        /// <summary>
        /// Assets klasöründen görseli dosya kilidi bırakmadan (belleğe kopyalayarak) yükler.
        /// </summary>
        public static Image LoadAssetImage(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            if (_imageCache.ContainsKey(fileName)) return _imageCache[fileName];

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string asmDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? baseDir;
            string[] candidates =
            {
                Path.Combine(asmDir, "Assets", fileName),
                Path.Combine(baseDir, "Assets", fileName),
                Path.Combine(asmDir, "..", "..", "Assets", fileName),
                Path.Combine(asmDir, "..", "..", "..", "Assets", fileName),
                Path.Combine(baseDir, "..", "..", "Assets", fileName)
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        using (var img = Image.FromStream(fs))
                        {
                            var bmp = new Bitmap(img);
                            _imageCache[fileName] = bmp;
                            return bmp;
                        }
                    }
                    catch
                    {
                        return null;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Ürün koduna göre Assets\Products\{UrunKodu}.jpg görselini yükler;
        /// yeni eklenen ürünlerde kategori/ad eşleştirmesiyle uygun görsele düşer.
        /// </summary>
        public static Image LoadProductImage(string urunKodu, string kategoriAdi = null, string urunAdi = null)
        {
            if (!string.IsNullOrWhiteSpace(urunKodu))
            {
                string safeCode = urunKodu.Trim();
                Image exact = LoadAssetImage(Path.Combine("Products", safeCode + ".jpg"));
                if (exact != null) return exact;
            }

            string text = ((kategoriAdi ?? "") + " " + (urunAdi ?? "")).ToLowerInvariant();
            if (text.Contains("deri") || text.Contains("motorcu"))
                return LoadAssetImage(Path.Combine("Products", "VNT-80-002.jpg")) ?? LoadAssetImage("urun_2_leather.jpg");
            if (text.Contains("süet") || text.Contains("kovboy"))
                return LoadAssetImage(Path.Combine("Products", "VNT-70-011.jpg")) ?? LoadAssetImage("urun_2_leather.jpg");
            if (text.Contains("rüzgarlık") || text.Contains("yağmurluk"))
                return LoadAssetImage(Path.Combine("Products", "VNT-90-015.jpg")) ?? LoadAssetImage("urun_1_denim.jpg");
            if (text.Contains("kadife") || text.Contains("blazer"))
                return LoadAssetImage(Path.Combine("Products", "VNT-80-016.jpg")) ?? LoadAssetImage("urun_2_leather.jpg");
            if (text.Contains("denim") || text.Contains("ceket") || text.Contains("mont"))
                return LoadAssetImage(Path.Combine("Products", "VNT-90-001.jpg")) ?? LoadAssetImage("urun_1_denim.jpg");
            if (text.Contains("kargo") || text.Contains("paraşüt"))
                return LoadAssetImage(Path.Combine("Products", "VNT-Y2K-006.jpg")) ?? LoadAssetImage("urun_1_denim.jpg");
            if (text.Contains("jean") || text.Contains("pantolon"))
                return LoadAssetImage(Path.Combine("Products", "VNT-90-005.jpg")) ?? LoadAssetImage("urun_1_denim.jpg");
            if (text.Contains("slip") || text.Contains("saten"))
                return LoadAssetImage(Path.Combine("Products", "VNT-90-004.jpg")) ?? LoadAssetImage("urun_3_dress.jpg");
            if (text.Contains("etek"))
                return LoadAssetImage(Path.Combine("Products", "VNT-60-014.jpg")) ?? LoadAssetImage("urun_3_dress.jpg");
            if (text.Contains("elbise"))
                return LoadAssetImage(Path.Combine("Products", "VNT-70-003.jpg")) ?? LoadAssetImage("urun_3_dress.jpg");
            if (text.Contains("bluz"))
                return LoadAssetImage(Path.Combine("Products", "VNT-80-007.jpg")) ?? LoadAssetImage("urun_3_dress.jpg");
            if (text.Contains("gömlek") || text.Contains("flanel") || text.Contains("oduncu"))
                return LoadAssetImage(Path.Combine("Products", "VNT-90-008.jpg")) ?? LoadAssetImage("urun_1_denim.jpg");
            if (text.Contains("sweatshirt"))
                return LoadAssetImage(Path.Combine("Products", "VNT-90-009.jpg")) ?? LoadAssetImage("urun_1_denim.jpg");
            if (text.Contains("kazak") || text.Contains("triko"))
                return LoadAssetImage(Path.Combine("Products", "VNT-80-010.jpg")) ?? LoadAssetImage("urun_3_dress.jpg");
            if (text.Contains("gözlük"))
                return LoadAssetImage(Path.Combine("Products", "VNT-90-013.jpg")) ?? LoadAssetImage("urun_4_bag.jpg");
            if (text.Contains("çanta") || text.Contains("aksesuar"))
                return LoadAssetImage(Path.Combine("Products", "VNT-Y2K-012.jpg")) ?? LoadAssetImage("urun_4_bag.jpg");

            return LoadAssetImage("urun_1_denim.jpg");
        }

        public static void DrawCoverImage(Graphics g, Image img, Rectangle dest)
        {
            if (img == null || dest.Width <= 0 || dest.Height <= 0) return;

            float destRatio = (float)dest.Width / dest.Height;
            float imgRatio = (float)img.Width / img.Height;

            Rectangle src;
            if (imgRatio > destRatio)
            {
                int srcW = (int)(img.Height * destRatio);
                int srcX = (img.Width - srcW) / 2;
                src = new Rectangle(srcX, 0, srcW, img.Height);
            }
            else
            {
                int srcH = (int)(img.Width / destRatio);
                int srcY = (img.Height - srcH) / 2;
                src = new Rectangle(0, srcY, img.Width, srcH);
            }

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, dest, src, GraphicsUnit.Pixel);
        }

        /// <summary>
        /// Deterministik yırtık kağıt (deckled torn paper) poligonu oluşturur.
        /// </summary>
        public static GraphicsPath CreateTornPaperPath(Rectangle bounds, int jagAmp = 3, int step = 12)
        {
            var points = new List<PointF>();
            int left = bounds.Left;
            int top = bounds.Top;
            int right = bounds.Right;
            int bottom = bounds.Bottom;

            if (bounds.Width <= 20 || bounds.Height <= 20)
            {
                var fallback = new GraphicsPath();
                fallback.AddRectangle(bounds);
                return fallback;
            }

            int[] pattern = { 0, 2, -1, 3, 1, -2, 2, 0, 3, -1, 1, 2 };
            int idx = 0;

            // Üst kenar (soldan sağa)
            for (int x = left; x < right; x += step)
            {
                float dy = (pattern[idx++ % pattern.Length] * jagAmp) / 3f;
                points.Add(new PointF(x, top + Math.Max(0, dy)));
            }
            points.Add(new PointF(right, top + 1));

            // Sağ kenar (yukarıdan aşağı)
            for (int y = top + step; y < bottom; y += step)
            {
                float dx = (pattern[idx++ % pattern.Length] * jagAmp) / 3f;
                points.Add(new PointF(right - Math.Max(0, dx), y));
            }
            points.Add(new PointF(right - 1, bottom));

            // Alt kenar (sağdan sola)
            for (int x = right - step; x > left; x -= step)
            {
                float dy = (pattern[idx++ % pattern.Length] * jagAmp) / 3f;
                points.Add(new PointF(x, bottom - Math.Max(0, dy)));
            }
            points.Add(new PointF(left, bottom - 1));

            // Sol kenar (aşağıdan yukarı)
            for (int y = bottom - step; y > top; y -= step)
            {
                float dx = (pattern[idx++ % pattern.Length] * jagAmp) / 3f;
                points.Add(new PointF(left + Math.Max(0, dx), y));
            }

            var path = new GraphicsPath();
            path.AddPolygon(points.ToArray());
            return path;
        }

        /// <summary>
        /// REFA86A000.jpg dokusu, yırtık kağıt kenarı, yumuşak gölge ve üst bant detayı ile Scrapbook kartı çizer.
        /// </summary>
        public static void ApplyTornPaperCard(Control card, bool drawTape = true, bool lighterWash = false)
        {
            if (card == null) return;
            EnableDoubleBuffer(card);
            card.BackColor = BgCanvas;

            card.Paint += (s, e) =>
            {
                var c = s as Control;
                if (c == null || c.Width <= 12 || c.Height <= 12) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var shadowRect = new Rectangle(4, 5, c.Width - 6, c.Height - 7);
                var paperRect = new Rectangle(1, 2, c.Width - 6, c.Height - 7);

                using (var shadowPath = CreateTornPaperPath(shadowRect, 3, 14))
                using (var shadowBrush = new SolidBrush(Color.FromArgb(42, 35, 22, 14)))
                {
                    e.Graphics.FillPath(shadowBrush, shadowPath);
                }

                using (var paperPath = CreateTornPaperPath(paperRect, 3, 14))
                {
                    var oldClip = e.Graphics.Clip;
                    e.Graphics.SetClip(paperPath);

                    Image parchment = LoadAssetImage("REFA86A000.jpg");
                    if (parchment != null)
                    {
                        DrawCoverImage(e.Graphics, parchment, paperRect);
                        int alpha = lighterWash ? 185 : 135;
                        Color washColor = lighterWash ? CardLight : CardBg;
                        using (var wash = new SolidBrush(Color.FromArgb(alpha, washColor)))
                        {
                            e.Graphics.FillRectangle(wash, paperRect);
                        }
                    }
                    else
                    {
                        using (var fill = new SolidBrush(lighterWash ? CardLight : CardBg))
                        {
                            e.Graphics.FillPath(fill, paperPath);
                        }
                    }

                    e.Graphics.Clip = oldClip;

                    using (var borderPen = new Pen(BorderSubtle, 1.1f))
                    {
                        e.Graphics.DrawPath(borderPen, paperPath);
                    }
                }

                if (drawTape && c.Width > 90)
                {
                    int tapeW = Math.Min(64, c.Width / 4);
                    var tapeRect = new Rectangle((c.Width - tapeW) / 2, 0, tapeW, 11);
                    using (var tapeBrush = new SolidBrush(Color.FromArgb(145, 206, 185, 148)))
                    using (var tapePen = new Pen(Color.FromArgb(95, 130, 108, 76), 1f))
                    {
                        e.Graphics.FillRectangle(tapeBrush, tapeRect);
                        e.Graphics.DrawRectangle(tapePen, tapeRect);
                    }
                }
            };
        }

        /// <summary>
        /// Eskitme parşömen kağıdı tarzı aksiyon/hızlı işlem butonu.
        /// </summary>
        public static void StyleScrapbookQuickButton(Button btn)
        {
            EnableDoubleBuffer(btn);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = CardBg;
            btn.ForeColor = TextDark;
            btn.Font = new Font("Segoe UI Semibold", 10f);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#9E876C");
            btn.FlatAppearance.MouseOverBackColor = GridSelectionBg;
            btn.Cursor = Cursors.Hand;
            btn.AutoEllipsis = true;
        }

        /// <summary>
        /// Alt formlar için tek başına açıldığında görünen, gömülü modda gizlenen üst başlık.
        /// </summary>
        public static Panel CreateHeader(Form form, string title, string subtitle)
        {
            EnableDoubleBuffer(form);
            var headerPanel = new Panel
            {
                Tag = "FormHeader",
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = GridHeaderBg,
                Padding = new Padding(20, 10, 20, 10)
            };

            var bottomBorder = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 2,
                BackColor = AntiqueBrass
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = TitleFont,
                ForeColor = TextLight,
                AutoSize = true,
                Location = new Point(20, 10)
            };

            var lblSub = new Label
            {
                Text = subtitle,
                Font = SubTitleFont,
                ForeColor = GridSelectionBg,
                AutoSize = true,
                Location = new Point(22, 40)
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

                if (c is DataGridView || c is TabControl || c is FlowLayoutPanel)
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
                    btn.BackColor = SidebarBtn;
                    btn.ForeColor = TextLight;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = AntiqueBrass;
                    btn.FlatAppearance.MouseOverBackColor = SidebarBtnHover;
                    break;
                case VintageButtonKind.DangerBurgundy:
                    btn.BackColor = Burgundy;
                    btn.ForeColor = TextLight;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = AntiqueBrass;
                    btn.FlatAppearance.MouseOverBackColor = Terracotta;
                    break;
                case VintageButtonKind.MenuEspresso:
                    btn.BackColor = SidebarBtn;
                    btn.ForeColor = TextLight;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = SidebarBtnHover;
                    break;
                case VintageButtonKind.SecondaryBrass:
                    btn.BackColor = CardBg;
                    btn.ForeColor = TextDark;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#9E876C");
                    btn.FlatAppearance.MouseOverBackColor = GridSelectionBg;
                    break;
            }
        }

        public static void StyleGrid(DataGridView grid, bool fillColumns = false)
        {
            EnableDoubleBuffer(grid);
            grid.BackgroundColor = CardLight;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.GridColor = ColorTranslator.FromHtml("#D8C9B0");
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
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextLight;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextLight;
            grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = CardLight;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = GridSelectionBg;
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
            grid.DefaultCellStyle.Padding = new Padding(8, 3, 8, 3);

            grid.AlternatingRowsDefaultCellStyle.BackColor = CardBg;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = GridSelectionBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextDark;

            grid.RowTemplate.Height = 32;
        }

        public static void StyleGroupBox(GroupBox grp)
        {
            EnableDoubleBuffer(grp);
            grp.BackColor = CardBg;
            grp.ForeColor = Burgundy;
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
                        ctrl.BackColor = CardLight;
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
