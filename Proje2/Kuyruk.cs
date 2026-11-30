using System;
using System.Collections;

public class Kuyruk : IEnumerable
{
    private object[] elemanlar;
    public int ElemanSayisi { get; private set; }

    public Kuyruk()
    {
        elemanlar = new object[4];
        ElemanSayisi = 0;
    }

    public void KuyrugaGir(object deger)
    {
        if (ElemanSayisi == elemanlar.Length)
        {
            object[] yeni = new object[elemanlar.Length * 2];
            for (int i = 0; i < ElemanSayisi; i++) yeni[i] = elemanlar[i];
            elemanlar = yeni;
        }
        elemanlar[ElemanSayisi++] = deger;
    }

    public object KuyruktanCik()
    {
        if (ElemanSayisi == 0) throw new InvalidOperationException("Kuyruk boş.");
        object sonuc = elemanlar[0];

        for (int i = 0; i < ElemanSayisi - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        elemanlar[--ElemanSayisi] = null;
        return sonuc;
    }

    public object Bak()
    {
        if (ElemanSayisi == 0) throw new InvalidOperationException("Kuyruk boş.");
        return elemanlar[0];
    }

    public void Temizle()
    {
        elemanlar = new object[4];
        ElemanSayisi = 0;
    }

    public object[] Diziye()
    {
        object[] sonuc = new object[ElemanSayisi];
        Array.Copy(elemanlar, sonuc, ElemanSayisi);
        return sonuc;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++) yield return elemanlar[i];
    }
}
