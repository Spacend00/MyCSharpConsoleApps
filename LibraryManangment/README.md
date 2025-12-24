# 📚 Library Management System (N-Tier Architecture)

Bu proje, nesne yönelimli programlama prensipleri ve **Katmanlı Mimari (N-Tier Architecture)** kullanılarak geliştirilmiş, Basit bir JSON tabanlı bir kütüphane yönetim sistemidir. Katmanlı mimariyi anlamaya ve uygulamaya çalıştığım ilk projedir.

## 🏗️ Proje Mimarisi
Proje, sorumlulukların ayrılması (Separation of Concerns) prensibine uygun olarak 4 ana yapıdan oluşur:

- **Data Layer:** `Book` entity sınıfını içerir (`Id`, `Name`, `Author`, `Status`).
- **Data Access Layer (DAL):** JSON dosyası ile iletişim kuran, verileri okuyan ve yazan katman.
- **Business Layer:** İş kurallarının (Örn: ödünç alma mantığı) işlendiği katman.
- **UI (Program.cs):** Kullanıcı etkileşiminin yönetildiği konsol arayüzü.

## ✨ Özellikler & Fonksiyonlar
Uygulama üzerinden aşağıdaki işlemler gerçekleştirilebilir:
1.  🔍 **Search for Books:** Kitaplar arasında arama yapma.
2.  📋 **List Books:** Envanterdeki tüm kitapları görüntüleme.
3.  📥 **Borrow a Book (Id):** Belirli bir kitabı ID üzerinden ödünç alma (Status güncelleme).
4.  📤 **Return Book (Id):** Ödünç alınan kitabı iade etme.
5.  ➕ **Add a Book:** Yeni kitap kaydı oluşturma.
6.  ❌ **Delete a Book (Id):** ID bazlı kitap silme.
7.  💾 **JSON Persistence:** Tüm veriler uygulama kapansa dahi bir `.json` dosyasında güvenle saklanır.

## 🛠 Kullanılan Teknolojiler
- **Dil:** C#
- **Platform:** .NET Framework 4.7.2
- **Veri Formatı:** JSON 
- **Mimari:** Katmanlı Mimari (N-Tier)

## 📖 Book Modeli
```csharp
public class Book {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Author { get; set; }
    public bool Status { get; set; } // Ödünç verilebilir mi?
}
```

---
Developed by [Mehmet Gündüz]