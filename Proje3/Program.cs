using System;

class Program
{
    static void Main()
    {
        Yigin gecmis = new Yigin();
        gecmis.Doldur("Öğrenci kaydı açıldı");
        gecmis.Doldur("Not bilgisi görüntülendi");
        gecmis.Doldur("Ders seçimi yapıldı");

        Console.WriteLine("Son işlem: " + gecmis.Bak());
        Console.WriteLine("\nİşlem geçmişi (son işlem ilk sırada):");
        foreach (object islem in gecmis) Console.WriteLine(islem);

        Console.WriteLine("\nGeri alınan işlem: " + gecmis.Cek());
        Console.WriteLine("Kalan işlem sayısı: " + gecmis.ElemanSayisi);
    }
}
