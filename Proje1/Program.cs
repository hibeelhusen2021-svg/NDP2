using System;

class Program
{
    static void Main()
    {
        DiziListe ogrenciler = new DiziListe();

        ogrenciler.SonaEkle("Hiba - 1001");
        ogrenciler.SonaEkle("Ali - 1002");
        ogrenciler.SonaEkle("Zeynep - 1003");
        ogrenciler.ArayaEkle(1, "Mert - 1004");

        Console.WriteLine("Öğrenci listesi:");
        foreach (object ogrenci in ogrenciler) Console.WriteLine(ogrenci);

        Console.WriteLine("Eleman sayısı: " + ogrenciler.ElemanSayisi);
        Console.WriteLine("Ali listede mi? " + ogrenciler.VarMi("Ali - 1002"));

        ogrenciler.Sil(0);
        ogrenciler.Sirala();
        Console.WriteLine("\nSilme ve sıralama sonrası:");
        foreach (object ogrenci in ogrenciler) Console.WriteLine(ogrenci);
    }
}
