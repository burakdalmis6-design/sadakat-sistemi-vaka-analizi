# Sadakat Sistemlerinde Idempotency Vaka Analizi

**[Canlı Simülasyonu Aç](https://burakdalmis6-design.github.io/sadakat-sistemi-vaka-analizi/)**

Mobil uygulamalarda sıkça karşılaşılan bir iş mantığı (business logic) hatasını ve çözümünü göstermek için hazırladığım küçük C# simülasyonu ve arayüz demosu. Tamamen eğitim ve mimari inceleme amaçlıdır, herhangi bir kurumla bağlantılı değildir.

## Sorun Nasıl Oluşuyor?

Ayda yalnızca bir kez alınabilen ücretsiz bir paket tanımlandığında, hat tarafında paket tek sefer aktifleşir (örneğin 6 GB sabit kalır). Ancak puanlama servisi hattın gerçek durumunu kontrol etmek yerine gelen her `ADD_PACKAGE` olayını sayıyorsa, aynı butona tekrar basıldığında genel işlem kotası (ör. 36) dolana kadar her seferinde ekstra puan yazılır.

## Çözüm

Bu durumun önüne geçmek için iki temel kontrol gerekiyor:

- Kullanıcı, paket ve dönem bilgisinden oluşan bir idempotency anahtarını (`user_id:package_id:period`) Redis veya veritabanı tarafında kilitlemek.
- Puan kazanımını arayüzdeki buton tıklamasına değil, veritabanında gerçekten yeni bir paket kaydı oluşmasına bağlamak.

## Dosyalar ve Çalıştırma

- `LoyaltySimulation.cs`: Hatalı ve düzeltilmiş akışları karşılaştıran C# konsol kodu.
- `index.html`: Tarayıcıda çalışan iki ekranlı görsel simülasyon.

C# kodunu test etmek için bir .NET konsol projesinde `Program.cs` yerine koyup `dotnet run` ile çalıştırabilirsiniz.
