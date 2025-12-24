# 🏦 Mini Bank Console Application (N-Tier & ADO.NET)

Bu proje; kurumsal mimari standartları, **Interface-driven development** (Arayüz odaklı geliştirme) ve **ADO.NET** teknolojisi kullanılarak geliştirilmiş kapsamlı bir bankacılık simülasyonudur. Diğer Console App projelerinden kazandığım bilgileri burada birleştirmeye çalıştım.

## 🏗️ Katmanlı Mimari (N-Tier) & Design
Proje, bakımı kolay ve sürdürülebilir bir yapı için 5 ana klasöre ayrılmıştır:
- **Interfaces:** Sistemdeki servislerin kontratlarını (Abstraction) belirler.
- **Data (Entities):** Veritabanı tablolarının C# tarafındaki karşılıkları (`User`, `Account`, `Credit`, `Payment`).
- **Data Access Layer (DAL):** SQL Server ile ADO.NET üzerinden bağlantı kuran, sorguları yöneten katman.
- **Business Layer:** Kredi onay mantığı, para transfer kontrolleri ve validasyonların yapıldığı katman.
- **UI:** Kullanıcı etkileşiminin yönetildiği konsol arayüzü.

## ✨ Öne Çıkan Özellikler
- **Kimlik Yönetimi:** Mail ve şifre ile Login/Register sistemi.
- **Otomatik Hesap Açılışı:** Kayıt olan her kullanıcıya sistem tarafından otomatik **Unique IBAN** ve başlangıç bakiyesi atanması.
- **Finansal İşlemler:** - IBAN tabanlı **Para Transferi**.
  - Bakiye yönetimi (Para Çekme/Yatırma).
- **Kredi & Ödeme Sistemi:** Kullanıcıya özel kredi seçenekleri sunma, kredi çekme ve borç ödeme (`Payments`) entegrasyonu.
- **Profil Yönetimi:** Ayarlar menüsü üzerinden kişisel bilgilerin ve şifrenin güncellenmesi.

## 🛠 Teknik Yetkinlikler
- **Veritabanı:** MS SQL Server (ADO.NET - `SqlConnection`, `SqlCommand`).
- **Soyutlama:** Bağımlılıkları yönetmek için `Interfaces` kullanımı.
- **Güvenlik:** SQL Injection önleyici parametreli sorgular.
- **Algoritma:** Dinamik IBAN üretimi ve bakiye-borç dengesi hesaplamaları.

## ⌨️ Uygulama Akışı
1. **Başlangıç:** `Login` / `Register` / `Exit`
2. **Dashboard:** Giriş sonrası ekranın üst kısmında kullanıcıya ait IBAN ve Güncel Bakiye bilgisi sabit gösterilir.
3. **Menü:** - `Withdraw/Deposit`: Bakiye güncellemeleri.
   - `Money Transfer`: Alıcı IBAN kontrolü ve bakiye transferi.
   - `Credits & Payments`: Kredi kullanımı ve taksit/borç ödeme döngüsü.

## 💾 Veritabanı Şeması (Özet)
- **Customers Table:** `CustomerId, CustomerName, CustomerSurname, CustomerMail, CustomerPassword`
- **Accounts Table:** `AccountId, CustomerId, IBAN, Balance`
- **Credits Table:** `CreditId, CustomerId, CreditLimit, CreditDebt, CreditMonthPaid, CreditMonthLimit`

---
Developed by [Mehmet Gündüz]