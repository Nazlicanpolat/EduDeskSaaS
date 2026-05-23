# EduDesk SaaS - Çok Kiracılı (Multi-Tenant) Mikroservis Altyapısı

Bu proje, ölçeklenebilir ve yüksek güvenlikli bir eğitim yönetim sistemi (LMS) ve destek paneli SaaS platformu mimarisidir. Projedeki tüm servisler asenkron, izole ve güvenli mimari pratiklerine uygun olarak geliştirilmiştir.

##  Öne Çıkan Mimari Özellikler & Mühendislik Tercihleri

1. **API Gateway (YARP):** Tüm mikroservislerin önünde tek bir giriş kapısı kurgulanmıştır. Gelen HTTP isteklerinin başlıklarından (`X-Tenant-Id`) kiracı bilgisi yakalanarak iç servislere güvenli bir şekilde iletilir.
2. **Çok Kiracılılık (Multi-Tenancy) & Row-Level Security (RLS):** `shared` katmanında kurgulanan `ITenantProvider` yapısı sayesinde her kiracının verisi izole edilmiştir. Veri katmanında, kiracıların birbirlerinin verilerini görmesini engelleyen filtreleme mekanizmaları (In-Memory Data Repository / RLS Simülasyonu) devreye alınmıştır.
3. **Bracket Öncelik Algoritması:** Destek taleplerinin (Tickets) kuyruktaki sırasını belirlemek için ters orantılı bir algoritma tasarlanmıştır. `Skor = (Aciliyet * Plan Katsayısı) * (100 / Kalan SLA Süresi)` formülü kullanılarak, kalan süresi en az olan acil biletlerin kuyrukta en öne çıkması sağlanmıştır.
4. **Asenkron İletişim (MassTransit Event-Driven):** Servisler arası senkron HTTP çağrıları tamamen yasaklanmıştır. Öğrenci sınavı bitirdiğinde `learning-service` bir `ExamCompletedEvent` yayınlar; `worker-service` ise arka planda bu mesajı tüketerek (Consume) sertifika üretim hattını asenkron tetikler.
5. **Gelişmiş Güvenlik (JWT & HMAC):** Kullanıcı rolleri (Admin, Instructor, Student, Support) 15 dakikalık kısa ömürlü JWT Access Token'lar ile korunur. Sınav görselleri ve sertifika indirme bağlantıları için 30 dakika geçerli, manipüle edilemez **HMAC-SHA256** imzalı güvenli URL'ler üretilir.

## 🛠 Sistem Bileşenleri
* **EduDesk.ApiGateway:** İstek yönlendirme ve Tenant izleme merkezi.
* **EduDesk.IdentityService:** JWT Token ve rol yönetim modülü.
* **EduDesk.LearningService:** Sınav tamamlama ve HMAC güvenli bağlantı üretim servisi.
* **EduDesk.SupportService:** RLS destekli veri izolasyonu ve Bracket algoritmasının işlendiği yer.
* **EduDesk.WorkerService:** Arka planda asenkron event'leri toplayan işleyici (Consumer).
* **EduDesk.Shared:** Tüm sistemin ortak kullandığı çekirdek kütüphane (Shared Kernel).

##  Projeyi Çalıştırma
Tüm servisler .NET 8.0 ile geliştirilmiş olup, Docker orkestrasyonuna hazırdır:
```bash
docker-compose up -d