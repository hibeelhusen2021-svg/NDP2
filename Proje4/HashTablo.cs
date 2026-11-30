using System;
using System.Collections;

public class HashTablo : IEnumerable
{
    private object[] anahtarlar;
    private object[] degerler;
    private bool[] dolu;
    private bool[] silinmis;
    private int kapasite = 101;
    public int ElemanSayisi { get; private set; }

    public HashTablo()
    {
        anahtarlar = new object[kapasite];
        degerler = new object[kapasite];
        dolu = new bool[kapasite];
        silinmis = new bool[kapasite];
    }

    public int HashUret(object anahtar)
    {
        if (anahtar == null) throw new ArgumentNullException(nameof(anahtar));
        return (anahtar.GetHashCode() & 0x7fffffff) % kapasite;
    }

    private int YerBul(object anahtar, bool ekleme)
    {
        int baslangic = HashUret(anahtar);
        int ilkSilinmis = -1;

        for (int i = 0; i < kapasite; i++)
        {
            int yer = (baslangic + i) % kapasite;

            if (dolu[yer] && Equals(anahtarlar[yer], anahtar)) return yer;

            if (!dolu[yer])
            {
                if (silinmis[yer])
                {
                    if (ilkSilinmis == -1) ilkSilinmis = yer;
                }
                else
                {
                    return ekleme && ilkSilinmis != -1 ? ilkSilinmis : yer;
                }
            }
        }
        return ekleme ? ilkSilinmis : -1;
    }

    public object[] Anahtarlar
    {
        get
        {
            object[] sonuc = new object[ElemanSayisi];
            int s = 0;
            for (int i = 0; i < kapasite; i++) if (dolu[i]) sonuc[s++] = anahtarlar[i];
            return sonuc;
        }
    }

    public object[] Degerler
    {
        get
        {
            object[] sonuc = new object[ElemanSayisi];
            int s = 0;
            for (int i = 0; i < kapasite; i++) if (dolu[i]) sonuc[s++] = degerler[i];
            return sonuc;
        }
    }

    public void Ekle(object anahtar, object deger)
    {
        int yer = YerBul(anahtar, true);
        if (yer == -1) throw new InvalidOperationException("Tablo dolu.");
        if (dolu[yer]) throw new ArgumentException("Bu anahtar zaten var.");

        anahtarlar[yer] = anahtar;
        degerler[yer] = deger;
        dolu[yer] = true;
        silinmis[yer] = false;
        ElemanSayisi++;
    }

    public void Sil(object anahtar)
    {
        int yer = YerBul(anahtar, false);
        if (yer == -1 || !dolu[yer]) return;

        dolu[yer] = false;
        silinmis[yer] = true;
        anahtarlar[yer] = null;
        degerler[yer] = null;
        ElemanSayisi--;
    }

    public void Temizle()
    {
        anahtarlar = new object[kapasite];
        degerler = new object[kapasite];
        dolu = new bool[kapasite];
        silinmis = new bool[kapasite];
        ElemanSayisi = 0;
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < kapasite; i++)
            if (dolu[i]) yield return new DictionaryEntry(anahtarlar[i], degerler[i]);
    }
}
