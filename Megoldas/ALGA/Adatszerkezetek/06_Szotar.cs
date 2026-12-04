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

        // ZH GYAKORLÓ 6.5: az eredeti hasítófüggvény kell az átméretezéshez
        private Func<K, int> eredetiHasito;
        private bool atmeretezesAlatt;

        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>?[meret];
            U = new LancoltLista<SzotarElem<K, T>>();

            h = x => ((hasitoFuggveny(x) % E.Length) + E.Length) % E.Length;  // mod E.Length, negatív hash esetén is 0..E.Length-1

            eredetiHasito = hasitoFuggveny;   // ZH GYAKORLÓ 6.5
            atmeretezesAlatt = false;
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

                    // ZH GYAKORLÓ 6.5: automatikus újrahasítás.
                    if (!atmeretezesAlatt && U.Elemszam * 2 > E.Length)  // a lista nagyobb a tömb felénél
                    {
                        Atmeretez(2 * E.Length);
                    }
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
                int hely = h(kulcs);
                E[hely] = null;

                // ZH GYAKORLÓ 6.4: egy ide hasító elem áthozása a listából
                SzotarElem<K, T>? athozando = null;
                U.Bejar(x =>
                {
                    if (athozando == null && h(x.kulcs) == hely)  // az első ide hasító elem
                    {
                        athozando = x;
                    }
                });
                if (athozando != null)
                {
                    U.Torol(athozando);
                    E[hely] = athozando;
                }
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

        // ================= ZH GYAKORLÓ 6.1 =================

        public T KiolvasVagyAlap(K kulcs, T alap)
        {
            SzotarElem<K, T>? elem = KulcsKeres(kulcs);
            return elem != null ? elem.tart : alap;
        }

        public int TulcsordultDarab => U.Elemszam;

        public double Toltottseg
        {
            get
            {
                int foglalt = 0;
                for (int i = 0; i < E.Length; i++)
                {
                    if (E[i] != null)
                    {
                        foglalt++;
                    }
                }
                return (double)foglalt / E.Length;  // double, különben egész osztás lenne
            }
        }

        public void Kiurit()
        {
            E = new SzotarElem<K, T>?[E.Length];
            U = new LancoltLista<SzotarElem<K, T>>();
        }

        // ================= ZH GYAKORLÓ 6.2 =================

        public T this[K kulcs]  // indexelő: sz[kulcs]
        {
            get { return Kiolvas(kulcs); }
            set { Beir(kulcs, value); }
        }

        public LancoltLista<K> Kulcsok()
        {
            LancoltLista<K> kulcsok = new LancoltLista<K>();
            for (int i = 0; i < E.Length; i++)
            {
                SzotarElem<K, T>? elem = E[i];
                if (elem != null)
                {
                    kulcsok.Hozzafuz(elem.kulcs);
                }
            }
            U.Bejar(x => kulcsok.Hozzafuz(x.kulcs));  // a listában lévők is
            return kulcsok;
        }

        public LancoltLista<T> Ertekek()
        {
            LancoltLista<T> ertekek = new LancoltLista<T>();
            for (int i = 0; i < E.Length; i++)
            {
                SzotarElem<K, T>? elem = E[i];
                if (elem != null)
                {
                    ertekek.Hozzafuz(elem.tart);
                }
            }
            U.Bejar(x => ertekek.Hozzafuz(x.tart));
            return ertekek;
        }

        // ================= ZH GYAKORLÓ 6.3 =================

        public void Modosit(K kulcs, Func<T, T> f)
        {
            SzotarElem<K, T>? elem = KulcsKeres(kulcs);
            if (elem == null)
            {
                throw new HibasKulcsKivetel();
            }
            elem.tart = f(elem.tart);
        }

        public bool BeirHaNincs(K kulcs, T ertek)
        {
            if (KulcsKeres(kulcs) != null)
            {
                return false;
            }
            Beir(kulcs, ertek);
            return true;
        }

        // ================= ZH GYAKORLÓ 6.4 =================

        public bool TombbenVan(K kulcs)
        {
            SzotarElem<K, T>? elem = E[h(kulcs)];
            return elem != null && Equals(elem.kulcs, kulcs);  // csak a tömbbeli helyet nézi
        }

        // ================= ZH GYAKORLÓ 6.5 =================

        public void Atmeretez(int ujMeret)
        {
            SzotarElem<K, T>?[] regiE = E;
            Lista<SzotarElem<K, T>> regiU = U;

            E = new SzotarElem<K, T>?[ujMeret];
            U = new LancoltLista<SzotarElem<K, T>>();
            Func<K, int> eredeti = eredetiHasito;
            h = x => ((eredeti(x) % E.Length) + E.Length) % E.Length;  // új méret -> új h

            atmeretezesAlatt = true;  // a visszaírás ne indítson újabb átméretezést
            for (int i = 0; i < regiE.Length; i++)
            {
                SzotarElem<K, T>? elem = regiE[i];
                if (elem != null)
                {
                    Beir(elem.kulcs, elem.tart);
                }
            }
            regiU.Bejar(x => Beir(x.kulcs, x.tart));
            atmeretezesAlatt = false;
        }
    }

    // ================= ZH GYAKORLÓ 6.3 =================

    public class SzogyujtoSzotar : HasitoSzotarTulcsordulasiTerulettel<char, LancoltLista<string>>
    {
        public SzogyujtoSzotar(int meret) : base(meret)
        {
        }

        public void Felvesz(string szo)
        {
            char kezdobetu = szo[0];
            BeirHaNincs(kezdobetu, new LancoltLista<string>());  // első szó ezzel a betűvel -> új lista
            Kiolvas(kezdobetu).Hozzafuz(szo);
        }
    }
}
