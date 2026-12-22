using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartBill.Data;
using SmartBill.Data.AI;
using SmartBill.Data.Database;

namespace SmartBill
{
    public partial class Form1 : RibbonForm
    {
        private enum MasaFiltre { Tumu, Dolu, Bos }

        private readonly IVeriDeposu _veriDeposu;
        private readonly IYapayZekaServisi _aiServisi;
        private readonly Image _ikonBos;
        private readonly Image _ikonDolu;
        private KafeVeri db;
        private MasaFiltre _aktifFiltre = MasaFiltre.Tumu;

        public Form1() : this(new SqliteEfVeriDeposu("smartbill.db"), new HibritYapayZekaServisi())
        {
        }

        public Form1(IVeriDeposu veriDeposu, IYapayZekaServisi aiServisi = null)
        {
            _veriDeposu = veriDeposu ?? new SqliteEfVeriDeposu("smartbill.db");
            _aiServisi = aiServisi ?? new HibritYapayZekaServisi();
            _ikonBos = UiStil.BeyazIkonGetir("svgimages/icon builder/travel_cafe.svg", 28);
            _ikonDolu = UiStil.BeyazIkonGetir("svgimages/icon builder/travel_restaurant.svg", 28);

            VerileriOku();
            InitializeComponent();
            IkonlariUygula();
            MasalariOlustur();
            DurumGuncelle();
            FiltreButonlariniGuncelle();
        }

        private void IkonlariUygula()
        {
            UiStil.RibbonIkonAyarla(bbiUrunler, "svgimages/icon builder/shopping_box.svg");
            UiStil.RibbonIkonAyarla(bbiGecmisSiparisler, "svgimages/icon builder/actions_clock.svg");
            UiStil.RibbonIkonAyarla(bbiRaporlar, "svgimages/icon builder/business_barchart.svg");
            UiStil.RibbonIkonAyarla(bbiGunSonu, "svgimages/icon builder/actions_calendar.svg");
            UiStil.RibbonIkonAyarla(bbiYapayZeka, "svgimages/icon builder/business_idea.svg");
            UiStil.RibbonIkonAyarla(bbiMasaSayisi, "svgimages/icon builder/actions_table.svg");
            UiStil.RibbonIkonAyarla(bbiYenile, "svgimages/icon builder/actions_refresh.svg");
            UiStil.RibbonIkonAyarla(bbiEkranKlavyesi, "svgimages/icon builder/electronics_keyboard.svg");
            UiStil.RibbonIkonAyarla(bciKoyuTema, "svgimages/icon builder/actions_settings.svg");

            UiStil.ButonStilAyarla(btnFiltreTumu, "svgimages/icon builder/actions_table.svg", null, 16);
            UiStil.ButonStilAyarla(btnFiltreDolu, "svgimages/icon builder/travel_restaurant.svg", null, 16);
            UiStil.ButonStilAyarla(btnFiltreBos, "svgimages/icon builder/travel_cafe.svg", null, 16);
        }

        private void OrnekVeriEkle()
        {
            if (db.Urunler.Count == 0)
            {
                db.UrunEkle("Çay", 20.00m, UrunKategori.SicakIcecek);
                db.UrunEkle("Türk Kahvesi", 55.00m, UrunKategori.SicakIcecek);
                db.UrunEkle("Ayran", 25.00m, UrunKategori.SogukIcecek);
                db.UrunEkle("Kola", 45.00m, UrunKategori.SogukIcecek);
                db.UrunEkle("Izgara Köfte", 240.00m, UrunKategori.AnaYemek);
                db.UrunEkle("Tavuk Şiş", 210.00m, UrunKategori.AnaYemek);
                db.UrunEkle("Kaşarlı Tost", 95.00m, UrunKategori.FastFood);
                db.UrunEkle("Hamburger", 195.00m, UrunKategori.FastFood);
                db.UrunEkle("Patates Kızartması", 75.00m, UrunKategori.Atistirmalik);
                db.UrunEkle("Fırın Sütlaç", 90.00m, UrunKategori.Tatli);
                db.UrunEkle("Künefe", 150.00m, UrunKategori.Tatli);
                VerileriYaz();
            }
        }

        private void MasalariOlustur()
        {
            tileMasalar.BeginUpdate();
            try
            {
                tileGroupMasalar.Items.Clear();

                for (int i = 1; i <= db.MasaSayisi; i++)
                {
                    TileItem item = new TileItem
                    {
                        ItemSize = TileItemSize.Wide,
                        Tag = i
                    };

                    // 0: Sol üst — Masa başlığı (büyük, net, okunaklı)
                    TileItemElement elBaslik = new TileItemElement
                    {
                        Text = string.Format("MASA {0:00}", i),
                        TextAlignment = TileItemContentAlignment.TopLeft,
                        TextLocation = new Point(6, 4)
                    };
                    elBaslik.Appearance.Normal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

                    // 1: Sağ üst — Sabit 28x28 saf beyaz vektör ikon (asla yazıların üstüne binmez!)
                    TileItemElement elIkon = new TileItemElement
                    {
                        ImageAlignment = TileItemContentAlignment.TopRight,
                        ImageLocation = new Point(-6, 4)
                    };
                    elIkon.ImageOptions.ImageScaleMode = TileItemImageScaleMode.NoScale;

                    // 2: Sol alt — Durum bilgisi
                    TileItemElement elDurum = new TileItemElement
                    {
                        TextAlignment = TileItemContentAlignment.BottomLeft,
                        TextLocation = new Point(6, -6)
                    };
                    elDurum.Appearance.Normal.Font = new Font("Segoe UI Semibold", 9.25F);

                    // 3: Sağ alt — Canlı tutar veya aksiyon ipucu
                    TileItemElement elTutar = new TileItemElement
                    {
                        TextAlignment = TileItemContentAlignment.BottomRight,
                        TextLocation = new Point(-6, -5)
                    };
                    elTutar.Appearance.Normal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

                    item.Elements.Add(elBaslik);
                    item.Elements.Add(elIkon);
                    item.Elements.Add(elDurum);
                    item.Elements.Add(elTutar);

                    MasaGorunumunuGuncelle(item, i);
                    tileGroupMasalar.Items.Add(item);
                }
            }
            finally
            {
                tileMasalar.EndUpdate();
            }
        }

        private void MasaGorunumunuGuncelle(TileItem item, int masaNo)
        {
            Siparis siparis = db.SiparisBul(masaNo);
            bool dolu = siparis != null;

            item.Elements[0].Text = string.Format("MASA {0:00}", masaNo);
            item.Elements[1].ImageOptions.Image = dolu ? _ikonDolu : _ikonBos;
            item.Elements[2].Text = dolu
                ? string.Format("● Dolu  •  {0} ürün", siparis.ToplamUrunAdedi)
                : "● Boş";
            item.Elements[3].Text = dolu ? siparis.ToplamTutarTL : "Sipariş Aç";
            item.Elements[3].Appearance.Normal.Font = dolu
                ? new Font("Segoe UI", 12F, FontStyle.Bold)
                : new Font("Segoe UI", 8.5F, FontStyle.Regular);
            item.Elements[3].Appearance.Normal.ForeColor = dolu
                ? Color.White
                : Color.FromArgb(220, 245, 232);

            if (dolu)
            {
                item.AppearanceItem.Normal.BackColor = UiStil.Kirmizi;
                item.AppearanceItem.Normal.BorderColor = UiStil.KirmiziKenar;
                item.AppearanceItem.Normal.ForeColor = Color.White;
                item.AppearanceItem.Hovered.BackColor = UiStil.KirmiziHover;
                item.AppearanceItem.Hovered.ForeColor = Color.White;
            }
            else
            {
                item.AppearanceItem.Normal.BackColor = UiStil.Yesil;
                item.AppearanceItem.Normal.BorderColor = UiStil.YesilKenar;
                item.AppearanceItem.Normal.ForeColor = Color.White;
                item.AppearanceItem.Hovered.BackColor = UiStil.YesilHover;
                item.AppearanceItem.Hovered.ForeColor = Color.White;
            }
        }

        private void FiltreUygula()
        {
            string arama = txtMasaAra.Text.Trim();
            tileMasalar.BeginUpdate();
            try
            {
                foreach (TileItem item in tileGroupMasalar.Items)
                {
                    int masaNo = (int)item.Tag;
                    bool dolu = db.MasaDoluMu(masaNo);

                    bool durumUygun = _aktifFiltre == MasaFiltre.Tumu ||
                                      (_aktifFiltre == MasaFiltre.Dolu && dolu) ||
                                      (_aktifFiltre == MasaFiltre.Bos && !dolu);

                    bool aramaUygun = string.IsNullOrEmpty(arama) ||
                                      masaNo.ToString().Contains(arama) ||
                                      string.Format("masa {0:00}", masaNo).Contains(arama.ToLowerInvariant());

                    item.Visible = durumUygun && aramaUygun;
                }
            }
            finally
            {
                tileMasalar.EndUpdate();
            }
        }

        private void FiltreButonlariniGuncelle()
        {
            int dolu = db.AktifSiparisler.Count;
            int bos = Math.Max(0, db.MasaSayisi - dolu);

            btnFiltreTumu.Text = string.Format("Tüm Masalar ({0})", db.MasaSayisi);
            btnFiltreDolu.Text = string.Format("Dolu ({0})", dolu);
            btnFiltreBos.Text = string.Format("Boş ({0})", bos);

            ButonAktifStil(btnFiltreTumu, _aktifFiltre == MasaFiltre.Tumu, UiStil.Mavi, "svgimages/icon builder/actions_table.svg");
            ButonAktifStil(btnFiltreDolu, _aktifFiltre == MasaFiltre.Dolu, UiStil.Kirmizi, "svgimages/icon builder/travel_restaurant.svg");
            ButonAktifStil(btnFiltreBos, _aktifFiltre == MasaFiltre.Bos, UiStil.Yesil, "svgimages/icon builder/travel_cafe.svg");
        }

        private void ButonAktifStil(SimpleButton btn, bool aktif, Color renk, string svgYol)
        {
            if (aktif)
            {
                btn.ImageOptions.SvgImage = null;
                UiStil.ButonStilAyarla(btn, svgYol, renk, 16);
            }
            else
            {
                btn.ImageOptions.Image = null;
                btn.Appearance.Options.UseBackColor = false;
                btn.Appearance.Options.UseForeColor = false;
                btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default;
                UiStil.ButonStilAyarla(btn, svgYol, null, 16);
            }
        }

        private void TumMasalariYenile()
        {
            tileMasalar.BeginUpdate();
            try
            {
                foreach (TileItem item in tileGroupMasalar.Items)
                {
                    int no = (int)item.Tag;
                    MasaGorunumunuGuncelle(item, no);
                }
            }
            finally
            {
                tileMasalar.EndUpdate();
            }
            FiltreButonlariniGuncelle();
            FiltreUygula();
            DurumGuncelle();
        }

        private void DurumGuncelle()
        {
            int dolu = db.AktifSiparisler.Count;
            int bos = Math.Max(0, db.MasaSayisi - dolu);
            decimal aktifToplam = db.AktifSiparisler.Sum(x => x.TutarHesapla());
            decimal bugunCiro = db.BugununCirosu();
            decimal son30Ciro = db.Son30GunCirosu();

            lblOzetBant.Text = string.Format(
                "İş Günü: {0:dd.MM.yyyy}   •   Bugün: {1:N2}₺   •   Son 30 Gün: {2:N2}₺",
                db.AktifIsGunu, bugunCiro, son30Ciro);

            bsiMasaDurum.Caption = string.Format("İş Günü: {0:dd.MM.yyyy}  |  Masalar: {1} (Dolu: {2}, Boş: {3})", db.AktifIsGunu, db.MasaSayisi, dolu, bos);
            bsiAktifTutar.Caption = string.Format("Aktif: {0:N2}₺", aktifToplam);
            bsiVeritabaniDurum.Caption = _veriDeposu is SqliteEfVeriDeposu efRepo
                ? efRepo.VeritabaniOzetGetir()
                : "Veri Deposu: Yerel";
            bsiGunlukCiro.Caption = string.Format("Bugün: {0:N2}₺  |  30 Gün: {1:N2}₺  |  AI: {2}",
                bugunCiro, son30Ciro, _aiServisi.BulutAktifMi ? "Gemini + ML.NET" : "ML.NET");
        }

        private void tileMasalar_ItemClick(object sender, TileItemEventArgs e)
        {
            if (e.Item == null || e.Item.Tag == null)
                return;

            int masaNo = (int)e.Item.Tag;
            Siparis siparis = db.SiparisBul(masaNo);

            if (siparis == null)
            {
                siparis = new Siparis(masaNo, db.AktifIsGunu);
                db.AktifSiparisler.Add(siparis);
            }

            using (SiparisForm siparisForm = new SiparisForm(db, siparis, _aiServisi))
            {
                siparisForm.MasaTasindi += MasaTasi;
                siparisForm.ShowDialog(this);
            }

            db.BosSiparisleriTemizle();
            VerileriYaz();
            TumMasalariYenile();
        }

        private void btnFiltreTumu_Click(object sender, EventArgs e)
        {
            _aktifFiltre = MasaFiltre.Tumu;
            FiltreButonlariniGuncelle();
            FiltreUygula();
        }

        private void btnFiltreDolu_Click(object sender, EventArgs e)
        {
            _aktifFiltre = MasaFiltre.Dolu;
            FiltreButonlariniGuncelle();
            FiltreUygula();
        }

        private void btnFiltreBos_Click(object sender, EventArgs e)
        {
            _aktifFiltre = MasaFiltre.Bos;
            FiltreButonlariniGuncelle();
            FiltreUygula();
        }

        private void txtMasaAra_EditValueChanged(object sender, EventArgs e)
        {
            FiltreUygula();
        }

        private void VerileriYaz()
        {
            _veriDeposu.Kaydet(db);
        }

        private void VerileriOku()
        {
            db = _veriDeposu.Yukle();
            db.BosSiparisleriTemizle();
            OrnekVeriEkle();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            db.BosSiparisleriTemizle();
            VerileriYaz();
        }

        private void bbiUrunler_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (UrunlerForm frm = new UrunlerForm(db))
            {
                frm.ShowDialog(this);
            }
            VerileriYaz();
            DurumGuncelle();
        }

        private void bbiGecmisSiparisler_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (GecmisSiparislerForm frm = new GecmisSiparislerForm(db))
            {
                frm.ShowDialog(this);
            }
        }

        private void bbiRaporlar_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (RaporlarForm frm = new RaporlarForm(db))
            {
                frm.ShowDialog(this);
            }
        }

        private void bbiGunSonu_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (GunSonuForm frm = new GunSonuForm(db, _veriDeposu))
            {
                frm.ShowDialog(this);
            }
            TumMasalariYenile();
        }

        private void bbiYapayZeka_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (YapayZekaAsistanForm frm = new YapayZekaAsistanForm(db, _aiServisi))
            {
                frm.ShowDialog(this);
            }
            DurumGuncelle();
        }

        private void bbiEkranKlavyesi_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("osk.exe") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ekran klavyesi açılamadı: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void bbiMasaSayisi_ItemClick(object sender, ItemClickEventArgs e)
        {
            string girdi = XtraInputBox.Show(
                string.Format("Salon masa sayısını giriniz (1 - 200 arası).\r\nMevcut masa sayısı: {0}", db.MasaSayisi),
                "Masa Sayısını Değiştir",
                db.MasaSayisi.ToString());

            if (girdi == null)
                return;

            if (!int.TryParse(girdi.Trim(), out int yeniSayi))
            {
                XtraMessageBox.Show("Lütfen geçerli bir tam sayı giriniz.", "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                db.MasaSayisiGuncelle(yeniSayi);
                VerileriYaz();
                MasalariOlustur();
                FiltreButonlariniGuncelle();
                FiltreUygula();
                DurumGuncelle();
                XtraMessageBox.Show(
                    string.Format("Masa sayısı {0} olarak güncellendi ve veritabanına kaydedildi.", db.MasaSayisi),
                    "Masa Sayısı Güncellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Masa Sayısı Değiştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void bbiYenile_ItemClick(object sender, ItemClickEventArgs e)
        {
            db.BosSiparisleriTemizle();
            TumMasalariYenile();
        }

        private void bciKoyuTema_CheckedChanged(object sender, ItemClickEventArgs e)
        {
            // Aynı WXI temasının Default (Açık) ve Darkness (Koyu) paletleri kullanılır;
            // böylece boyutlar, boşluklar, Ribbon yüksekliği ve yazı tipleri %100 sabit kalır.
            if (bciKoyuTema.Checked)
            {
                UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Darkness);
                bciKoyuTema.Caption = "Açık Tema";
            }
            else
            {
                UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Default);
                bciKoyuTema.Caption = "Koyu Tema";
            }
        }

        public void MasaTasi(int kaynak, int hedef)
        {
            foreach (TileItem masa in tileGroupMasalar.Items)
            {
                int no = (int)masa.Tag;
                if (no == kaynak || no == hedef)
                {
                    MasaGorunumunuGuncelle(masa, no);
                }
            }
            FiltreButonlariniGuncelle();
            FiltreUygula();
            DurumGuncelle();
        }
    }
}
