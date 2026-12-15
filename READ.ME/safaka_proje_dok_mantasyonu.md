# SafakA

**SafakA**, hasta kayıt ve arama süreçlerini yöneten, arka planda SQLite veritabanı ve yapay zeka destekli yorumlama sistemi kullanan bir C# (Windows Forms) masaüstü uygulamasıdır.

---

## 🛠️ Kullanılan Teknolojiler

* **Dil ve Çatı:** C# / .NET (Windows Forms)
* **Veritabanı:** SQLite
* **IDE:** Visual Studio
* **Ek Özellikler:** Yapay Zeka (AI) Entegrasyonu

---

## 🚀 Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

### 1. Projeyi Klonlayın
Terminal veya Visual Studio üzerinden depoyu bilgisayarınıza indirin:
```bash
git clone https://github.com/ahmetcaglararslantas-dev/SafakA.git
```

### 2. Visual Studio ile Açın
* Proje klasöründeki `SafakA.sln` dosyasını **Visual Studio** ile açın.

### 3. Bağımlılıkları (NuGet Paketlerini) Yükleyin
* Visual Studio projeyi açtığında eksik NuGet paketlerini otomatik olarak yükleyecektir.
* Otomatik yüklenmezse: Solution Explorer'da çözüme (Solution) sağ tıklayın ve **"Restore NuGet Packages"** seçeneğine tıklayın.

### 4. SQLite Veritabanı Yapılandırması
* Yerel veritabanı dosyası (`.db` / `.sqlite`) güvenlik ve temiz geliştirme ortamı amacıyla `.gitignore` ile hariç tutulmuştur.
* Projedeki `Data` klasörü altındaki veritabanı bağlantı ayarlarını (Connection String) kontrol edin.
* Uygulama ilk çalıştırıldığında veritabanı dosyası otomatik oluşmuyorsa, ilgili şemaya uygun boş bir SQLite veritabanı oluşturup bağlantı yolunu güncelleyin.

### 5. Projeyi Çalıştırın
* Visual Studio üst menüsünden **Start (F5)** butonuna basarak uygulamayı derleyip başlatabilirsiniz.

---

## 📂 Proje Yapısı

* **`Data/`**: Veritabanı bağlantıları ve SQLite veri erişim katmanı.
* **`Services/`**: Arka plan servisleri ve yapay zeka (AI) entegrasyon mantığı.
* **`frmLogin.cs` & `frmMain.cs`**: Uygulamanın giriş ve ana ekran formları.
* **`ucNewPatient.cs` & `ucSearchPatient.cs`**: Yeni hasta ekleme ve hasta arama kullanıcı kontrolleri (UserControls).
* **`Patient.cs`**: Hasta veri modeli.
* **`UIHelper.cs`**: Arayüz yardımcı metotları.

---

## 📌 Geliştirme Hedefleri (Yapılacaklar / TODO)

Mevcut aşamada öncelikli olarak üzerinde çalışılacak geliştirmeler şunlardır:

- [ ] **Arka Plan Yorumlama Sistemi:** Uygulamanın arka planındaki analiz/yorumlama mekanizmasının geliştirilmesi ve optimize edilmesi.
- [ ] **Yapay Zeka Dil Desteği (Türkçe Sabitleme):** Yapay zekanın şu an Türkçe ve İngilizce karışık yanıtlar üretme sorununun giderilerek, çıktıların tamamen **Türkçe** olacak şekilde sabitlenmesi (prompt/sistem talimatı veya dil filtresi düzenlemesi).

---

## 🤝 Geliştirme Akışı

Değişikliklerinizi yaparken ana dalı (`master`/`main`) korumak için yeni bir dal (branch) açıp çalışmanız önerilir:
```bash
git checkout -b gelistirme/ozellik-adi
```
Değişikliklerinizi tamamladıktan sonra Visual Studio'daki **Git Changes** sekmesinden commit ve push işlemlerini gerçekleştirebilirsiniz.