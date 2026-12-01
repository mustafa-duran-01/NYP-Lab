# NYP Lab - Akıllı Ev Cihaz Yönetimi

## Hafta 2 - Tasarım Notları

### Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?
Hafta 1'de `Cihaz` normal (somut) bir sınıftı ve cihaz türünü `CihazTuru` enum'ı ile tutuyordu. Hafta 2'de `CihazTuru` enum'ı kaldırıldı ve `Cihaz` sınıfı tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak davranışlarını (`Ac()`, `Kapat()`) barındıran **`abstract`** bir temel sınıfa dönüştürüldü. Ayrıca `BilgileriGoster()` metodu `abstract` yapılarak her alt sınıfın kendi bilgilerini kendi formatında yazdırması sağlandı.

### Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?
Her cihaz türünün kendine özgü özellikleri ve kuralları vardır: `Lamba` parlaklık (`1–100`), `Klima` hedef sıcaklık (`16–30 °C`) tutarken `GuvenlikSistemi` yalnızca açık/kapalı durumuna sahiptir. Bunları tek bir `Cihaz` sınıfında `if/else` ve enum ile yönetmek yerine ayrı alt sınıflara ayırmak, kalıtım ve polimorfizm sayesinde kodu daha düzenli, okunabilir ve yeni cihaz türleri eklemeye açık hale getirir.

### `IAyarlanabilir` neden yalnızca `Lamba` ve `Klima`da kullanıldı?
`Lamba` ve `Klima` çalışma sırasında değeri değiştirilebilen (parlaklık ve hedef sıcaklık) cihazlardır; bu ortak yetenek `IAyarlanabilir` arayüzü ile ifade edilmiştir. `GuvenlikSistemi` ise ayarlanabilir bir değere sahip olmadığı için bu arayüzü uygulamamıştır. Böylece menüde `is IAyarlanabilir` kontrolüyle ayarlanabilir olmayan cihazlar kolayca ayırt edilebilmektedir.
