using System;
using System.Collections;

class Program
{
    static void Main()
    {
        HashTablo ogrenciler = new HashTablo();
        ogrenciler.Ekle(1001, "Hiba");
        ogrenciler.Ekle(1002, "Ali");
        ogrenciler.Ekle(1003, "Zeynep");

        Console.WriteLine("Öğrenci numarası ve adları:");
        foreach (DictionaryEntry ogrenci in ogrenciler)
            Console.WriteLine(ogrenci.Key + " - " + ogrenci.Value);

        Console.WriteLine("\nEleman sayısı: " + ogrenciler.ElemanSayisi);
        Console.WriteLine("1002 anahtarının hash değeri: " + ogrenciler.HashUret(1002));

        ogrenciler.Sil(1002);
        Console.WriteLine("Silme sonrası eleman sayısı: " + ogrenciler.ElemanSayisi);
    }
}
