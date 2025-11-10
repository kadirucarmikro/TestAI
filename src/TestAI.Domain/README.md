# TestAI.Domain

Domain katmanı, uygulamanın iş mantığının merkezidir. Bu katman, diğer hiçbir katmana bağımlı değildir ve projenin en iç katmanıdır.

## 🎯 Amaç

Domain katmanı şunları içerir:
- **Entities**: İş mantığını içeren domain nesneleri
- **Value Objects**: Değer nesneleri
- **Domain Events**: Domain içinde gerçekleşen olaylar
- **Repository Interfaces**: Veri erişim katmanı için sözleşmeler
- **Domain Services**: Domain mantığını içeren servisler
- **Domain Exceptions**: Domain'e özel exception'lar

## 📋 Prensipler

1. **Bağımsızlık**: Bu katman hiçbir dış bağımlılığa sahip değildir
2. **Saf İş Mantığı**: Teknik detaylar burada bulunmaz
3. **Framework Bağımsız**: .NET framework'üne özel kodlar minimum seviyede tutulur

## 📁 Klasör Yapısı

```
TestAI.Domain/
├── Entities/           # Domain entity'leri
├── ValueObjects/       # Value object'ler
├── Events/            # Domain event'ler
├── Interfaces/        # Repository ve servis interface'leri
├── Services/          # Domain servisleri
└── Exceptions/        # Domain exception'ları
```

## 🔗 Bağımlılıklar

Bu katman **hiçbir katmana bağımlı değildir**.

## 📝 Notlar

- Entity'ler sadece iş kurallarını içermelidir
- Veritabanı veya harici servis referansları burada bulunmamalıdır
- Tüm bağımlılıklar interface'ler üzerinden tanımlanmalıdır

