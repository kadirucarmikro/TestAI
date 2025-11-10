# TestAI

AI destekli test otomasyon aracı - .NET 8 ile geliştirilmiş, platform bağımsız bir uygulama.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## 🚀 Hızlı Başlangıç

```bash
# API anahtarını ayarlayın
export GROQ_API_KEY="your-api-key"

# İlk test senaryosunu oluşturun
dotnet run -- generate \
  --name "MyTest" \
  --endpoint "https://api.example.com/users" \
  --framework xUnit

# Testi çalıştırın
dotnet run -- execute \
  --endpoint "https://api.example.com/users"
```

## ✨ Özellikler

- 🤖 **AI Destekli Test Senaryosu Oluşturma**: Groq API kullanarak otomatik test senaryoları oluşturma
- 🔄 **REST API Test Desteği**: REST API'leri test etme
- 🔌 **SOAP/ASMX Test Desteği**: SOAP servislerini test etme
- 🧪 **Çoklu Test Framework Desteği**: xUnit, NUnit, MSTest
- 📊 **Test Sonuçları Analizi**: AI destekli test sonuçları analizi
- 📝 **Raporlama**: JSON, HTML ve Console çıktı formatları

## Gereksinimler

- .NET 8 SDK
- Groq API Key (ücretsiz tier mevcut)

## Kurulum

1. Projeyi klonlayın:
```bash
git clone <repository-url>
cd TestAI
```

2. Groq API anahtarını yapılandırın:
   - `appsettings.json` dosyasına API anahtarınızı ekleyin:
   ```json
   {
     "Groq": {
       "ApiKey": "your-api-key-here"
     }
   }
   ```
   - Veya `GROQ_API_KEY` environment variable olarak ayarlayın

3. Projeyi derleyin:
```bash
dotnet build
```

## 📖 Dokümantasyon

- **[Hızlı Başlangıç](docs/QUICKSTART.md)** - 5 dakikada başlayın
- **[Kurulum Kılavuzu](docs/INSTALLATION.md)** - Detaylı kurulum adımları
- **[Kullanıcı Kılavuzu](docs/USER_GUIDE.md)** - Kapsamlı kullanım rehberi
- **[Komut Referansı](docs/COMMANDS.md)** - Tüm komutların detaylı açıklamaları
- **[Örnekler](docs/EXAMPLES.md)** - Pratik kullanım örnekleri

## 🎯 Kullanım

### Test Senaryosu Oluşturma

```bash
dotnet run -- generate \
  --name "MyTest" \
  --endpoint "https://api.example.com/users" \
  --framework xUnit \
  --api-type Rest
```

### Test Çalıştırma

```bash
dotnet run -- execute \
  --endpoint "https://api.example.com/users" \
  --method GET \
  --api-type Rest
```

### Test Sonuçlarını Analiz Etme

```bash
dotnet run -- analyze
```

### Test Senaryosunu Güncelleme

```bash
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Add timeout handling"
```

## Proje Yapısı

```
TestAI/
├── src/
│   ├── TestAI.Domain/          # Domain entities ve interfaces
│   ├── TestAI.Application/      # Use cases ve business logic
│   ├── TestAI.Infrastructure/   # External services (AI, HTTP, SOAP)
│   └── TestAI.Presentation/     # CLI uygulaması
└── tests/
    └── TestAI.Tests/            # Unit testler
```

## Mimari

Proje Clean Architecture prensiplerine uygun olarak geliştirilmiştir:

- **Domain**: Core business entities ve interfaces
- **Application**: Use cases ve business logic
- **Infrastructure**: External services implementasyonları
- **Presentation**: CLI ve kullanıcı arayüzü

## Teknolojiler

- .NET 8
- Groq API (AI servisi)
- xUnit, NUnit, MSTest
- HttpClient / RestSharp
- System.ServiceModel (SOAP)

## 🤝 Katkıda Bulunma

Katkılarınızı bekliyoruz! Lütfen [Katkıda Bulunma Kılavuzu](docs/CONTRIBUTING.md) dosyasını okuyun.

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

## 🙏 Teşekkürler

- [Groq](https://groq.com/) - Ücretsiz AI API desteği için
- [.NET](https://dotnet.microsoft.com/) - Güçlü platform desteği için

## 📞 Destek

Sorularınız veya sorunlarınız için:
- [Issues](https://github.com/your-repo/issues) - Hata bildirimi ve özellik istekleri
- [Discussions](https://github.com/your-repo/discussions) - Genel sorular ve tartışmalar
