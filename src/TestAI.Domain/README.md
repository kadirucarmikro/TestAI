# TestAI.Domain

Domain katmanı - İş mantığının kalbi.

## 🎯 Bu Katman Ne İşe Yarar?

Bu katman, uygulamanın temel iş mantığını içerir. **Hiçbir dış bağımlılığa sahip değildir** ve projenin en iç katmanıdır.

## 📁 Klasör Yapısı

```
TestAI.Domain/
├── Entities/              # İş nesneleri
│   ├── TestScenario.cs    # Test senaryosu
│   ├── TestResult.cs      # Test sonucu
│   ├── TestSuite.cs       # Test suite'i
│   ├── TestTemplate.cs    # Test şablonu
│   └── TestScenarioVersion.cs  # Senaryo versiyonu
├── Enums/                 # Enum'lar
│   ├── ApiType.cs         # REST veya SOAP
│   └── TestFramework.cs   # xUnit, NUnit, MSTest
├── Interfaces/            # Sözleşmeler
│   ├── IAIService.cs      # AI servisi interface'i
│   ├── ITestExecutor.cs   # Test executor interface'i
│   ├── ITestFrameworkGenerator.cs
│   └── ITestResultAnalyzer.cs
└── ValueObjects/          # Değer nesneleri
    └── ApiEndpoint.cs     # API endpoint value object
```

## 🔑 Entity'ler

### TestScenario

Bir test senaryosunu temsil eder.

**Özellikler**:
- `Id`: Benzersiz tanımlayıcı
- `Name`: Senaryo adı
- `ApiEndpoint`: Test edilecek API endpoint'i
- `HttpMethod`: HTTP metodu (GET, POST, vb.)
- `TestCode`: AI tarafından üretilen test kodu
- `Framework`: Test framework'ü (xUnit, NUnit, MSTest)
- `ApiType`: API türü (Rest, Soap)

### TestResult

Bir test çalıştırmasının sonucunu temsil eder.

**Özellikler**:
- `Id`: Benzersiz tanımlayıcı
- `TestScenarioId`: İlişkili senaryo ID'si
- `IsSuccess`: Başarı durumu
- `StatusCode`: HTTP status code
- `ResponseBody`: Response içeriği
- `ExecutionTimeMs`: Çalıştırma süresi
- `ErrorMessage`: Hata mesajı (varsa)

### TestSuite

Test senaryolarını gruplamak için kullanılır.

**Özellikler**:
- `Id`: Benzersiz tanımlayıcı
- `Name`: Suite adı
- `ScenarioIds`: Senaryo ID'leri listesi

## 📋 Prensipler

1. **Bağımsızlık**: Bu katman hiçbir dış bağımlılığa sahip değildir
2. **Saf İş Mantığı**: Teknik detaylar burada bulunmaz
3. **Framework Bağımsız**: .NET'e özel kodlar minimum seviyede

## 🔗 Bağımlılıklar

**Bu katman hiçbir katmana bağımlı değildir!**

## 💡 Kullanım Örneği

```csharp
// Entity oluşturma
var scenario = new TestScenario
{
    Id = Guid.NewGuid(),
    Name = "GetUsers",
    ApiEndpoint = "https://api.example.com/users",
    HttpMethod = "GET",
    Framework = TestFramework.xUnit,
    ApiType = ApiType.Rest,
    CreatedAt = DateTime.UtcNow
};

// Value object kullanımı
var endpoint = new ApiEndpoint("https://api.example.com/users");
```

## 📝 Notlar

- Entity'ler sadece iş kurallarını içermelidir
- Veritabanı veya harici servis referansları burada bulunmamalıdır
- Tüm bağımlılıklar interface'ler üzerinden tanımlanmalıdır
- Value object'ler immutable olmalıdır

## 🔧 Yeni Entity Ekleme

1. `Entities/` klasöründe yeni bir sınıf oluşturun
2. Gerekli özellikleri ekleyin
3. İş kurallarını entity içinde implement edin
4. Gerekirse yeni interface'ler ekleyin

## 📚 Daha Fazla Bilgi

- [Ana README](../../README.md)
- [Application Katmanı](../TestAI.Application/README.md)
