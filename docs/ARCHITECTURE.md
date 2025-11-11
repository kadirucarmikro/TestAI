# Mimari Dokümantasyon

Bu dokümantasyon, TestAI projesinin mimari yapısını ve tasarım kararlarını açıklar.

## 🏛️ Clean Architecture

Bu proje, **Clean Architecture** (Temiz Mimari) prensiplerine göre tasarlanmıştır. Clean Architecture, yazılımın bağımlılıklarını dışarıdan içeriye doğru yönlendirerek, iş mantığını teknik detaylardan ayırır.

## 📊 Katman Diyagramı

### Katman Yapısı

```mermaid
graph TB
    subgraph Presentation["🎨 Presentation Layer"]
        CLI[CLI Commands]
        Router[Command Router]
    end
    
    subgraph Application["💼 Application Layer"]
        UC1[Generate UseCase]
        UC2[Execute UseCase]
        UC3[Update UseCase]
        UC4[Analyze UseCase]
    end
    
    subgraph Domain["🏛️ Domain Layer"]
        E1[TestScenario]
        E2[TestResult]
        E3[TestSuite]
        I1[IAIService]
        I2[ITestExecutor]
    end
    
    subgraph Infrastructure["🔧 Infrastructure Layer"]
        AI[GroqAIService]
        REST[RestApiExecutor]
        SOAP[SoapApiExecutor]
        REPO[Repositories]
    end
    
    CLI --> Router
    Router --> UC1
    Router --> UC2
    Router --> UC3
    Router --> UC4
    
    UC1 --> I1
    UC2 --> I2
    UC3 --> I1
    UC4 --> I1
    
    UC1 --> E1
    UC2 --> E1
    UC2 --> E2
    
    I1 --> AI
    I2 --> REST
    I2 --> SOAP
    
    REPO --> E1
    REPO --> E2
    REPO --> E3
    
    style Presentation fill:#e1f5ff
    style Application fill:#f3e5f5
    style Domain fill:#e8f5e9
    style Infrastructure fill:#fff4e1
```

### Metin Tabanlı Katman Yapısı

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

### Bağımlılık Akış Diyagramı

```mermaid
graph LR
    P[Presentation] -->|Kullanır| A[Application]
    A -->|Kullanır| D[Domain]
    I[Infrastructure] -->|Implement eder| A
    I -->|Kullanır| D
    
    style D fill:#e8f5e9,stroke:#4caf50,stroke-width:3px
    style A fill:#f3e5f5
    style P fill:#e1f5ff
    style I fill:#fff4e1
    
    note1[Domain hiçbir katmana<br/>bağımlı değildir!]
    D -.->|Bağımsız| note1
```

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

## ⚡ Performans Özellikleri

### Paralel Execution

Test senaryoları paralel olarak çalıştırılabilir:

- **run-all --parallel**: Tüm senaryoları paralel çalıştırır
- **run-batch --parallel**: Belirli senaryoları paralel çalıştırır
- **suite run --parallel**: Suite içindeki senaryoları paralel çalıştırır

**Paralel vs Sıralı Çalıştırma:**

```mermaid
gantt
    title Test Çalıştırma Karşılaştırması (5 Senaryo)
    dateFormat X
    axisFormat %Ls
    
    section Sıralı
    Senaryo 1 (500ms)    :0, 500
    Senaryo 2 (500ms)    :500, 500
    Senaryo 3 (500ms)    :1000, 500
    Senaryo 4 (500ms)    :1500, 500
    Senaryo 5 (500ms)    :2000, 500
    
    section Paralel
    Senaryo 1 (500ms)    :0, 500
    Senaryo 2 (500ms)    :0, 500
    Senaryo 3 (500ms)    :0, 500
    Senaryo 4 (500ms)    :0, 500
    Senaryo 5 (500ms)    :0, 500
```

**Avantajlar:**
- Önemli ölçüde zaman tasarrufu (özellikle çok sayıda test için)
- CPU kaynaklarını daha verimli kullanır
- Testler birbirinden bağımsızsa güvenle kullanılabilir

**Paralel Çalıştırma Akışı:**

```mermaid
flowchart TD
    A[run-all --parallel] --> B[Senaryoları Al]
    B --> C[Task Listesi Oluştur]
    C --> D[Paralel Çalıştır]
    
    D --> E1[Task 1: Senaryo 1]
    D --> E2[Task 2: Senaryo 2]
    D --> E3[Task 3: Senaryo 3]
    D --> E4[Task N: Senaryo N]
    
    E1 --> F1[HTTP Request]
    E2 --> F2[HTTP Request]
    E3 --> F3[HTTP Request]
    E4 --> F4[HTTP Request]
    
    F1 --> G[Task.WhenAll]
    F2 --> G
    F3 --> G
    F4 --> G
    
    G --> H[Sonuçları Topla]
    H --> I[Özet Rapor]
    
    style D fill:#e8f5e9
    style G fill:#fff4e1
    style I fill:#e1f5ff
```

## 🔄 Gelecek Geliştirmeler

- [ ] MediatR entegrasyonu (CQRS için)
- [ ] AutoMapper entegrasyonu
- [ ] FluentValidation entegrasyonu
- [ ] Entity Framework Core entegrasyonu
- [ ] Swagger/OpenAPI dokümantasyonu
- [ ] Logging ve monitoring
- [ ] Caching stratejisi
- [x] Paralel execution desteği (✅ Tamamlandı)
- [x] Test suite/grupları (✅ Tamamlandı)
- [x] Senaryo versiyonlama (✅ Tamamlandı)
- [x] Coverage raporları (✅ Tamamlandı)

## 📚 Referanslar

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [.NET Architecture Guides](https://dotnet.microsoft.com/learn/aspnet/architecture)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)

