# TestAI - Komut Referansı

TestAI'nin tüm komutları ve parametrelerinin detaylı referansı.

## 📋 Genel Kullanım

```bash
dotnet run -- <command> [options]
```

Komutlar çalıştırılmadan önce `dotnet run --` öneki kullanılmalıdır.

## 🔧 Komutlar

### generate

AI kullanarak yeni bir test senaryosu oluşturur.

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

**Çıktı:**
- Oluşturulan test senaryosunun ID'si
- Üretilen C# test kodu

---

### execute

Test senaryosunu çalıştırır ve sonuçları gösterir.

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

# SOAP servisi
dotnet run -- execute \
  --endpoint "https://example.com/Service.asmx" \
  --api-type Soap
```

**Çıktı:**
- Test durumu (Success/Failure)
- HTTP status code
- Execution time (milisaniye)
- Response body (varsa)
- Hata mesajları (varsa)

---

### analyze

Test sonuçlarını AI kullanarak analiz eder.

**Sözdizimi:**
```bash
dotnet run -- analyze [options]
```

**Opsiyonel Parametreler:**

| Parametre | Açıklama | Durum |
|-----------|----------|-------|
| `--file` | Test sonuçları JSON dosyası | Gelecek sürümde |

**Not:** Şu anda bu komut örnek verilerle çalışmaktadır. Dosya desteği gelecek sürümlerde eklenecektir.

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

# Assertion güncelleme
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Update assertions to check response schema validation"
```

**Çıktı:**
- Güncellenmiş test kodu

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
dotnet run -- execute \
  --endpoint "https://api.example.com/test"
```

### Senaryo: Farklı Framework'lerle Test

```bash
# xUnit
dotnet run -- generate --name "Test1" --endpoint "https://api.example.com" --framework xUnit

# NUnit
dotnet run -- generate --name "Test2" --endpoint "https://api.example.com" --framework NUnit

# MSTest
dotnet run -- generate --name "Test3" --endpoint "https://api.example.com" --framework MSTest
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
3. **GUID Format**: Update komutunda GUID formatını doğru kullanın
4. **Endpoint URL**: HTTPS kullanmaya özen gösterin

## 📚 İlgili Dokümantasyon

- [Kullanıcı Kılavuzu](docs/USER_GUIDE.md) - Detaylı kullanım bilgileri
- [Örnekler](docs/EXAMPLES.md) - Pratik kullanım örnekleri
- [Hızlı Başlangıç](docs/QUICKSTART.md) - Hızlı başlangıç rehberi

