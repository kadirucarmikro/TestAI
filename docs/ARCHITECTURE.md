# Mimari Dokümantasyon

Bu dokümantasyon, TestAI projesinin mimari yapısını ve tasarım kararlarını açıklar.

## 🏛️ Clean Architecture

Bu proje, **Clean Architecture** (Temiz Mimari) prensiplerine göre tasarlanmıştır. Clean Architecture, yazılımın bağımlılıklarını dışarıdan içeriye doğru yönlendirerek, iş mantığını teknik detaylardan ayırır.

## 📊 Katman Diyagramı

```
┌─────────────────────────────────────┐
│      Presentation Layer             │
│  (API, Console, Web UI)             │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│      Application Layer              │
│  (Use Cases, DTOs, Validators)      │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│      Domain Layer                   │
│  (Entities, Value Objects, Events)  │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│      Infrastructure Layer            │
│  (Repositories, External Services)  │
└─────────────────────────────────────┘
```

## 🔄 Bağımlılık Yönü

Bağımlılıklar **sadece içeriye doğru** akar:

- Presentation → Application → Domain
- Infrastructure → Application → Domain
- Infrastructure → Domain

**Önemli**: Domain katmanı hiçbir katmana bağımlı değildir!

## 📦 Katman Detayları

### 1. Domain Layer (Çekirdek)

**Sorumluluklar:**
- İş kuralları ve domain mantığı
- Entity'ler ve Value Object'ler
- Domain Event'ler
- Repository interface'leri

**Özellikler:**
- Framework bağımsız
- Harici bağımlılık yok
- En iç katman

### 2. Application Layer

**Sorumluluklar:**
- Use case'ler (Commands & Queries)
- İş akışları
- DTO'lar
- Validasyon kuralları

**Özellikler:**
- Sadece Domain'e bağımlı
- Infrastructure detaylarından bağımsız
- Interface'ler üzerinden çalışır

### 3. Infrastructure Layer

**Sorumluluklar:**
- Repository implementasyonları
- Harici servis entegrasyonları
- Veritabanı erişimi
- Dosya sistemi işlemleri

**Özellikler:**
- Application interface'lerini implement eder
- Teknik detayları içerir
- Harici paketlere bağımlı

### 4. Presentation Layer

**Sorumluluklar:**
- Kullanıcı arayüzü
- API endpoint'leri
- HTTP istek/yanıt yönetimi
- Dependency Injection yapılandırması

**Özellikler:**
- En dış katman
- İnce katman (thin layer)
- İş mantığını Application'a delegate eder

## 🎯 Tasarım Prensipleri

### SOLID Prensipleri

1. **Single Responsibility**: Her sınıf tek bir sorumluluğa sahiptir
2. **Open/Closed**: Genişlemeye açık, değişikliğe kapalı
3. **Liskov Substitution**: Alt sınıflar üst sınıfların yerine kullanılabilir
4. **Interface Segregation**: Küçük, özel interface'ler
5. **Dependency Inversion**: Yüksek seviye modüller düşük seviye modüllere bağımlı olmamalı

### CQRS (Command Query Responsibility Segregation)

- **Commands**: Veri değiştiren işlemler
- **Queries**: Veri okuma işlemleri
- Use case'ler ayrılır ve optimize edilir

### Repository Pattern

- Veri erişim mantığını soyutlar
- Test edilebilirliği artırır
- Veritabanı değişikliklerinden bağımsız hale getirir

## 🔐 Güvenlik

- Authentication ve Authorization Application katmanında yönetilir
- Domain entity'leri doğrudan expose edilmez
- DTO'lar kullanılarak veri transferi yapılır

## 🧪 Test Edilebilirlik

- Her katman bağımsız olarak test edilebilir
- Mock'lar interface'ler üzerinden kolayca oluşturulur
- Domain mantığı framework bağımlılığı olmadan test edilir

## 📈 Ölçeklenebilirlik

- Yeni use case'ler kolayca eklenebilir
- Yeni veri kaynakları Infrastructure'a eklenebilir
- Yeni presentation katmanları (Web, Mobile) eklenebilir

## 🔄 Gelecek Geliştirmeler

- [ ] MediatR entegrasyonu (CQRS için)
- [ ] AutoMapper entegrasyonu
- [ ] FluentValidation entegrasyonu
- [ ] Entity Framework Core entegrasyonu
- [ ] Swagger/OpenAPI dokümantasyonu
- [ ] Logging ve monitoring
- [ ] Caching stratejisi

## 📚 Referanslar

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [.NET Architecture Guides](https://dotnet.microsoft.com/learn/aspnet/architecture)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)

