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
- 📦 **Test Suite/Grupları**: İlgili senaryoları gruplama ve toplu çalıştırma
- 🔍 **Senaryo Arama/Filtreleme**: Hızlı senaryo bulma
- 🌍 **Environment Variables**: Dinamik endpoint'ler için değişken desteği
- 📚 **Senaryo Versiyonlama**: Senaryo geçmişi ve geri dönme
- 📊 **Test Coverage**: Kapsamlı test coverage raporları

## 📚 Temel Kavramlar

### Test Senaryosu Yaşam Döngüsü

```mermaid
stateDiagram-v2
    [*] --> Oluşturuldu: generate komutu
    Oluşturuldu --> Kaydedildi: Save
    Kaydedildi --> Çalıştırıldı: run komutu
    Çalıştırıldı --> SonuçKaydedildi: Test sonucu
    SonuçKaydedildi --> Güncellendi: update komutu
    Güncellendi --> VersiyonKaydedildi: Otomatik versiyon
    VersiyonKaydedildi --> Çalıştırıldı
    Çalıştırıldı --> AnalizEdildi: analyze komutu
    AnalizEdildi --> [*]
    
    note right of Güncellendi
        Her güncelleme
        otomatik versiyon
        oluşturur
    end note
```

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

**İşlem Akışı:**

```mermaid
sequenceDiagram
    participant U as Kullanıcı
    participant C as CLI
    participant A as Application
    participant AI as Groq AI
    participant S as Storage
    
    U->>C: generate --name --endpoint
    C->>A: GenerateTestScenarioUseCase
    A->>AI: Test kodu üret
    AI-->>A: Test kodu
    A->>A: TestScenario oluştur
    A-->>C: TestScenario + Kod
    C->>S: Senaryoyu kaydet
    S-->>C: Başarılı
    C-->>U: Senaryo ID + Kod
```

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

### 2. Senaryo Yönetimi

#### list - Senaryoları Listeleme

Tüm kaydedilmiş test senaryolarını listeler.

```bash
# Tüm senaryoları listele
dotnet run -- list

# Filtreleme ile
dotnet run -- list --filter "name:User"
```

#### search - Senaryo Arama

Senaryoları isme veya endpoint'e göre arar.

```bash
dotnet run -- search --name "User"
dotnet run -- search --name "User" --endpoint "https://api.example.com"
```

#### show - Senaryo Detayları

Belirli bir senaryonun detaylarını gösterir.

```bash
dotnet run -- show --id "12345678-1234-1234-1234-123456789012"
```

#### copy - Senaryo Kopyalama

Mevcut bir senaryoyu kopyalar.

```bash
dotnet run -- copy --id "12345678-1234-1234-1234-123456789012" --name "UserTestCopy"
```

#### delete - Senaryo Silme

Bir senaryoyu siler.

```bash
dotnet run -- delete --id "12345678-1234-1234-1234-123456789012"
```

### 3. Test Çalıştırma

#### run - Kaydedilmiş Senaryo Çalıştırma

Kaydedilmiş bir test senaryosunu çalıştırır.

```bash
dotnet run -- run --id "12345678-1234-1234-1234-123456789012"
```

#### run-all - Tüm Senaryoları Çalıştırma

Tüm kaydedilmiş senaryoları çalıştırır.

**Çalıştırma Akışı:**

```mermaid
flowchart TD
    A[run-all Komutu] --> B{Paralel mi?}
    B -->|Evet| C[Senaryoları Paralel Çalıştır]
    B -->|Hayır| D[Senaryoları Sıralı Çalıştır]
    
    C --> E[Task.WhenAll]
    E --> F[Her Senaryo için Executor]
    F --> G[HTTP İsteği]
    G --> H[Sonuç Toplama]
    
    D --> I[For Loop]
    I --> J[Senaryo 1 Çalıştır]
    J --> K[Senaryo 2 Çalıştır]
    K --> L[Senaryo N Çalıştır]
    L --> H
    
    H --> M[Sonuçları Kaydet]
    M --> N[Özet Rapor Göster]
    
    style C fill:#e8f5e9
    style D fill:#fff9c4
    style H fill:#e1f5ff
```

```bash
# Sıralı çalıştırma
dotnet run -- run-all

# Paralel çalıştırma (daha hızlı!)
dotnet run -- run-all --parallel
```

**Paralel Çalıştırma Ne Zaman Kullanılır?**
- Çok sayıda test senaryonuz varsa
- Testler birbirinden bağımsızsa
- Zamandan tasarruf etmek istiyorsanız

#### run-batch - Toplu Çalıştırma

Belirtilen senaryoları toplu olarak çalıştırır.

```bash
# Sıralı çalıştırma
dotnet run -- run-batch --ids "id1,id2,id3"

# Paralel çalıştırma
dotnet run -- run-batch --ids "id1,id2,id3" --parallel
```

#### execute - Hızlı Test

Test senaryosunu kaydetmeden hızlıca çalıştırır.

```bash
dotnet run -- execute --endpoint "https://api.example.com/users"
```

### 4. Test Suite Yönetimi

Test suite'leri, ilgili senaryoları gruplamak için kullanılır.

#### suite create - Suite Oluşturma

```bash
dotnet run -- suite create --name "UserAPISuite" --description "User API tests"
```

#### suite add - Senaryo Ekleme

```bash
dotnet run -- suite add --name "UserAPISuite" --ids "id1,id2,id3"
```

#### suite run - Suite Çalıştırma

Suite içindeki tüm senaryoları çalıştırır.

```bash
# Sıralı çalıştırma
dotnet run -- suite run --name "UserAPISuite"

# Paralel çalıştırma
dotnet run -- suite run --name "UserAPISuite" --parallel
```

#### suite list - Suite Listeleme

```bash
dotnet run -- suite list
```

#### suite show - Suite Detayları

```bash
dotnet run -- suite show --name "UserAPISuite"
```

#### suite delete - Suite Silme

```bash
dotnet run -- suite delete --name "UserAPISuite"
```

### 5. Raporlama

#### results - Test Sonuçları

Test sonuçlarını görüntüler.

```bash
# Tüm sonuçlar
dotnet run -- results

# Belirli senaryo için
dotnet run -- results --id "12345678-1234-1234-1234-123456789012"
```

#### report - HTML Rapor

HTML formatında görsel test raporu oluşturur.

```bash
dotnet run -- report --format html --output report.html
```

#### coverage - Coverage Raporu

Test coverage raporu oluşturur.

```bash
dotnet run -- coverage --output coverage.txt
```

### 6. Test Sonuçlarını Analiz Etme (analyze)

AI kullanarak test sonuçlarını analiz eder ve öneriler sunar.

**Kullanım:**
```bash
dotnet run -- analyze
```

### 7. Test Senaryosunu Güncelleme (update)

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

**İşlem Akışı:**

```mermaid
flowchart TD
    A[API Endpoint Belirle] --> B[generate Komutu]
    B --> C[AI Test Kodu Üret]
    C --> D[Senaryo Kaydedildi]
    D --> E[run Komutu]
    E --> F[HTTP İsteği Gönder]
    F --> G{Başarılı mı?}
    G -->|Evet| H[Sonuç Kaydet]
    G -->|Hayır| I[Hata Logla]
    H --> J[Sonuçları Görüntüle]
    I --> J
    
    style A fill:#e1f5ff
    style C fill:#fff4e1
    style H fill:#e8f5e9
    style I fill:#ffebee
```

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

### Senaryo 4: Test Suite Oluşturma ve Çalıştırma

**Suite İşlem Akışı:**

```mermaid
flowchart LR
    A[suite create] --> B[Suite Oluştur]
    B --> C[suite add]
    C --> D[Senaryoları Ekle]
    D --> E[suite run]
    E --> F{Paralel mi?}
    F -->|Evet| G[Paralel Çalıştır]
    F -->|Hayır| H[Sıralı Çalıştır]
    G --> I[Sonuçları Topla]
    H --> I
    I --> J[Özet Rapor]
    
    style B fill:#e1f5ff
    style D fill:#f3e5f5
    style G fill:#e8f5e9
    style J fill:#fff4e1
```

```bash
# Senaryoları oluştur
dotnet run -- generate --name "GetUserTest" --endpoint "https://api.example.com/users/1"
dotnet run -- generate --name "CreateUserTest" --endpoint "https://api.example.com/users" --method POST

# Suite oluştur
dotnet run -- suite create --name "UserAPISuite" --description "User API test suite"

# Senaryoları ekle (ID'leri list komutundan alın)
dotnet run -- suite add --name "UserAPISuite" --ids "id1,id2"

# Suite'i çalıştır (paralel modda - daha hızlı!)
dotnet run -- suite run --name "UserAPISuite" --parallel
```

### Senaryo 5: Environment Variables ile Dinamik Testler

```bash
# Environment variable ayarla
dotnet run -- env set --name API_BASE_URL --value "https://api.example.com"

# Senaryo oluştur (variable kullan)
dotnet run -- generate \
  --name "DynamicUserTest" \
  --endpoint "${API_BASE_URL}/users"

# Test çalıştır (variable otomatik çözümlenir)
dotnet run -- run --id <scenario-id>
```

### Senaryo 6: Senaryo Versiyonlama

```bash
# Senaryo oluştur
dotnet run -- generate --name "MyTest" --endpoint "https://api.example.com/test"

# Senaryoyu güncelle (otomatik versiyon kaydedilir)
dotnet run -- update --id <scenario-id> --changes "Add timeout handling"

# Versiyonları görüntüle
dotnet run -- version list --id <scenario-id>

# Versiyon detaylarını görüntüle
dotnet run -- version show --id <scenario-id> --version 1

# Eski versiyona geri dön
dotnet run -- version restore --id <scenario-id> --version 1
```

### Senaryo 7: Şablon Kullanımı

Hazır şablonlardan hızlıca senaryo oluşturma:

```bash
# Mevcut şablonları listele
dotnet run -- template list

# Şablondan senaryo oluştur
dotnet run -- template generate \
  --template REST_GET \
  --name "UserAPITest" \
  --endpoint "https://api.example.com/users"
```

### Senaryo 8: Coverage Raporu

Test kapsamınızı analiz edin:

```bash
# Coverage raporu oluştur
dotnet run -- coverage --output coverage.txt

# Raporu görüntüle
cat coverage.txt
```

## 🚀 İleri Seviye Özellikler

### Export/Import

Senaryoları JSON formatında dışa aktarabilir ve içe aktarabilirsiniz.

```bash
# Senaryoları dışa aktar
dotnet run -- export --file scenarios.json

# Senaryoları içe aktar
dotnet run -- import --file scenarios.json
```

### Environment Variables

Farklı ortamlar için dinamik endpoint'ler kullanabilirsiniz.

```bash
# Environment variable ayarla
dotnet run -- env set --name API_BASE_URL --value "https://api.example.com"

# Senaryolarda kullanım
dotnet run -- generate \
  --name "DynamicTest" \
  --endpoint "${API_BASE_URL}/users"
```

Senaryolarda `${VARIABLE_NAME}` formatında kullanılabilir.

### Senaryo Şablonları

Hazır şablonlardan hızlıca senaryo oluşturabilirsiniz.

```bash
# Mevcut şablonları listele
dotnet run -- template list

# Şablondan senaryo oluştur
dotnet run -- template generate \
  --template REST_GET \
  --name "UserAPITest" \
  --endpoint "https://api.example.com/users"
```

### Senaryo Versiyonlama

Senaryo değişikliklerini takip edebilir ve geri dönebilirsiniz.

```bash
# Versiyonları listele
dotnet run -- version list --id "12345678-1234-1234-1234-123456789012"

# Versiyon detayları
dotnet run -- version show --id "12345678-1234-1234-1234-123456789012" --version 1

# Versiyona geri dön
dotnet run -- version restore --id "12345678-1234-1234-1234-123456789012" --version 1
```

**Not:** `update` komutu kullanıldığında otomatik olarak versiyon kaydedilir.

### Farklı Test Framework'leri

Her framework'ün kendine özgü avantajları vardır:

- **xUnit**: Modern, esnek, geniş topluluk desteği
- **NUnit**: Klasik, kararlı, geniş özellik seti
- **MSTest**: Visual Studio ile entegre, Microsoft desteği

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

Senaryoları JSON formatında export edebilirsiniz:

```bash
dotnet run -- export --file scenarios.json
```

### HTML Raporu

HTML formatında görsel test raporu oluşturabilirsiniz:

```bash
dotnet run -- report --format html --output report.html
```

Tarayıcıda açarak detaylı sonuçları görüntüleyebilirsiniz.

### Coverage Raporu

Test coverage raporu oluşturabilirsiniz:

```bash
dotnet run -- coverage --output coverage.txt
```

Rapor şunları içerir:
- Toplam senaryo sayısı
- Test edilen/edilmeyen senaryolar
- Coverage yüzdesi
- Başarı oranı
- Framework ve API türü dağılımları

## 🔒 Güvenlik Notları

1. **API Anahtarları**: `appsettings.json` dosyasını Git'e commit etmeyin
2. **Sensitive Data**: Request body'lerde hassas bilgiler kullanmayın
3. **HTTPS**: Mümkün olduğunca HTTPS endpoint'leri kullanın

## 📞 Destek

- [Örnekler](docs/EXAMPLES.md) - Daha fazla kullanım örneği
- [Komut Referansı](docs/COMMANDS.md) - Detaylı komut açıklamaları
- [Hızlı Başlangıç](docs/QUICKSTART.md) - Hızlı başlangıç rehberi

