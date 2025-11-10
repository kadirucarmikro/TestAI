# Katkıda Bulunma Rehberi

TestAI projesine katkıda bulunmak istediğiniz için teşekkür ederiz! Bu dokümantasyon, projeye nasıl katkıda bulunabileceğinizi açıklar.

## 🤝 Katkıda Bulunma Süreci

### 1. Fork ve Clone

1. Repository'yi fork edin
2. Fork'unuzu local'inize clone edin:
```bash
git clone https://github.com/your-username/TestAI.git
cd TestAI
```

### 2. Branch Oluşturma

Yeni bir feature veya bug fix için branch oluşturun:

```bash
git checkout -b feature/your-feature-name
# veya
git checkout -b fix/your-bug-fix-name
```

**Branch İsimlendirme Kuralları:**
- `feature/`: Yeni özellikler için
- `fix/`: Bug düzeltmeleri için
- `refactor/`: Kod refactoring için
- `docs/`: Dokümantasyon değişiklikleri için
- `test/`: Test eklemeleri için

### 3. Değişikliklerinizi Yapın

- Clean Architecture prensiplerine uyun
- Kod standartlarına uyun
- Unit testler yazın
- Dokümantasyonu güncelleyin

### 4. Commit Mesajları

Anlamlı commit mesajları yazın:

```
feat: Add user authentication feature
fix: Resolve null reference exception in repository
docs: Update architecture documentation
refactor: Improve error handling in application layer
test: Add unit tests for domain entities
```

**Commit Mesaj Formatı:**
- `feat:`: Yeni özellik
- `fix:`: Bug düzeltmesi
- `docs:`: Dokümantasyon
- `style:`: Formatting, noktalama vb.
- `refactor:`: Kod refactoring
- `test:`: Test eklemeleri
- `chore:`: Build, config vb.

### 5. Push ve Pull Request

Değişikliklerinizi push edin:

```bash
git push origin feature/your-feature-name
```

GitHub'da Pull Request oluşturun.

## 📝 Kod Standartları

### C# Kod Stili

- **Naming Conventions**: 
  - PascalCase: Sınıf, metod, property isimleri
  - camelCase: Local değişkenler, parametreler
  - _camelCase: Private field'lar

- **Indentation**: 2 veya 4 space (proje genelinde tutarlı)

- **Braces**: Allman style veya K&R style (proje genelinde tutarlı)

### Clean Code Prensipleri

- **SOLID** prensiplerine uyun
- **DRY** (Don't Repeat Yourself)
- **KISS** (Keep It Simple, Stupid)
- Anlamlı isimler kullanın
- Küçük, odaklanmış metodlar yazın
- Yorumlar yerine self-documenting code yazın

### Katman Kuralları

- **Domain**: Hiçbir katmana bağımlı değil
- **Application**: Sadece Domain'e bağımlı
- **Infrastructure**: Domain ve Application'a bağımlı
- **Presentation**: Application ve Infrastructure'a bağımlı

## 🧪 Test Gereksinimleri

- Yeni özellikler için unit testler yazın
- Test coverage %80'in üzerinde olmalı
- Tüm testler geçmeli
- Test isimlendirme: `MethodName_Scenario_ExpectedResult`

## 📚 Dokümantasyon

- Yeni özellikler için README güncellemesi yapın
- Kod yorumları ekleyin (gerekli yerlerde)
- Architecture.md'yi güncelleyin (mimari değişiklikler için)

## 🔍 Code Review Süreci

1. Pull Request oluşturduğunuzda, en az bir reviewer atanır
2. Reviewer'lar kodunuzu inceler ve geri bildirimde bulunur
3. Gerekli değişiklikleri yapın
4. Tüm geri bildirimler ele alındıktan sonra PR merge edilir

## ❓ Sorularınız mı Var?

- Issue açarak sorularınızı sorabilirsiniz
- Discussions bölümünü kullanabilirsiniz

## 🙏 Teşekkürler

Katkılarınız için teşekkür ederiz! Projeyi daha iyi hale getirmek için birlikte çalışıyoruz.

