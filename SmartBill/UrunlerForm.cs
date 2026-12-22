using DevExpress.Export;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraPrinting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using SmartBill.Data;

namespace SmartBill
{
    public partial class UrunlerForm : XtraForm
    {
        private readonly BindingList<Urun> blUrunler;
        private readonly KafeVeri db;

        public UrunlerForm(KafeVeri kafeVeri)
        {
            db = kafeVeri;
            blUrunler = new BindingList<Urun>(db.Urunler);
            InitializeComponent();
            StilUygula();

            KategorileriYukle();

            gcUrunler.DataSource = blUrunler;
            gvUrunler.PopulateColumns();
            KolonlariAyarla();
        }

        private void StilUygula()
        {
            UiStil.GridStilUygula(gvUrunler);
            UiStil.ButonStilAyarla(btnUrunEkle, "svgimages/icon builder/actions_addcircled.svg", UiStil.Yesil, 18);
            UiStil.ButonStilAyarla(btnUrunGuncelle, "svgimages/icon builder/actions_edit.svg", UiStil.Mavi, 18);
            UiStil.ButonStilAyarla(btnSil, "svgimages/icon builder/actions_trash.svg", UiStil.Kirmizi, 18);
            UiStil.ButonStilAyarla(btnExcelAktar, "svgimages/export/exporttoxlsx.svg", null, 18);
        }

        private void KategorileriYukle()
        {
            cboKategori.Properties.Items.Clear();
            foreach (KategoriSecenek kat in UrunKategoriYardimcisi.TumKategoriler())
            {
                cboKategori.Properties.Items.Add(kat);
            }
            if (cboKategori.Properties.Items.Count > 0)
                cboKategori.SelectedIndex = 0;
        }

        private void KolonlariAyarla()
        {
            if (gvUrunler.Columns["Id"] != null)
                gvUrunler.Columns["Id"].Caption = "ID";
            if (gvUrunler.Columns["Kategori"] != null)
                gvUrunler.Columns["Kategori"].Visible = false;
            if (gvUrunler.Columns["KdvOrani"] != null)
                gvUrunler.Columns["KdvOrani"].Visible = false;

            if (gvUrunler.Columns["UrunAd"] != null)
                gvUrunler.Columns["UrunAd"].Caption = "Ürün Adı";
            if (gvUrunler.Columns["KategoriAd"] != null)
                gvUrunler.Columns["KategoriAd"].Caption = "Kategori";
            if (gvUrunler.Columns["TurBilgisi"] != null)
                gvUrunler.Columns["TurBilgisi"].Caption = "Tür / Detay";
            if (gvUrunler.Columns["BirimFiyat"] != null)
            {
                gvUrunler.Columns["BirimFiyat"].Caption = "Birim Fiyat (₺)";
                gvUrunler.Columns["BirimFiyat"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gvUrunler.Columns["BirimFiyat"].DisplayFormat.FormatString = "N2";
            }
        }

        private UrunKategori SeciliKategoriGetir()
        {
            if (cboKategori.SelectedItem is KategoriSecenek secenek && secenek.Deger.HasValue)
                return secenek.Deger.Value;
            return UrunKategori.Atistirmalik;
        }

        private void KategoriSec(UrunKategori kategori)
        {
            foreach (object item in cboKategori.Properties.Items)
            {
                if (item is KategoriSecenek secenek && secenek.Deger == kategori)
                {
                    cboKategori.SelectedItem = item;
                    return;
                }
            }
        }

        private void gvUrunler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (gvUrunler.GetRow(e.FocusedRowHandle) is Urun secili)
            {
                txtUrunAd.Text = secili.UrunAd;
                nudBirimFiyat.Value = secili.BirimFiyat;
                KategoriSec(secili.Kategori);
            }
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            try
            {
                db.UrunEkle(txtUrunAd.Text, nudBirimFiyat.Value, SeciliKategoriGetir());
                blUrunler.ResetBindings();
                txtUrunAd.Text = string.Empty;
                nudBirimFiyat.Value = 0;
                txtUrunAd.Focus();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Ürün Eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUrunGuncelle_Click(object sender, EventArgs e)
        {
            if (!(gvUrunler.GetFocusedRow() is Urun secili))
            {
                XtraMessageBox.Show("Lütfen güncellemek için listeden bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                db.UrunGuncelle(secili, txtUrunAd.Text, nudBirimFiyat.Value, SeciliKategoriGetir());
                blUrunler.ResetBindings();
                XtraMessageBox.Show("Ürün bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int[] seciliSatirlar = gvUrunler.GetSelectedRows();
            if (seciliSatirlar.Length == 0)
                return;

            DialogResult dr = XtraMessageBox.Show(
                "Seçili ürün(ler) menüden silinecek. Onaylıyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (dr != DialogResult.Yes)
                return;

            List<Urun> silinecekler = new List<Urun>();
            foreach (int rowHandle in seciliSatirlar)
            {
                if (gvUrunler.GetRow(rowHandle) is Urun u)
                {
                    silinecekler.Add(u);
                }
            }

            foreach (var u in silinecekler)
            {
                blUrunler.Remove(u);
            }
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = "Menu_Listesi.xlsx"
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    gcUrunler.ExportToXlsx(sfd.FileName, new XlsxExportOptionsEx { ExportType = ExportType.WYSIWYG });
                    XtraMessageBox.Show("Menü listesi Excel dosyasına aktarıldı.", "Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
