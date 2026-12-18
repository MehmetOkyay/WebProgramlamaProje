# WebProgramlamaProje - Veteriner Klinik Sistemi

- Başlık : Veteriner Klinik Sistemi
- Numara ve Ad/Soyad : B241210007 Mehmet OKYAY
- Ders Grubu : 1. Öğretim B grubu
- Github : https://github.com/MehmetOkyay/WebProgramlamaProje


## Proje Hakkında

ASP.NET Core MVC ile veteriner klinik randevu sistemi. Hayvan sahipleri, veterinerin müsaitlik durumuna göre randevu alabilir. Randevuyu aldıktan sonra iptal edebilir. Hayvan ekleyebilir, hayvana aşı kaydı ekleyebilir. Her hayvan sahibi kendi hayvanına erişir. Veteriner randevuları onaylayabilir, tamamlayabilir, reddedebilir. Randevu notu ekleyebilir. Her veteriner sadece kendi randevularına erişebilir. Admin bütün bilgileri görebiliyor ve düzenleyebiliyor. Aynı zamanda hayvan sahibinin yaptığı işlemler dışardan bir MCP sunucusu ve REST API yardımıyla da yapılabiliyor. 

Kullanılan Teknolojiler : ASP.NET Core MVC (.NET 10 LTS), C#, SQLite, Entity Framework Core, LINQ, ASP.NET Core Identity, ModelContextProtocol.AspNetCore, Bootstrap 5


## ER Diyagramı

```mermaid
erDiagram
    AspNetUsers ||--o| HayvanSahibi : "kullaniciId"
    AspNetUsers ||--o| Veteriner : "kullaniciId"
    HayvanSahibi ||--o{ EvcilHayvan : "hayvanSahibiId"
    EvcilHayvan ||--o{ AsiKaydi : "asiKayitlari"
    EvcilHayvan ||--o{ Randevu : "evcilHayvanId"
    Veteriner ||--o{ Randevu : "veterinerId"
    Hizmet ||--o{ Randevu : "hizmetId"
    Veteriner }o--o{ Hizmet : "veteriner-hizmet"
    Veteriner ||--o{ MusaitZamanlar : "veterinerId"
    Klinik ||--o{ Hizmet : "hizmet"
    Klinik ||--o{ Veteriner : "klinik"
    Klinik ||--o{ AsiKaydi : "klinik"

    AspNetUsers {
        string Id PK
        string Email
    }
    HayvanSahibi {
        int id PK
        string ad
        string soyad
        string kullaniciId FK
    }
    EvcilHayvan {
        int id PK
        string ad
        int hayvanSahibiId FK
        string tur
        string irk
        datetime dogumTarihi
        string cinsiyet
        string kilo
    }
    AsiKaydi {
        int id PK
        int evcilHayvanId FK
        string asiAdi
        datetime asiTarihi
        datetime sonrakiAsiTarihi
        string aciklama
    }
    Hizmet {
        int id PK
        string hizmetAdi
        int sureDakika
        int ucreti
    }
    Veteriner {
        int id PK
        string ad
        string soyad
        string uzmanlikAlani
        string kullaniciId FK
    }
    MusaitZamanlar {
        int id PK
        int veterinerId FK
        date tarih
        time baslangicSaati
        time bitisSaati
    }
    Randevu {
        int id PK
        int evcilHayvanId FK
        int veterinerId FK
        int hizmetId FK
        date randevuTarihi
        time baslangicZamani
        time bitisZamani
        int randevuDurumu
        string aciklama
        string randevuNotu
    }
    Klinik {
        int id PK
        string calismaSaati
    }
```

Bir hayvan sahibinin birden fazla hayvanı olabiliyor. Bir hayvanın birden fazla aşı kaydı da olabiliyor. Aşı kayıtları ayrı tabloda duruyor. Randevu; hayvan, veteriner ve hizmeti birbirine bağlıyor. Bir hayvanın birden fazla randevusu olabilir. Bir randevu yalnızca bir hayvana ait olabilir. Bir hayvan sahibinin birden fazla randevusu olabilir. Bir veterinerin de birden fazla randevusu olabilir. Veterinerin müsait saatleri ayrı tabloda tutulur ve birden fazla müsait saati olabilir. 


## Ekran Görüntüleri

### Ana sayfa
![Ana sayfa](docs/ekran-goruntuleri/ana-sayfa.png)

### Hayvanlarım ve aşı kayıtları
![Hayvanlarım](docs/ekran-goruntuleri/hayvanlarim.png)
![Aşı kayıtları](docs/ekran-goruntuleri/hayvan-asi-kayitlari.png)

### Randevu alma
![Randevu alındı](docs/ekran-goruntuleri/randevu-alindi.png)
![Çakışma uyarısı](docs/ekran-goruntuleri/randevu-cakisma.png)
![Randevu detayı (üye)](docs/ekran-goruntuleri/randevu-detay-uye.png)

### Veteriner: onayla, reddet, muayene notu
![Randevu listesi](docs/ekran-goruntuleri/randevu-listesi.png)
![Onayla ve reddet](docs/ekran-goruntuleri/randevu-onayla-reddet.png)

### Yönetim paneli
![Admin paneli](docs/ekran-goruntuleri/admin-paneli.png)
![Hizmetler](docs/ekran-goruntuleri/hizmetler.png)
![Veterinerler](docs/ekran-goruntuleri/veterinerler.png)
![Hizmet raporu](docs/ekran-goruntuleri/rapor.png)

### Yetkisiz erişim
![Erişim engellendi](docs/ekran-goruntuleri/erisim-engellendi.png)

### REST API
![API: hizmet listesi](docs/ekran-goruntuleri/api-hizmetler.png)
![API: girişsiz istek](docs/ekran-goruntuleri/api-401.png)


## REST API

API'de LINQ kullandım ve entity sınıflarını doğrudan döndürmek yerine DTO'lara çevirdim. Giriş yapmamış istek 401, yetkisiz istek 403 alıyor.

* `GET /api/hizmetler`: hizmet listesi. `?ara=aşı` yazınca arama yapıyor.
* `POST /api/hizmetler`: hizmet ekler, sadece Admin. Eksik veya hatalı bilgide 400 veriyor.
* `GET /api/randevular`: giriş yapan kişinin görebildiği randevular. Üye kendi randevularını, veteriner kendisine gelenleri, Admin hepsini görüyor.
* `POST /api/randevular`: üye randevu oluşturur. Saat doluysa 409 dönüyor.
* `PUT /api/randevular/{id}/onayla`: randevuyu onaylar. Veteriner başkasının randevusunu onaylamaya çalışırsa 403 alıyor.
* `GET /api/rapor/hizmetler`: hizmet başına randevu sayısı ve gelir, sadece Admin.

Örnek istek, `POST /api/randevular`:

```json
{ "evcilHayvanId": 2, "veterinerId": 1, "hizmetId": 2, "randevuTarihi": "2026-12-21", "baslangicZamani": "10:00:00" }
```

Cevap, `201 Created`:

```json
{ "id": 6, "randevuDurumu": "Beklemede", "evcilHayvanAdi": "mavi", "hizmetAdi": "Muayene" }
```

Aynı saate tekrar istek atınca `409 Conflict`:

```json
{ "hata": "Seçilen saatler başka bir randevu ile çakışıyor" }
```

## MCP

MCP sunucusu uygulamanın içinde, `https://localhost:7187/mcp` adresinde çalışıyor. Bağlanırken e-posta ve şifre Basic kimlik doğrulamasıyla gönderiliyor, gönderilmezse 401 geliyor. Araçlar kimin istek yaptığına bakıp sadece o kullanıcının verisiyle çalışıyor. MVC ve API ile aynı servisleri kullanıyorlar.

Araçlar:

* `hayvanlarimi_listele`: kullanıcının hayvanları
* `randevularimi_listele`: kullanıcının randevuları
* `hizmetleri_listele`: hizmetler, süre ve ücret
* `veterinerleri_listele`: veterinerler
* `musait_zamanlari_getir`: veterinerin bir günkü boş saatleri
* `asi_takvimi`: hayvan adı verilince geçmiş ve yaklaşan aşıları
* `randevu_olustur`: randevu oluşturur (yazma)
* `randevu_iptal_et`: kullanıcının kendi randevusunu iptal eder (yazma)

MCP Inspector ile denedim:

![Araç listesi](docs/ekran-goruntuleri/mcp-araclar.png)
![asi_takvimi](docs/ekran-goruntuleri/mcp-asi-takvimi.png)
![randevu_olustur](docs/ekran-goruntuleri/mcp-randevu-olustur.png)
![Başkasının randevusunu iptal etmeye çalışma](docs/ekran-goruntuleri/mcp-yetkisiz.png)