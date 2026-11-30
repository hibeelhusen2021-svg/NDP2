using System;
using System.Collections;

public class DiziListe : IEnumerable
{
    private object[] elemanlar;
    public int ElemanSayisi { get; private set; }

    public DiziListe(int kapasite = 4)
    {
        if (kapasite < 1) kapasite = 1;
        elemanlar = new object[kapasite];
        ElemanSayisi = 0;
    }

    private void KapasiteyiArtir()
    {
        object[] yeni = new object[elemanlar.Length * 2];
        for (int i = 0; i < ElemanSayisi; i++)
            yeni[i] = elemanlar[i];
        elemanlar = yeni;
    }

    public void SonaEkle(object deger)
    {
        if (ElemanSayisi == elemanlar.Length) KapasiteyiArtir();
        elemanlar[ElemanSayisi] = deger;
        ElemanSayisi++;
    }

    public void ArayaEkle(int indeks, object deger)
    {
        if (indeks < 0 || indeks > ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        if (ElemanSayisi == elemanlar.Length) KapasiteyiArtir();

        for (int i = ElemanSayisi; i > indeks; i--)
            elemanlar[i] = elemanlar[i - 1];

        elemanlar[indeks] = deger;
        ElemanSayisi++;
    }

    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        for (int i = indeks; i < ElemanSayisi - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        ElemanSayisi--;
        elemanlar[ElemanSayisi] = null;
    }

    public void Sil(object deger)
    {
        int indeks = Bul(deger);
        if (indeks != -1) Sil(indeks);
    }

    public bool VarMi(object deger) => Bul(deger) != -1;

    public int Bul(object deger)
    {
        for (int i = 0; i < ElemanSayisi; i++)
            if (Equals(elemanlar[i], deger)) return i;
        return -1;
    }

    public void Temizle()
    {
        elemanlar = new object[4];
        ElemanSayisi = 0;
    }

    public void Sirala()
    {
        for (int i = 0; i < ElemanSayisi - 1; i++)
        {
            for (int j = 0; j < ElemanSayisi - 1 - i; j++)
            {
                string a = elemanlar[j].ToString();
                string b = elemanlar[j + 1].ToString();
                if (string.Compare(a, b, StringComparison.Ordinal) > 0)
                {
                    object gecici = elemanlar[j];
                    elemanlar[j] = elemanlar[j + 1];
                    elemanlar[j + 1] = gecici;
                }
            }
        }
    }

    public void TerCevir()
    {
        int sol = 0, sag = ElemanSayisi - 1;
        while (sol < sag)
        {
            object gecici = elemanlar[sol];
            elemanlar[sol] = elemanlar[sag];
            elemanlar[sag] = gecici;
            sol++;
            sag--;
        }
    }

    public object this[int indeks]
    {
        get
        {
            if (indeks < 0 || indeks >= ElemanSayisi) throw new ArgumentOutOfRangeException(nameof(indeks));
            return elemanlar[indeks];
        }
        set
        {
            if (indeks < 0 || indeks >= ElemanSayisi) throw new ArgumentOutOfRangeException(nameof(indeks));
            elemanlar[indeks] = value;
        }
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < ElemanSayisi; i++) yield return elemanlar[i];
    }
}
