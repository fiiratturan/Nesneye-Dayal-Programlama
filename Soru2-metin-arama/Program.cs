using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSİ
**					2020-2021 BAHAR DÖNEMİ
**	
**				ÖDEV NUMARASI..........:1(Soru2)
**				ÖĞRENCİ ADI............:Fırat TURAN
**				ÖĞRENCİ NUMARASI.......:B201210308
**              DERSİN ALINDIĞI GRUP...:1. Öğretim B Grubu
****************************************************************************/

namespace Firat_Turan_B201210308_Soru_2
{
    class Program
    {
        static void Main(string[] args)
        {
            int sayi;
            string aranicakKelime;
            string karakterDizini;

            Console.WriteLine("1-String bir değişkende, string değer substring kullanmadan ara");
            Console.WriteLine("2-String bir değişkende, string değer substring kullanarak ara");
            Console.WriteLine("3-Alfabenin karakterlerini bir string de ara kaç adet geçiyor bul ve çiz");

            Console.WriteLine("Seçiminiz");
            sayi = Convert.ToInt16(Console.ReadLine());

            


            if (sayi == 1)//1. soru
            {

                int indexNo=0;//index numarısını tutması için değişken tanımladık.
                int adet = 0;//Kaç adet olduğunu tutması için değişken atadık.

                Console.WriteLine("Aranıcak Kelime");
                aranicakKelime = Console.ReadLine();

                Console.WriteLine("Karakter Dizini");
                karakterDizini = Console.ReadLine();

                
                for (int i = 0; i <= karakterDizini.Length - aranicakKelime.Length; i++)//Tüm cümleyi taraya bilmek için for döngüsü oluşturulduk.Çünkü indexOf metodu aranan kelimenin baştan itibaren ilk bulunduğu yeri döndürüyor
                {
                   
                    if (indexNo != -1)//IndexOf metodu veri bulamadığı zaman -1 değerini döndürdüğü için kontrol sağladık.
                    {
                        indexNo = karakterDizini.IndexOf(aranicakKelime, i);//IndexOf metodu ile aranan kelimenin i den itibaren ilk bulunduğu indeksini döndürdük.
                        i = indexNo;//Sıfırdan başlamaması için bulundu yerden devam etmesi için indexNo yu i ye eşitledik.
                        if (indexNo != -1)//Son bulunan indexten sonra başka aranan kelime bulamadığından -1 döndürmesini engelledik.
                        {
                            adet++;//Aranan kelimeyi adedini bulmak için kullandık.
                            Console.WriteLine("Kelime: " + aranicakKelime + " Indis: " + indexNo.ToString());//Indis değerlerini yazırdık
                        }
                            
                    }
                   
                }
                Console.WriteLine("Kelime: " + aranicakKelime + " Adet: " + adet.ToString());//Adet bilgisini yazdırdık.
                Console.ReadKey();
            }

            if (sayi == 2)//Soru 2
            {
                int sayac=0;
                int adet = 0;

                Console.WriteLine("Aranıcak Kelime");
                aranicakKelime = Console.ReadLine();

                Console.WriteLine("Karakter Dizini");
                karakterDizini = Console.ReadLine();

                for (int i = 0; i <= karakterDizini.Length - aranicakKelime.Length; i++)//Tüm cümleyi taraya bilmek için for döngüsü oluşturulduk.
                {
                    
                    sayac++;//Indısı hesaplamak için sayaç kullandık
                    if(karakterDizini.Substring(i,aranicakKelime.Length)==aranicakKelime)//i'ninci elemandan başlayıp aradığımız kelimenin uzunluğu kadar Substring metodu ile arama yaptık.
                    {
                        Console.WriteLine("Kelime: " + aranicakKelime + " Indis: " + (sayac - 1).ToString()) ;//Indis numarasını yazdırdık.
                        adet++;//Adet bilgisini tuttuk.
                    }
                }
                Console.WriteLine("Kelime: " + aranicakKelime + " Adet: " + adet.ToString());//Adet bilgisini yazdırdık.
                Console.ReadKey();
            }

            if (sayi == 3)
            {
                Console.WriteLine("Karakter Dizini");
                karakterDizini = Console.ReadLine();

                Console.WriteLine("---------------------------");

                KarakterHesapla(karakterDizini, 'a');
                KarakterHesapla(karakterDizini, 'b');
                KarakterHesapla(karakterDizini, 'c');
                KarakterHesapla(karakterDizini, 'ç');
                KarakterHesapla(karakterDizini, 'd');
                KarakterHesapla(karakterDizini, 'e');
                KarakterHesapla(karakterDizini, 'f');
                KarakterHesapla(karakterDizini, 'g');
                KarakterHesapla(karakterDizini, 'ğ');
                KarakterHesapla(karakterDizini, 'ı');
                KarakterHesapla(karakterDizini, 'i');
                KarakterHesapla(karakterDizini, 'j');
                KarakterHesapla(karakterDizini, 'k');
                KarakterHesapla(karakterDizini, 'l');
                KarakterHesapla(karakterDizini, 'm');
                KarakterHesapla(karakterDizini, 'n');
                KarakterHesapla(karakterDizini, 'o');
                KarakterHesapla(karakterDizini, 'ö');
                KarakterHesapla(karakterDizini, 'p');
                KarakterHesapla(karakterDizini, 'q');
                KarakterHesapla(karakterDizini, 'r');
                KarakterHesapla(karakterDizini, 's');
                KarakterHesapla(karakterDizini, 'ş');
                KarakterHesapla(karakterDizini, 't');
                KarakterHesapla(karakterDizini, 'u');
                KarakterHesapla(karakterDizini, 'ü');
                KarakterHesapla(karakterDizini, 'v');
                KarakterHesapla(karakterDizini, 'w');
                KarakterHesapla(karakterDizini, 'x');
                KarakterHesapla(karakterDizini, 'y');
                KarakterHesapla(karakterDizini, 'z');
                Console.ReadKey();
            }
        }
        private static void KarakterHesapla(string karakterDizini,char karakter)
        {
            int sayac = 0;//Harf adedini tutması için sayaç oluşturduk.
            
            for (int i = 0; i < karakterDizini.Length; i++)
            {
                if (karakterDizini[i] == Char.ToLower(karakter) || karakterDizini[i] == Char.ToUpper(karakter))//Gelen değeri büyük ve küçük harfe göre arama yaptık
                {
                    sayac++;
                }
            }

            Console.Write(karakter + " " + sayac.ToString());//Harf Adedini yazdırdık
            for (int j = 0; j < sayac; j++)//Adet kadar "*" değeri yazdırdık
            {
                Console.Write(" * ");
                
            }
            Console.WriteLine(" ");
        }
    }
}
