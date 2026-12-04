using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class FaElem<T> where T : IComparable<T>
    {
        public T Tartalom { get; set; }

        public FaElem<T> Bal { get; set; }

        public FaElem<T> Jobb { get; set; }

        public FaElem(T tartalom)
        {
            Tartalom = tartalom;
            Bal = null;
            Jobb = null;
        }
    }

    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {
        private FaElem<T> gyoker;

        public FaHalmaz()
        {
            gyoker = null;
        }

        public void Beszur(T ertek)
        {
            gyoker = BeszurRekurziv(gyoker, ertek);
        }

        private FaElem<T> BeszurRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return new FaElem<T>(ertek);  // üres hely -> ide kerül
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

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

        public bool Eleme(T ertek)
        {
            return ElemeRekurziv(gyoker, ertek);
        }

        private bool ElemeRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return false;
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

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

        public void Torol(T ertek)
        {
            gyoker = TorolRekurziv(gyoker, ertek);
        }

        private FaElem<T> TorolRekurziv(FaElem<T> elem, T ertek)
        {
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

        public void Bejar(Action<T> akcio)
        {
            PreorderBejaras(akcio);
        }

        // ================= ZH GYAKORLÓ 5.1 =================
        public int Elemszam()
        {
            return ReszfaElemszam(gyoker);
        }

        private static int ReszfaElemszam(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            return 1 + ReszfaElemszam(p.Bal) + ReszfaElemszam(p.Jobb);  // önmaga + a két részfa
        }

        public int Magassag()
        {
            return ReszfaMagassag(gyoker);
        }

        private static int ReszfaMagassag(FaElem<T>? p)
        {
            if (p == null)
            {
                return 0;
            }
            return 1 + Math.Max(ReszfaMagassag(p.Bal), ReszfaMagassag(p.Jobb));  // a magasabb részfa + 1
        }

        public T Minimum()
        {
            if (gyoker == null)
            {
                throw new NincsElemKivetel();
            }
            FaElem<T> p = gyoker;
            while (p.Bal != null)  // a legbaloldalibb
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
            while (p.Jobb != null)  // a legjobboldalibb
            {
                p = p.Jobb;
            }
            return p.Tartalom;
        }

        // ================= ZH GYAKORLÓ 5.2 =================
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
            if (p.Bal == null && p.Jobb == null)  // levél
            {
                return 1;
            }
            return ReszfaLevelek(p.Bal) + ReszfaLevelek(p.Jobb);
        }

        public int SzintenLevok(int szint)
        {
            return ReszfaSzinten(gyoker, szint);
        }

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

        public T[] InOrderTombbe()
        {
            T[] tomb = new T[Elemszam()];
            int i = 0;
            InorderBejaras(x =>  // inorder = növekvő sorrend
            {
                tomb[i] = x;
                i++;
            });
            return tomb;
        }

        // ================= ZH GYAKORLÓ 5.3 =================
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

        public int Melyseg(T ertek)
        {
            FaElem<T>? p = gyoker;
            int melyseg = 0;
            while (p != null)
            {
                int c = ertek.CompareTo(p.Tartalom);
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
        public T KovetkezoNagyobb(T ertek)
        {
            FaElem<T>? p = gyoker;
            FaElem<T>? jelolt = null;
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

        public bool KiegyensulyozottE()
        {
            return KiegyensulyozottMagassag(gyoker) != -1;
        }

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
            if (Math.Abs(bal - jobb) > 1)  // -1 = nem kiegyensúlyozott
            {
                return -1;
            }
            return 1 + Math.Max(bal, jobb);
        }

        // ================= ZH GYAKORLÓ 5.5 =================
        public FaHalmaz<T> Unio(FaHalmaz<T> masik)
        {
            FaHalmaz<T> eredmeny = new FaHalmaz<T>();
            Bejar(x => eredmeny.Beszur(x));  // halmaz: a duplikátum nem kerül be kétszer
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
            LancoltLista<T> torlendok = new LancoltLista<T>();
            Bejar(x =>
            {
                if (feltetel(x))
                {
                    torlendok.Hozzafuz(x);
                }
            });
            int db = 0;
            torlendok.Bejar(x =>  // bejárás közben nem törlünk, ezért előbb gyűjtjük
            {
                Torol(x);
                db++;
            });
            return db;
        }

        public void PreorderBejaras(Action<T> akcio)
        {
            PreorderRekurziv(gyoker, akcio);
        }

        private void PreorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                akcio(elem.Tartalom);  // preorder: gyökér, bal, jobb
                PreorderRekurziv(elem.Bal, akcio);
                PreorderRekurziv(elem.Jobb, akcio);
            }
        }

        public void InorderBejaras(Action<T> akcio)
        {
            InorderRekurziv(gyoker, akcio);
        }

        private void InorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                InorderRekurziv(elem.Bal, akcio);
                akcio(elem.Tartalom);  // inorder: bal, gyökér, jobb (növekvő sorrend)
                InorderRekurziv(elem.Jobb, akcio);
            }
        }

        public void PostorderBejaras(Action<T> akcio)
        {
            PostorderRekurziv(gyoker, akcio);
        }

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
