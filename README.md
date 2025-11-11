# TestAI

🤖 **AI destekli test otomasyon aracı** - REST ve SOAP API'lerinizi otomatik olarak test edin!

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## 📖 Nedir?

TestAI, yapay zeka kullanarak API test senaryolarını otomatik olarak oluşturan ve çalıştıran bir komut satırı aracıdır. Groq AI ile entegre çalışır ve REST/SOAP API'lerinizi test etmenizi sağlar.

## 🔄 Genel Akış

TestAI'nin nasıl çalıştığını gösteren akış diagramı:

```mermaid
flowchart TD
    A[Kullanıcı Komut Girer] --> B{Komut Tipi?}
    B -->|generate| C[AI ile Test Senaryosu Oluştur]
    B -->|run| D[Test Senaryosunu Çalıştır]
    B -->|list| E[Senaryoları Listele]
    B -->|analyze| F[Sonuçları Analiz Et]
    
    C --> G[Groq AI API]
    G --> H[Test Kodu Üret]
    H --> I[Senaryoyu Kaydet]
    
    D --> J{Paralel mi?}
    J -->|Evet| K[Paralel Çalıştır]
    J -->|Hayır| L[Sıralı Çalıştır]
    K --> M[Test Sonuçlarını Kaydet]
    L --> M
    
    M --> N[Sonuçları Göster]
    F --> O[AI Analiz Raporu]
    
    style A fill:#e1f5ff
    style G fill:#fff4e1
    style M fill:#e8f5e9
```

## ✨ Özellikler

### 🎯 Temel Özellikler
- 🤖 **AI Destekli Test Oluşturma**: Groq AI ile otomatik test senaryoları oluşturun
- 🔄 **REST API Desteği**: RESTful API'lerinizi test edin
- 🔌 **SOAP Desteği**: SOAP/ASMX web servislerinizi test edin
- 🧪 **Çoklu Framework**: xUnit, NUnit, MSTest desteği
- 📊 **AI Analiz**: Test sonuçlarınızı AI ile analiz edin
- 📝 **Çoklu Rapor Formatı**: JSON, HTML ve Console çıktıları

### 🚀 Gelişmiş Özellikler
- 📦 **Test Suite'ler**: İlgili testleri gruplayın ve toplu çalıştırın
- 🔍 **Akıllı Arama**: Senaryolarınızı hızlıca bulun
- 📋 **HTML Raporlar**: Tarayıcıda görüntüleyebileceğiniz görsel raporlar
- 📑 **Senaryo Yönetimi**: Kopyalama, versiyonlama, export/import
- 🌍 **Environment Variables**: Farklı ortamlar için dinamik endpoint'ler
- 📝 **Hazır Şablonlar**: Hızlı başlangıç için hazır test şablonları
- 📊 **Coverage Raporları**: Test kapsamınızı analiz edin
- ⚡ **Paralel Çalıştırma**: Testleri paralel çalıştırarak zamandan tasarruf edin

## 🚀 Hızlı Başlangıç

### 1. Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (v8.0 veya üzeri)
- [Groq API Key](https://console.groq.com/) (ücretsiz hesap açabilirsiniz)

### 2. Kurulum

```bash
# Projeyi klonlayın
git clone <repository-url>
cd TestAI

# Projeyi derleyin
dotnet build
```

### 3. API Anahtarını Ayarlayın

**Yöntem 1: appsettings.json (Önerilen)**

`src/TestAI.Presentation/appsettings.json` dosyasını oluşturun:

```json
{
  "Groq": {
    "ApiKey": "gsk_your-api-key-here"
  }
}
```

**Yöntem 2: Environment Variable**

```bash
export GROQ_API_KEY="gsk_your-api-key-here"
```

### 4. İlk Testinizi Çalıştırın

```bash
# Presentation dizinine gidin
cd src/TestAI.Presentation

# Hızlı test (kaydetmeden)
dotnet run -- execute --endpoint "https://jsonplaceholder.typicode.com/posts/1"
```

## 📖 Kullanım Örnekleri

### Test Senaryosu Oluşturma

```bash
# Basit bir test senaryosu oluşturun
dotnet run -- generate \
  --name "GetUsers" \
  --endpoint "https://api.example.com/users" \
  --framework xUnit

# POST isteği ile test oluşturun
dotnet run -- generate \
  --name "CreateUser" \
  --endpoint "https://api.example.com/users" \
  --method POST \
  --body '{"name":"John","email":"john@example.com"}'
```

### Senaryoları Yönetme

```bash
# Tüm senaryoları listele
dotnet run -- list

# Senaryo detaylarını görüntüle
dotnet run -- show --id <scenario-id>

# Senaryo ara
dotnet run -- search --name "User"
```

### Testleri Çalıştırma

```bash
# Tek senaryo çalıştır
dotnet run -- run --id <scenario-id>

# Tüm senaryoları çalıştır
dotnet run -- run-all

# Paralel çalıştır (daha hızlı!)
dotnet run -- run-all --parallel

# Belirli senaryoları çalıştır
dotnet run -- run-batch --ids "id1,id2,id3" --parallel
```

### Test Suite Kullanımı

```bash
# Suite oluştur
dotnet run -- suite create --name "UserAPISuite"

# Senaryoları suite'e ekle
dotnet run -- suite add --name "UserAPISuite" --ids "id1,id2,id3"

# Suite'i çalıştır
dotnet run -- suite run --name "UserAPISuite" --parallel
```

### Raporlama

```bash
# Test sonuçlarını görüntüle
dotnet run -- results

# HTML rapor oluştur
dotnet run -- report --format html --output report.html

# Coverage raporu
dotnet run -- coverage
```

## 📚 Detaylı Dokümantasyon

- **[🚀 Hızlı Başlangıç](docs/QUICKSTART.md)** - 5 dakikada başlayın
- **[📦 Kurulum Kılavuzu](docs/INSTALLATION.md)** - Detaylı kurulum adımları
- **[📖 Kullanıcı Kılavuzu](docs/USER_GUIDE.md)** - Kapsamlı kullanım rehberi
- **[⌨️ Komut Referansı](docs/COMMANDS.md)** - Tüm komutların detaylı açıklamaları
- **[💡 Örnekler](docs/EXAMPLES.md)** - Pratik kullanım örnekleri

## 🏗️ Proje Yapısı

```
TestAI/
├── src/
│   ├── TestAI.Domain/          # İş mantığı ve entity'ler
│   ├── TestAI.Application/     # Use case'ler ve iş kuralları
│   ├── TestAI.Infrastructure/   # Harici servisler (AI, HTTP, Storage)
│   └── TestAI.Presentation/    # CLI uygulaması (Program.cs)
├── tests/
│   └── TestAI.Tests/           # Unit testler
└── docs/                       # Dokümantasyon
```

## 🎯 Mimari

Proje **Clean Architecture** prensiplerine uygun olarak geliştirilmiştir:

- **Domain**: İş mantığı ve entity'ler (hiçbir katmana bağımlı değil)
- **Application**: Use case'ler ve iş kuralları
- **Infrastructure**: Harici servisler (AI, HTTP, Storage)
- **Presentation**: CLI arayüzü

## 🛠️ Teknolojiler

- **.NET 8** - Modern C# platformu
- **Groq API** - Hızlı AI servisi
- **xUnit/NUnit/MSTest** - Test framework desteği
- **HttpClient** - HTTP istekleri için
- **JSON Storage** - Senaryo ve sonuç saklama

## ❓ Sık Sorulan Sorular

### API anahtarı nasıl alınır?

1. [Groq Console](https://console.groq.com/) adresine gidin
2. Ücretsiz hesap oluşturun
3. API Keys bölümünden yeni bir anahtar oluşturun
4. Anahtarı `appsettings.json` dosyasına ekleyin

### Test senaryoları nerede saklanıyor?

Senaryolar `~/.testai/scenarios.json` dosyasında saklanır. Bu dosya otomatik olarak oluşturulur.

### Paralel çalıştırma ne zaman kullanılmalı?

Çok sayıda test senaryonuz varsa ve bunlar birbirinden bağımsızsa, `--parallel` flag'i ile çalıştırarak zamandan tasarruf edebilirsiniz.

### Hata alıyorum, ne yapmalıyım?

1. API anahtarınızın doğru olduğundan emin olun
2. `.NET 8 SDK` yüklü olduğunu kontrol edin
3. `dotnet build` komutu ile projeyi derleyin
4. Hata mesajını kontrol edin - genellikle açıklayıcıdır

## 🤝 Katkıda Bulunma

Katkılarınızı bekliyoruz! Lütfen [Katkıda Bulunma Kılavuzu](docs/CONTRIBUTING.md) dosyasını okuyun.

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

## 🙏 Teşekkürler

- [Groq](https://groq.com/) - Ücretsiz ve hızlı AI API desteği için
- [.NET](https://dotnet.microsoft.com/) - Güçlü ve modern platform desteği için

## 📞 Destek

Sorularınız veya sorunlarınız için:
- **Issues**: Hata bildirimi ve özellik istekleri
- **Discussions**: Genel sorular ve tartışmalar

---

**Not**: Bu araç test amaçlıdır. Production ortamlarında dikkatli kullanın.
