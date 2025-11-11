# TestAI - Kurulum Kılavuzu

Bu kılavuz, TestAI'yi sisteminize kurmak için gereken tüm adımları içerir.

## 🔄 Kurulum Akışı

```mermaid
flowchart TD
    A[Kurulum Başla] --> B{.NET 8 SDK<br/>Yüklü mü?}
    B -->|Hayır| C[.NET 8 SDK Kur]
    B -->|Evet| D[Projeyi İndir]
    C --> D
    D --> E[Projeyi Derle]
    E --> F{Groq API Key<br/>Var mı?}
    F -->|Hayır| G[Groq Console'dan Key Al]
    F -->|Evet| H[API Key Ayarla]
    G --> H
    H --> I[Kurulumu Test Et]
    I --> J{Kurulum<br/>Başarılı mı?}
    J -->|Hayır| K[Sorun Giderme]
    J -->|Evet| L[Kullanıma Hazır!]
    K --> I
    
    style A fill:#e1f5ff
    style E fill:#fff4e1
    style H fill:#f3e5f5
    style L fill:#e8f5e9
```

## 📋 Gereksinimler

### Sistem Gereksinimleri

- **İşletim Sistemi**: Windows, macOS veya Linux (herhangi biri)
- **.NET SDK**: .NET 8.0 veya üzeri
- **Disk Alanı**: En az 200 MB boş alan
- **İnternet Bağlantısı**: Groq API'ye erişim için gerekli

### Yazılım Gereksinimleri

- **.NET 8 SDK**: [İndirme sayfası](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Groq API Anahtarı**: [Groq Console](https://console.groq.com/) üzerinden ücretsiz alınabilir

## 🔧 Kurulum Adımları

### 1. .NET 8 SDK Kurulumu

#### Windows
1. [.NET 8 SDK indirme sayfasına](https://dotnet.microsoft.com/download/dotnet/8.0) gidin
2. Windows x64 installer'ı indirin
3. İndirilen `.exe` dosyasını çalıştırın
4. Kurulum sihirbazını takip edin

#### macOS
```bash
# Homebrew ile
brew install --cask dotnet-sdk

# Veya manuel indirme
# https://dotnet.microsoft.com/download/dotnet/8.0 adresinden macOS installer'ı indirin
```

#### Linux
```bash
# Ubuntu/Debian
wget https://dot.net/v1/dotnet-install.sh
chmod +x ./dotnet-install.sh
./dotnet-install.sh --channel 8.0

# Fedora/RHEL
sudo dnf install dotnet-sdk-8.0
```

### 2. Kurulumu Doğrulama

Terminal/Command Prompt'ta şu komutu çalıştırın:

```bash
dotnet --version
```

Çıktı `8.0.x` veya üzeri bir sürüm göstermelidir.

### 3. Projeyi İndirme

#### Git ile (Önerilen)
```bash
git clone <repository-url>
cd TestAI
```

#### ZIP olarak İndirme
1. Projeyi ZIP olarak indirin
2. ZIP dosyasını açın
3. Terminal'de proje klasörüne gidin

### 4. Projeyi Derleme

Proje klasöründe:

```bash
dotnet restore
dotnet build
```

Başarılı derleme çıktısı:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

## 🔑 API Anahtarı Yapılandırması

### Groq API Anahtarı Alma

1. [Groq Console](https://console.groq.com/) adresine gidin
2. Hesap oluşturun veya giriş yapın
3. "API Keys" bölümüne gidin
4. "Create API Key" butonuna tıklayın
5. Oluşturulan anahtarı kopyalayın (başında `gsk_` olmalı)

### API Anahtarını Ayarlama

#### Yöntem 1: appsettings.json (Önerilen)

`src/TestAI.Presentation/appsettings.json` dosyasını açın:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "Groq": {
    "ApiKey": "gsk_your_actual_api_key_here"
  }
}
```

**⚠️ Güvenlik Uyarısı**: Bu dosyayı Git'e commit etmeyin! `.gitignore` dosyasına ekleyin.

#### Yöntem 2: Environment Variable

**Windows (PowerShell)**
```powershell
$env:GROQ_API_KEY="gsk_your_actual_api_key_here"
```

**Windows (CMD)**
```cmd
set GROQ_API_KEY=gsk_your_actual_api_key_here
```

**macOS/Linux**
```bash
export GROQ_API_KEY="gsk_your_actual_api_key_here"
```

Kalıcı olması için `~/.bashrc` veya `~/.zshrc` dosyasına ekleyin:
```bash
echo 'export GROQ_API_KEY="gsk_your_actual_api_key_here"' >> ~/.bashrc
source ~/.bashrc
```

### API Anahtarını Doğrulama

```bash
dotnet run -- generate --name "Test" --endpoint "https://api.example.com" --framework xUnit
```

Eğer API anahtarı doğru ayarlanmışsa, test senaryosu oluşturulacaktır.

## ✅ Kurulum Kontrolü

Kurulumun başarılı olduğunu doğrulamak için:

```bash
# 1. .NET sürümünü kontrol edin
dotnet --version

# 2. Projeyi derleyin
dotnet build

# 3. Yardım mesajını görüntüleyin
dotnet run
```

Tüm komutlar hatasız çalışıyorsa kurulum tamamlanmıştır!

## 🐛 Yaygın Sorunlar ve Çözümleri

### Sorun: "dotnet: command not found"

**Çözüm**: .NET SDK'nın PATH'e eklendiğinden emin olun.

### Sorun: "Groq API key not found"

**Çözüm**: 
- `appsettings.json` dosyasında API anahtarını kontrol edin
- Veya `GROQ_API_KEY` environment variable'ını ayarlayın
- Terminal'i yeniden başlatın

### Sorun: "Build failed"

**Çözüm**:
```bash
# Paketleri yeniden yükleyin
dotnet clean
dotnet restore
dotnet build
```

### Sorun: "NuGet package restore failed"

**Çözüm**:
```bash
# NuGet cache'i temizleyin
dotnet nuget locals all --clear
dotnet restore
```

## 📦 Gelişmiş Kurulum

### Global Tool Olarak Kurulum (İsteğe Bağlı)

Projeyi global bir tool olarak kurmak için:

```bash
dotnet pack
dotnet tool install --global --add-source ./nupkg TestAI.Presentation
```

Sonrasında her yerden `testai` komutu ile kullanabilirsiniz.

## 🔄 Güncelleme

Projeyi güncellemek için:

```bash
git pull
dotnet restore
dotnet build
```

## 🚀 Yeni Özellikler

Son güncellemelerle eklenen özellikler:

- ⚡ **Paralel Çalıştırma**: Testleri paralel çalıştırarak zamandan tasarruf edin
  ```bash
  dotnet run -- run-all --parallel
  ```

- 📝 **Test Şablonları**: Hazır şablonlardan hızlıca senaryo oluşturun
  ```bash
  dotnet run -- template list
  ```

- 📚 **Versiyonlama**: Senaryo değişikliklerini takip edin
  ```bash
  dotnet run -- version list --id <scenario-id>
  ```

- 📊 **Coverage Raporları**: Test kapsamınızı analiz edin
  ```bash
  dotnet run -- coverage
  ```

## 📞 Yardım

Kurulum sırasında sorun yaşıyorsanız:

1. [Kullanıcı Kılavuzu - Sorun Giderme](docs/USER_GUIDE.md#sorun-giderme) bölümüne bakın
2. Proje issue tracker'ında benzer sorunları arayın
3. Yeni bir issue oluşturun

