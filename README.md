# NYP Lab - Akıllı Ev Cihaz Yönetimi

## Hafta 2 - Tasarım Notları

### Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?
Hafta 1'de `Cihaz` normal (somut) bir sınıftı ve cihaz türünü `CihazTuru` enum'ı ile tutuyordu. Hafta 2'de `CihazTuru` enum'ı kaldırıldı ve `Cihaz` sınıfı tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak davranışlarını (`Ac()`, `Kapat()`) barındıran **`abstract`** bir temel sınıfa dönüştürüldü. Ayrıca `BilgileriGoster()` metodu `abstract` yapılarak her alt sınıfın kendi bilgilerini kendi formatında yazdırması sağlandı.

### Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?
Her cihaz türünün kendine özgü özellikleri ve kuralları vardır: `Lamba` parlaklık (`1–100`), `Klima` hedef sıcaklık (`16–30 °C`) tutarken `GuvenlikSistemi` yalnızca açık/kapalı durumuna sahiptir. Bunları tek bir `Cihaz` sınıfında `if/else` ve enum ile yönetmek yerine ayrı alt sınıflara ayırmak, kalıtım ve polimorfizm sayesinde kodu daha düzenli, okunabilir ve yeni cihaz türleri eklemeye açık hale getirir.

### `IAyarlanabilir` neden yalnızca `Lamba` ve `Klima`da kullanıldı?
`Lamba` ve `Klima` çalışma sırasında değeri değiştirilebilen (parlaklık ve hedef sıcaklık) cihazlardır; bu ortak yetenek `IAyarlanabilir` arayüzü ile ifade edilmiştir. `GuvenlikSistemi` ise ayarlanabilir bir değere sahip olmadığı için bu arayüzü uygulamamıştır. Böylece menüde `is IAyarlanabilir` kontrolüyle ayarlanabilir olmayan cihazlar kolayca ayırt edilebilmektedir.

## Hafta 3 - Bildirim Sistemi ve Tasarım Notları

### `CihazYoneticisi` neden oluşturuldu?
Hafta 2'de `Program` sınıfı hem kullanıcı menüsünü yönetiyor hem de cihaz listesini tutup ekleme, bulma, açma, kapatma ve ayarlama işlemlerini yapıyordu. Hafta 3'te bu iş mantığı `CihazYoneticisi` sınıfına taşınarak `Program` sınıfının yalnızca menü ve kullanıcı girdileriyle ilgilenmesi sağlandı.

### `CihazYoneticisi` neden doğrudan `KonsolBildirimServisi`ne bağlı değildir?
Doğrudan `KonsolBildirimServisi`ne bağlı olsaydı ileride SMS, e-posta gibi farklı bir bildirim yöntemi eklemek istediğimizde `CihazYoneticisi` sınıfını değiştirmemiz gerekirdi. `IBildirimServisi` arayüzü üzerinden çalışması sayesinde bildirim yöntemi değişse bile `CihazYoneticisi` koduna dokunulmaz.

### Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılığın `CihazYoneticisi` içinde `new` ile oluşturulması yerine constructor üzerinden dışarıdan verilmesi (Dependency Injection) sınıfın hangi somut bildirim servisini kullandığını bilmesini engeller. Böylece farklı bir `IBildirimServisi` implementasyonu `Program` tarafında tek satırda değiştirilebilir.

### Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları nelerdir?
- **Single Responsibility Principle (SRP):** `Program` sadece menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirim göndermeyi, `Lamba`/`Klima`/`GuvenlikSistemi` ise yalnızca kendi durum ve davranışlarını yönetir.
- **Open/Closed Principle (OCP):** Yeni bir bildirim servisi (`IBildirimServisi`) veya yeni bir cihaz türü (`Cihaz`) eklendiğinde mevcut `CihazYoneticisi` sınıfında değişiklik yapmaya gerek kalmaz.
- **Interface Segregation Principle (ISP):** `IAyarlanabilir` arayüzü yalnızca ayarlanabilen `Lamba` ve `Klima` sınıflarına uygulanmış, `GuvenlikSistemi` gereksiz metotları uygulamaya zorlanmamıştır.
- **Dependency Inversion Principle (DIP):** `CihazYoneticisi`, somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne bağımlıdır.
