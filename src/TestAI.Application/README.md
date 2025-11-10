# TestAI.Application

Application katmanı, uygulamanın use case'lerini ve iş kurallarını içerir. Bu katman, Domain katmanını kullanarak uygulama mantığını organize eder.

## 🎯 Amaç

Application katmanı şunları içerir:
- **Use Cases / Commands & Queries**: Uygulama use case'leri (CQRS pattern kullanılabilir)
- **DTOs**: Data Transfer Objects
- **Mappings**: Entity'lerden DTO'lara mapping'ler
- **Validators**: İş kuralı validasyonları
- **Application Services**: Uygulama seviyesi servisler
- **Interfaces**: Infrastructure katmanı için sözleşmeler

## 📋 Prensipler

1. **Use Case Odaklı**: Her use case ayrı bir sınıf olarak tanımlanır
2. **Domain'e Bağımlı**: Sadece Domain katmanına bağımlıdır
3. **Infrastructure'dan Bağımsız**: Infrastructure detayları burada bulunmaz

## 📁 Klasör Yapısı

```
TestAI.Application/
├── Commands/          # Command handler'lar (CQRS)
├── Queries/           # Query handler'lar (CQRS)
├── DTOs/              # Data Transfer Objects
├── Mappings/          # AutoMapper profilleri
├── Validators/        # FluentValidation validatörleri
├── Services/          # Application servisleri
└── Interfaces/        # Infrastructure için interface'ler
```

## 🔗 Bağımlılıklar

- **TestAI.Domain**: Domain entity'leri ve interface'leri kullanır

## 📝 Notlar

- Use case'ler Domain entity'lerini kullanarak iş mantığını uygular
- Infrastructure implementasyonları burada değil, Infrastructure katmanında olmalıdır
- DTO'lar veri transferi için kullanılır, Domain entity'leri dış katmanlara expose edilmemelidir

## 🔧 Önerilen Paketler

- **MediatR**: CQRS pattern implementasyonu için
- **AutoMapper**: Entity-DTO mapping için
- **FluentValidation**: Validasyon kuralları için

