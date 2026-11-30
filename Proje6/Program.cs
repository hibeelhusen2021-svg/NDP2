using System;

class Program
{
    static void Main()
    {
        GenerikListe<int> numaralar = new GenerikListe<int>();

        numaralar.Ekle(1003);
        numaralar.Ekle(1001);
        numaralar.Ekle(1004);
        numaralar.Ekle(1, 1002);

        Console.WriteLine("Öğrenci numaraları:");
        foreach (int numara in numaralar)
            Console.WriteLine(numara);

        Console.WriteLine("\n1002 numarası var mı? " + numaralar.VarMi(1002));
        Console.WriteLine("1002 numarasının indeksi: " + numaralar.Bul(1002));
        Console.WriteLine("0. indeks: " + numaralar[0]);

        // Değere göre silme: object dönüşümü, indeks overload'undan ayırır.
        numaralar.Sil((object)1003);
        // İndekse göre silme örneği:
        // numaralar.Sil(0);

        numaralar.Sirala();
        Console.WriteLine("\nSilme ve sıralama sonrası:");
        foreach (int numara in numaralar)
            Console.WriteLine(numara);

        numaralar.TerCevir();
        Console.WriteLine("\nTerCevir sonrası:");
        foreach (int numara in numaralar)
            Console.WriteLine(numara);

        GenerikListe<string> isimler = new GenerikListe<string>();
        isimler.Ekle("Hiba");
        isimler.Ekle("Ali");
        isimler.Sil("Ali");

        Console.WriteLine("\nİsimler:");
        foreach (string isim in isimler)
            Console.WriteLine(isim);
    }
}
