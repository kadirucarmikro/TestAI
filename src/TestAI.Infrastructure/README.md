# TestAI.Infrastructure

Infrastructure katmanı, harici servislerin ve teknik detayların implementasyonlarını içerir. Veritabanı, API client'ları, dosya sistemleri gibi dış bağımlılıklar burada bulunur.

## 🎯 Amaç

Infrastructure katmanı şunları içerir:
- **Repository Implementations**: Veri erişim katmanı implementasyonları
- **External Services**: Harici API client'ları ve servisler
- **Data Access**: Entity Framework, Dapper vb. implementasyonları
- **Configuration**: Harici servis yapılandırmaları
- **Caching**: Cache implementasyonları
- **Logging**: Logging implementasyonları

## 📋 Prensipler

1. **Interface Implementasyonu**: Application katmanında tanımlanan interface'leri implement eder
2. **Teknik Detaylar**: Tüm teknik detaylar burada bulunur
3. **Harici Bağımlılıklar**: NuGet paketleri ve harici servisler burada kullanılır

## 📁 Klasör Yapısı

```
TestAI.Infrastructure/
├── Repositories/      # Repository implementasyonları
├── Services/          # Harici servis implementasyonları
├── Data/              # DbContext ve veritabanı yapılandırmaları
├── Configurations/    # Harici servis yapılandırmaları
├── Clients/           # API client'ları
└── Extensions/        # Extension metodlar
```

## 🔗 Bağımlılıklar

- **TestAI.Domain**: Domain entity'leri ve interface'leri
- **TestAI.Application**: Application interface'leri

## 📦 NuGet Paketleri

- **Betalgo.OpenAI** (v8.7.2): OpenAI API entegrasyonu için

## 📝 Notlar

- Tüm harici bağımlılıklar bu katmanda bulunmalıdır
- Application katmanındaki interface'leri implement eder
- Dependency Injection container'ı burada yapılandırılır
- Veritabanı migration'ları bu katmanda bulunur

## 🔧 Önerilen Paketler

- **Entity Framework Core**: ORM için
- **Dapper**: Performanslı veri erişimi için
- **Serilog**: Logging için
- **Polly**: Resilience ve retry politikaları için

