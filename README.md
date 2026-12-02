# Nesneye Dayalı Programlama Ödevi

Sakarya Üniversitesi Nesneye Dayalı Programlama dersi (2020-2021 Bahar) 1. ödevi. İki ayrı C# konsol uygulamasından oluşur. Soruların tam metni `docs/odev-tanimi.pdf` dosyasındadır.

## Sorular

| Klasör | Konu |
|---|---|
| [Soru1-kale-yerlestirme](Soru1-kale-yerlestirme) | 8×8 satranç tahtasına birbirini yemeyen 8 kaleyi rastgele yerleştirme |
| [Soru2-metin-arama](Soru2-metin-arama) | Metin içinde kelime arama (Substring'li ve Substring'siz) ve harf frekansı |

### Soru 1: Kale yerleştirme

- `ChessBoard` sınıfı 8×8 bir `string` matrisi tutar ve tahtayı `*` ile doldurup ekrana çizer (`ShowBaseBoard`).
- `Castle` sınıfı rastgele bir (x, y) konumu ve `K` adını tutar; `CastleRandom()` konumu yeniden üretir.
- Her yeni kale yerleştirildiğinde:
  - `SameLocationControl` başka bir kalenin üzerine denk gelip gelmediğine bakar.
  - `CastleControl` önceki kalelerle aynı satır veya sütunda olup olmadığına (birbirini yeme durumuna) bakar. Yiyorsa "Kaleler birbirini yiyor" yazar ve son kalenin konumunu yeniden rastgele belirler.
- Her adımda tahta yeniden çizilir ve devam etmek için tuşa basılması beklenir. Sonunda 8 kale, her satır ve sütunda bir tane olacak şekilde yerleşir.

### Soru 2: Metin arama

Program açılışta üç seçenek sunar:

1. **Substring kullanmadan arama**: `IndexOf(kelime, i)` ile aranan kelimenin geçtiği her indisi ve toplam adedi yazdırır.
2. **Substring ile arama**: Her konumda `Substring(i, kelime.Length)` karşılaştırması yapar; iç içe geçen eşleşmeleri de bulur.
3. **Harf frekansı**: Türk alfabesindeki her harfin (`ç`, `ğ`, `ı`, `ö`, `ş`, `ü` dahil) metinde kaç kez geçtiğini sayar ve yazdırır.

Örnek (seçenek 1, kelime `ana`, metin `muz ana banana`):

```
Kelime: ana Indis: 4
Kelime: ana Indis: 9
Kelime: ana Indis: 11
Kelime: ana Adet: 3
```

## Kullanılan Teknolojiler

- C#, .NET Framework 4.7.2
- Visual Studio 2019

## Klasör Yapısı

```
Soru1-kale-yerlestirme/
├── KaleYerlestirme.sln / KaleYerlestirme.csproj
├── Program.cs            # ChessBoard, Castle ve yerleştirme mantığı
├── App.config
└── Properties/AssemblyInfo.cs
Soru2-metin-arama/
├── MetinArama.sln / MetinArama.csproj
├── Program.cs            # Menü, iki arama yöntemi, harf frekansı
├── App.config
└── Properties/AssemblyInfo.cs
docs/
└── odev-tanimi.pdf       # Ödev soruları
```

## Derleme ve Çalıştırma

### Visual Studio (Windows)

İlgili klasördeki `.sln` dosyasını açıp `F5` ile çalıştırın.

### Komut satırı

Windows'ta Visual Studio Developer Command Prompt ile:

```bash
msbuild Soru2-metin-arama/MetinArama.sln
Soru2-metin-arama\bin\Debug\MetinArama.exe
```

Linux/macOS'ta [Mono](https://www.mono-project.com/) ile:

```bash
msbuild Soru2-metin-arama/MetinArama.sln
mono Soru2-metin-arama/bin/Debug/MetinArama.exe
```

Soru 1 her adımda `Console.ReadKey()` ile tuş beklediği için gerçek bir terminalde çalıştırılmalıdır.
