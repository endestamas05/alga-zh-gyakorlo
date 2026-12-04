using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class Kupac<T>
    {
        protected T[] E;
        protected int n;
        protected Func<T, T, bool> nagyobb;

        public Kupac(T[] E, int n, Func<T, T, bool> nagyobbPrioritas)
        {
            this.E = E;
            this.n = n;
            this.nagyobb = nagyobbPrioritas;
            KupacotEpit();
        }

        public static int Bal(int i)
        {
            return 2 * i + 1;
        }

        public static int Jobb(int i)
        {
            return 2 * i + 2;
        }

        public static int Szulo(int i)
        {
            return (i - 1) / 2;  // 0-tól indexelt kupac
        }

        protected void Kupacol(int i)
        {
            int b = Bal(i);
            int j = Jobb(i);
            int max;

            if (b < n && nagyobb(E[b], E[i]))
            {
                max = b;
            }
            else
            {
                max = i;
            }
            if (j < n && nagyobb(E[j], E[max]))  // a két gyerek közül a nagyobb
            {
                max = j;
            }

            if (max != i)
            {
                T csere = E[i];
                E[i] = E[max];
                E[max] = csere;
                Kupacol(max);  // lefelé folytatjuk
            }
        }

        protected void KupacotEpit()
        {
            for (int i = n / 2 - 1; i >= 0; i--)  // a levelek már kupacok
            {
                Kupacol(i);
            }
        }
    }

    public class KupacRendezes<T> : Kupac<T> where T : IComparable<T>
    {
        public KupacRendezes(T[] A) : base(A, A.Length, (x, y) => x.CompareTo(y) > 0)
        {
        }

        public void Rendezes()
        {
            KupacotEpit();
            for (int i = n - 1; i >= 1; i--)
            {
                T csere = E[0];
                E[0] = E[i];
                E[i] = csere;
                n--;  // a kirakott elem már nem része a kupacnak
                Kupacol(0);
            }
        }
    }

    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public KupacPrioritasosSor(int meret, Func<T, T, bool> nagyobbPrioritas)
            : base(new T[meret], 0, nagyobbPrioritas)
        {
        }

        public bool Ures
        {
            get { return n == 0; }
        }

        private void KulcsotFelvisz(int i)
        {
            int sz = Szulo(i);
            if (i > 0 && nagyobb(E[i], E[sz]))  // felfelé cserélgetés
            {
                T csere = E[sz];
                E[sz] = E[i];
                E[i] = csere;
                KulcsotFelvisz(sz);
            }
        }

        public void Sorba(T ertek)
        {
            if (n < E.Length)
            {
                E[n] = ertek;
                n++;
                KulcsotFelvisz(n - 1);
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        public T Sorbol()
        {
            if (!Ures)
            {
                T max = E[0];
                E[0] = E[n - 1];  // az utolsó elem a gyökérbe
                n--;
                Kupacol(0);
                return max;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return E[0];
        }

        public void Frissit(T ertek)
        {
            int i = 0;
            while (i < n && !Equals(E[i], ertek))  // megkeressük az elemet
            {
                i++;
            }
            if (i < n)
            {
                KulcsotFelvisz(i);
                Kupacol(i);
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }
    }
}
