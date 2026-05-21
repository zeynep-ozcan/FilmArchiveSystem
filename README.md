# Film Arşiv Sistemi

ASP.NET Core MVC, Entity Framework Core ve SQLite kullanan film CRUD uygulaması.

## Gereksinimler

- .NET SDK 8 veya üzeri (bu makinede .NET 10 kurulu)
- Visual Studio 2022 / VS Code

## Çalıştırma

```bash
cd /Users/apple/MovieReservationSystem/FilmArchiveSystem
dotnet run
```

Tarayıcıda açın: **https://localhost:xxxx/Movies**

(Port numarası terminal çıktısında görünür.)

## CRUD Testleri

1. **Listeleme:** `/Movies`
2. **Ekleme:** "Yeni Film Ekle" → formu doldur → Kaydet
3. **Güncelleme:** Satırdaki "Düzenle"
4. **Silme:** Satırdaki "Sil" → onayla

## Veritabanı

SQLite dosyası: `filmarchive.db` (proje klasöründe oluşur).

Migration oluşturmak için:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Uygulama başlarken `Database.Migrate()` ile migration otomatik uygulanır.

## Model Alanları

| Alan | Açıklama |
|------|----------|
| Film Adı | Zorunlu |
| Tür | Zorunlu |
| Yönetmen | Zorunlu |
| Yayın Yılı | 1888–2100 |
| Puan | 0–10 |
| Afiş Resmi URL | İsteğe bağlı |
