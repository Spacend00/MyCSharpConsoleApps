# 🚀 C# Console Applications Portfolio

Bu depo, C# ve .NET ekosistemindeki gelişim sürecimi yansıtan, temel algoritmalardan kurumsal mimari yapılarına kadar uzanan projelerimi içermektedir. Projeler; basit mantıktan, **Katmanlı Mimari (N-Tier)** ve **Veritabanı Yönetimi** gibi ileri seviye konulara doğru ilerlemektedir.

---

## 🛠️ Teknik Yetkinlikler
* **Mimari Yapı:** N-Tier Architecture (Katmanlı Mimari), SOLID Prensipleri, OOP, Interfaces.
* **Veri Yönetimi:** MS SQL Server (ADO.NET), JSON Serialization, File I/O.
* **Backend:** İş Kuralları Yönetimi (Business Logic), Validasyonlar, Parametreli SQL Sorguları.

---

## 📁 Projelerim

Her proje, kendi içerisinde detaylı teknik açıklamalar ve kurulum adımları içeren bir README dosyasına sahiptir.

### 1. 🏦 Mini Bank App 
SQL Server ve ADO.NET kullanılarak geliştirilmiş, tam kapsamlı bir bankacılık simülasyonudur.
- **Teknik:** Interfaces, N-Tier Architecture, SQL CRUD işlemleri.
- **Özellikler:** IBAN tabanlı para transferi, kredi hesaplama/ödeme sistemi, dinamik bakiye yönetimi.
- **Katmanlar:** `Data`, `DataAccess`, `Business`, `UI`, `Interfaces`.

### 2. 📚 Library Management System
JSON tabanlı veri saklama altyapısına sahip, nesne yönelimli programlama prensipleriyle geliştirilmiş yönetim sistemi.
- **Teknik:** `System.IO` (File operations), JSON Serialization, List Management.
- **Özellikler:** Kitap ekleme, silme, ID ile arama ve ödünç alma/iade etme döngüsü.

### 3. 🎓 Grade Calculator (calNotes)
Üniversite ve lise düzeyleri için farklı hesaplama algoritmaları sunan komut satırı tabanlı bir araç.
- **Öne Çıkan:** Farklı ağırlıklı ortalama hesaplamaları (%40 vize - %60 final) ve harf notu skalası.
- **Komutlar:** `uni`, `highsc`, `help`, `exit`.

### 4. 🎯 Find Number Game
Kullanıcı deneyimi odaklı, akıllı yönlendirmeler içeren bir sayı tahmin oyunudur.
- **Öne Çıkan:** Can/Hak yönetimi, rastgele sayı üretimi ve güvenli kullanıcı girişi (`int.TryParse`).

### 5. 🧮 Calculator
Hata yönetimi ve veri doğruluğu üzerine odaklanmış temel aritmetik işlem merkezi.
- **Öne Çıkan:** Bölme işleminde sıfıra bölünme hatası kontrolü ve temiz kod yapısı.