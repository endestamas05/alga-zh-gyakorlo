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
}
