# TestAI - Hızlı Başlangıç Kılavuzu

Bu kılavuz, TestAI'yi hızlıca kullanmaya başlamanız için gerekli adımları içerir.

## 🚀 5 Dakikada Başlayın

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
dotnet run -- execute \
  --endpoint "https://jsonplaceholder.typicode.com/users/1" \
  --method GET \
  --api-type Rest
```

## ✅ Başarı Kontrolü

Komutları çalıştırdığınızda:
- ✅ Test senaryosu oluşturuldu
- ✅ Test kodu üretildi
- ✅ Test başarıyla çalıştırıldı

gibi mesajlar görüyorsanız, kurulum başarılıdır!

## 📚 Sonraki Adımlar

- [Kullanıcı Kılavuzu](USER_GUIDE.md) - Detaylı kullanım bilgileri
- [Komut Referansı](COMMANDS.md) - Tüm komutların açıklamaları
- [Örnekler](EXAMPLES.md) - Pratik kullanım örnekleri

## ❓ Sorun mu Yaşıyorsunuz?

- API anahtarı hatası alıyorsanız: [Kurulum Kılavuzu - API Anahtarı](INSTALLATION.md#api-anahtari-yapilandirmasi)
- Derleme hatası alıyorsanız: [Kurulum Kılavuzu - Derleme](INSTALLATION.md#projeyi-derleme)
- Diğer sorunlar için: [Sorun Giderme](USER_GUIDE.md#sorun-giderme)

