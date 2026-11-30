using System;
using System.Collections;

// SortedList yerine kullanılan non-generik sıralı liste.
// Anahtarlar IComparable olmalı ve küçükten büyüğe sıralanır.
public class SiraliListe : IEnumerable
{
    private object[] anahtarlar;
    private object[] degerler;
    private int kapasite;

    public int ElemanSayisi { get; private set; }

    public SiraliListe() : this(4) { }

    public SiraliListe(int baslangicKapasitesi)
    {
        if (baslangicKapasitesi < 1)
            baslangicKapasitesi = 1;

        kapasite = baslangicKapasitesi;
        anahtarlar = new object[kapasite];
        degerler = new object[kapasite];
    }

    public object[] Anahtarlar
    {
        get
        {
            object[] sonuc = new object[ElemanSayisi];
            Array.Copy(anahtarlar, sonuc, ElemanSayisi);
            return sonuc;
        }
    }

    public object[] Degerler
    {
        get
        {
            object[] sonuc = new object[ElemanSayisi];
            Array.Copy(degerler, sonuc, ElemanSayisi);
            return sonuc;
        }
    }

    public int HashUret(object anahtar)
    {
        if (anahtar == null)
            throw new ArgumentNullException(nameof(anahtar));

        return anahtar.GetHashCode();
    }

    private int Karsilastir(object x, object y)
    {
        if (x is not IComparable karsilastirilabilir)
            throw new ArgumentException("Anahtarlar IComparable arayüzünü uygulamalıdır.");

        return karsilastirilabilir.CompareTo(y);
    }

    private void KapasiteyiArtir()
    {
        kapasite = kapasite * 2;
        Array.Resize(ref anahtarlar, kapasite);
        Array.Resize(ref degerler, kapasite);
    }

    public void Ekle(object anahtar, object deger)
    {
        if (anahtar == null)
            throw new ArgumentNullException(nameof(anahtar));

        int indeks = 0;
        while (indeks < ElemanSayisi && Karsilastir(anahtarlar[indeks], anahtar) < 0)
            indeks++;

        if (indeks < ElemanSayisi && Karsilastir(anahtarlar[indeks], anahtar) == 0)
            throw new ArgumentException("Bu anahtar zaten listede bulunuyor.");

        if (ElemanSayisi == kapasite)
            KapasiteyiArtir();

        for (int i = ElemanSayisi; i > indeks; i--)
        {
            anahtarlar[i] = anahtarlar[i - 1];
            degerler[i] = degerler[i - 1];
        }

        anahtarlar[indeks] = anahtar;
        degerler[indeks] = deger;
        ElemanSayisi++;
    }

    // Anahtara göre silme. int anahtar kullanırken (object) ile dönüştürün:
    // liste.Sil((object)1002);
    public void Sil(object anahtar)
    {
        if (anahtar == null)
            throw new ArgumentNullException(nameof(anahtar));

        int indeks = 0;
        while (indeks < ElemanSayisi && Karsilastir(anahtarlar[indeks], anahtar) != 0)
            indeks++;

        if (indeks < ElemanSayisi)
            Sil(indeks);
    }

    // İndekse göre silme.
    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        for (int i = indeks; i < ElemanSayisi - 1; i++)
        {
            anahtarlar[i] = anahtarlar[i + 1];
            degerler[i] = degerler[i + 1];
        }

        ElemanSayisi--;
        anahtarlar[ElemanSayisi] = null;
        degerler[ElemanSayisi] = null;
    }

    public void Temizle()
    {
        kapasite = 4;
        anahtarlar = new object[kapasite];
        degerler = new object[kapasite];
        ElemanSayisi = 0;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return new DictionaryEntry(anahtarlar[i], degerler[i]);
    }
}
