# 🧺 Kuru Temizleme Otomasyonu

Nesne Tabanlı Programlama dersi dönem projesi. Bir kuru temizleme işletmesinin **müşteri, sipariş, fiyat tarifesi ve ödeme** süreçlerini yöneten, **yapay zeka destekli** bir Windows masaüstü uygulaması.

## Özellikler

- **Personel girişi**: Şifreler SHA-256 özetiyle saklanır, rol bazlı yetki (Yönetici / Çalışan)
- **Gösterge paneli**: Aktif, hazır bekleyen ve geciken siparişler, günlük tahsilat, toplam alacak
- **Müşteri yönetimi**: Ekle / listele / güncelle / sil (CRUD), arama, Excel'e aktarma
- **Sipariş yönetimi**: Kalem bazlı sipariş (kıyafet + hizmet + adet), ekspres sipariş, otomatik fiş numarası ve teslim tarihi
- **Durum takibi**: Teslim Alındı → Temizleniyor → Hazır → Teslim Edildi (ödemesi tamamlanmadan teslim edilemez)
- **Ödeme alma**: Nakit / kredi kartı / havale, kısmi ödeme, kalan tutar takibi
- **Fiyat tarifesi**: Kıyafet × hizmet matrisi, grid üzerinden anında düzenleme (yalnızca yönetici)
- **Raporlama**: Listeleri Excel'e aktarma ve yazdırma önizlemesi
- **🤖 Yapay zeka (Google Gemini)**:
  - **Leke önerisi**: Leke açıklamasına göre temizleme yöntemi, risk ve ek hizmet önerisi
  - **Müşteri mesajı**: Siparişin durumuna göre SMS/WhatsApp bilgilendirme metni
  - **Asistan**: İşletmenin güncel verilerini bağlam olarak kullanan soru-cevap ekranı
  - İnternet ya da API anahtarı yoksa **yerel öneri motoruna** otomatik geçiş

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / Platform | C#, .NET 11, Windows Forms |
| IDE | Visual Studio 2026 |
| Arayüz | DevExpress WinForms (Ribbon, GridControl, LookUpEdit, XtraTabbedMdi, Skin: WXI) |
| Veritabanı | PostgreSQL 16 |
| ORM | Entity Framework Core + Npgsql (Code-First, Migrations) |
| Yapay zeka | Google Gemini API (HttpClient ile REST) |
| Sürüm kontrolü | Git & GitHub |

## Mimari (Katmanlı Yapı)

```
KuruTemizleme.slnx
├── src/KuruTemizleme.Entities     → Varlık sınıfları (Musteri, Siparis, ...), enum'lar
├── src/KuruTemizleme.DataAccess   → EF Core DbContext, Migrations, Repository'ler
├── src/KuruTemizleme.Business     → İş kuralları, servisler, fiyatlandırma, yapay zeka
└── src/KuruTemizleme.UI           → DevExpress arayüzü (formlar)
```

Bağımlılık yönü: `UI → Business → DataAccess → Entities`

## Veritabanı Tabloları

`Musteriler`, `Personeller`, `KiyafetTurleri`, `HizmetTurleri`, `FiyatTarifeleri`, `Siparisler`, `SiparisDetaylari`, `Odemeler`

- Müşteri 1 — N Sipariş
- Sipariş 1 — N Sipariş Detayı, Sipariş 1 — N Ödeme
- Kıyafet Türü N — N Hizmet Türü (Fiyat Tarifesi ara tablosu üzerinden)
- Personel 1 — N Sipariş (teslim alan)

## OOP Kavramlarının Kullanımı

| Kavram | Nerede |
|---|---|
| Soyut sınıf + kalıtım | `BaseEntity` → tüm varlıklar; `Kisi` (abstract) → `Musteri`, `Personel` |
| Kapsülleme / doğrulama | `Kisi.Ad`, `Kisi.Telefon`, `SiparisDetay.Adet`, `Odeme.Tutar` setter'larında kontrol |
| Çok biçimlilik | `Kisi.KartBilgisi()` (abstract/override); `StandartFiyatHesaplayici` → `EkspresFiyatHesaplayici` (virtual/override) |
| Arayüz (interface) | `IRepository<T>`, `IFiyatHesaplayici`, `IYapayZekaServisi` (Gemini / Yerel / Yedekli uygulamaları) |
| Generic yapılar | `IRepository<T> where T : BaseEntity`, `EfRepository<T>` |
| Koleksiyonlar | `List<T>`, `Dictionary<(int,int), decimal>` (fiyat önbelleği), `BindingList<T>` |
| İstisna yönetimi | Özel `IsKuraliException`, `YapayZekaException`; arayüzde `try/catch` ile anlamlı mesajlar |
| Tasarım desenleri | Repository, Strategy (fiyatlandırma), Factory, Decorator (yedekli YZ servisi) |

## Kurulum ve Çalıştırma

1. **Gereksinimler**: Windows 10/11, Visual Studio 2026 (.NET masaüstü iş yükü), PostgreSQL 16, DevExpress lisans/deneme anahtarı (`%AppData%\DevExpress\DevExpress_License.txt`)
2. Repoyu klonlayın:
   ```
   git clone https://github.com/Edanuryasak/KuruTemizlemeOtomasyonu.git
   ```
3. Kök klasördeki `baglanti.ornek.json` dosyasını **`baglanti.json`** adıyla kopyalayın; PostgreSQL şifrenizi ve (isteğe bağlı) Gemini API anahtarınızı yazın. Bu dosya `.gitignore` ile repoya **yüklenmez**.
4. Veritabanını oluşturun (tablolar ve başlangıç verileri otomatik eklenir):
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project src/KuruTemizleme.DataAccess --startup-project src/KuruTemizleme.UI
   ```
5. Çalıştırın:
   ```
   dotnet run --project src/KuruTemizleme.UI
   ```
6. İlk giriş: **admin / admin123**

## Güvenlik Notu

Veritabanı şifresi ve API anahtarı kodda yer almaz; `baglanti.json` dosyasından okunur ve bu dosya repoya eklenmez.

## Yapay Zeka Kullanımı Beyanı

Bu projede yapay zeka hem **uygulama özelliği** (Google Gemini API) olarak hem de geliştirme sürecinde **kod yardımcısı** (Claude) olarak kullanılmıştır. Ayrıntılar proje raporunda belirtilmiştir.

## Geliştirici

**Edanur Yasak** — Nesne Tabanlı Programlama, 2. Sınıf
