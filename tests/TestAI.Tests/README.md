# TestAI.Tests

TestAI projesi için unit test projesi.

## 🎯 Bu Proje Ne İşe Yarar?

Bu proje, TestAI'nin tüm katmanlarını test eder. Unit testler ile kod kalitesini ve doğruluğunu garanti eder.

## 📁 Klasör Yapısı

```
TestAI.Tests/
├── Domain/                # Domain katmanı testleri
│   ├── Entities/         # Entity testleri
│   └── ValueObjects/     # Value object testleri
├── Application/          # Application katmanı testleri
│   ├── UseCases/        # Use case testleri
│   └── DTOs/            # DTO testleri
└── Presentation/         # Presentation katmanı testleri
    └── Commands/        # Command handler testleri
```

## 🧪 Test Çalıştırma

### Tüm Testleri Çalıştırma

```bash
# Proje kökünden
cd /path/to/TestAI
dotnet test

# Test projesi dizininden
cd tests/TestAI.Tests
dotnet test
```

### Belirli Testleri Çalıştırma

```bash
# Belirli bir sınıfı test et
dotnet test --filter "FullyQualifiedName~TestScenarioTests"

# Belirli bir metodu test et
dotnet test --filter "FullyQualifiedName~TestScenarioTests.TestScenario_Should_Initialize_With_Default_Values"
```

### Detaylı Çıktı

```bash
# Normal verbosity
dotnet test --verbosity normal

# Detaylı çıktı
dotnet test --verbosity detailed
```

### Code Coverage

```bash
# Coverage topla
dotnet test --collect:"XPlat Code Coverage"

# Coverage raporu oluştur (reportgenerator gerekir)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage" -reporttypes:Html
```

## 📦 Kullanılan Test Kütüphaneleri

- **xUnit**: Test framework
- **Moq**: Mocking framework
- **FluentAssertions**: Okunabilir assertion'lar

## 📝 Test Yazım Prensipleri

### AAA Pattern

Her test üç bölümden oluşur:

```csharp
[Fact]
public void MethodName_Scenario_ExpectedResult()
{
    // Arrange - Hazırlık
    var entity = new TestScenario();
    
    // Act - Eylem
    var result = entity.DoSomething();
    
    // Assert - Doğrulama
    result.Should().NotBeNull();
}
```

### Test İsimlendirme

Format: `MethodName_Scenario_ExpectedResult`

Örnekler:
- `TestScenario_Should_Initialize_With_Default_Values`
- `ExecuteAsync_Should_Return_Success_When_Endpoint_Is_Valid`
- `GenerateTestCode_Should_Throw_Exception_When_ApiKey_Is_Invalid`

## 💡 Örnek Test

```csharp
using FluentAssertions;
using Xunit;

namespace TestAI.Tests.Domain.Entities;

public class TestScenarioTests
{
    [Fact]
    public void TestScenario_Should_Initialize_With_Default_Values()
    {
        // Arrange & Act
        var scenario = new TestScenario();

        // Assert
        scenario.Id.Should().Be(Guid.Empty);
        scenario.Name.Should().BeEmpty();
        scenario.ApiEndpoint.Should().BeEmpty();
    }
}
```

## 🔧 Mock Kullanımı

```csharp
using Moq;

public class UseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_Should_Call_Service()
    {
        // Arrange
        var mockService = new Mock<IAIService>();
        mockService
            .Setup(s => s.GenerateTestCodeAsync(It.IsAny<string>()))
            .ReturnsAsync("test code");
        
        var useCase = new GenerateTestScenarioUseCase(mockService.Object);

        // Act
        var result = await useCase.ExecuteAsync(request);

        // Assert
        mockService.Verify(s => s.GenerateTestCodeAsync(It.IsAny<string>()), Times.Once);
    }
}
```

## 📊 Test Kapsamı

### Domain Katmanı
- ✅ Entity'ler
- ✅ Value Objects
- ✅ Enum'lar

### Application Katmanı
- ✅ Use Case'ler
- ✅ DTO'lar

### Presentation Katmanı
- ✅ Command Handler'lar (kısmi)

## 🎯 Test Hedefleri

- **Code Coverage**: %80+ hedeflenir
- **Unit Test**: Her public metod için test
- **Edge Cases**: Sınır durumları test edilir
- **Error Handling**: Hata durumları test edilir

## 🐛 Sorun Giderme

### Test Çalışmıyor

```bash
# Projeyi temizle
dotnet clean

# Paketleri restore et
dotnet restore

# Tekrar test et
dotnet test
```

### Mock Hatası

Mock setup'larını kontrol edin. `It.IsAny<T>()` kullanarak esnek mock'lar oluşturun.

### FluentAssertions Hatası

`Should()` metodunu kullanmadan önce `using FluentAssertions;` eklediğinizden emin olun.

## 📚 Daha Fazla Bilgi

- [Ana README](../../README.md)
- [xUnit Dokümantasyonu](https://xunit.net/)
- [Moq Dokümantasyonu](https://github.com/moq/moq4)
- [FluentAssertions Dokümantasyonu](https://fluentassertions.com/)
