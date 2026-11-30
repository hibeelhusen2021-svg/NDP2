using System;
using System.Collections;

public class Yigin : IEnumerable
{
    private object[] elemanlar;
    public int ElemanSayisi { get; private set; }

    public Yigin()
    {
        elemanlar = new object[4];
        ElemanSayisi = 0;
    }

    public void Doldur(object deger)
    {
        if (ElemanSayisi == elemanlar.Length)
        {
            object[] yeni = new object[elemanlar.Length * 2];
            Array.Copy(elemanlar, yeni, ElemanSayisi);
            elemanlar = yeni;
        }
        elemanlar[ElemanSayisi++] = deger;
    }

    public object Cek()
    {
        if (ElemanSayisi == 0) throw new InvalidOperationException("Yığın boş.");
        object sonuc = elemanlar[--ElemanSayisi];
        elemanlar[ElemanSayisi] = null;
        return sonuc;
    }

    public object Bak()
    {
        if (ElemanSayisi == 0) throw new InvalidOperationException("Yığın boş.");
        return elemanlar[ElemanSayisi - 1];
    }

    public void Temizle()
    {
        elemanlar = new object[4];
        ElemanSayisi = 0;
    }

    public object[] Diziye()
    {
        object[] sonuc = new object[ElemanSayisi];
        for (int i = 0; i < ElemanSayisi; i++)
            sonuc[i] = elemanlar[ElemanSayisi - 1 - i];
        return sonuc;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = ElemanSayisi - 1; i >= 0; i--) yield return elemanlar[i];
    }
}
