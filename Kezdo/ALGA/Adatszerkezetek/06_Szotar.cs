using System;

namespace OE.ALGA.Adatszerkezetek
{
    // Kulcs-érték pár
    public class SzotarElem<K, T>
    {
        public K kulcs;  // a kulcs

        public T tart;  // a kulcshoz tartozó érték

        // Új kulcs-érték pár
        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    // Hasító táblás szótár túlcsordulási listával
    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        private SzotarElem<K, T>?[] E;  // hasító tábla (null = üres rés)
        private Func<K, int> h;  // kulcs -> tömbindex
        private Lista<SzotarElem<K, T>> U;  // túlcsordulási terület (ütköző elemek)

        // Üres szótár saját hasítófüggvénnyel
        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>?[meret];
            U = new LancoltLista<SzotarElem<K, T>>();

            h = x => ((hasitoFuggveny(x) % E.Length) + E.Length) % E.Length;  // mod E.Length, negatív hash esetén is 0..E.Length-1
        }

        // Üres szótár GetHashCode-dal
        public HasitoSzotarTulcsordulasiTerulettel(int meret)
            : this(meret, x => x!.GetHashCode())
        {
        }

        // A kulcs eleme a tömbből vagy a listából (null = nincs)
        private SzotarElem<K, T>? KulcsKeres(K kulcs)
        {
            SzotarElem<K, T>? e = null;  // a találat (null = nincs)

            SzotarElem<K, T>? x0 = E[h(kulcs)];  // ami a kulcs saját helyén van

            if (x0 != null && Equals(x0.kulcs, kulcs))  // a tömbben van?
            {
                e = x0;
            }
            else
            {
                U.Bejar(x =>  // különben a túlcsordulási listában keressük
                {
                    if (Equals(x.kulcs, kulcs))
                    {
                        e = x;
                    }
                });
            }
            return e;
        }

        // Beírás vagy felülírás
        public void Beir(K kulcs, T ertek)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);  // a már bent lévő elem
            if (meglevo != null)
            {
                meglevo.tart = ertek;
            }
            else
            {
                SzotarElem<K, T> uj = new SzotarElem<K, T>(kulcs, ertek);  // az új elem
                if (E[h(kulcs)] == null)
                {
                    E[h(kulcs)] = uj;
                }
                else
                {
                    U.Hozzafuz(uj);  // ütközés -> a listába
                }
            }
        }

        // A kulcshoz tartozó érték
        public T Kiolvas(K kulcs)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);  // a már bent lévő elem
            if (meglevo != null)
            {
                return meglevo.tart;
            }
            else
            {
                throw new HibasKulcsKivetel();
            }
        }

        // A kulcs törlése
        public void Torol(K kulcs)
        {
            if (kulcs == null)
            {
                throw new HibasKulcsKivetel();
            }

            SzotarElem<K, T>? x0 = E[h(kulcs)];  // ami a kulcs saját helyén van
            if (x0 != null && Equals(x0.kulcs, kulcs))
            {
                E[h(kulcs)] = null;  // a rés újra szabad
            }
            else
            {
                SzotarElem<K, T>? e = null;  // a találat
                U.Bejar(x =>
                {
                    if (Equals(x.kulcs, kulcs))
                    {
                        e = x;
                    }
                });

                if (e != null)
                {
                    U.Torol(e);  // a bejárás után törlünk
                }
                else
                {
                    throw new HibasKulcsKivetel();
                }
            }
        }
    }
}
