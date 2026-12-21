# Hastane Randevu Sistemi – OOP Final (Sade Sürüm)

C# · .NET 10 · Windows Forms

## Çalıştırma
1. Zip'e sağ tıklayıp **Tümünü ayıkla** deyin.
2. `HastaneRandevu.csproj` dosyasını Visual Studio 2026 ile açın ve F5'e basın.
3. Ana menüden istediğiniz modülü açın. 8 hasta, 5 doktor ve 8 randevu (1'i iptal) hazır yüklü gelir.

## Kim nerede?
| Klasör | Kim | Dosyalar |
|---|---|---|
| `Modul1_HastaKayit` | Hüseyin Benli | Hasta, SgkHasta, OzelSigortaliHasta, HastaForm |
| `Modul2_Randevu` | Abdullah Selim Yaşar | Brans, RandevuSlotu, Doktor, Randevu, Bildirim, DoktorMesgulException, RandevuServisi, RandevuForm |
| `Modul3_Raporlama` | Mehmet Hilmi Akhan | Depo, RaporForm |
| `Ortak` | ekip | Veri (ortak listeler + örnek kayıtlar), AnaForm |

Her dosyanın en üstünde kimin modülüne ait olduğu yazar.

---

## Modül 1 – Hüseyin
| İster | Nerede |
|---|---|
| 1. Hasta abstract sınıfı, private alan + property doğrulama | `Hasta.cs`: 4 private alan; `set` içinde kontrol, hata varsa `ArgumentException` |
| 2. Alt sınıflar `: base(...)` | `SgkHasta.cs`, `OzelSigortaliHasta.cs` |
| 3. `HastaPayi` ve `ToString` override | SGK: `ucret * 0.10m` · Özel: `ucret * (1 - KapsamOrani)`. Listede her hastanın 1000 TL'lik muayenedeki payı görünür |
| 4. 2 constructor + static sayaçla Id | Telefonlu ve telefonsuz constructor, `: this(...)`; `sayac++` → `Id` |
| 5. `IComparable<Hasta>` | `CompareTo` ada göre karşılaştırır; liste her yenilendiğinde `Sirala()` çağrılır |
| 6. HastaForm, TryParse, MessageBox | Ekle / Güncelle / Sil + ListBox; doğum yılı ve kapsam `TryParse` ile okunur |
| 7. En az 8 kayıt | `Ortak/Veri.cs` |

## Modül 2 – Abdullah Selim
| İster | Nerede |
|---|---|
| 1. Randevu sınıfı, enum Brans, struct RandevuSlotu | `Randevu.cs`, `Brans.cs`, `RandevuSlotu.cs` |
| 2. IBildirimServisi + 3 sınıf | `Bildirim.cs`: `SmsBildirim`, `EpostaBildirim`, `BildirimYok` |
| 3. Kurallar serviste (SOLID, Strategy) | `RandevuServisi.cs`: kurallar (geçmiş tarih, doktor dolu) burada. Bildirim türü formdan seçilerek değiştirilir |
| 4. DoktorMesgulException, try-catch-finally | Servis doktor doluysa fırlatır; `RandevuForm.btnRandevuAl_Click` yakalar |
| 5. Event RandevuIptalEdildi | `RandevuServisi`: tanım + `IptalEt` içinde `?.Invoke` |
| 6. RandevuForm, en az 6 kayıt | `RandevuForm.cs`; 8 randevu `Ortak/Veri.cs` içinde |

## Modül 3 – Mehmet Hilmi
| İster | Nerede |
|---|---|
| 1. LINQ raporları | `RaporForm.RaporlariGoster`: GroupBy branş, GroupBy doktor+gün, bugünkü randevular (Where + OrderBy), iptal oranı |
| 2. `Dictionary<Brans, List<Doktor>>` | Aynı metodun sonunda; rapor listesinde görünür |
| 3. Olaya abone olma `+=` / `-=` | `RaporForm_Load` içinde `+=`, `RaporForm_FormClosed` içinde `-=` |
| 4. Kendi delegate'i ile filtreleme | `HastaFiltresi` delegate'i; `Filtrele` metodu onu parametre olarak alır |
| 5. Arama kutusu, OfType, sıralama | `Ara()` metodu: OfType ile tür filtresi → delegate ile arama → OrderBy |
| 6. `Depo<T>` generic sınıfı | `Depo.cs`; `Veri.cs`'de `Depo<Hasta>`, `Depo<Doktor>`, `Depo<Randevu>` |

---

## Sunum demosu
1. **Hüseyin:** Hatalı TC (örn. `123`) ile Ekle → hata mesajı. Doğru bir kayıt ekleyin; yeni Id ve hasta payı listede görünür.
2. **Abdullah Selim:** Bugün saat 9'da Dr. Ahmet Yıldız'a randevu almayı deneyin → "Doktor Meşgul". Başka bir saat seçin → alınır. Bildirimi E-posta yapıp tekrar deneyin → mesaj değişir.
3. **Mehmet Hilmi:** Rapor ekranı açıkken Randevu ekranından bir randevu iptal edin → "Canlı iptal bildirimleri" listesine anında düşer, iptal oranı güncellenir.

## Olası sorular
- **Abstract class neden?** "Hasta" tek başına anlamsız; her hastanın bir türü var ve `HastaPayi` türe göre değişiyor.
- **Static sayaç?** Sayaç nesneye değil sınıfa ait; bütün hastalar aynı sayacı paylaşıyor.
- **base / this?** `base(...)` üst sınıfın, `this(...)` aynı sınıftaki diğer constructor'ı çağırır.
- **Struct neden?** RandevuSlotu küçük bir değer; iki slot tarih ve saati aynıysa eşittir.
- **Strategy nedir?** Servis sadece `IBildirimServisi`'yi bilir; SMS mi e-posta mı olduğunu bilmez. Yöntem çalışırken değiştirilebilir.
- **finally ne zaman çalışır?** Her zaman: hata olsa da olmasa da.
- **`-=` neden?** Form kapandıktan sonra olay ona haber göndermesin diye.
- **Generic neden?** Aynı depo kodu her tür için tekrar yazılmadan kullanılır.
- **Delegate nedir?** Metot tutan değişken. İmzası uyan her lambda veya metot atanabilir.
