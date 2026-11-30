using System;
using System.Collections;
using System.Collections.Generic;

// List<T> yerine kullanılan generik liste.
public class GenerikListe<T> : IEnumerable<T>
{
    private T[] elemanlar;
    public int ElemanSayisi { get; private set; }

    public GenerikListe() : this(4) { }

    public GenerikListe(int kapasite)
    {
        if (kapasite < 1)
            kapasite = 1;

        elemanlar = new T[kapasite];
        ElemanSayisi = 0;
    }

    private void KapasiteyiArtir()
    {
        int yeniKapasite = elemanlar.Length == 0 ? 4 : elemanlar.Length * 2;
        T[] yeniDizi = new T[yeniKapasite];
        Array.Copy(elemanlar, yeniDizi, ElemanSayisi);
        elemanlar = yeniDizi;
    }

    // Sona ekleme.
    public void Ekle(T deger)
    {
        if (ElemanSayisi == elemanlar.Length)
            KapasiteyiArtir();

        elemanlar[ElemanSayisi] = deger;
        ElemanSayisi++;
    }

    // Belirtilen indekse ekleme.
    public void Ekle(int indeks, T deger)
    {
        if (indeks < 0 || indeks > ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        if (ElemanSayisi == elemanlar.Length)
            KapasiteyiArtir();

        for (int i = ElemanSayisi; i > indeks; i--)
            elemanlar[i] = elemanlar[i - 1];

        elemanlar[indeks] = deger;
        ElemanSayisi++;
    }

    // İndekse göre silme.
    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        for (int i = indeks; i < ElemanSayisi - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        ElemanSayisi--;
        elemanlar[ElemanSayisi] = default(T);
    }

    // Değere göre silme. object kullanılması, T=int olduğunda
    // Sil(int indeks) ile imza çakışmasını önler.
    // int değeri silmek için liste.Sil((object)1003) yazılır.
    public void Sil(object deger)
    {
        if (deger is T tipliDeger)
        {
            int indeks = Bul(tipliDeger);
            if (indeks >= 0)
                Sil(indeks);
        }
        else if (deger == null && default(T) is null)
        {
            int indeks = Bul(default(T));
            if (indeks >= 0)
                Sil(indeks);
        }
    }

    public bool VarMi(T deger)
    {
        return Bul(deger) != -1;
    }

    public int Bul(T deger)
    {
        for (int i = 0; i < ElemanSayisi; i++)
        {
            if (EqualityComparer<T>.Default.Equals(elemanlar[i], deger))
                return i;
        }

        return -1;
    }

    public void Temizle()
    {
        elemanlar = new T[4];
        ElemanSayisi = 0;
    }

    // Bubble Sort algoritması.
    public void Sirala()
    {
        for (int i = 0; i < ElemanSayisi - 1; i++)
        {
            for (int j = 0; j < ElemanSayisi - 1 - i; j++)
            {
                if (Comparer<T>.Default.Compare(elemanlar[j], elemanlar[j + 1]) > 0)
                {
                    T gecici = elemanlar[j];
                    elemanlar[j] = elemanlar[j + 1];
                    elemanlar[j + 1] = gecici;
                }
            }
        }
    }

    public void TerCevir()
    {
        int sol = 0;
        int sag = ElemanSayisi - 1;

        while (sol < sag)
        {
            T gecici = elemanlar[sol];
            elemanlar[sol] = elemanlar[sag];
            elemanlar[sag] = gecici;
            sol++;
            sag--;
        }
    }

    // Endeksleyici.
    public T this[int indeks]
    {
        get
        {
            if (indeks < 0 || indeks >= ElemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks));
            return elemanlar[indeks];
        }
        set
        {
            if (indeks < 0 || indeks >= ElemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks));
            elemanlar[indeks] = value;
        }
    }

    // Nümeratör.
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++)
            yield return elemanlar[i];
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
