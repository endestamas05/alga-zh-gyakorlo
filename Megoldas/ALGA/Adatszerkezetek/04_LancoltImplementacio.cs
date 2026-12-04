using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class LancElem<T>
    {
        public T tart;
        public LancElem<T> kov;

        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }

    public class LancoltVerem<T> : Verem<T>
    {
        private LancElem<T> fej;

        public bool Ures => fej == null;

        public LancoltVerem()
        {
            fej = null;
        }

        public void Verembe(T ertek)
        {
            fej = new LancElem<T>(ertek, fej);  // az új elem lesz a lánc eleje
        }

        public T Verembol()
        {
            if (Ures) throw new NincsElemKivetel();

            T temp = fej.tart;
            fej = fej.kov;
            return temp;
        }

        public T Felso()
        {
            if (Ures) throw new NincsElemKivetel();
            return fej.tart;
        }

        // ================= ZH GYAKORLÓ 4.1 =================

        public int Elemszam
        {
            get
            {
                int db = 0;
                for (LancElem<T>? p = fej; p != null; p = p.kov)
                {
                    db++;
                }
                return db;
            }
        }

        public void Kiurit()
        {
            fej = null!;
        }

        public LancoltVerem<T> Masolat()
        {
            LancoltVerem<T> masolat = new LancoltVerem<T>();
            LancElem<T>? utolso = null;
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                LancElem<T> uj = new LancElem<T>(p.tart, null!);
                if (utolso == null)
                {
                    masolat.fej = uj;
                }
                else
                {
                    utolso.kov = uj;  // a végére fűzzük, így megmarad a sorrend
                }
                utolso = uj;
            }
            return masolat;
        }
    }

    public class LancoltSor<T> : Sor<T>
    {
        private LancElem<T> fej;
        private LancElem<T> vege;

        public bool Ures => fej == null;

        public LancoltSor()
        {
            fej = null;
            vege = null;
        }

        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);

            if (Ures)
            {
                fej = uj;
            }
            else
            {
                vege.kov = uj;  // a végére fűzzük
            }
            vege = uj;
        }

        public T Sorbol()
        {
            if (Ures) throw new NincsElemKivetel();

            T temp = fej.tart;
            fej = fej.kov;

            if (fej == null)
            {
                vege = null;  // kiürült a sor
            }
            return temp;
        }

        public T Elso()
        {
            if (Ures) throw new NincsElemKivetel();
            return fej.tart;
        }

        // ================= ZH GYAKORLÓ 4.1 =================

        public int Elemszam
        {
            get
            {
                int db = 0;
                for (LancElem<T>? p = fej; p != null; p = p.kov)
                {
                    db++;
                }
                return db;
            }
        }

        public T Utolso()
        {
            if (Ures) throw new NincsElemKivetel();
            return vege.tart;
        }

        public void Kiurit()
        {
            fej = null!;
            vege = null!;
        }

        // ================= ZH GYAKORLÓ 4.5 =================

        public void Forgat(int k)
        {
            if (k < 0)
            {
                throw new ArgumentException("k nem lehet negatív.");
            }
            if (Ures)
            {
                return;
            }
            k = k % Elemszam;  // a teljes körök kimaradnak
            if (k == 0)
            {
                return;
            }
            LancElem<T> p = fej;
            for (int i = 1; i < k; i++)
            {
                p = p.kov;
            }
            vege.kov = fej;  // körré zárjuk, majd p után elvágjuk
            fej = p.kov;
            p.kov = null!;
            vege = p;
        }

        public void Hozzafuz(LancoltSor<T> masik)
        {
            if (masik == this)
            {
                throw new ArgumentException("Önmagához nem fűzhető.");
            }
            if (masik.Ures)
            {
                return;
            }
            if (Ures)
            {
                fej = masik.fej;
            }
            else
            {
                vege.kov = masik.fej;
            }
            vege = masik.vege;
            masik.fej = null!;  // a másik kiürül, az elemeit átvettük
            masik.vege = null!;
        }
    }

    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        private LancElem<T> fej;

        public int Elemszam
        {
            get
            {
                int db = 0;
                LancElem<T> p = fej;
                while (p != null)
                {
                    db++;
                    p = p.kov;
                }
                return db;
            }
        }

        public LancoltLista()
        {
            fej = null;
        }

        private LancElem<T> ElemKereses(int index)
        {
            if (index < 0) throw new HibasIndexKivetel();

            LancElem<T> p = fej;
            int i = 0;

            while (p != null && i < index)  // index lépés előre
            {
                p = p.kov;
                i++;
            }

            if (p == null) throw new HibasIndexKivetel();

            return p;
        }

        public T Kiolvas(int index)
        {
            return ElemKereses(index).tart;
        }

        public void Modosit(int index, T ertek)
        {
            ElemKereses(index).tart = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);

            if (fej == null)
            {
                fej = uj;
            }
            else
            {
                LancElem<T> p = fej;
                while (p.kov != null)  // az utolsó elemig megyünk
                {
                    p = p.kov;
                }
                p.kov = uj;
            }
        }

        public void Beszur(int index, T ertek)
        {
            if (index == 0)
            {
                fej = new LancElem<T>(ertek, fej);
            }
            else
            {
                LancElem<T> elozo = ElemKereses(index - 1);
                elozo.kov = new LancElem<T>(ertek, elozo.kov);  // befűzés az elozo után
            }
        }
        public void Torol(T ertek)
        {
            LancElem<T> p = fej;

            LancElem<T> e = null;  // a p előtti elem

            var comparer = EqualityComparer<T>.Default;

            do
            {
                while (p != null && !comparer.Equals(p.tart, ertek))
                {
                    e = p;
                    p = p.kov;
                }

                if (p != null)
                {
                    LancElem<T> q = p.kov;

                    if (e == null)
                    {
                        fej = q;
                    }
                    else
                    {
                        e.kov = q;  // p kifűzése
                    }

                    p = q;
                }
            } while (p != null);
        }

        public void Bejar(Action<T> muvelet)
        {
            LancElem<T> p = fej;
            while (p != null)
            {
                muvelet(p.tart);
                p = p.kov;  // továbblépés
            }
        }

        // ================= ZH GYAKORLÓ 4.2 =================

        public int Keres(T ertek)
        {
            var comparer = EqualityComparer<T>.Default;
            int i = 0;
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                if (comparer.Equals(p.tart, ertek))
                {
                    return i;
                }
                i++;
            }
            return -1;
        }

        public void TorolIndex(int index)
        {
            if (index < 0 || fej == null)
            {
                throw new HibasIndexKivetel();
            }
            if (index == 0)
            {
                fej = fej.kov;
                return;
            }
            LancElem<T> elozo = ElemKereses(index - 1);
            if (elozo.kov == null)
            {
                throw new HibasIndexKivetel();
            }
            elozo.kov = elozo.kov.kov;  // átugorjuk a törlendőt
        }

        public T[] TombbeMasol()
        {
            T[] tomb = new T[Elemszam];
            int i = 0;
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                tomb[i] = p.tart;
                i++;
            }
            return tomb;
        }

        // ================= ZH GYAKORLÓ 4.3 =================

        public void Megfordit()
        {
            LancElem<T>? elozo = null;
            LancElem<T>? akt = fej;
            while (akt != null)
            {
                LancElem<T>? kov = akt.kov;
                akt.kov = elozo!;  // a mutató megfordítása
                elozo = akt;
                akt = kov;
            }
            fej = elozo!;
        }

        public T UtolsoElotti()
        {
            if (fej == null || fej.kov == null)
            {
                throw new NincsElemKivetel();
            }
            LancElem<T> p = fej;
            while (p.kov.kov != null)  // az utolsó előttinél állunk meg
            {
                p = p.kov;
            }
            return p.tart;
        }

        public T Kozepso()
        {
            if (fej == null)
            {
                throw new NincsElemKivetel();
            }
            LancElem<T> lassu = fej;
            LancElem<T>? gyors = fej;
            while (gyors != null && gyors.kov != null)
            {
                lassu = lassu.kov;
                gyors = gyors.kov.kov;  // kétszer olyan gyors -> a lassú a közepén áll meg
            }
            return lassu.tart;
        }

        // ================= ZH GYAKORLÓ 4.4 =================

        public int DuplikatumokTorlese()
        {
            var comparer = EqualityComparer<T>.Default;
            int db = 0;
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                LancElem<T> q = p;
                while (q.kov != null)
                {
                    if (comparer.Equals(q.kov.tart, p.tart))
                    {
                        q.kov = q.kov.kov;  // duplikátum kifűzése
                        db++;
                    }
                    else
                    {
                        q = q.kov;
                    }
                }
            }
            return db;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(fej);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        private LancElem<T> fej;
        private LancElem<T> aktualisElem;
        private bool indult;

        public T Current => aktualisElem.tart;
        object IEnumerator.Current => Current;

        public LancoltListaBejaro(LancElem<T> fej)
        {
            this.fej = fej;
            this.aktualisElem = null;
            this.indult = false;
        }

        public bool MoveNext()
        {
            if (!indult)
            {
                aktualisElem = fej;  // első hívás: az első elemre állunk
                indult = true;
            }
            else if (aktualisElem != null)
            {
                aktualisElem = aktualisElem.kov;
            }

            return aktualisElem != null;
        }

        public void Reset()
        {
            aktualisElem = null;
            indult = false;
        }

        public void Dispose()
        {
        }
    }

    // ================= ZH GYAKORLÓ 4.4 =================

    public static class ListaMuveletek
    {
        public static LancoltLista<T> Osszefesul<T>(LancoltLista<T> a, LancoltLista<T> b) where T : IComparable<T>
        {
            LancoltLista<T> eredmeny = new LancoltLista<T>();
            IEnumerator<T> ia = a.GetEnumerator();
            IEnumerator<T> ib = b.GetEnumerator();
            bool vanA = ia.MoveNext();
            bool vanB = ib.MoveNext();
            while (vanA && vanB)
            {
                if (ia.Current.CompareTo(ib.Current) <= 0)  // a kisebbik jön
                {
                    eredmeny.Hozzafuz(ia.Current);
                    vanA = ia.MoveNext();
                }
                else
                {
                    eredmeny.Hozzafuz(ib.Current);
                    vanB = ib.MoveNext();
                }
            }
            while (vanA)  // a maradék elemek
            {
                eredmeny.Hozzafuz(ia.Current);
                vanA = ia.MoveNext();
            }
            while (vanB)
            {
                eredmeny.Hozzafuz(ib.Current);
                vanB = ib.MoveNext();
            }
            return eredmeny;
        }
    }
}
