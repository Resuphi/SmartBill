# SmartBill — Akıllı Restoran & Adisyon Sistemi

**SmartBill**, Nesne Tabanlı Programlama (NTP) dersi kapsamında **C# (.NET 10 Windows Forms)**, **DevExpress 26.2**, **Entity Framework Core + SQLite** ve **Hibrit Yapay Zeka (Google Gemini API + Microsoft ML.NET)** teknolojileriyle geliştirilmiş masaüstü restoran/kafe adisyon otomasyonudur.

---

## Kullanılan Teknolojiler

- **Dil & Platform:** C# / .NET 10 (`net10.0-windows`) — Visual Studio 2026
- **Arayüz (UI):** DevExpress WinForms 26.2 (`RibbonForm`, `RibbonControl`, `RibbonStatusBar`, `TileControl`, `GridControl`, `ChartControl`, `XtraTabControl`, `SplitContainerControl`, `SkinDropDownButtonItem`, eşit boyutlu WXI Açık/Koyu tema, vektör SVG ikonlar, Excel/PDF dışa aktarma)
- **Veritabanı & ORM:** SQLite + **Entity Framework Core 10** (`Microsoft.EntityFrameworkCore.Sqlite`) — **6 ilişkili tablo**
- **Yapay Zeka (Hibrit AI):**
  - **Google Gemini API (`HttpClient`):** Güncel işletme verilerine dayalı doğal dil asistanı, gün sonu analizi, kampanya önerisi ve masaya özel akıllı ürün önerisi
  - **Microsoft ML.NET (`SdcaLogisticRegression`):** Çevrimdışı çalışan Türkçe sipariş notu / müşteri geri bildirimi duygu analizi + birliktelik (Market Basket) tabanlı yerel ürün öneri motoru

---

## Veritabanı Tasarımı (SQLite + Entity Framework Core)

Uygulama açılışında `smartbill.db` SQLite veritabanı ve aşağıdaki **6 ilişkili tablo** EF Core (`SmartBillDbContext`) tarafından otomatik oluşturulur:

| Tablo | Açıklama | İlişkiler (Foreign Key) |
|---|---|---|
| `Kategoriler` | Ürün kategorileri (Sıcak İçecek, Soğuk İçecek, Ana Yemek, Fast Food, Tatlı, Atıştırmalık) | 1 → N `Urunler` |
| `Urunler` | Menü ürünleri, fiyatlar, tür (`Yiyecek` / `Icecek`) ve hazırlama süresi | `KategoriId` → `Kategoriler.Id` (`Restrict`) |
| `Siparisler` | Aktif ve geçmiş masa adisyonları, iş günü tarihi, indirim, not, ödeme yöntemi ve komisyon | `GunSonuId` → `GunSonuKayitlari.Id` (`SetNull`), 1 → N `SiparisDetaylari` |
| `SiparisDetaylari` | Siparişteki ürün kalemleri, adet ve anlık birim fiyat | `SiparisId` → `Siparisler.Id` (`Cascade`), `UrunId` → `Urunler.Id` (`SetNull`) |
| `GunSonuKayitlari` | Kapatılan iş günlerinin Z-Raporu kayıtları (Nakit/Kart/Yemek Kartı/Komisyon/Net Ciro) | 1 → N `Siparisler` |
| `Ayarlar` | Kalıcı uygulama ayarları (`MasaSayisi`, `AktifIsGunu`) | Anahtar-Değer (`PK: Anahtar`) |

---

## Nesne Tabanlı Programlama (OOP) Mimarisi

```text
SmartBill/
├── SmartBill.sln
├── SmartBill/                    # Kullanıcı Arayüzü (DevExpress WinForms)
│   ├── Form1.cs                  # Ana Salon Ekranı (Ribbon, Filtre Bar, TileControl)
│   ├── SiparisForm.cs            # Sipariş, İndirim, Ödeme, AI Ürün Öner, ML.NET Not Analizi
│   ├── UrunlerForm.cs            # Menü / Ürün CRUD & Excel Çıktı
│   ├── GecmisSiparislerForm.cs   # Geçmiş Siparişler (Master-Detail Grid, Excel/PDF)
│   ├── RaporlarForm.cs           # KPI Kartları, DevExpress Grafikleri, 30 Gün Trendi, Z-Raporları
│   ├── GunSonuForm.cs            # Gün Sonu Kapanışı & Z-Raporu Ekranı
│   ├── YapayZekaAsistanForm.cs   # Google Gemini + ML.NET Hibrit AI Asistan Ekranı
│   └── UiStil.cs                 # Merkezi DevExpress Stil ve SVG İkon Yardımcısı
└── SmartBill.Data/               # İş Mantığı, Domain Modelleri, Veritabanı & Yapay Zeka
    ├── MenuElemani.cs            # abstract temel ürün sınıfı (Soyutlama & Kapsülleme)
    ├── Urun.cs                   # Urun, Yiyecek, Icecek (Kalıtım & Polimorfizm)
    ├── OdemeYontemi.cs           # IOdemeYontemi + Nakit / Kredi Kartı / Yemek Kartı
    ├── IHesaplanabilir.cs        # Siparis & SiparisDetay ortak tutar sözleşmesi
    ├── IVeriDeposu.cs            # Veri erişim soyutlaması (Repository Pattern)
    ├── Database/                 # SmartBillDbContext, Entities, SqliteEfVeriDeposu
    └── AI/                       # IYapayZekaServisi, Gemini, ML.NET, Hibrit, AiAyarlari
```

---

## Temel Özellikler

- **Dinamik Salon & Masa Yönetimi (1–200 Masa):** Boş/dolu renkli `TileControl` kartları, Tümü/Dolu/Boş filtreleri, anlık masa arama ve SQLite'a kalıcı kaydedilen masa sayısı ayarı.
- **Sipariş & Ödeme İşlemleri:** Kategori filtresi, aynı üründe otomatik satır birleştirme, `%` indirim, sipariş notu (canlı ML.NET duygu analizi), masa taşıma, ödeme yöntemi seçimi, adisyon fişi (`yazdir.txt`).
- **İş Günü & Gün Sonu (Z-Raporu):** Bugünün cirosu ve Son 30 Gün cirosu takibi, açık masa kontrolü ile güvenli gün sonu kapanışı, otomatik `z_raporu_yyyyMMdd.txt` çıktısı ve kapanan günler geçmişi.
- **Raporlar, Grafikler & Dışa Aktarma:** En çok satılanlar sütun grafiği, ödeme dağılımı halka grafiği, son 30 gün ciro grafiği, `GridView` alt toplamları, Excel (`.xlsx`) ve PDF (`.pdf`) dışa aktarma.
- **Hibrit Yapay Zeka Asistanı:** Google Gemini API ile doğal dilde işletme analizi ve ürün önerisi + internet/anahtar yokken kesintisiz çalışan yerel **ML.NET** duygu analizi ve öneri motoru.
- **Tema Seçici:** Eşit boyutlu **WXI Açık / Koyu** tema geçişi ve DevExpress tema galerisi.

---

## Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10 / 11
- Visual Studio 2026 (veya .NET 10 SDK)
- DevExpress WinForms 26.2 (30 günlük ücretsiz deneme sürümü)

### Adımlar
1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/Resuphi/SmartBill.git
   cd SmartBill
   ```
2. `SmartBill.sln` dosyasını Visual Studio ile açın ve NuGet paketlerinin geri yüklenmesini bekleyin.
3. `F5` ile uygulamayı başlatın — `smartbill.db` SQLite veritabanı ve örnek menü ilk açılışta otomatik oluşturulur.
4. *(Opsiyonel)* Google Gemini API için ücretsiz anahtarınızı `aistudio.google.com` üzerinden alıp uygulama içindeki **AI Asistan → Gemini API Anahtarı Ayarla** ekranından girebilirsiniz. Anahtar yalnızca `.gitignore` ile hariç tutulan yerel `appsettings.local.json` dosyasında saklanır (`appsettings.local.example.json` şablon olarak verilmiştir).
