using DevExpress.Images;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Drawing;

namespace SmartBill
{
    /// <summary>
    /// Uygulama genelinde modern ve tutarlı DevExpress arayüz stili ve vektör SVG ikon yardımcısı.
    /// </summary>
    internal static class UiStil
    {
        public static readonly Color Yesil = Color.FromArgb(33, 140, 91);
        public static readonly Color YesilHover = Color.FromArgb(26, 112, 73);
        public static readonly Color YesilKenar = Color.FromArgb(46, 204, 113);

        public static readonly Color Kirmizi = Color.FromArgb(201, 59, 59);
        public static readonly Color KirmiziHover = Color.FromArgb(169, 46, 46);
        public static readonly Color KirmiziKenar = Color.FromArgb(231, 76, 60);

        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        public static readonly Color Mor = Color.FromArgb(124, 58, 237);
        public static readonly Color Turuncu = Color.FromArgb(217, 119, 6);

        public static SvgImage SvgGetir(string yol)
        {
            if (string.IsNullOrWhiteSpace(yol))
                return null;

            try
            {
                SvgImage img = ImageResourceCache.Default.GetSvgImage(yol);
                if (img != null)
                    return img;

                string kodlu = yol.Replace(" ", "%20");
                img = ImageResourceCache.Default.GetSvgImage(kodlu);
                if (img != null)
                    return img;

                return ImageResourceCache.Default.GetSvgImage(yol.Replace("%20", " "));
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static void RibbonIkonAyarla(BarItem item, string svgYol)
        {
            if (item == null)
                return;

            SvgImage svg = SvgGetir(svgYol);
            if (svg != null)
            {
                item.ImageOptions.SvgImage = svg;
            }
        }

        public static Bitmap BeyazIkonGetir(string yol, int boyut = 24)
        {
            SvgImage svg = SvgGetir(yol);
            if (svg == null)
                return null;

            using (Image hamImg = new SvgBitmap(svg).Render(new Size(boyut, boyut), null))
            using (Bitmap ham = new Bitmap(hamImg))
            {
                Bitmap beyaz = new Bitmap(ham.Width, ham.Height);
                for (int y = 0; y < ham.Height; y++)
                {
                    for (int x = 0; x < ham.Width; x++)
                    {
                        Color p = ham.GetPixel(x, y);
                        if (p.A > 0)
                            beyaz.SetPixel(x, y, Color.FromArgb(p.A, 255, 255, 255));
                    }
                }
                return beyaz;
            }
        }

        public static void ButonStilAyarla(SimpleButton btn, string svgYol, Color? arkaPlan = null, int ikonBoyut = 18)
        {
            if (btn == null)
                return;

            btn.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
            btn.Appearance.Options.UseFont = true;
            btn.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
            btn.ImageOptions.ImageToTextIndent = 8;

            if (arkaPlan.HasValue)
            {
                btn.Appearance.BackColor = arkaPlan.Value;
                btn.Appearance.ForeColor = Color.White;
                btn.Appearance.Options.UseBackColor = true;
                btn.Appearance.Options.UseForeColor = true;
                btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;

                Bitmap beyazIkon = BeyazIkonGetir(svgYol, ikonBoyut);
                if (beyazIkon != null)
                    btn.ImageOptions.Image = beyazIkon;
            }
            else
            {
                SvgImage svg = SvgGetir(svgYol);
                if (svg != null)
                {
                    btn.ImageOptions.SvgImage = svg;
                    btn.ImageOptions.SvgImageSize = new Size(ikonBoyut, ikonBoyut);
                }
            }
        }

        public static void KartStilUygula(PanelControl pnl, Color arkaPlan)
        {
            if (pnl == null)
                return;

            pnl.LookAndFeel.UseDefaultLookAndFeel = false;
            pnl.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            pnl.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnl.Appearance.BackColor = arkaPlan;
            pnl.Appearance.Options.UseBackColor = true;
        }

        public static void GridStilUygula(GridView view)
        {
            if (view == null)
                return;

            view.RowHeight = 32;
            view.ColumnPanelRowHeight = 36;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;

            view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.5F);
            view.Appearance.HeaderPanel.Options.UseFont = true;
            view.Appearance.Row.Font = new Font("Segoe UI", 9.5F);
            view.Appearance.Row.Options.UseFont = true;
            view.Appearance.FooterPanel.Font = new Font("Segoe UI Semibold", 9.5F);
            view.Appearance.FooterPanel.Options.UseFont = true;
        }
    }
}
