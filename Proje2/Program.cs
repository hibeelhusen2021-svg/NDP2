using System;

class Program
{
    static void Main()
    {
        Kuyruk danisma = new Kuyruk();
        danisma.KuyrugaGir("1001 - Hiba");
        danisma.KuyrugaGir("1002 - Ali");
        danisma.KuyrugaGir("1003 - Zeynep");

        Console.WriteLine("Sıradaki öğrenci: " + danisma.Bak());
        Console.WriteLine("\nBekleyen öğrenciler:");
        foreach (object ogrenci in danisma) Console.WriteLine(ogrenci);

        Console.WriteLine("\nİşlem yapılan öğrenci: " + danisma.KuyruktanCik());
        Console.WriteLine("Kalan öğrenci sayısı: " + danisma.ElemanSayisi);
    }
}
