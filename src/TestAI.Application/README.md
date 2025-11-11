# TestAI.Application

Uygulama katmanı - İş mantığı ve use case'ler.

## 🎯 Bu Katman Ne İşe Yarar?

Bu katman, uygulamanın iş mantığını içerir. Domain katmanını kullanarak gerçek dünya senaryolarını çözer.

## 📁 Klasör Yapısı

```
TestAI.Application/
├── UseCases/              # İş mantığı use case'leri
│   ├── GenerateTestScenarioUseCase.cs
│   ├── ExecuteTestUseCase.cs
│   ├── UpdateTestScenarioUseCase.cs
│   └── AnalyzeTestResultsUseCase.cs
├── DTOs/                  # Veri transfer nesneleri
│   ├── GenerateTestScenarioRequest.cs
│   └── GenerateTestScenarioResponse.cs
└── Services/              # Uygulama servisleri
    └── PromptTemplates.cs
```

## 🔑 Use Case'ler

### GenerateTestScenarioUseCase

AI kullanarak yeni bir test senaryosu oluşturur.

**Girdi**: `GenerateTestScenarioRequest`
- API endpoint
- HTTP metodu
- Framework seçimi
- vb.

**Çıktı**: `GenerateTestScenarioResponse`
- Oluşturulan test senaryosu
- Üretilen test kodu

### ExecuteTestUseCase

Bir test senaryosunu çalıştırır.

**Girdi**: `TestScenario`
**Çıktı**: `TestResult`
- Başarı durumu
- HTTP status code
- Response body
- Execution time

### UpdateTestScenarioUseCase

Mevcut bir test senaryosunu AI ile günceller.

**Girdi**: `TestScenario` + değişiklik açıklaması
**Çıktı**: Güncellenmiş `TestScenario`

### AnalyzeTestResultsUseCase

Test sonuçlarını AI ile analiz eder.

**Girdi**: Test sonuçları listesi
**Çıktı**: Analiz raporu

## 📋 Prensipler

1. **Use Case Odaklı**: Her iş akışı ayrı bir use case
2. **Domain'e Bağımlı**: Sadece Domain katmanını kullanır
3. **Infrastructure'dan Bağımsız**: Interface'ler üzerinden çalışır

## 🔗 Bağımlılıklar

- **TestAI.Domain**: Entity'ler ve interface'ler
- **Microsoft.Extensions.Logging**: Logging için
- **Microsoft.Extensions.DependencyInjection**: DI için

## 💡 Kullanım Örneği

```csharp
// Use case'i dependency injection ile alın
var useCase = serviceProvider.GetRequiredService<GenerateTestScenarioUseCase>();

// Request oluşturun
var request = new GenerateTestScenarioRequest
{
    Name = "MyTest",
    ApiEndpoint = "https://api.example.com/users",
    Framework = TestFramework.xUnit
};

// Use case'i çalıştırın
var response = await useCase.ExecuteAsync(request);
```

## 📝 Notlar

- Use case'ler Domain entity'lerini kullanır
- Infrastructure implementasyonları burada değil, Infrastructure katmanında
- DTO'lar veri transferi için kullanılır
- Validation burada yapılabilir

## 🔧 Yeni Use Case Ekleme

1. `UseCases/` klasöründe yeni bir sınıf oluşturun
2. Gerekli bağımlılıkları constructor'da alın
3. `ExecuteAsync` metodunu implement edin
4. `DependencyInjection.cs` dosyasına ekleyin

## 📚 Daha Fazla Bilgi

- [Ana README](../../README.md)
- [Domain Katmanı](../TestAI.Domain/README.md)
