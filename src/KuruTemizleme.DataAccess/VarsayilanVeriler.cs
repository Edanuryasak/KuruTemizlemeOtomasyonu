using KuruTemizleme.Entities;

namespace KuruTemizleme.DataAccess
{
    /// <summary>
    /// Veritabanı ilk kez oluşturulduğunda eklenen başlangıç verileri:
    /// yönetici hesabı, kıyafet türleri, hizmet türleri ve fiyat tarifesi.
    /// </summary>
    internal static class VarsayilanVeriler
    {
        // SHA-256("admin123") - ilk girişten sonra şifreyi değiştirmeniz önerilir.
        private const string AdminSifreHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9";

        public static void Yukle(KuruTemizlemeContext db)
        {
            if (!db.Personeller.Any())
            {
                db.Personeller.Add(new Personel
                {
                    Ad = "Sistem",
                    Soyad = "Yöneticisi",
                    Telefon = "05550000000",
                    KullaniciAdi = "admin",
                    SifreHash = AdminSifreHash,
                    Rol = PersonelRol.Yonetici
                });
            }

            if (!db.KiyafetTurleri.Any())
            {
                // Kıyafet türü ve "kuru temizleme" taban fiyatı (TL)
                var kiyafetler = new (string Ad, decimal TabanFiyat)[]
                {
                    ("Gömlek", 120), ("Pantolon", 150), ("Takım Elbise", 350), ("Ceket", 220),
                    ("Mont / Kaban", 400), ("Elbise", 250), ("Gelinlik", 1500), ("Perde (m²)", 90),
                    ("Yorgan / Battaniye", 450), ("Kazak", 160)
                };

                // Hizmet türü, işlem süresi (gün) ve taban fiyata göre çarpanı
                var hizmetler = new (string Ad, int Gun, decimal Carpan)[]
                {
                    ("Kuru Temizleme", 2, 1.00m), ("Ütü", 1, 0.40m),
                    ("Leke Çıkarma", 3, 0.60m), ("Yıkama + Ütü", 2, 0.70m)
                };

                var hizmetNesneleri = hizmetler
                    .Select(h => new HizmetTuru { Ad = h.Ad, IslemSuresiGun = h.Gun })
                    .ToList();
                db.HizmetTurleri.AddRange(hizmetNesneleri);

                foreach (var k in kiyafetler)
                {
                    var kiyafet = new KiyafetTuru { Ad = k.Ad };
                    db.KiyafetTurleri.Add(kiyafet);

                    for (int i = 0; i < hizmetler.Length; i++)
                    {
                        // 5 TL'nin katına yuvarla
                        var fiyat = Math.Round(k.TabanFiyat * hizmetler[i].Carpan / 5m) * 5m;
                        db.FiyatTarifeleri.Add(new FiyatTarifesi
                        {
                            KiyafetTuru = kiyafet,
                            HizmetTuru = hizmetNesneleri[i],
                            Fiyat = fiyat
                        });
                    }
                }
            }

            db.SaveChanges();
        }
    }
}
