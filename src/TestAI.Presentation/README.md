# TestAI.Presentation

Presentation katmanı, uygulamanın giriş noktasıdır. Bu katman, kullanıcı arayüzü veya API endpoint'lerini içerir.

## 🎯 Amaç

Presentation katmanı şunları içerir:
- **Entry Point**: Uygulamanın başlangıç noktası (Program.cs)
- **Controllers**: API controller'ları (Web API ise)
- **Middleware**: HTTP middleware'leri
- **Configuration**: Uygulama yapılandırması
- **Dependency Injection**: DI container yapılandırması

## 📋 Prensipler

1. **İnce Katman**: Mümkün olduğunca ince tutulmalıdır
2. **Delegasyon**: İş mantığı Application katmanına delegate edilir
3. **Yapılandırma**: Uygulama yapılandırması burada yapılır

## 📁 Klasör Yapısı

```
TestAI.Presentation/
├── Controllers/       # API controller'ları (Web API ise)
├── Middleware/        # Custom middleware'ler
├── Filters/           # Action filter'lar
├── Extensions/        # Extension metodlar
└── Program.cs         # Uygulama giriş noktası
```

## 🔗 Bağımlılıklar

- **TestAI.Application**: Use case'leri çağırır
- **TestAI.Infrastructure**: Infrastructure servislerini kullanır

## 📝 Notlar

- Bu katman sadece HTTP isteklerini alır ve Application katmanına yönlendirir
- İş mantığı burada bulunmamalıdır
- Validation ve error handling burada yapılabilir
- Dependency Injection yapılandırması burada yapılır

## 🚀 Çalıştırma

Uygulamayı çalıştırmak için:

```bash
dotnet run --project src/TestAI.Presentation/TestAI.Presentation.csproj
```

## 🔧 Önerilen Paketler (Web API için)

- **Swashbuckle.AspNetCore**: Swagger/OpenAPI dokümantasyonu için
- **Serilog.AspNetCore**: ASP.NET Core logging için
- **FluentValidation.AspNetCore**: Model validation için

