using System;

namespace OE.ALGA.Adatszerkezetek
{
    /// <summary>
    /// A bináris keresőfa egyetlen csomópontját képviselő generikus osztály.
    /// A T típusnak meg kell valósítania az IComparable megkötést az összehasonlíthatóság miatt.
    /// </summary>
    public class FaElem<T> where T : IComparable<T>
    {
        // A csomópontban tárolt érték
        public T Tartalom { get; set; }

        // Mutató a bal oldali gyermekcsomópontra (kisebb értékek)
        public FaElem<T> Bal { get; set; }

        // Mutató a jobb oldali gyermekcsomópontra (nagyobb értékek)
        public FaElem<T> Jobb { get; set; }

        /// <summary>
        /// Konstruktor, amely beállítja a tárolandó értéket, 
        /// a gyermekek mutatóit pedig kezdetben null-ra állítja.
        /// </summary>
        public FaElem(T tartalom)
        {
            Tartalom = tartalom;
            Bal = null;
            Jobb = null;
        }
    }

    /// <summary>
    /// A Bináris Keresőfa (BST) alapján működő Halmaz adatszerkezet.
    /// Implementálja az OE.ALGA.Halmaz<T> interfészt.
    /// </summary>
    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {
        // A fa legfelső eleme, a gyökércsomópont
        private FaElem<T> gyoker;

        /// <summary>
        /// Konstruktor: üres fa létrehozása.
        /// </summary>
        public FaHalmaz()
        {
            gyoker = null;
        }

        #region Beszúrás (Beszur)

        /// <summary>
        /// Új elem beszúrása a halmazba (Halmaz<T> interfész tagja).
        /// </summary>
        public void Beszur(T ertek)
        {
            // A rekurzív hívás visszatérési értéke lesz az új (vagy módosított) gyökér
            gyoker = BeszurRekurziv(gyoker, ertek);
        }

        /// <summary>
        /// Rekurzív segédmetódus a beszúráshoz. Megkeresi az új elem megfelelő helyét.
        /// </summary>
        private FaElem<T> BeszurRekurziv(FaElem<T> elem, T ertek)
        {
            // Bázisest: Ha elértünk egy üres pozíciót (null), ott létrehozzuk az új csomópontot
            if (elem == null)
            {
                return new FaElem<T>(ertek);
            }

            // Összehasonlítjuk a beszúrandó értéket az aktuális csomópont tartalmával
            int komparalas = ertek.CompareTo(elem.Tartalom);

            if (komparalas < 0)
            {
                // Ha a beszúrandó érték kisebb, a bal részfába szúrjuk be
                elem.Bal = BeszurRekurziv(elem.Bal, ertek);
            }
            else if (komparalas > 0)
            {
                // Ha a beszúrandó érték nagyobb, a jobb részfába szúrjuk be
                elem.Jobb = BeszurRekurziv(elem.Jobb, ertek);
            }
            // Ha komparalas == 0 (az érték már létezik), halmaz tulajdonság miatt nem szúrjuk be újra!

            return elem;
        }

        #endregion

        #region Keresés (Eleme)

        /// <summary>
        /// Megvizsgálja, hogy egy adott érték szerepel-e a halmazban (Halmaz<T> interfész tagja).
        /// </summary>
        public bool Eleme(T ertek)
        {
            return ElemeRekurziv(gyoker, ertek);
        }

        /// <summary>
        /// Rekurzív kereső funkció, amely a BST tulajdonságait használja a logaritmikus kereséshez.
        /// </summary>
        private bool ElemeRekurziv(FaElem<T> elem, T ertek)
        {
            // Bázisest: Ha elértünk egy null mutatót, az elem nincs a fában
            if (elem == null)
            {
                return false;
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

            if (komparalas == 0)
            {
                // Megtaláltuk az elemet
                return true;
            }
            if (komparalas < 0)
            {
                // Kisebb érték esetén a bal részfában keresünk tovább
                return ElemeRekurziv(elem.Bal, ertek);
            }

            // Nagyobb érték esetén a jobb részfában keresünk tovább
            return ElemeRekurziv(elem.Jobb, ertek);
        }

        #endregion

        #region Törlés (Torol)

        /// <summary>
        /// Elem eltávolítása a halmazból (Halmaz<T> interfész tagja).
        /// </summary>
        public void Torol(T ertek)
        {
            gyoker = TorolRekurziv(gyoker, ertek);
        }

        /// <summary>
        /// Rekurzív törlő metódus, amely kezeli a 0, 1 és 2 gyermekkel rendelkező csomópontok törlését.
        /// Nem létező elem esetén NincsElemKivetel-t dob a jegyzet előírása szerint.
        /// </summary>
        private FaElem<T> TorolRekurziv(FaElem<T> elem, T ertek)
        {
            // Bázisest: Ha a fa üres vagy nem találtuk meg a törlendő elemet
            if (elem == null)
            {
                throw new NincsElemKivetel();
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

            if (komparalas < 0)
            {
                elem.Bal = TorolRekurziv(elem.Bal, ertek);
            }
            else if (komparalas > 0)
            {
                elem.Jobb = TorolRekurziv(elem.Jobb, ertek);
            }
            else
            {
                // Megtaláltuk a törlendő csomópontot

                // 1. és 2. eset: A csomópontnak legfeljebb egy gyermeke van
                if (elem.Bal == null)
                {
                    // Ha nincs bal gyermeke, a jobb gyermek veszi át a helyét (ami lehet null is)
                    return elem.Jobb;
                }
                if (elem.Jobb == null)
                {
                    // Ha nincs jobb gyermeke, a bal gyermek veszi át a helyét
                    return elem.Bal;
                }

                // 3. eset: A csomópontnak két gyermeke van
                // Megkeressük a jobb oldali részfa legkisebb elemét (inorder rákövetkező)
                elem.Tartalom = LegkisebbErtek(elem.Jobb);

                // Eltávolítjuk a jobb oldali részfából a helyettesítésre használt elemet
                elem.Jobb = TorolRekurziv(elem.Jobb, elem.Tartalom);
            }

            return elem;
        }

        /// <summary>
        /// Segédmetódus a törléshez: megkeresi a megadott részfa legkisebb értékét 
        /// (mindig a legbaloldalibb elemet követve).
        /// </summary>
        private T LegkisebbErtek(FaElem<T> elem)
        {
            T min = elem.Tartalom;
            while (elem.Bal != null)
            {
                min = elem.Bal.Tartalom;
                elem = elem.Bal;
            }
            return min;
        }

        #endregion

        #region Halmaz bejárása (Bejar)

        /// <summary>
        /// A halmaz elemeinek bejárása (Halmaz<T> interfész tagja).
        /// A jegyzet specifikációja alapján a standard Bejar metódus Preorder bejárást végez.
        /// </summary>
        public void Bejar(Action<T> akcio)
        {
            PreorderBejaras(akcio);
        }

        #endregion

        #region ZH GYAKORLÓ 5.1

        public int Elemszam()
        {
            return ReszfaElemszam(gyoker);
        }

        // MIÉRT statikus: nem használja a FaHalmaz mezőit, csak a kapott részfát (a jegyzet mintája).
        private static int ReszfaElemszam(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;   // üres részfa
            }
            // MIÉRT 1 + bal + jobb: maga a csúcs, plusz a két részfája elemei.
            return 1 + ReszfaElemszam(p.Bal) + ReszfaElemszam(p.Jobb);
        }

        public int Magassag()
        {
            return ReszfaMagassag(gyoker);
        }

        private static int ReszfaMagassag(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;   // MIÉRT 0: a feladat szerint az üres fa 0, az egyetlen elem 1 magas
            }
            return 1 + Math.Max(ReszfaMagassag(p.Bal), ReszfaMagassag(p.Jobb));
        }

        public T Minimum()
        {
            if (gyoker == null)
            {
                throw new NincsElemKivetel();
            }
            // MIÉRT mindig balra: a keresőfa-tulajdonság miatt a legkisebb elem a bal szélen van.
            FaElem<T> p = gyoker;
            while (p.Bal != null)
            {
                p = p.Bal;
            }
            return p.Tartalom;
        }

        public T Maximum()
        {
            if (gyoker == null)
            {
                throw new NincsElemKivetel();
            }
            FaElem<T> p = gyoker;
            while (p.Jobb != null)
            {
                p = p.Jobb;
            }
            return p.Tartalom;
        }

        #endregion

        #region ZH GYAKORLÓ 5.2

        public int LevelekSzama()
        {
            return ReszfaLevelek(gyoker);
        }

        private static int ReszfaLevelek(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            if (p.Bal == null && p.Jobb == null)
            {
                return 1;   // levél: nincs gyereke
            }
            return ReszfaLevelek(p.Bal) + ReszfaLevelek(p.Jobb);
        }

        public int SzintenLevok(int szint)
        {
            return ReszfaSzinten(gyoker, szint);
        }

        // MIÉRT csökkentjük a szintet: a gyerek részfájában ugyanaz a csúcs eggyel kisebb mélységben van.
        private static int ReszfaSzinten(FaElem<T>? p, int szint)
        {
            if (p == null || szint < 0)
            {
                return 0;
            }
            if (szint == 0)
            {
                return 1;   // ez a csúcs pont a keresett szinten van
            }
            return ReszfaSzinten(p.Bal, szint - 1) + ReszfaSzinten(p.Jobb, szint - 1);
        }

        public T[] InOrderTombbe()
        {
            T[] tomb = new T[Elemszam()];
            int i = 0;
            // MIÉRT inorder: keresőfán az inorder bejárás növekvő sorrendet ad.
            //   A lambda bezárja az i változót, így minden hívás a következő cellába ír.
            InorderBejaras(x =>
            {
                tomb[i] = x;
                i++;
            });
            return tomb;
        }

        #endregion

        #region ZH GYAKORLÓ 5.3

        public void IntervallumBejaras(T also, T felso, Action<T> muvelet)
        {
            ReszfaIntervallum(gyoker, also, felso, muvelet);
        }

        private static void ReszfaIntervallum(FaElem<T>? p, T also, T felso, Action<T> muvelet)
        {
            if (p == null)
            {
                return;
            }
            // MIÉRT csak akkor megyünk balra, ha also < p: különben a bal részfa minden eleme
            //   (ami p-nél kisebb) az intervallum alatt van, fölösleges bejárni.
            if (also.CompareTo(p.Tartalom) < 0)
            {
                ReszfaIntervallum(p.Bal, also, felso, muvelet);
            }
            if (also.CompareTo(p.Tartalom) <= 0 && p.Tartalom.CompareTo(felso) <= 0)
            {
                muvelet(p.Tartalom);   // MIÉRT itt (bal és jobb között): így marad növekvő a sorrend
            }
            if (p.Tartalom.CompareTo(felso) < 0)
            {
                ReszfaIntervallum(p.Jobb, also, felso, muvelet);
            }
        }

        public int Melyseg(T ertek)
        {
            FaElem<T>? p = gyoker;
            int melyseg = 0;
            // MIÉRT ciklus: a keresés egyetlen gyökértől lefelé haladó út, minden lépés +1 szint.
            while (p != null)
            {
                int c = ertek.CompareTo(p.Tartalom);
                if (c == 0)
                {
                    return melyseg;
                }
                p = c < 0 ? p.Bal : p.Jobb;
                melyseg++;
            }
            throw new NincsElemKivetel();
        }

        #endregion

        #region ZH GYAKORLÓ 5.4

        public T KovetkezoNagyobb(T ertek)
        {
            FaElem<T>? p = gyoker;
            FaElem<T>? jelolt = null;
            while (p != null)
            {
                if (ertek.CompareTo(p.Tartalom) < 0)
                {
                    // MIÉRT jelölt és balra: p nagyobb az értéknél, tehát lehet a válasz,
                    //   de a bal részfájában lehet nála kisebb, ami még mindig nagyobb az értéknél.
                    jelolt = p;
                    p = p.Bal;
                }
                else
                {
                    // MIÉRT jobbra: p <= ertek, tehát se p, se a bal részfája nem lehet a válasz.
                    p = p.Jobb;
                }
            }
            if (jelolt == null)
            {
                throw new NincsElemKivetel();
            }
            return jelolt.Tartalom;
        }

        public bool KiegyensulyozottE()
        {
            return KiegyensulyozottMagassag(gyoker) != -1;
        }

        // MIÉRT -1 jelzés: így egyetlen bejárással (O(n)) kapjuk meg a magasságot ÉS a választ.
        //   Ha a magasságot minden csúcsnál külön számolnánk, O(n²) lenne.
        private static int KiegyensulyozottMagassag(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            int bal = KiegyensulyozottMagassag(p.Bal);
            if (bal == -1)
            {
                return -1;
            }
            int jobb = KiegyensulyozottMagassag(p.Jobb);
            if (jobb == -1)
            {
                return -1;
            }
            if (Math.Abs(bal - jobb) > 1)
            {
                return -1;
            }
            return 1 + Math.Max(bal, jobb);
        }

        #endregion

        #region ZH GYAKORLÓ 5.5

        public FaHalmaz<T> Unio(FaHalmaz<T> masik)
        {
            FaHalmaz<T> eredmeny = new FaHalmaz<T>();
            // MIÉRT elég Beszur-ni: a halmaz a duplikátumot magától kihagyja.
            Bejar(x => eredmeny.Beszur(x));
            masik.Bejar(x => eredmeny.Beszur(x));
            return eredmeny;
        }

        public FaHalmaz<T> Metszet(FaHalmaz<T> masik)
        {
            FaHalmaz<T> eredmeny = new FaHalmaz<T>();
            Bejar(x =>
            {
                if (masik.Eleme(x))
                {
                    eredmeny.Beszur(x);
                }
            });
            return eredmeny;
        }

        public bool Reszhalmaza(FaHalmaz<T> masik)
        {
            bool igen = true;
            Bejar(x =>
            {
                if (!masik.Eleme(x))
                {
                    igen = false;
                }
            });
            return igen;
        }

        public int TorolHa(Func<T, bool> feltetel)
        {
            // MIÉRT előbb gyűjtünk: bejárás közben törölve a mutatók átállnának,
            //   és a bejárás kihagyhatna vagy kétszer érinthetne elemeket.
            LancoltLista<T> torlendok = new LancoltLista<T>();
            Bejar(x =>
            {
                if (feltetel(x))
                {
                    torlendok.Hozzafuz(x);
                }
            });
            int db = 0;
            torlendok.Bejar(x =>
            {
                Torol(x);
                db++;
            });
            return db;
        }

        #endregion

        #region Fa Bejárások (Preorder, Inorder, Postorder)

        /// <summary>
        /// Preorder bejárás: Gyökér -> Bal részfa -> Jobb részfa.
        /// </summary>
        public void PreorderBejaras(Action<T> akcio)
        {
            PreorderRekurziv(gyoker, akcio);
        }

        private void PreorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                akcio(elem.Tartalom);              // Gyökér feldolgozása
                PreorderRekurziv(elem.Bal, akcio);  // Bal részfa bejárása
                PreorderRekurziv(elem.Jobb, akcio); // Jobb részfa bejárása
            }
        }

        /// <summary>
        /// Inorder bejárás: Bal részfa -> Gyökér -> Jobb részfa.
        /// Ez a bejárási mód növekvő sorrendben dolgozza fel a keresőfa elemeit.
        /// </summary>
        public void InorderBejaras(Action<T> akcio)
        {
            InorderRekurziv(gyoker, akcio);
        }

        private void InorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                InorderRekurziv(elem.Bal, akcio);   // Bal részfa bejárása
                akcio(elem.Tartalom);              // Gyökér feldolgozása
                InorderRekurziv(elem.Jobb, akcio);  // Jobb részfa bejárása
            }
        }

        /// <summary>
        /// Postorder bejárás: Bal részfa -> Jobb részfa -> Gyökér.
        /// </summary>
        public void PostorderBejaras(Action<T> akcio)
        {
            PostorderRekurziv(gyoker, akcio);
        }

        private void PostorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                PostorderRekurziv(elem.Bal, akcio);  // Bal részfa bejárása
                PostorderRekurziv(elem.Jobb, akcio); // Jobb részfa bejárása
                akcio(elem.Tartalom);              // Gyökér feldolgozása
            }
        }

        #endregion
    }
}
