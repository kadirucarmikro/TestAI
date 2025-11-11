# TestAI - Komut Referansı

TestAI'nin tüm komutları ve parametrelerinin detaylı referansı.

## 📋 Genel Kullanım

```bash
dotnet run -- <command> [options]
```

Komutlar çalıştırılmadan önce `dotnet run --` öneki kullanılmalıdır.

## 🔄 Komut İşleme Akışı

```mermaid
flowchart TD
    A[Kullanıcı Komut Girer] --> B[Program.cs]
    B --> C[CommandRouter]
    C --> D{Komut Bulundu mu?}
    D -->|Hayır| E[Hata Mesajı]
    D -->|Evet| F[CommandHandler Seç]
    F --> G[Handler.ExecuteAsync]
    G --> H{Handler Tipi?}
    
    H -->|generate| I[GenerateCommandHandler]
    H -->|run| J[RunCommandHandler]
    H -->|list| K[ListCommandHandler]
    H -->|analyze| L[AnalyzeCommandHandler]
    
    I --> M[UseCase Çağır]
    J --> M
    L --> M
    
    M --> N[Sonuç Döndür]
    N --> O[Kullanıcıya Göster]
    
    style A fill:#e1f5ff
    style C fill:#f3e5f5
    style M fill:#e8f5e9
    style O fill:#fff4e1
```

## 🔧 Temel Komutlar

### generate

AI kullanarak yeni bir test senaryosu oluşturur.

**İşlem Akışı:**

```mermaid
sequenceDiagram
    participant U as Kullanıcı
    participant H as GenerateHandler
    participant UC as GenerateUseCase
    participant AI as Groq AI
    participant S as Storage
    
    U->>H: generate --name --endpoint
    H->>H: Parametreleri Parse Et
    H->>UC: ExecuteAsync(Request)
    UC->>AI: GenerateTestCodeAsync()
    AI-->>UC: Test Kodu
    UC->>UC: TestScenario Oluştur
    UC-->>H: Response (Scenario + Code)
    H->>S: SaveAsync(Scenario)
    S-->>H: Başarılı
    H-->>U: Senaryo ID + Kod
```

**Sözdizimi:**
```bash
dotnet run -- generate --name <name> --endpoint <url> [options]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Test senaryosu adı | `"UserApiTest"` |
| `--endpoint` | API endpoint URL'i | `"https://api.example.com/users"` |

**Opsiyonel Parametreler:**

| Parametre | Varsayılan | Açıklama | Geçerli Değerler |
|-----------|------------|----------|------------------|
| `--framework` | `xUnit` | Test framework'ü | `xUnit`, `NUnit`, `MSTest` |
| `--api-type` | `Rest` | API türü | `Rest`, `Soap` |
| `--method` | `GET` | HTTP metodu | `GET`, `POST`, `PUT`, `DELETE`, `PATCH` |
| `--body` | - | Request body (JSON) | Geçerli JSON string |
| `--description` | `""` | Senaryo açıklaması | Herhangi bir string |

**Örnekler:**

```bash
# Basit GET isteği
dotnet run -- generate \
  --name "GetUsers" \
  --endpoint "https://api.example.com/users"

# POST isteği ile body
dotnet run -- generate \
  --name "CreateUser" \
  --endpoint "https://api.example.com/users" \
  --method POST \
  --body '{"name":"John","email":"john@example.com"}'

# NUnit framework ile
dotnet run -- generate \
  --name "UserTests" \
  --endpoint "https://api.example.com/users" \
  --framework NUnit

# SOAP servisi
dotnet run -- generate \
  --name "SoapTest" \
  --endpoint "https://example.com/Service.asmx" \
  --api-type Soap \
  --framework MSTest
```

---

### list

Tüm test senaryolarını listeler.

**Sözdizimi:**
```bash
dotnet run -- list [--filter <criteria>]
```

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--filter` | Filtreleme kriteri | `"name:User"`, `"framework:xUnit"` |

**Örnekler:**

```bash
# Tüm senaryoları listele
dotnet run -- list

# İsme göre filtrele
dotnet run -- list --filter "name:User"

# Framework'e göre filtrele
dotnet run -- list --filter "framework:xUnit"
```

---

### search

Senaryoları arama.

**Sözdizimi:**
```bash
dotnet run -- search --name <name> [--endpoint <url>]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Aranacak isim (kısmi eşleşme) | `"User"` |

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--endpoint` | Endpoint'e göre filtrele | `"https://api.example.com"` |

**Örnekler:**

```bash
# İsme göre arama
dotnet run -- search --name "User"

# İsim ve endpoint'e göre arama
dotnet run -- search --name "User" --endpoint "https://api.example.com"
```

---

### show

Test senaryosu detaylarını gösterir.

**Sözdizimi:**
```bash
dotnet run -- show --id <guid>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Senaryo GUID'i | `"12345678-1234-1234-1234-123456789012"` |

**Örnek:**

```bash
dotnet run -- show --id "12345678-1234-1234-1234-123456789012"
```

---

### run

Kaydedilmiş bir test senaryosunu çalıştırır.

**Çalıştırma Akışı:**

```mermaid
flowchart TD
    A[run --id] --> B[ID'yi Parse Et]
    B --> C[Senaryoyu Bul]
    C --> D{Senaryo Var mı?}
    D -->|Hayır| E[Hata Mesajı]
    D -->|Evet| F[ExecuteTestUseCase]
    F --> G{API Tipi?}
    G -->|REST| H[RestApiExecutor]
    G -->|SOAP| I[SoapApiExecutor]
    H --> J[HTTP İsteği Gönder]
    I --> K[SOAP İsteği Gönder]
    J --> L[Sonuç Al]
    K --> L
    L --> M[TestResult Oluştur]
    M --> N[Sonucu Kaydet]
    N --> O[Kullanıcıya Göster]
    
    style F fill:#e8f5e9
    style H fill:#e1f5ff
    style I fill:#fff4e1
    style O fill:#f3e5f5
```

**Sözdizimi:**
```bash
dotnet run -- run --id <guid>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Senaryo GUID'i | `"12345678-1234-1234-1234-123456789012"` |

**Örnek:**

```bash
dotnet run -- run --id "12345678-1234-1234-1234-123456789012"
```

---

### run-all

Tüm kaydedilmiş test senaryolarını çalıştırır.

**Sözdizimi:**
```bash
dotnet run -- run-all [--parallel]
```

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--parallel` | Senaryoları paralel çalıştırır (daha hızlı) | - |

**Örnekler:**

```bash
# Sıralı çalıştırma
dotnet run -- run-all

# Paralel çalıştırma (önerilen - daha hızlı!)
dotnet run -- run-all --parallel
```

**Çıktı:**
- Her senaryo için sonuç özeti
- Toplam başarı/başarısızlık sayısı
- Toplam çalıştırma süresi
- Paralel modda çalıştırıldıysa "Mode: Parallel Execution" bilgisi

**Performans İpucu:**
Paralel çalıştırma, özellikle çok sayıda test senaryonuz varsa önemli ölçüde zaman tasarrufu sağlar. Testler birbirinden bağımsızsa `--parallel` flag'ini kullanmanız önerilir.

---

### run-batch

Belirtilen senaryoları toplu olarak çalıştırır.

**Sözdizimi:**
```bash
dotnet run -- run-batch --ids <id1,id2,id3> [--parallel]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--ids` | Virgülle ayrılmış GUID listesi | `"id1,id2,id3"` |

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--parallel` | Senaryoları paralel çalıştırır (daha hızlı) | - |

**Örnekler:**

```bash
# Sıralı çalıştırma
dotnet run -- run-batch --ids "id1,id2,id3"

# Paralel çalıştırma (önerilen)
dotnet run -- run-batch --ids "id1,id2,id3" --parallel
```

---

### execute

Test senaryosunu kaydetmeden hızlıca çalıştırır.

**Sözdizimi:**
```bash
dotnet run -- execute --endpoint <url> [options]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--endpoint` | API endpoint URL'i | `"https://api.example.com/users"` |

**Opsiyonel Parametreler:**

| Parametre | Varsayılan | Açıklama | Geçerli Değerler |
|-----------|------------|----------|------------------|
| `--api-type` | `Rest` | API türü | `Rest`, `Soap` |
| `--method` | `GET` | HTTP metodu | `GET`, `POST`, `PUT`, `DELETE`, `PATCH` |
| `--body` | - | Request body (JSON) | Geçerli JSON string |

**Örnekler:**

```bash
# Basit GET isteği
dotnet run -- execute \
  --endpoint "https://jsonplaceholder.typicode.com/posts/1"

# POST isteği
dotnet run -- execute \
  --endpoint "https://api.example.com/users" \
  --method POST \
  --body '{"name":"Test User"}'
```

---

### delete

Test senaryosunu siler.

**Sözdizimi:**
```bash
dotnet run -- delete --id <guid>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Senaryo GUID'i | `"12345678-1234-1234-1234-123456789012"` |

**Örnek:**

```bash
dotnet run -- delete --id "12345678-1234-1234-1234-123456789012"
```

---

### copy

Test senaryosunu kopyalar.

**Sözdizimi:**
```bash
dotnet run -- copy --id <guid> --name <new-name>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Kopyalanacak senaryo GUID'i | `"12345678-1234-1234-1234-123456789012"` |
| `--name` | Yeni senaryo adı | `"UserTestCopy"` |

**Örnek:**

```bash
dotnet run -- copy --id "12345678-1234-1234-1234-123456789012" --name "UserTestCopy"
```

---

### update

Mevcut bir test senaryosunu AI ile günceller.

**Sözdizimi:**
```bash
dotnet run -- update --id <guid> --changes <description>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Test senaryosu GUID'i | `"12345678-1234-1234-1234-123456789012"` |
| `--changes` | Yapılacak değişikliklerin açıklaması | `"Add timeout handling"` |

**Örnekler:**

```bash
# Timeout ekleme
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Add 30 second timeout to HTTP requests"

# Retry logic ekleme
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Add retry logic for failed requests with exponential backoff"
```

---

### results

Test sonuçlarını görüntüler.

**Sözdizimi:**
```bash
dotnet run -- results [--id <guid>]
```

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Belirli bir senaryo için sonuçlar | `"12345678-1234-1234-1234-123456789012"` |

**Örnekler:**

```bash
# Tüm sonuçları göster
dotnet run -- results

# Belirli senaryo için sonuçlar
dotnet run -- results --id "12345678-1234-1234-1234-123456789012"
```

---

### analyze

Test sonuçlarını AI kullanarak analiz eder.

**Sözdizimi:**
```bash
dotnet run -- analyze
```

**Örnek:**

```bash
dotnet run -- analyze
```

**Çıktı:**
- Başarı oranı analizi
- Performans analizi
- Hata desenleri
- İyileştirme önerileri

---

## 📦 Test Suite Komutları

### suite create

Yeni bir test suite oluşturur.

**Sözdizimi:**
```bash
dotnet run -- suite create --name <name> [--description <desc>]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Suite adı | `"UserAPISuite"` |

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--description` | Suite açıklaması | `"User API test suite"` |

**Örnek:**

```bash
dotnet run -- suite create --name "UserAPISuite" --description "User API tests"
```

---

### suite add

Senaryoları bir suite'e ekler.

**Sözdizimi:**
```bash
dotnet run -- suite add --name <name> --ids <id1,id2,id3>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Suite adı | `"UserAPISuite"` |
| `--ids` | Virgülle ayrılmış GUID listesi | `"id1,id2,id3"` |

**Örnek:**

```bash
dotnet run -- suite add --name "UserAPISuite" --ids "id1,id2,id3"
```

---

### suite run

Suite içindeki tüm senaryoları çalıştırır.

**Sözdizimi:**
```bash
dotnet run -- suite run --name <name> [--parallel]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Suite adı | `"UserAPISuite"` |

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--parallel` | Senaryoları paralel çalıştırır (daha hızlı) | - |

**Örnekler:**

```bash
# Sıralı çalıştırma
dotnet run -- suite run --name "UserAPISuite"

# Paralel çalıştırma (önerilen - daha hızlı!)
dotnet run -- suite run --name "UserAPISuite" --parallel
```

---

### suite list

Tüm test suite'leri listeler.

**Sözdizimi:**
```bash
dotnet run -- suite list
```

**Örnek:**

```bash
dotnet run -- suite list
```

---

### suite show

Test suite detaylarını gösterir.

**Sözdizimi:**
```bash
dotnet run -- suite show --name <name> [--id <guid>]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Suite adı | `"UserAPISuite"` |

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Belirli bir senaryo detayı için | `"12345678-1234-1234-1234-123456789012"` |

**Örnek:**

```bash
dotnet run -- suite show --name "UserAPISuite"
```

---

### suite delete

Test suite'i siler.

**Sözdizimi:**
```bash
dotnet run -- suite delete --name <name> [--id <guid>]
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Suite adı | `"UserAPISuite"` |

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Suite'ten belirli bir senaryoyu silmek için | `"12345678-1234-1234-1234-123456789012"` |

**Örnekler:**

```bash
# Tüm suite'i sil
dotnet run -- suite delete --name "UserAPISuite"

# Suite'ten belirli senaryoyu sil
dotnet run -- suite delete --name "UserAPISuite" --id "12345678-1234-1234-1234-123456789012"
```

---

## 📊 Raporlama Komutları

### report

Test raporu oluşturur.

**Sözdizimi:**
```bash
dotnet run -- report [--format html] [--output <file>]
```

**Opsiyonel Parametreler:**

| Parametre | Varsayılan | Açıklama | Geçerli Değerler |
|-----------|------------|----------|------------------|
| `--format` | `console` | Rapor formatı | `console`, `html` |
| `--output` | - | Çıktı dosyası | Dosya yolu |

**Örnekler:**

```bash
# Console raporu
dotnet run -- report

# HTML raporu
dotnet run -- report --format html --output report.html
```

---

### coverage

Test coverage raporu oluşturur.

**Sözdizimi:**
```bash
dotnet run -- coverage [--output <file>]
```

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--output` | Çıktı dosyası | `"coverage.txt"` |

**Örnek:**

```bash
dotnet run -- coverage --output coverage.txt
```

**Çıktı:**
- Toplam senaryo sayısı
- Test edilen/edilmeyen senaryolar
- Coverage yüzdesi
- Başarı oranı
- Framework ve API türü dağılımları

---

## 💾 Export/Import Komutları

### export

Senaryoları JSON formatında dışa aktarır.

**Sözdizimi:**
```bash
dotnet run -- export --file <path>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--file` | Çıktı dosya yolu | `"scenarios.json"` |

**Örnek:**

```bash
dotnet run -- export --file scenarios.json
```

---

### import

JSON dosyasından senaryoları içe aktarır.

**Sözdizimi:**
```bash
dotnet run -- import --file <path>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--file` | İçe aktarılacak dosya yolu | `"scenarios.json"` |

**Örnek:**

```bash
dotnet run -- import --file scenarios.json
```

**Not:** Mevcut senaryolar güncellenir, yeni senaryolar eklenir.

---

## 🌍 Environment Variables Komutları

### env list

Tüm environment variable'ları listeler.

**Sözdizimi:**
```bash
dotnet run -- env list
```

**Örnek:**

```bash
dotnet run -- env list
```

---

### env set

Environment variable ayarlar.

**Sözdizimi:**
```bash
dotnet run -- env set --name <name> --value <value>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Variable adı | `"API_BASE_URL"` |
| `--value` | Variable değeri | `"https://api.example.com"` |

**Örnek:**

```bash
dotnet run -- env set --name API_BASE_URL --value "https://api.example.com"
```

**Not:** Senaryolarda `${VARIABLE_NAME}` formatında kullanılabilir.

---

### env get

Environment variable değerini gösterir.

**Sözdizimi:**
```bash
dotnet run -- env get --name <name>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--name` | Variable adı | `"API_BASE_URL"` |

**Örnek:**

```bash
dotnet run -- env get --name API_BASE_URL
```

---

## 📝 Template Komutları

### template list

Mevcut şablonları listeler.

**Sözdizimi:**
```bash
dotnet run -- template list
```

**Örnek:**

```bash
dotnet run -- template list
```

**Çıktı:**
- REST_GET, REST_POST, REST_PUT, REST_DELETE
- SOAP_BASIC, SOAP_COMPLEX
- vb.

---

### template generate

Şablondan yeni senaryo oluşturur.

**Sözdizimi:**
```bash
dotnet run -- template generate --template <name> --name <name> --endpoint <url>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--template` | Şablon adı | `"REST_GET"` |
| `--name` | Senaryo adı | `"UserAPITest"` |
| `--endpoint` | API endpoint URL'i | `"https://api.example.com/users"` |

**Örnek:**

```bash
dotnet run -- template generate \
  --template REST_GET \
  --name "UserAPITest" \
  --endpoint "https://api.example.com/users"
```

---

## 📚 Version Komutları

### version list

Senaryonun tüm versiyonlarını listeler.

**Sözdizimi:**
```bash
dotnet run -- version list --id <guid>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Senaryo GUID'i | `"12345678-1234-1234-1234-123456789012"` |

**Örnek:**

```bash
dotnet run -- version list --id "12345678-1234-1234-1234-123456789012"
```

---

### version show

Belirli bir versiyonun detaylarını gösterir.

**Sözdizimi:**
```bash
dotnet run -- version show --id <guid> --version <number>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Senaryo GUID'i | `"12345678-1234-1234-1234-123456789012"` |
| `--version` | Versiyon numarası | `1` |

**Örnek:**

```bash
dotnet run -- version show --id "12345678-1234-1234-1234-123456789012" --version 1
```

---

### version restore

Senaryoyu belirli bir versiyona geri döndürür.

**Sözdizimi:**
```bash
dotnet run -- version restore --id <guid> --version <number>
```

**Zorunlu Parametreler:**

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `--id` | Senaryo GUID'i | `"12345678-1234-1234-1234-123456789012"` |
| `--version` | Versiyon numarası | `1` |

**Örnek:**

```bash
dotnet run -- version restore --id "12345678-1234-1234-1234-123456789012" --version 1
```

**Not:** Mevcut versiyon otomatik olarak kaydedilir.

---

## 📝 Parametre Detayları

### Framework Seçenekleri

- **xUnit**: Modern, fonksiyonel test framework'ü
  - Özellikler: `[Fact]`, `[Theory]`, `Assert.True()`
  - Kullanım: Genel amaçlı testler için

- **NUnit**: Klasik, özellik zengin framework
  - Özellikler: `[Test]`, `[SetUp]`, `[TearDown]`, `Assert.That()`
  - Kullanım: Karmaşık test senaryoları için

- **MSTest**: Visual Studio entegrasyonu
  - Özellikler: `[TestMethod]`, `[TestInitialize]`, `Assert.IsTrue()`
  - Kullanım: Visual Studio projeleri için

### API Türleri

- **Rest**: RESTful API'ler için
  - HTTP metodları: GET, POST, PUT, DELETE, PATCH
  - Content-Type: application/json
  - Response: JSON formatında

- **Soap**: SOAP/ASMX web servisleri için
  - Protocol: SOAP 1.1/1.2
  - Content-Type: text/xml
  - Response: XML formatında

### HTTP Metodları

- **GET**: Veri okuma
- **POST**: Yeni kayıt oluşturma
- **PUT**: Kayıt güncelleme (tam güncelleme)
- **PATCH**: Kayıt güncelleme (kısmi güncelleme)
- **DELETE**: Kayıt silme

## 🔄 Komut Kombinasyonları

### Senaryo: Test Oluştur ve Hemen Çalıştır

```bash
# 1. Test oluştur
dotnet run -- generate \
  --name "QuickTest" \
  --endpoint "https://api.example.com/test" \
  --framework xUnit

# 2. Test çalıştır
dotnet run -- run --id <scenario-id>
```

### Senaryo: Suite Oluştur ve Çalıştır

```bash
# 1. Senaryoları oluştur
dotnet run -- generate --name "Test1" --endpoint "https://api.example.com/test1"
dotnet run -- generate --name "Test2" --endpoint "https://api.example.com/test2"

# 2. Suite oluştur
dotnet run -- suite create --name "MySuite"

# 3. Senaryoları ekle
dotnet run -- suite add --name "MySuite" --ids "id1,id2"

# 4. Suite'i çalıştır
dotnet run -- suite run --name "MySuite"
```

### Senaryo: Environment Variables ile Dinamik Endpoint'ler

```bash
# 1. Environment variable ayarla
dotnet run -- env set --name API_BASE_URL --value "https://api.example.com"

# 2. Senaryo oluştur (endpoint'te variable kullan)
dotnet run -- generate \
  --name "DynamicTest" \
  --endpoint "${API_BASE_URL}/users"

# 3. Test çalıştır (variable otomatik çözümlenir)
dotnet run -- run --id <scenario-id>
```

## ⚠️ Hata Kodları

| Exit Code | Açıklama |
|-----------|----------|
| 0 | Başarılı |
| 1 | Genel hata |
| 2 | Geçersiz parametre |
| 3 | API anahtarı bulunamadı |
| 4 | Ağ hatası |

## 💡 İpuçları

1. **Uzun Komutlar**: Çok satırlı komutlar için `\` (backslash) kullanın
2. **JSON Body**: JSON string'lerinde tırnak işaretlerini escape edin veya tek tırnak kullanın
3. **GUID Format**: GUID formatını doğru kullanın
4. **Endpoint URL**: HTTPS kullanmaya özen gösterin
5. **Environment Variables**: Senaryolarda `${VARIABLE_NAME}` formatını kullanın
6. **Paralel Çalıştırma**: Çok sayıda test için `--parallel` flag'ini kullanın
   ```bash
   dotnet run -- run-all --parallel
   dotnet run -- run-batch --ids "id1,id2,id3" --parallel
   dotnet run -- suite run --name "MySuite" --parallel
   ```
7. **Batch Execution**: Büyük suite'ler için `run-batch` veya `suite run` kullanın

## 🧪 Test Komutları

Projenin testlerini çalıştırmak için kullanılan komutlar.

### Tüm Testleri Çalıştırma

```bash
# Tüm test projelerini çalıştır
dotnet test

# Detaylı çıktı ile
dotnet test --verbosity normal

# Minimal çıktı ile
dotnet test --verbosity quiet
```

### Belirli Test Projesini Çalıştırma

```bash
# TestAI.Tests projesini çalıştır
dotnet test tests/TestAI.Tests/TestAI.Tests.csproj
```

### Test Filtreleme

```bash
# Belirli bir test sınıfını çalıştır
dotnet test --filter "FullyQualifiedName~UnitTest1"

# Belirli bir test metodunu çalıştır
dotnet test --filter "FullyQualifiedName~UnitTest1.Test1"
```

### Code Coverage (Test Kapsamı)

```bash
# Code coverage topla
dotnet test --collect:"XPlat Code Coverage"

# Coverage raporunu görüntüle (reportgenerator gerekir)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage" -reporttypes:Html
```

### Test Sonuçlarını Dosyaya Kaydetme

```bash
# Sonuçları TRX formatında kaydet
dotnet test --logger "trx;LogFileName=test-results.trx"

# Sonuçları JSON formatında kaydet
dotnet test --logger "json;LogFileName=test-results.json"
```

### Örnekler

```bash
# Tüm testleri çalıştır ve sonuçları göster
dotnet test

# Sadece başarısız testleri göster
dotnet test --verbosity normal | grep -i "failed"

# Test coverage ile çalıştır
dotnet test --collect:"XPlat Code Coverage" --results-directory:"./coverage"
```

**Test Sonuçları:**
- ✅ **Passed**: Test başarılı
- ❌ **Failed**: Test başarısız
- ⏭️ **Skipped**: Test atlandı
- ⏱️ **Duration**: Test süresi

## 📚 İlgili Dokümantasyon

- [Kullanıcı Kılavuzu](USER_GUIDE.md) - Detaylı kullanım bilgileri
- [Örnekler](EXAMPLES.md) - Pratik kullanım örnekleri
- [Hızlı Başlangıç](QUICKSTART.md) - Hızlı başlangıç rehberi
