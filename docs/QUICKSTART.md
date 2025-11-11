# TestAI - Hızlı Başlangıç Kılavuzu

Bu kılavuz, TestAI'yi hızlıca kullanmaya başlamanız için gerekli adımları içerir.

## 🚀 5 Dakikada Başlayın

### Başlangıç Akışı

```mermaid
flowchart LR
    A[.NET 8 SDK Kur] --> B[Groq API Key Al]
    B --> C[API Key Ayarla]
    C --> D[Test Senaryosu Oluştur]
    D --> E[Testi Çalıştır]
    E --> F[Sonuçları Görüntüle]
    
    style A fill:#e1f5ff
    style B fill:#fff4e1
    style C fill:#f3e5f5
    style D fill:#e8f5e9
    style E fill:#fff9c4
    style F fill:#e0f2f1
```

### 1. Gereksinimleri Kontrol Edin

- .NET 8 SDK yüklü olmalı
- Groq API anahtarına ihtiyacınız var (ücretsiz: https://console.groq.com/)

### 2. API Anahtarını Ayarlayın

**Seçenek 1: appsettings.json**
```json
{
  "Groq": {
    "ApiKey": "gsk_your_api_key_here"
  }
}
```

**Seçenek 2: Environment Variable**
```bash
export GROQ_API_KEY="gsk_your_api_key_here"
```

### 3. İlk Test Senaryosunu Oluşturun

```bash
dotnet run -- generate \
  --name "UserApiTest" \
  --endpoint "https://jsonplaceholder.typicode.com/users/1" \
  --framework xUnit \
  --api-type Rest \
  --method GET
```

### 4. Testi Çalıştırın

```bash
# Hızlı test (kaydetmeden)
dotnet run -- execute \
  --endpoint "https://jsonplaceholder.typicode.com/users/1" \
  --method GET \
  --api-type Rest

# Veya kaydedilmiş senaryoyu çalıştırın
dotnet run -- run --id <scenario-id>
```

### 5. Paralel Çalıştırma (İsteğe Bağlı)

Çok sayıda testiniz varsa, paralel çalıştırarak zamandan tasarruf edebilirsiniz:

```bash
# Tüm senaryoları paralel çalıştır
dotnet run -- run-all --parallel
```

## ✅ Başarı Kontrolü

Komutları çalıştırdığınızda:
- ✅ Test senaryosu oluşturuldu
- ✅ Test kodu üretildi
- ✅ Test başarıyla çalıştırıldı

gibi mesajlar görüyorsanız, kurulum başarılıdır!

## 🎯 Hızlı İpuçları

- **Paralel Çalıştırma**: Çok sayıda test için `--parallel` flag'i kullanın
- **Test Suite**: İlgili testleri gruplamak için `suite create` kullanın
- **Environment Variables**: Farklı ortamlar için `${VARIABLE_NAME}` formatını kullanın
- **Şablonlar**: Hızlı başlangıç için `template list` ve `template generate` kullanın

## 📚 Sonraki Adımlar

- [Kullanıcı Kılavuzu](USER_GUIDE.md) - Detaylı kullanım bilgileri
- [Komut Referansı](COMMANDS.md) - Tüm komutların açıklamaları
- [Örnekler](EXAMPLES.md) - Pratik kullanım örnekleri
- [Kurulum Kılavuzu](INSTALLATION.md) - Detaylı kurulum adımları

## ❓ Sorun mu Yaşıyorsunuz?

- API anahtarı hatası alıyorsanız: [Kurulum Kılavuzu - API Anahtarı](INSTALLATION.md#api-anahtari-yapilandirmasi)
- Derleme hatası alıyorsanız: [Kurulum Kılavuzu - Derleme](INSTALLATION.md#projeyi-derleme)
- Diğer sorunlar için: [Sorun Giderme](USER_GUIDE.md#sorun-giderme)

