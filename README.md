
# Öğrenci Ders Notu ve Başarı Analiz Otomasyonu

## Proje Hakkında

Bu proje, Manisa Celal Bayar Üniversitesi Kırkağaç Meslek Yüksekokulu BLI 1117 Programlama Temelleri dersi kapsamında geliştirilen iki kişilik bir ekip projesidir.

Projenin amacı, öğrencilerin sınav notlarını kaydetmek, başarı durumlarını hesaplamak ve sınıf başarı analizini gerçekleştirmektir.

## Kullanılan Teknolojiler

- C#
- .NET 10.0
- Visual Studio 2026
- Git ve GitHub

## Proje Özellikleri

- Öğrenci ekleme
- Öğrencileri listeleme
- Öğrenci adına göre arama
- Vize ve final notu kontrolü
- Ağırlıklı ortalama hesaplama
- Harf notu belirleme
- Geçti veya kaldı durumunu belirleme
- `Array.Sort` ve `Array.Reverse` ile başarıya göre sıralama (yüksekten düşüğe)
- Özyinelemeli (Recursive) metotlarla sınıf not toplamı ve geçen öğrenci sayısı hesaplama
- Detaylı sınıf başarı raporu (sınıf ortalaması, geçen/kalan sayısı, başarı oranı, en yüksek/en düşük ortalama ve harf notu dağılımı)

## Not Hesaplama Sistemi

- Vize ağırlığı: %40
- Final ağırlığı: %60
- Geçme notu: 60
- Maksimum öğrenci kapasitesi: 100

Ortalama = (Vize x 0.40) + (Final x 0.60)

## Kullanılan Programlama Yapıları

- Değişkenler ve sabitler
- Aritmetik ve mantıksal operatörler
- If-else ve switch-case
- For, foreach, while ve do-while döngüleri
- Tek ve çok boyutlu diziler
- Dizi metotları (`Array.Sort`, `Array.Reverse`, `Array.IndexOf`)
- String metotları
- Parametre alan ve değer döndüren metotlar
- Özyinelemeli (Recursive) metotlar

## Projeyi Çalıştırma

1. GitHub deposunu bilgisayarınıza klonlayın.
2. OgrenciNotAnalizi.slnx dosyasını Visual Studio ile açın.
3. Ctrl + F5 tuşlarına basarak programı çalıştırın.

Öğrenci bilgileri program belleğinde saklanmaktadır.
Program kapatıldığında kayıtlar silinir.

## Proje Durumu

Temel modüller, başarıya göre sıralama, özyinelemeli (recursive) hesaplama metotları ve sınıf başarı raporu tamamlandı.
