# TestAI.Tests

TestAI projesi için unit test ve integration test projesi.

## 🎯 Amaç

Bu test projesi şunları içerir:
- **Unit Tests**: Domain ve Application katmanları için unit testler
- **Integration Tests**: Infrastructure ve Presentation katmanları için integration testler
- **Test Utilities**: Test helper'ları ve mock'lar

## 📋 Test Stratejisi

### Unit Tests
- Domain entity'leri ve value object'ler
- Application use case'leri (Command/Query handler'lar)
- Domain servisleri

### Integration Tests
- Repository implementasyonları
- API endpoint'leri
- Harici servis entegrasyonları

## 📁 Klasör Yapısı

```
TestAI.Tests/
├── Unit/              # Unit testler
│   ├── Domain/        # Domain testleri
│   └── Application/   # Application testleri
├── Integration/       # Integration testler
│   ├── Infrastructure/# Infrastructure testleri
│   └── Presentation/  # Presentation testleri
└── Helpers/           # Test helper'ları ve utilities
```

## 🧪 Test Çalıştırma

Tüm testleri çalıştırmak için:

```bash
dotnet test
```

Belirli bir test sınıfını çalıştırmak için:

```bash
dotnet test --filter "FullyQualifiedName~TestClassName"
```

Coverage raporu almak için:

```bash
dotnet test /p:CollectCoverage=true
```

## 📦 Önerilen Test Paketleri

- **xUnit**: Test framework
- **Moq**: Mocking framework
- **FluentAssertions**: Assertion library
- **AutoFixture**: Test data generation
- **coverlet.collector**: Code coverage

## 📝 Test Yazım Prensipleri

1. **AAA Pattern**: Arrange, Act, Assert
2. **Test İsimlendirme**: `MethodName_Scenario_ExpectedResult` formatı
3. **Tek Sorumluluk**: Her test tek bir şeyi test etmeli
4. **Bağımsızlık**: Testler birbirinden bağımsız olmalı
5. **Hızlı**: Testler hızlı çalışmalı

## 🔧 Örnek Test Yapısı

```csharp
public class EntityTests
{
    [Fact]
    public void CreateEntity_WithValidData_ShouldSucceed()
    {
        // Arrange
        var entity = new Entity();
        
        // Act
        var result = entity.DoSomething();
        
        // Assert
        result.Should().NotBeNull();
    }
}
```

