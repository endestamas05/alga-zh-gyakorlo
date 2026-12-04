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
}
