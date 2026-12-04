using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // Láncelem: adat + következő elem
    public class LancElem<T>
    {
        public T tart;  // az adat
        public LancElem<T> kov;  // a következő elem (null = vége)

        // Új láncelem
        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }

    // Verem láncolt elemekkel
    public class LancoltVerem<T> : Verem<T>
    {
        private LancElem<T> fej;  // a lánc első eleme

        // Igaz, ha üres
        public bool Ures => fej == null;

        // Üres verem
        public LancoltVerem()
        {
            fej = null;
        }

        // Elem a verem tetejére
        public void Verembe(T ertek)
        {
            fej = new LancElem<T>(ertek, fej);  // az új elem lesz a lánc eleje
        }

        // Legfelső elem kivétele
        public T Verembol()
        {
            if (Ures) throw new NincsElemKivetel();

            T temp = fej.tart;  // a kivett adat
            fej = fej.kov;
            return temp;
        }

        // Legfelső elem (kivétel nélkül)
        public T Felso()
        {
            if (Ures) throw new NincsElemKivetel();
            return fej.tart;
        }

        // ================= ZH GYAKORLÓ 4.1 =================

        // Elemek száma (megszámolja)
        public int Elemszam
        {
            get
            {
                int db = 0;  // számláló
                for (LancElem<T>? p = fej; p != null; p = p.kov)
                {
                    db++;
                }
                return db;
            }
        }

        // Minden elem törlése
        public void Kiurit()
        {
            fej = null!;
        }

        // Független másolat ugyanazzal a sorrenddel
        public LancoltVerem<T> Masolat()
        {
            LancoltVerem<T> masolat = new LancoltVerem<T>();  // az új verem
            LancElem<T>? utolso = null;  // a másolat utolsó eleme
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                LancElem<T> uj = new LancElem<T>(p.tart, null!);  // az elem másolata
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

    // Sor láncolt elemekkel
    public class LancoltSor<T> : Sor<T>
    {
        private LancElem<T> fej;  // a lánc első eleme
        private LancElem<T> vege;  // a lánc utolsó eleme

        // Igaz, ha üres
        public bool Ures => fej == null;

        // Üres sor
        public LancoltSor()
        {
            fej = null;
            vege = null;
        }

        // Elem a sor végére
        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);  // az új elem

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

        // Az első elem kivétele
        public T Sorbol()
        {
            if (Ures) throw new NincsElemKivetel();

            T temp = fej.tart;  // a kivett adat
            fej = fej.kov;

            if (fej == null)
            {
                vege = null;  // kiürült a sor
            }
            return temp;
        }

        // Az első elem (kivétel nélkül)
        public T Elso()
        {
            if (Ures) throw new NincsElemKivetel();
            return fej.tart;
        }

        // ================= ZH GYAKORLÓ 4.1 =================

        // Elemek száma (megszámolja)
        public int Elemszam
        {
            get
            {
                int db = 0;  // számláló
                for (LancElem<T>? p = fej; p != null; p = p.kov)
                {
                    db++;
                }
                return db;
            }
        }

        // Az utolsó elem
        public T Utolso()
        {
            if (Ures) throw new NincsElemKivetel();
            return vege.tart;
        }

        // Minden elem törlése
        public void Kiurit()
        {
            fej = null!;
            vege = null!;
        }

        // ================= ZH GYAKORLÓ 4.5 =================

        // Az első k elem a végére kerül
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
            LancElem<T> p = fej;  // az aktuális elem
            for (int i = 1; i < k; i++)
            {
                p = p.kov;
            }
            vege.kov = fej;  // körré zárjuk, majd p után elvágjuk
            fej = p.kov;
            p.kov = null!;
            vege = p;
        }

        // A másik sor elemeinek átfűzése a végére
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

    // Lista láncolt elemekkel
    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        private LancElem<T> fej;  // a lánc első eleme

        // Elemek száma (megszámolja)
        public int Elemszam
        {
            get
            {
                int db = 0;  // számláló
                LancElem<T> p = fej;  // az aktuális elem
                while (p != null)
                {
                    db++;
                    p = p.kov;
                }
                return db;
            }
        }

        // Üres lista
        public LancoltLista()
        {
            fej = null;
        }

        // Az index. láncelem
        private LancElem<T> ElemKereses(int index)
        {
            if (index < 0) throw new HibasIndexKivetel();

            LancElem<T> p = fej;  // az aktuális elem
            int i = 0;  // az aktuális index

            while (p != null && i < index)  // index lépés előre
            {
                p = p.kov;
                i++;
            }

            if (p == null) throw new HibasIndexKivetel();

            return p;
        }

        // Az index. elem
        public T Kiolvas(int index)
        {
            return ElemKereses(index).tart;
        }

        // Az index. elem felülírása
        public void Modosit(int index, T ertek)
        {
            ElemKereses(index).tart = ertek;
        }

        // Elem a lista végére
        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);  // az új elem

            if (fej == null)
            {
                fej = uj;
            }
            else
            {
                LancElem<T> p = fej;  // az aktuális elem
                while (p.kov != null)  // az utolsó elemig megyünk
                {
                    p = p.kov;
                }
                p.kov = uj;
            }
        }

        // Elem beszúrása az index. helyre
        public void Beszur(int index, T ertek)
        {
            if (index == 0)
            {
                fej = new LancElem<T>(ertek, fej);
            }
            else
            {
                LancElem<T> elozo = ElemKereses(index - 1);  // a beszúrás helye előtti elem
                elozo.kov = new LancElem<T>(ertek, elozo.kov);  // befűzés az elozo után
            }
        }
        // Az összes ilyen értékű elem törlése
        public void Torol(T ertek)
        {
            LancElem<T> p = fej;  // az aktuális elem

            LancElem<T> e = null;  // a p előtti elem

            var comparer = EqualityComparer<T>.Default;  // általános egyenlőségvizsgáló

            do
            {
                while (p != null && !comparer.Equals(p.tart, ertek))
                {
                    e = p;
                    p = p.kov;
                }

                if (p != null)
                {
                    LancElem<T> q = p.kov;  // a törlendő utáni elem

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

        // A művelet minden elemre
        public void Bejar(Action<T> muvelet)
        {
            LancElem<T> p = fej;  // az aktuális elem
            while (p != null)
            {
                muvelet(p.tart);
                p = p.kov;  // továbblépés
            }
        }

        // ================= ZH GYAKORLÓ 4.2 =================

        // Az érték első indexe (-1, ha nincs)
        public int Keres(T ertek)
        {
            var comparer = EqualityComparer<T>.Default;  // általános egyenlőségvizsgáló
            int i = 0;  // az aktuális index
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

        // Az index. elem törlése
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
            LancElem<T> elozo = ElemKereses(index - 1);  // a beszúrás helye előtti elem
            if (elozo.kov == null)
            {
                throw new HibasIndexKivetel();
            }
            elozo.kov = elozo.kov.kov;  // átugorjuk a törlendőt
        }

        // Az elemek tömbben
        public T[] TombbeMasol()
        {
            T[] tomb = new T[Elemszam];  // az eredménytömb
            int i = 0;  // az aktuális index
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                tomb[i] = p.tart;
                i++;
            }
            return tomb;
        }

        // ================= ZH GYAKORLÓ 4.3 =================

        // A lánc megfordítása helyben
        public void Megfordit()
        {
            LancElem<T>? elozo = null;  // a már megfordított rész eleje
            LancElem<T>? akt = fej;  // az aktuális elem
            while (akt != null)
            {
                LancElem<T>? kov = akt.kov;  // a következő (mielőtt elveszne)
                akt.kov = elozo!;  // a mutató megfordítása
                elozo = akt;
                akt = kov;
            }
            fej = elozo!;
        }

        // Az utolsó előtti elem
        public T UtolsoElotti()
        {
            if (fej == null || fej.kov == null)
            {
                throw new NincsElemKivetel();
            }
            LancElem<T> p = fej;  // az aktuális elem
            while (p.kov.kov != null)  // az utolsó előttinél állunk meg
            {
                p = p.kov;
            }
            return p.tart;
        }

        // A középső elem
        public T Kozepso()
        {
            if (fej == null)
            {
                throw new NincsElemKivetel();
            }
            LancElem<T> lassu = fej;  // egyesével lép
            LancElem<T>? gyors = fej;  // kettesével lép
            while (gyors != null && gyors.kov != null)
            {
                lassu = lassu.kov;
                gyors = gyors.kov.kov;  // kétszer olyan gyors -> a lassú a közepén áll meg
            }
            return lassu.tart;
        }

        // ================= ZH GYAKORLÓ 4.4 =================

        // Ismétlődések törlése; a töröltek száma
        public int DuplikatumokTorlese()
        {
            var comparer = EqualityComparer<T>.Default;  // általános egyenlőségvizsgáló
            int db = 0;  // számláló
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                LancElem<T> q = p;  // a p utáni rész bejárója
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

        // Bejáró a foreach-hez
        public IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(fej);
        }

        // Nem generikus változat, továbbhív
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // A LancoltLista bejárója
    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        private LancElem<T> fej;  // a lánc első eleme
        private LancElem<T> aktualisElem;  // ahol most állunk
        private bool indult;  // elindult-e már a bejárás

        // Az aktuális elem
        public T Current => aktualisElem.tart;
        // Nem generikus Current
        object IEnumerator.Current => Current;

        // Bejáró az első elem elé állítva
        public LancoltListaBejaro(LancElem<T> fej)
        {
            this.fej = fej;
            this.aktualisElem = null;
            this.indult = false;
        }

        // Lépés a következőre; igaz, ha van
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

        // Vissza az első elem elé
        public void Reset()
        {
            aktualisElem = null;
            indult = false;
        }

        // Nincs mit felszabadítani
        public void Dispose()
        {
        }
    }

    // ================= ZH GYAKORLÓ 4.4 =================

    // Listákon végzett segédműveletek
    public static class ListaMuveletek
    {
        // Két rendezett lista összefésülése
        public static LancoltLista<T> Osszefesul<T>(LancoltLista<T> a, LancoltLista<T> b) where T : IComparable<T>
        {
            LancoltLista<T> eredmeny = new LancoltLista<T>();  // az összefésült lista
            IEnumerator<T> ia = a.GetEnumerator();  // bejáró az a listán
            IEnumerator<T> ib = b.GetEnumerator();  // bejáró a b listán
            bool vanA = ia.MoveNext();  // van-e még elem a-ban
            bool vanB = ib.MoveNext();  // van-e még elem b-ben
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
