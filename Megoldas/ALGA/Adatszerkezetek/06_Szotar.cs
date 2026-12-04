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

        // ZH GYAKORLÓ 6.5: az eredeti hasítófüggvény kell az átméretezéshez
        private Func<K, int> eredetiHasito;  // a kapott hasítófüggvény (mod nélkül)
        private bool atmeretezesAlatt;  // épp átméretezünk-e

        // Üres szótár saját hasítófüggvénnyel
        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>?[meret];
            U = new LancoltLista<SzotarElem<K, T>>();

            h = x => ((hasitoFuggveny(x) % E.Length) + E.Length) % E.Length;  // mod E.Length, negatív hash esetén is 0..E.Length-1

            eredetiHasito = hasitoFuggveny;   // ZH GYAKORLÓ 6.5
            atmeretezesAlatt = false;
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

                    // ZH GYAKORLÓ 6.5: automatikus újrahasítás.
                    if (!atmeretezesAlatt && U.Elemszam * 2 > E.Length)  // a lista nagyobb a tömb felénél
                    {
                        Atmeretez(2 * E.Length);
                    }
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
                int hely = h(kulcs);  // a kulcs helye a tömbben
                E[hely] = null;

                // ZH GYAKORLÓ 6.4: egy ide hasító elem áthozása a listából
                SzotarElem<K, T>? athozando = null;  // a listából áthozandó elem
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

        // ================= ZH GYAKORLÓ 6.1 =================

        // Az érték, vagy alap, ha nincs ilyen kulcs
        public T KiolvasVagyAlap(K kulcs, T alap)
        {
            SzotarElem<K, T>? elem = KulcsKeres(kulcs);  // a kulcs eleme
            return elem != null ? elem.tart : alap;
        }

        // Elemek száma a listában
        public int TulcsordultDarab => U.Elemszam;

        // A tömb foglalt réseinek aránya
        public double Toltottseg
        {
            get
            {
                int foglalt = 0;  // foglalt rések száma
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

        // Minden elem törlése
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

        // Az összes kulcs
        public LancoltLista<K> Kulcsok()
        {
            LancoltLista<K> kulcsok = new LancoltLista<K>();  // az eredménylista
            for (int i = 0; i < E.Length; i++)
            {
                SzotarElem<K, T>? elem = E[i];  // az i. rés eleme
                if (elem != null)
                {
                    kulcsok.Hozzafuz(elem.kulcs);
                }
            }
            U.Bejar(x => kulcsok.Hozzafuz(x.kulcs));  // a listában lévők is
            return kulcsok;
        }

        // Az összes érték
        public LancoltLista<T> Ertekek()
        {
            LancoltLista<T> ertekek = new LancoltLista<T>();  // az eredménylista
            for (int i = 0; i < E.Length; i++)
            {
                SzotarElem<K, T>? elem = E[i];  // az i. rés eleme
                if (elem != null)
                {
                    ertekek.Hozzafuz(elem.tart);
                }
            }
            U.Bejar(x => ertekek.Hozzafuz(x.tart));
            return ertekek;
        }

        // ================= ZH GYAKORLÓ 6.3 =================

        // Az érték átírása f(érték)-re
        public void Modosit(K kulcs, Func<T, T> f)
        {
            SzotarElem<K, T>? elem = KulcsKeres(kulcs);  // a kulcs eleme
            if (elem == null)
            {
                throw new HibasKulcsKivetel();
            }
            elem.tart = f(elem.tart);
        }

        // Csak új kulcsot ír be; igaz, ha beírta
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

        // A kulcs a tömbben van-e
        public bool TombbenVan(K kulcs)
        {
            SzotarElem<K, T>? elem = E[h(kulcs)];  // ami a kulcs helyén van
            return elem != null && Equals(elem.kulcs, kulcs);  // csak a tömbbeli helyet nézi
        }

        // ================= ZH GYAKORLÓ 6.5 =================

        // Új méretű tömb, minden elem újrahasítva
        public void Atmeretez(int ujMeret)
        {
            SzotarElem<K, T>?[] regiE = E;
            Lista<SzotarElem<K, T>> regiU = U;  // a régi lista

            E = new SzotarElem<K, T>?[ujMeret];
            U = new LancoltLista<SzotarElem<K, T>>();
            Func<K, int> eredeti = eredetiHasito;  // a mod nélküli hasítófüggvény
            h = x => ((eredeti(x) % E.Length) + E.Length) % E.Length;  // új méret -> új h

            atmeretezesAlatt = true;  // a visszaírás ne indítson újabb átméretezést
            for (int i = 0; i < regiE.Length; i++)
            {
                SzotarElem<K, T>? elem = regiE[i];  // a régi tömb i. eleme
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

    // Szavak kezdőbetű szerint csoportosítva
    public class SzogyujtoSzotar : HasitoSzotarTulcsordulasiTerulettel<char, LancoltLista<string>>
    {
        // Üres szógyűjtő
        public SzogyujtoSzotar(int meret) : base(meret)
        {
        }

        // Szó felvétele a kezdőbetűje alá
        public void Felvesz(string szo)
        {
            char kezdobetu = szo[0];  // a szó első betűje
            BeirHaNincs(kezdobetu, new LancoltLista<string>());  // első szó ezzel a betűvel -> új lista
            Kiolvas(kezdobetu).Hozzafuz(szo);
        }
    }
}
