using System;
using System.Collections;

class Program
{
    static void Main()
    {
        SiraliListe ogrenciler = new SiraliListe();

        ogrenciler.Ekle(1003, "Zeynep");
        ogrenciler.Ekle(1001, "Hiba");
        ogrenciler.Ekle(1002, "Ali");

        Console.WriteLine("Numaraya göre sıralı öğrenciler:");
        foreach (DictionaryEntry ogrenci in ogrenciler)
            Console.WriteLine(ogrenci.Key + " - " + ogrenci.Value);

        Console.WriteLine("\nEleman sayısı: " + ogrenciler.ElemanSayisi);
        Console.WriteLine("1002 hash değeri: " + ogrenciler.HashUret(1002));

        // int anahtar ile Sil(int indeks) karışmaması için object dönüşümü yapılır.
        ogrenciler.Sil((object)1002);

        Console.WriteLine("\n1002 anahtarı silindikten sonra:");
        foreach (DictionaryEntry ogrenci in ogrenciler)
            Console.WriteLine(ogrenci.Key + " - " + ogrenci.Value);

        Console.WriteLine("\nAnahtarlar:");
        foreach (object anahtar in ogrenciler.Anahtarlar)
            Console.WriteLine(anahtar);

        Console.WriteLine("Değerler:");
        foreach (object deger in ogrenciler.Degerler)
            Console.WriteLine(deger);
    }
}
