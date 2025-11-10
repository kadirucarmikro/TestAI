# TestAI - Kullanıcı Kılavuzu

TestAI'yi etkili bir şekilde kullanmak için kapsamlı kılavuz.

## 📖 İçindekiler

1. [Giriş](#giriş)
2. [Temel Kavramlar](#temel-kavramlar)
3. [Komutlar](#komutlar)
4. [Kullanım Senaryoları](#kullanım-senaryoları)
5. [İleri Seviye Özellikler](#ileri-seviye-özellikler)
6. [Sorun Giderme](#sorun-giderme)

## 🎯 Giriş

TestAI, yapay zeka destekli bir test otomasyon aracıdır. REST API ve SOAP servisleri için otomatik test senaryoları oluşturmanıza, çalıştırmanıza ve analiz etmenize olanak sağlar.

### Ana Özellikler

- 🤖 **AI Destekli Test Oluşturma**: Groq AI ile otomatik test senaryoları
- 🔄 **REST & SOAP Desteği**: Her iki API türü için test desteği
- 🧪 **Çoklu Framework**: xUnit, NUnit, MSTest desteği
- 📊 **Akıllı Analiz**: Test sonuçlarını AI ile analiz etme
- 📝 **Detaylı Raporlama**: JSON, HTML ve Console çıktıları

## 📚 Temel Kavramlar

### Test Senaryosu (Test Scenario)

Bir test senaryosu, test edilecek API endpoint'i, HTTP metodu, request body ve diğer parametreleri içeren bir yapılandırmadır.

**Özellikler:**
- API endpoint URL'i
- HTTP metodu (GET, POST, PUT, DELETE, vb.)
- Request body (isteğe bağlı)
- Headers (isteğe bağlı)
- Test framework seçimi (xUnit, NUnit, MSTest)

### Test Sonucu (Test Result)

Test çalıştırıldığında oluşan sonuç bilgileri:

- Başarı durumu (Success/Failure)
- HTTP status code
- Response body
- Execution time
- Hata mesajları (varsa)

### API Türleri

**REST API**: Modern web servisleri için standart HTTP tabanlı API'ler
**SOAP/ASMX**: XML tabanlı eski web servis protokolü

## 🛠️ Komutlar

### 1. Test Senaryosu Oluşturma (generate)

AI kullanarak yeni bir test senaryosu oluşturur.

**Temel Kullanım:**
```bash
dotnet run -- generate --name "MyTest" --endpoint "https://api.example.com/users"
```

**Tüm Parametreler:**
```bash
dotnet run -- generate \
  --name "TestScenarioName" \           # Zorunlu: Test senaryosu adı
  --endpoint "https://api.example.com" \ # Zorunlu: API endpoint URL'i
  --framework xUnit \                    # Opsiyonel: xUnit, NUnit, MSTest (varsayılan: xUnit)
  --api-type Rest \                      # Opsiyonel: Rest veya Soap (varsayılan: Rest)
  --method GET \                         # Opsiyonel: HTTP metodu (varsayılan: GET)
  --body '{"key":"value"}' \             # Opsiyonel: Request body (JSON)
  --description "Test açıklaması"       # Opsiyonel: Senaryo açıklaması
```

**Örnekler:**

REST API için xUnit testi:
```bash
dotnet run -- generate \
  --name "GetUserTest" \
  --endpoint "https://jsonplaceholder.typicode.com/users/1" \
  --framework xUnit \
  --api-type Rest \
  --method GET
```

POST isteği ile test:
```bash
dotnet run -- generate \
  --name "CreateUserTest" \
  --endpoint "https://api.example.com/users" \
  --method POST \
  --body '{"name":"John","email":"john@example.com"}' \
  --framework NUnit
```

SOAP servisi için test:
```bash
dotnet run -- generate \
  --name "SoapServiceTest" \
  --endpoint "https://example.com/Service.asmx" \
  --api-type Soap \
  --framework MSTest
```

### 2. Test Çalıştırma (execute)

Oluşturulan test senaryosunu veya hızlı bir testi çalıştırır.

**Temel Kullanım:**
```bash
dotnet run -- execute --endpoint "https://api.example.com/users"
```

**Tüm Parametreler:**
```bash
dotnet run -- execute \
  --endpoint "https://api.example.com" \ # Zorunlu: API endpoint URL'i
  --api-type Rest \                       # Opsiyonel: Rest veya Soap (varsayılan: Rest)
  --method GET \                          # Opsiyonel: HTTP metodu (varsayılan: GET)
  --body '{"key":"value"}'                # Opsiyonel: Request body (JSON)
```

**Örnekler:**

Basit GET isteği:
```bash
dotnet run -- execute \
  --endpoint "https://jsonplaceholder.typicode.com/posts/1" \
  --method GET
```

POST isteği:
```bash
dotnet run -- execute \
  --endpoint "https://api.example.com/users" \
  --method POST \
  --body '{"name":"Test User","email":"test@example.com"}'
```

### 3. Test Sonuçlarını Analiz Etme (analyze)

AI kullanarak test sonuçlarını analiz eder ve öneriler sunar.

**Kullanım:**
```bash
dotnet run -- analyze
```

**Not**: Şu anda bu komut örnek verilerle çalışmaktadır. Gelecek sürümlerde dosyadan veya veritabanından sonuç okuma desteği eklenecektir.

### 4. Test Senaryosunu Güncelleme (update)

Mevcut bir test senaryosunu AI ile günceller.

**Kullanım:**
```bash
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Add timeout handling and retry logic"
```

**Parametreler:**
- `--id`: Güncellenecek test senaryosunun GUID'i (zorunlu)
- `--changes`: Yapılacak değişikliklerin açıklaması (zorunlu)

## 💡 Kullanım Senaryoları

### Senaryo 1: Yeni Bir REST API'yi Test Etme

1. **Test senaryosu oluşturun:**
```bash
dotnet run -- generate \
  --name "UserApiTests" \
  --endpoint "https://api.example.com/users" \
  --framework xUnit \
  --description "User API endpoint tests"
```

2. **Oluşturulan test kodunu inceleyin** ve gerekirse düzenleyin

3. **Testi çalıştırın:**
```bash
dotnet run -- execute \
  --endpoint "https://api.example.com/users" \
  --method GET
```

### Senaryo 2: SOAP Servisi Test Etme

```bash
# Test oluştur
dotnet run -- generate \
  --name "SoapServiceTest" \
  --endpoint "https://example.com/Service.asmx" \
  --api-type Soap \
  --framework MSTest

# Test çalıştır
dotnet run -- execute \
  --endpoint "https://example.com/Service.asmx" \
  --api-type Soap
```

### Senaryo 3: POST İsteği ile Veri Gönderme

```bash
dotnet run -- generate \
  --name "CreateOrderTest" \
  --endpoint "https://api.example.com/orders" \
  --method POST \
  --body '{"productId":123,"quantity":2,"customerId":456}' \
  --framework NUnit
```

## 🚀 İleri Seviye Özellikler

### Özel Headers Ekleme

Test senaryosu oluştururken headers eklemek için, oluşturulan test kodunu düzenleyebilirsiniz. Gelecek sürümlerde CLI üzerinden header desteği eklenecektir.

### Farklı Test Framework'leri

Her framework'ün kendine özgü avantajları vardır:

- **xUnit**: Modern, esnek, geniş topluluk desteği
- **NUnit**: Klasik, kararlı, geniş özellik seti
- **MSTest**: Visual Studio ile entegre, Microsoft desteği

### Batch Test Execution

Birden fazla testi sırayla çalıştırmak için script kullanabilirsiniz:

```bash
#!/bin/bash
dotnet run -- execute --endpoint "https://api.example.com/users/1"
dotnet run -- execute --endpoint "https://api.example.com/users/2"
dotnet run -- execute --endpoint "https://api.example.com/users/3"
```

## 🐛 Sorun Giderme

### Problem: "Groq API key not found"

**Çözüm:**
1. `appsettings.json` dosyasında API anahtarını kontrol edin
2. Environment variable'ı kontrol edin: `echo $GROQ_API_KEY`
3. Terminal'i yeniden başlatın

### Problem: "Failed to generate test code"

**Olası Nedenler:**
- API anahtarı geçersiz veya süresi dolmuş
- Groq API rate limit'e takıldınız
- İnternet bağlantısı sorunu

**Çözüm:**
1. API anahtarınızı kontrol edin
2. Birkaç dakika bekleyip tekrar deneyin
3. İnternet bağlantınızı kontrol edin

### Problem: "Test execution failed"

**Olası Nedenler:**
- API endpoint'i erişilebilir değil
- Yanlış HTTP metodu
- Request body formatı hatalı

**Çözüm:**
1. Endpoint URL'ini tarayıcıda test edin
2. HTTP metodunu kontrol edin
3. Request body JSON formatını doğrulayın

### Problem: "Build failed"

**Çözüm:**
```bash
dotnet clean
dotnet restore
dotnet build
```

## 📊 Çıktı Formatları

### Console Çıktısı

Test çalıştırıldığında console'da şu bilgiler görüntülenir:
- Test durumu (Success/Failure)
- HTTP status code
- Execution time
- Response body (varsa)
- Hata mesajları (varsa)

### JSON Raporu

Gelecek sürümlerde JSON formatında rapor export özelliği eklenecektir.

### HTML Raporu

Gelecek sürümlerde HTML formatında görsel rapor özelliği eklenecektir.

## 🔒 Güvenlik Notları

1. **API Anahtarları**: `appsettings.json` dosyasını Git'e commit etmeyin
2. **Sensitive Data**: Request body'lerde hassas bilgiler kullanmayın
3. **HTTPS**: Mümkün olduğunca HTTPS endpoint'leri kullanın

## 📞 Destek

- [Örnekler](docs/EXAMPLES.md) - Daha fazla kullanım örneği
- [Komut Referansı](docs/COMMANDS.md) - Detaylı komut açıklamaları
- [Hızlı Başlangıç](docs/QUICKSTART.md) - Hızlı başlangıç rehberi

