using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class SzotarElem<K, T>
    {
        public K kulcs;

        public T tart;

        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        private SzotarElem<K, T>?[] E;
        private Func<K, int> h;
        private Lista<SzotarElem<K, T>> U;

        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>?[meret];
            U = new LancoltLista<SzotarElem<K, T>>();

            h = x => ((hasitoFuggveny(x) % E.Length) + E.Length) % E.Length;  // mod E.Length, negatív hash esetén is 0..E.Length-1
        }

        public HasitoSzotarTulcsordulasiTerulettel(int meret)
            : this(meret, x => x!.GetHashCode())
        {
        }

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

        public void Beir(K kulcs, T ertek)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                meglevo.tart = ertek;
            }
            else
            {
                SzotarElem<K, T> uj = new SzotarElem<K, T>(kulcs, ertek);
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

        public T Kiolvas(K kulcs)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                return meglevo.tart;
            }
            else
            {
                throw new HibasKulcsKivetel();
            }
        }

        public void Torol(K kulcs)
        {
            if (kulcs == null)
            {
                throw new HibasKulcsKivetel();
            }

            SzotarElem<K, T>? x0 = E[h(kulcs)];
            if (x0 != null && Equals(x0.kulcs, kulcs))
            {
                E[h(kulcs)] = null;  // a rés újra szabad
            }
            else
            {
                SzotarElem<K, T>? e = null;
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
