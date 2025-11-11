# TestAI.Presentation

CLI (Command Line Interface) uygulaması - TestAI'nin kullanıcı arayüzü.

## 🎯 Bu Katman Ne İşe Yarar?

Bu katman, kullanıcının komut satırından TestAI'yi kullanmasını sağlar. Tüm komutlar burada işlenir ve uygun use case'lere yönlendirilir.

## 🚀 Nasıl Çalıştırılır?

### Temel Kullanım

```bash
# Proje dizinine gidin
cd src/TestAI.Presentation

# Komut olmadan çalıştırın (yardım menüsü görünür)
dotnet run

# Komut ile çalıştırın
dotnet run -- <komut> [parametreler]
```

### Örnek Komutlar

```bash
# Senaryoları listele
dotnet run -- list

# Yeni senaryo oluştur
dotnet run -- generate --name "MyTest" --endpoint "https://api.example.com/users"

# Senaryo çalıştır
dotnet run -- run --id <scenario-id>

# Tüm senaryoları paralel çalıştır
dotnet run -- run-all --parallel
```

### Proje Kökünden Çalıştırma

```bash
# Proje kökünden de çalıştırabilirsiniz
cd /path/to/TestAI
dotnet run --project src/TestAI.Presentation/TestAI.Presentation.csproj -- list
```

## 📁 Klasör Yapısı

```
TestAI.Presentation/
├── Commands/              # Komut handler'ları (her komut için bir handler)
│   ├── GenerateCommandHandler.cs
│   ├── RunCommandHandler.cs
│   ├── ListCommandHandler.cs
│   └── ...
├── Routing/               # Komut yönlendirme
│   └── CommandRouter.cs
├── Helpers/               # Yardımcı sınıflar
│   └── ArgumentParser.cs
├── Extensions/            # Extension metodlar
│   └── DependencyInjection.cs
├── Program.cs             # Uygulama giriş noktası
└── appsettings.json       # Yapılandırma dosyası
```

## 🔧 Yapılandırma

### appsettings.json

API anahtarınızı bu dosyada saklayın:

```json
{
  "Groq": {
    "ApiKey": "gsk_your-api-key-here"
  }
}
```

**Güvenlik Notu**: Bu dosya `.gitignore` içinde olmalıdır. API anahtarınızı asla Git'e commit etmeyin!

### Environment Variable

Alternatif olarak environment variable kullanabilirsiniz:

```bash
export GROQ_API_KEY="gsk_your-api-key-here"
```

## 📝 Komut Yapısı

Her komut bir `ICommandHandler` implementasyonudur:

```csharp
public interface ICommandHandler
{
    Task ExecuteAsync(string[] args);
}
```

### Yeni Komut Ekleme

1. `Commands/` klasöründe yeni bir handler oluşturun
2. `ICommandHandler` interface'ini implement edin
3. `DependencyInjection.cs` dosyasına handler'ı ekleyin
4. `CommandRouter.cs` dosyasına route ekleyin

## 🔗 Bağımlılıklar

- **TestAI.Application**: Use case'leri çağırır
- **TestAI.Infrastructure**: Storage ve diğer servisleri kullanır

## 💡 Önemli Notlar

- Tüm iş mantığı Application katmanında olmalıdır
- Bu katman sadece kullanıcı arayüzü ve yönlendirme yapar
- Hata yönetimi ve validation burada yapılabilir
- Dependency Injection burada yapılandırılır

## 🐛 Sorun Giderme

### "Groq API key not found" Hatası

1. `appsettings.json` dosyasını kontrol edin
2. Environment variable'ı kontrol edin: `echo $GROQ_API_KEY`
3. Terminal'i yeniden başlatın

### "Command not found" Hatası

Komut adını doğru yazdığınızdan emin olun. Yardım için:
```bash
dotnet run
```

### Build Hatası

```bash
dotnet clean
dotnet restore
dotnet build
```

## 📚 Daha Fazla Bilgi

- [Ana README](../../README.md)
- [Komut Referansı](../../docs/COMMANDS.md)
- [Kullanıcı Kılavuzu](../../docs/USER_GUIDE.md)
