# TestAI - Kullanım Örnekleri

TestAI'yi gerçek dünya senaryolarında nasıl kullanacağınıza dair pratik örnekler.

## 🔄 Genel Kullanım Akışı

```mermaid
flowchart TD
    Start([Başla]) --> Create[Test Senaryosu Oluştur]
    Create --> Save[Senaryoyu Kaydet]
    Save --> Run[Testi Çalıştır]
    Run --> Result{Başarılı mı?}
    Result -->|Evet| Analyze[Sonuçları Analiz Et]
    Result -->|Hayır| Update[Senaryoyu Güncelle]
    Update --> Run
    Analyze --> Report[Rapor Oluştur]
    Report --> End([Bitiş])
    
    style Create fill:#e1f5ff
    style Run fill:#e8f5e9
    style Analyze fill:#fff4e1
    style Report fill:#f3e5f5
```

## 📚 İçindekiler

1. [Temel Örnekler](#temel-örnekler)
2. [REST API Örnekleri](#rest-api-örnekleri)
3. [SOAP Servis Örnekleri](#soap-servis-örnekleri)
4. [Gelişmiş Senaryolar](#gelişmiş-senaryolar)
5. [Entegrasyon Örnekleri](#entegrasyon-örnekleri)

## 🎯 Temel Örnekler

### Örnek 1: Basit GET İsteği

En basit kullanım senaryosu - bir REST API endpoint'ini test etme.

```bash
# Test senaryosu oluştur
dotnet run -- generate \
  --name "GetUsersTest" \
  --endpoint "https://jsonplaceholder.typicode.com/users/1" \
  --framework xUnit \
  --api-type Rest \
  --method GET

# Testi çalıştır
dotnet run -- execute \
  --endpoint "https://jsonplaceholder.typicode.com/users/1" \
  --method GET
```

**Beklenen Çıktı:**
```
Test execution completed!
Success: True
Status Code: 200
Execution Time: 245ms
```

### Örnek 2: POST İsteği ile Veri Gönderme

Yeni bir kayıt oluşturma testi.

```bash
dotnet run -- generate \
  --name "CreatePostTest" \
  --endpoint "https://jsonplaceholder.typicode.com/posts" \
  --method POST \
  --body '{"title":"Test Post","body":"This is a test","userId":1}' \
  --framework NUnit
```

### Örnek 3: PUT İsteği ile Güncelleme

Mevcut bir kaydı güncelleme testi.

```bash
dotnet run -- generate \
  --name "UpdateUserTest" \
  --endpoint "https://api.example.com/users/123" \
  --method PUT \
  --body '{"name":"Updated Name","email":"updated@example.com"}' \
  --framework MSTest
```

## 🌐 REST API Örnekleri

### Örnek 4: Kullanıcı Yönetimi API'si

Tam bir kullanıcı yönetimi API'si için test senaryoları.

```bash
# 1. Kullanıcı listesini getir
dotnet run -- execute \
  --endpoint "https://api.example.com/users" \
  --method GET

# 2. Belirli bir kullanıcıyı getir
dotnet run -- execute \
  --endpoint "https://api.example.com/users/123" \
  --method GET

# 3. Yeni kullanıcı oluştur
dotnet run -- execute \
  --endpoint "https://api.example.com/users" \
  --method POST \
  --body '{"name":"John Doe","email":"john@example.com","role":"user"}'

# 4. Kullanıcıyı güncelle
dotnet run -- execute \
  --endpoint "https://api.example.com/users/123" \
  --method PUT \
  --body '{"name":"John Updated","email":"john.updated@example.com"}'

# 5. Kullanıcıyı sil
dotnet run -- execute \
  --endpoint "https://api.example.com/users/123" \
  --method DELETE
```

### Örnek 5: E-ticaret API'si

Ürün ve sipariş yönetimi için örnekler.

```bash
# Ürün listesi
dotnet run -- generate \
  --name "GetProductsTest" \
  --endpoint "https://api.example.com/products" \
  --framework xUnit

# Sipariş oluştur
dotnet run -- generate \
  --name "CreateOrderTest" \
  --endpoint "https://api.example.com/orders" \
  --method POST \
  --body '{
    "customerId": 456,
    "items": [
      {"productId": 1, "quantity": 2},
      {"productId": 3, "quantity": 1}
    ],
    "shippingAddress": "123 Main St, City, Country"
  }' \
  --framework NUnit
```

### Örnek 6: Authentication API'si

Kimlik doğrulama endpoint'leri için testler.

```bash
# Login
dotnet run -- generate \
  --name "LoginTest" \
  --endpoint "https://api.example.com/auth/login" \
  --method POST \
  --body '{"username":"user@example.com","password":"securePassword123"}' \
  --framework xUnit

# Token refresh
dotnet run -- generate \
  --name "RefreshTokenTest" \
  --endpoint "https://api.example.com/auth/refresh" \
  --method POST \
  --body '{"refreshToken":"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."}' \
  --framework xUnit
```

## 🔌 SOAP Servis Örnekleri

### Örnek 7: SOAP Web Servisi Testi

ASMX web servisi için test oluşturma.

```bash
# SOAP servisi için test oluştur
dotnet run -- generate \
  --name "SoapServiceTest" \
  --endpoint "https://www.dneonline.com/calculator.asmx" \
  --api-type Soap \
  --framework MSTest \
  --description "Calculator SOAP service test"

# SOAP servisini test et
dotnet run -- execute \
  --endpoint "https://www.dneonline.com/calculator.asmx" \
  --api-type Soap
```

### Örnek 8: WSDL Tabanlı Servis

WSDL URL'i ile SOAP servisi.

```bash
dotnet run -- generate \
  --name "WeatherServiceTest" \
  --endpoint "https://example.com/WeatherService.asmx" \
  --api-type Soap \
  --framework NUnit
```

## 🚀 Gelişmiş Senaryolar

### Örnek 9: Paralel Test Çalıştırma

Çok sayıda testi paralel çalıştırarak zamandan tasarruf edin:

**Paralel vs Sıralı Karşılaştırma:**

```mermaid
graph LR
    subgraph Sequential["Sıralı Çalıştırma"]
        S1[Test 1<br/>500ms] --> S2[Test 2<br/>500ms]
        S2 --> S3[Test 3<br/>500ms]
        S3 --> S4[Test 4<br/>500ms]
        S4 --> S5[Test 5<br/>500ms]
        S5 --> ST[Toplam: 2500ms]
    end
    
    subgraph Parallel["Paralel Çalıştırma"]
        P1[Test 1<br/>500ms]
        P2[Test 2<br/>500ms]
        P3[Test 3<br/>500ms]
        P4[Test 4<br/>500ms]
        P5[Test 5<br/>500ms]
        P1 & P2 & P3 & P4 & P5 --> PT[Toplam: 500ms]
    end
    
    style Sequential fill:#ffebee
    style Parallel fill:#e8f5e9
    style ST fill:#ffcdd2
    style PT fill:#c8e6c9
```

```bash
# Tüm senaryoları paralel çalıştır
dotnet run -- run-all --parallel

# Belirli senaryoları paralel çalıştır
dotnet run -- run-batch --ids "id1,id2,id3" --parallel

# Suite'i paralel çalıştır
dotnet run -- suite run --name "UserAPISuite" --parallel
```

**Performans İyileştirmesi:**
- 10 senaryo: ~5 saniye (sıralı) → ~1 saniye (paralel)
- 50 senaryo: ~25 saniye (sıralı) → ~5 saniye (paralel)

### Örnek 10: Batch Test Execution

Birden fazla endpoint'i sırayla test etme.

**Windows (PowerShell):**
```powershell
$endpoints = @(
    "https://api.example.com/users/1",
    "https://api.example.com/users/2",
    "https://api.example.com/users/3"
)

foreach ($endpoint in $endpoints) {
    Write-Host "Testing: $endpoint"
    dotnet run -- execute --endpoint $endpoint
    Start-Sleep -Seconds 1
}
```

**macOS/Linux (Bash):**
```bash
#!/bin/bash
endpoints=(
    "https://api.example.com/users/1"
    "https://api.example.com/users/2"
    "https://api.example.com/users/3"
)

for endpoint in "${endpoints[@]}"; do
    echo "Testing: $endpoint"
    dotnet run -- execute --endpoint "$endpoint"
    sleep 1
done
```

### Örnek 11: Şablon Kullanımı

Hazır şablonlardan hızlıca senaryo oluşturma:

```bash
# Mevcut şablonları listele
dotnet run -- template list

# REST GET şablonundan senaryo oluştur
dotnet run -- template generate \
  --template REST_GET \
  --name "GetUsersTest" \
  --endpoint "https://api.example.com/users"

# REST POST şablonundan senaryo oluştur
dotnet run -- template generate \
  --template REST_POST \
  --name "CreateUserTest" \
  --endpoint "https://api.example.com/users" \
  --body '{"name":"John","email":"john@example.com"}'
```

### Örnek 12: Farklı Framework'lerle Karşılaştırma

Aynı endpoint için farklı framework'lerle test oluşturma.

```bash
# xUnit versiyonu
dotnet run -- generate \
  --name "UserApiTest_xUnit" \
  --endpoint "https://api.example.com/users" \
  --framework xUnit

# NUnit versiyonu
dotnet run -- generate \
  --name "UserApiTest_NUnit" \
  --endpoint "https://api.example.com/users" \
  --framework NUnit

# MSTest versiyonu
dotnet run -- generate \
  --name "UserApiTest_MSTest" \
  --endpoint "https://api.example.com/users" \
  --framework MSTest
```

### Örnek 13: Test Senaryosunu Güncelleme ve Versiyonlama

Mevcut bir test senaryosunu iyileştirme.

```bash
# Timeout ekleme
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Add 30 second timeout to HttpClient requests"

# Error handling iyileştirme
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Add comprehensive error handling with retry logic and exponential backoff"

# Assertion güçlendirme
dotnet run -- update \
  --id "12345678-1234-1234-1234-123456789012" \
  --changes "Add response schema validation and status code range checking"
```

## 🔗 Entegrasyon Örnekleri

### Örnek 14: Coverage Raporu Oluşturma

Test kapsamınızı analiz edin:

```bash
# Coverage raporu oluştur
dotnet run -- coverage --output coverage.txt

# Raporu görüntüle
cat coverage.txt

# Rapor içeriği:
# - Toplam senaryo sayısı
# - Test edilen/edilmeyen senaryolar
# - Coverage yüzdesi
# - Başarı oranı
# - Framework ve API türü dağılımları
```

### Örnek 15: CI/CD Pipeline Entegrasyonu

GitHub Actions örneği:

```yaml
name: API Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      
      - name: Set API Key
        run: echo "GROQ_API_KEY=${{ secrets.GROQ_API_KEY }}" >> $GITHUB_ENV
      
      - name: Run Tests
        run: |
          dotnet run -- execute \
            --endpoint "https://api.example.com/health" \
            --method GET
```

### Örnek 13: Docker Container'da Çalıştırma

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet restore
RUN dotnet build

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/src/TestAI.Presentation/bin/Debug/net8.0 .
ENV GROQ_API_KEY=""
ENTRYPOINT ["dotnet", "TestAI.Presentation.dll"]
```

Kullanım:
```bash
docker build -t testai .
docker run -e GROQ_API_KEY="your-key" testai execute --endpoint "https://api.example.com"
```

### Örnek 14: Script ile Otomasyon

Test script'i oluşturma:

**test-api.sh:**
```bash
#!/bin/bash

API_BASE="https://api.example.com"
ENDPOINTS=(
    "/users"
    "/products"
    "/orders"
)

echo "Starting API tests..."
for endpoint in "${ENDPOINTS[@]}"; do
    echo "Testing: $API_BASE$endpoint"
    dotnet run -- execute --endpoint "$API_BASE$endpoint"
    
    if [ $? -eq 0 ]; then
        echo "✓ $endpoint - PASSED"
    else
        echo "✗ $endpoint - FAILED"
    fi
    echo "---"
done

echo "All tests completed!"
```

## 📊 Gerçek Dünya Senaryoları

### Örnek 17: Microservices Testi

Farklı servisler için testler:

```bash
# User Service
dotnet run -- generate \
  --name "UserServiceTest" \
  --endpoint "https://user-service.example.com/api/users" \
  --framework xUnit

# Order Service
dotnet run -- generate \
  --name "OrderServiceTest" \
  --endpoint "https://order-service.example.com/api/orders" \
  --framework xUnit

# Payment Service
dotnet run -- generate \
  --name "PaymentServiceTest" \
  --endpoint "https://payment-service.example.com/api/payments" \
  --framework xUnit
```

### Örnek 18: API Versioning Testi

Farklı API versiyonları için testler:

```bash
# v1 API
dotnet run -- execute \
  --endpoint "https://api.example.com/v1/users" \
  --method GET

# v2 API
dotnet run -- execute \
  --endpoint "https://api.example.com/v2/users" \
  --method GET
```

## 💡 İpuçları ve En İyi Uygulamalar

1. **Test İsimlendirme**: Açıklayıcı isimler kullanın
   ```bash
   --name "GetUserById_ValidId_ReturnsUser"
   ```

2. **Paralel Çalıştırma**: Çok sayıda test için `--parallel` flag'ini kullanın
   ```bash
   dotnet run -- run-all --parallel
   ```

3. **Test Suite'ler**: İlgili testleri gruplayın ve toplu çalıştırın
   ```bash
   dotnet run -- suite create --name "UserAPISuite"
   dotnet run -- suite run --name "UserAPISuite" --parallel
   ```

4. **Environment Variables**: Farklı ortamlar için değişkenler kullanın
   ```bash
   dotnet run -- env set --name API_BASE_URL --value "https://api.example.com"
   dotnet run -- generate --name "Test" --endpoint "${API_BASE_URL}/users"
   ```

5. **Şablonlar**: Hızlı başlangıç için hazır şablonları kullanın
   ```bash
   dotnet run -- template list
   dotnet run -- template generate --template REST_GET --name "Test" --endpoint "https://api.example.com/users"
   ```

6. **Versiyonlama**: Önemli değişikliklerde versiyonları takip edin
   ```bash
   dotnet run -- version list --id <scenario-id>
   dotnet run -- version restore --id <scenario-id> --version 1
   ```

7. **Coverage Raporları**: Düzenli olarak test kapsamınızı kontrol edin
   ```bash
   dotnet run -- coverage
   ```

8. **Endpoint Validation**: Endpoint'leri önce manuel test edin
   ```bash
   curl https://api.example.com/users
   ```

9. **Error Scenarios**: Sadece başarılı senaryoları değil, hata senaryolarını da test edin

10. **Performance Testing**: Execution time'ları takip edin ve paralel çalıştırma ile optimize edin

## 📚 İlgili Dokümantasyon

- [Kullanıcı Kılavuzu](docs/USER_GUIDE.md) - Detaylı kullanım bilgileri
- [Komut Referansı](docs/COMMANDS.md) - Tüm komutların açıklamaları
- [Hızlı Başlangıç](docs/QUICKSTART.md) - Hızlı başlangıç rehberi

