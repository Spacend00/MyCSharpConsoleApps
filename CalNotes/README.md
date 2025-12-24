# 🗒️ calNotes (Academic Grade Service)

`calNotes`, üniversite ve lise düzeyi için farklı hesaplama algoritmaları sunan, komut satırı tabanlı bir akademik not hesaplama servisidir.

## 🚀 Öne Çıkan Özellikler
- **Çift Servis Altyapısı:** Uygulama, girilen komuta göre farklı hesaplama mantıklarını (Logic) devreye alır.
- **`uni` Servisi (Üniversite Modu):** - 1. Sınav (%40) ve 2. Sınav (%60) ağırlıklı hesaplama.
  - Hesaplanan sonuca göre dinamik harf notu ataması (AA, AB, BB...).
- **`highsc` Servisi (Lise Modu):** - İki sınavın aritmetik ortalamasını (%50 - %50) baz alan hesaplama.
- **Komut Yönetimi:** `help` ve `exit` gibi yardımcı komutlarla kullanıcı dostu bir navigasyon.

## 🛠 Teknik Detaylar
- **Mimari:** Komut tabanlı (Command-based) yapı sayesinde her servis kendi iş kuralını yönetir.
- **Hesaplama Mantığı:** - `Result = (Exam1 * 0.4) + (Exam2 * 0.6)` (Üniversite için)
  - `Result = (Exam1 + Exam2) / 2` (Lise için)
- **Hata Yönetimi:** Geçersiz komut girişlerinde kullanıcıyı `help` menüsüne yönlendiren kontrol mekanizması.

## ⌨️ Komut Listesi
| Komut | Açıklama |
| :--- | :--- |
| `uni` | Üniversite not hesaplama modunu başlatır. |
| `highsc` | Lise not hesaplama modunu başlatır. |
| `help` | Kullanılabilir tüm komutları listeler. |
| `exit` | Uygulamadan güvenli çıkış yapar. |

## 🧪 Örnek Kullanım
1. Uygulamayı başlatın.
2. `uni` yazarak üniversite moduna geçin.
3. Sınav notlarını girin ve harf notu sonucunuzu anında görün!

---
Developed by [Mehmet Gündüz]