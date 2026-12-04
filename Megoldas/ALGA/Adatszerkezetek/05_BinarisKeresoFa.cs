using System;

namespace OE.ALGA.Adatszerkezetek
{
    // A keresőfa egy csúcsa
    public class FaElem<T> where T : IComparable<T>
    {
        // A tárolt érték
        public T Tartalom { get; set; }

        // Bal gyerek (kisebb értékek)
        public FaElem<T> Bal { get; set; }

        // Jobb gyerek (nagyobb értékek)
        public FaElem<T> Jobb { get; set; }

        // Gyerek nélküli csúcs
        public FaElem(T tartalom)
        {
            Tartalom = tartalom;
            Bal = null;
            Jobb = null;
        }
    }

    // Halmaz bináris keresőfával
    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {
        private FaElem<T> gyoker;  // a fa gyökere

        // Üres halmaz
        public FaHalmaz()
        {
            gyoker = null;
        }

        // Új elem beszúrása
        public void Beszur(T ertek)
        {
            gyoker = BeszurRekurziv(gyoker, ertek);
        }

        // Beszúrás a részfába; a részfa gyökerét adja
        private FaElem<T> BeszurRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return new FaElem<T>(ertek);  // üres hely -> ide kerül
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);  // <0 kisebb, 0 egyenlő, >0 nagyobb

            if (komparalas < 0)
            {
                elem.Bal = BeszurRekurziv(elem.Bal, ertek);  // kisebb -> balra
            }
            else if (komparalas > 0)
            {
                elem.Jobb = BeszurRekurziv(elem.Jobb, ertek);  // nagyobb -> jobbra
            }

            return elem;
        }

        // Benne van-e az érték
        public bool Eleme(T ertek)
        {
            return ElemeRekurziv(gyoker, ertek);
        }

        // Keresés a részfában
        private bool ElemeRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return false;
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);  // <0 kisebb, 0 egyenlő, >0 nagyobb

            if (komparalas == 0)
            {
                return true;
            }
            if (komparalas < 0)
            {
                return ElemeRekurziv(elem.Bal, ertek);  // kisebb -> csak balra lehet
            }

            return ElemeRekurziv(elem.Jobb, ertek);
        }

        // Elem törlése
        public void Torol(T ertek)
        {
            gyoker = TorolRekurziv(gyoker, ertek);
        }

        // Törlés a részfából; a részfa gyökerét adja
        private FaElem<T> TorolRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                throw new NincsElemKivetel();
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);  // <0 kisebb, 0 egyenlő, >0 nagyobb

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
                if (elem.Bal == null)
                {
                    return elem.Jobb;  // 0 vagy 1 gyerek: a gyerek kerül a helyére
                }
                if (elem.Jobb == null)
                {
                    return elem.Bal;
                }

                elem.Tartalom = LegkisebbErtek(elem.Jobb);  // 2 gyerek: jobb részfa legkisebbje jön ide

                elem.Jobb = TorolRekurziv(elem.Jobb, elem.Tartalom);  // az átmásolt eredeti törlése
            }

            return elem;
        }

        // A részfa legkisebb értéke
        private T LegkisebbErtek(FaElem<T> elem)
        {
            T min = elem.Tartalom;  // az eddigi legkisebb
            while (elem.Bal != null)
            {
                min = elem.Bal.Tartalom;
                elem = elem.Bal;
            }
            return min;
        }

        // A művelet minden elemre (preorder)
        public void Bejar(Action<T> akcio)
        {
            PreorderBejaras(akcio);
        }

        // ================= ZH GYAKORLÓ 5.1 =================
        // Elemek száma
        public int Elemszam()
        {
            return ReszfaElemszam(gyoker);
        }

        // A részfa elemszáma
        private static int ReszfaElemszam(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            return 1 + ReszfaElemszam(p.Bal) + ReszfaElemszam(p.Jobb);  // önmaga + a két részfa
        }

        // A fa magassága (üres = 0)
        public int Magassag()
        {
            return ReszfaMagassag(gyoker);
        }

        // A részfa magassága
        private static int ReszfaMagassag(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            return 1 + Math.Max(ReszfaMagassag(p.Bal), ReszfaMagassag(p.Jobb));  // a magasabb részfa + 1
        }

        // A legkisebb elem
        public T Minimum()
        {
            if (gyoker == null)
            {
                throw new NincsElemKivetel();
            }
            FaElem<T> p = gyoker;  // az aktuális csúcs
            while (p.Bal != null)  // a legbaloldalibb
            {
                p = p.Bal;
            }
            return p.Tartalom;
        }

        // A legnagyobb elem
        public T Maximum()
        {
            if (gyoker == null)
            {
                throw new NincsElemKivetel();
            }
            FaElem<T> p = gyoker;  // az aktuális csúcs
            while (p.Jobb != null)  // a legjobboldalibb
            {
                p = p.Jobb;
            }
            return p.Tartalom;
        }

        // ================= ZH GYAKORLÓ 5.2 =================
        // A levelek száma
        public int LevelekSzama()
        {
            return ReszfaLevelek(gyoker);
        }

        // A részfa leveleinek száma
        private static int ReszfaLevelek(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            if (p.Bal == null && p.Jobb == null)  // levél
            {
                return 1;
            }
            return ReszfaLevelek(p.Bal) + ReszfaLevelek(p.Jobb);
        }

        // Csúcsok száma az adott szinten
        public int SzintenLevok(int szint)
        {
            return ReszfaSzinten(gyoker, szint);
        }

        // Csúcsok a részfa adott szintjén
        private static int ReszfaSzinten(FaElem<T>? p, int szint)
        {
            if (p == null || szint < 0)
            {
                return 0;
            }
            if (szint == 0)  // ezen a szinten vagyunk
            {
                return 1;
            }
            return ReszfaSzinten(p.Bal, szint - 1) + ReszfaSzinten(p.Jobb, szint - 1);
        }

        // Az elemek növekvő sorrendben
        public T[] InOrderTombbe()
        {
            T[] tomb = new T[Elemszam()];  // az eredménytömb
            int i = 0;  // következő szabad index
            InorderBejaras(x =>  // inorder = növekvő sorrend
            {
                tomb[i] = x;
                i++;
            });
            return tomb;
        }

        // ================= ZH GYAKORLÓ 5.3 =================
        // A művelet az [also, felso] közötti elemekre
        public void IntervallumBejaras(T also, T felso, Action<T> muvelet)
        {
            ReszfaIntervallum(gyoker, also, felso, muvelet);
        }

        // Intervallum-bejárás a részfán
        private static void ReszfaIntervallum(FaElem<T>? p, T also, T felso, Action<T> muvelet)
        {
            if (p == null)
            {
                return;
            }
            if (also.CompareTo(p.Tartalom) < 0)  // balra csak akkor, ha ott lehet még jó elem
            {
                ReszfaIntervallum(p.Bal, also, felso, muvelet);
            }
            if (also.CompareTo(p.Tartalom) <= 0 && p.Tartalom.CompareTo(felso) <= 0)
            {
                muvelet(p.Tartalom);
            }
            if (p.Tartalom.CompareTo(felso) < 0)
            {
                ReszfaIntervallum(p.Jobb, also, felso, muvelet);
            }
        }

        // Az érték mélysége (gyökér = 0)
        public int Melyseg(T ertek)
        {
            FaElem<T>? p = gyoker;  // az aktuális csúcs
            int melyseg = 0;  // eddig megtett szintek
            while (p != null)
            {
                int c = ertek.CompareTo(p.Tartalom);  // merre menjünk
                if (c == 0)
                {
                    return melyseg;
                }
                p = c < 0 ? p.Bal : p.Jobb;  // keresés lefelé, közben számolunk
                melyseg++;
            }
            throw new NincsElemKivetel();
        }

        // ================= ZH GYAKORLÓ 5.4 =================
        // A legkisebb, értéknél nagyobb elem
        public T KovetkezoNagyobb(T ertek)
        {
            FaElem<T>? p = gyoker;  // az aktuális csúcs
            FaElem<T>? jelolt = null;  // az eddigi legjobb jelölt
            while (p != null)
            {
                if (ertek.CompareTo(p.Tartalom) < 0)
                {
                    jelolt = p;  // nagyobb -> jelölt, balra keresünk kisebbet
                    p = p.Bal;
                }
                else
                {
                    p = p.Jobb;
                }
            }
            if (jelolt == null)
            {
                throw new NincsElemKivetel();
            }
            return jelolt.Tartalom;
        }

        // Kiegyensúlyozott-e (magasságkülönbség <= 1)
        public bool KiegyensulyozottE()
        {
            return KiegyensulyozottMagassag(gyoker) != -1;
        }

        // Magasság, vagy -1, ha nem kiegyensúlyozott
        private static int KiegyensulyozottMagassag(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            int bal = KiegyensulyozottMagassag(p.Bal);  // a bal részfa magassága
            if (bal == -1)
            {
                return -1;
            }
            int jobb = KiegyensulyozottMagassag(p.Jobb);  // a jobb részfa magassága
            if (jobb == -1)
            {
                return -1;
            }
            if (Math.Abs(bal - jobb) > 1)  // -1 = nem kiegyensúlyozott
            {
                return -1;
            }
            return 1 + Math.Max(bal, jobb);
        }

        // ================= ZH GYAKORLÓ 5.5 =================
        // A két halmaz uniója
        public FaHalmaz<T> Unio(FaHalmaz<T> masik)
        {
            FaHalmaz<T> eredmeny = new FaHalmaz<T>();  // az eredményhalmaz
            Bejar(x => eredmeny.Beszur(x));  // halmaz: a duplikátum nem kerül be kétszer
            masik.Bejar(x => eredmeny.Beszur(x));
            return eredmeny;
        }

        // A két halmaz metszete
        public FaHalmaz<T> Metszet(FaHalmaz<T> masik)
        {
            FaHalmaz<T> eredmeny = new FaHalmaz<T>();  // az eredményhalmaz
            Bejar(x =>
            {
                if (masik.Eleme(x))
                {
                    eredmeny.Beszur(x);
                }
            });
            return eredmeny;
        }

        // Részhalmaza-e a másiknak
        public bool Reszhalmaza(FaHalmaz<T> masik)
        {
            bool igen = true;  // eddig minden elem benne volt
            Bejar(x =>
            {
                if (!masik.Eleme(x))
                {
                    igen = false;
                }
            });
            return igen;
        }

        // A feltételnek megfelelők törlése; a törölt darab
        public int TorolHa(Func<T, bool> feltetel)
        {
            LancoltLista<T> torlendok = new LancoltLista<T>();  // a törlendő elemek
            Bejar(x =>
            {
                if (feltetel(x))
                {
                    torlendok.Hozzafuz(x);
                }
            });
            int db = 0;  // törölt elemek száma
            torlendok.Bejar(x =>  // bejárás közben nem törlünk, ezért előbb gyűjtjük
            {
                Torol(x);
                db++;
            });
            return db;
        }

        // Bejárás: gyökér, bal, jobb
        public void PreorderBejaras(Action<T> akcio)
        {
            PreorderRekurziv(gyoker, akcio);
        }

        // Preorder a részfán
        private void PreorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                akcio(elem.Tartalom);  // preorder: gyökér, bal, jobb
                PreorderRekurziv(elem.Bal, akcio);
                PreorderRekurziv(elem.Jobb, akcio);
            }
        }

        // Bejárás: bal, gyökér, jobb (növekvő)
        public void InorderBejaras(Action<T> akcio)
        {
            InorderRekurziv(gyoker, akcio);
        }

        // Inorder a részfán
        private void InorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                InorderRekurziv(elem.Bal, akcio);
                akcio(elem.Tartalom);  // inorder: bal, gyökér, jobb (növekvő sorrend)
                InorderRekurziv(elem.Jobb, akcio);
            }
        }

        // Bejárás: bal, jobb, gyökér
        public void PostorderBejaras(Action<T> akcio)
        {
            PostorderRekurziv(gyoker, akcio);
        }

        // Postorder a részfán
        private void PostorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                PostorderRekurziv(elem.Bal, akcio);
                PostorderRekurziv(elem.Jobb, akcio);
                akcio(elem.Tartalom);  // postorder: bal, jobb, gyökér
            }
        }
    }
}
