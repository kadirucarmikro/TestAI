# TestAI.Infrastructure

Infrastructure katmanı - Harici servisler ve teknik detaylar.

## 🎯 Bu Katman Ne İşe Yarar?

Bu katman, harici servislerin implementasyonlarını içerir. AI servisleri, HTTP client'ları, dosya sistemi işlemleri gibi teknik detaylar burada bulunur.

## 📁 Klasör Yapısı

```
TestAI.Infrastructure/
├── Services/              # Harici servisler
│   └── GroqAIService.cs   # Groq AI entegrasyonu
├── Executors/             # Test executor'ları
│   ├── RestApiTestExecutor.cs    # REST API test executor
│   └── SoapApiTestExecutor.cs    # SOAP API test executor
├── Storage/               # Veri saklama
│   ├── TestScenarioRepository.cs
│   ├── TestSuiteRepository.cs
│   └── TestScenarioVersionRepository.cs
├── Reports/               # Rapor oluşturucular
│   ├── HtmlReportGenerator.cs
│   └── CoverageReportGenerator.cs
├── Templates/             # Şablon yönetimi
│   └── TestTemplateRepository.cs
├── Helpers/               # Yardımcı sınıflar
│   └── EnvironmentVariableResolver.cs
└── Generators/            # Kod üreticiler
    └── TestFrameworkGenerator.cs
```

## 🔑 Önemli Sınıflar

### GroqAIService

Groq AI API'sini kullanarak test kodu üretir ve analiz yapar.

**Metodlar**:
- `GenerateTestCodeAsync()`: Test kodu üretir
- `UpdateTestCodeAsync()`: Test kodunu günceller
- `AnalyzeTestResultsAsync()`: Test sonuçlarını analiz eder

### RestApiTestExecutor

REST API'leri test eder.

**Özellikler**:
- HTTP metodları desteği (GET, POST, PUT, DELETE, PATCH)
- Header yönetimi
- Request body desteği
- Environment variable çözümleme

### SoapApiTestExecutor

SOAP/ASMX web servislerini test eder.

**Özellikler**:
- SOAP envelope oluşturma
- XML request/response işleme
- Environment variable çözümleme

### TestScenarioRepository

Test senaryolarını JSON dosyasında saklar.

**Lokasyon**: `~/.testai/scenarios.json`

**Metodlar**:
- `GetAllAsync()`: Tüm senaryoları getirir
- `GetByIdAsync()`: ID'ye göre senaryo getirir
- `SaveAsync()`: Senaryoyu kaydeder
- `DeleteAsync()`: Senaryoyu siler
- `SaveTestResultAsync()`: Test sonucunu kaydeder

## 📋 Prensipler

1. **Interface Implementasyonu**: Application katmanındaki interface'leri implement eder
2. **Teknik Detaylar**: Tüm teknik detaylar burada bulunur
3. **Harici Bağımlılıklar**: NuGet paketleri burada kullanılır

## 🔗 Bağımlılıklar

- **TestAI.Domain**: Entity'ler ve interface'ler
- **Microsoft.Extensions.Http**: HTTP client için
- **System.Text.Json**: JSON işleme için

## 💡 Kullanım Örneği

```csharp
// AI servisi kullanımı
var aiService = new GroqAIService(apiKey, logger);
var testCode = await aiService.GenerateTestCodeAsync(prompt);

// Test executor kullanımı
var executor = new RestApiTestExecutor(httpClient, logger);
var result = await executor.ExecuteAsync(scenario);

// Repository kullanımı
var repository = new TestScenarioRepository();
var scenarios = await repository.GetAllAsync();
```

## 🔧 Yeni Servis Ekleme

1. Domain katmanında interface tanımlayın
2. Infrastructure katmanında implement edin
3. `DependencyInjection.cs` dosyasına ekleyin

## 📝 Notlar

- Tüm harici bağımlılıklar bu katmanda bulunmalıdır
- Application katmanındaki interface'leri implement eder
- Dependency Injection burada yapılandırılır
- Veri saklama JSON dosyaları ile yapılır (`~/.testai/`)

## 🗂️ Veri Saklama

Tüm veriler kullanıcının home dizininde saklanır:

```
~/.testai/
├── scenarios.json         # Test senaryoları
├── results.json          # Test sonuçları
├── suites.json           # Test suite'leri
└── versions.json         # Senaryo versiyonları
```

## 📚 Daha Fazla Bilgi

- [Ana README](../../README.md)
- [Domain Katmanı](../TestAI.Domain/README.md)
- [Application Katmanı](../TestAI.Application/README.md)
