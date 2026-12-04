using System;

namespace OE.ALGA.Adatszerkezetek
{
    // Bináris kupac tömbben
    public class Kupac<T>
    {
        protected T[] E;  // a kupac tömbje
        protected int n;  // elemek száma
        protected Func<T, T, bool> nagyobb;  // (x, y): x nagyobb prioritású-e

        // Kupac a tömb első n eleméből
        public Kupac(T[] E, int n, Func<T, T, bool> nagyobbPrioritas)
        {
            this.E = E;
            this.n = n;
            this.nagyobb = nagyobbPrioritas;
            KupacotEpit();
        }

        // Bal gyerek indexe
        public static int Bal(int i)
        {
            return 2 * i + 1;
        }

        // Jobb gyerek indexe
        public static int Jobb(int i)
        {
            return 2 * i + 2;
        }

        // Szülő indexe
        public static int Szulo(int i)
        {
            return (i - 1) / 2;  // 0-tól indexelt kupac
        }

        // Az i. elem lesüllyesztése a helyére
        protected void Kupacol(int i)
        {
            int b = Bal(i);  // bal gyerek indexe
            int j = Jobb(i);  // jobb gyerek indexe
            int max;  // a legnagyobb prioritású indexe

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
                T csere = E[i];  // csere segédváltozó
                E[i] = E[max];
                E[max] = csere;
                Kupacol(max);  // lefelé folytatjuk
            }
        }

        // Kupac a teljes tömbből
        protected void KupacotEpit()
        {
            for (int i = n / 2 - 1; i >= 0; i--)  // a levelek már kupacok
            {
                Kupacol(i);
            }
        }
    }

    // Kupacrendezés
    public class KupacRendezes<T> : Kupac<T> where T : IComparable<T>
    {
        // Rendező az A tömbhöz (max-kupac)
        public KupacRendezes(T[] A) : base(A, A.Length, (x, y) => x.CompareTo(y) > 0)
        {
        }

        // Növekvő rendezés helyben
        public void Rendezes()
        {
            KupacotEpit();
            for (int i = n - 1; i >= 1; i--)
            {
                T csere = E[0];  // csere segédváltozó
                E[0] = E[i];
                E[i] = csere;
                n--;  // a kirakott elem már nem része a kupacnak
                Kupacol(0);
            }
        }
    }

    // Prioritásos sor kupaccal
    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        // Üres sor meret férőhellyel
        public KupacPrioritasosSor(int meret, Func<T, T, bool> nagyobbPrioritas)
            : base(new T[meret], 0, nagyobbPrioritas)
        {
        }

        // Igaz, ha üres
        public bool Ures
        {
            get { return n == 0; }
        }

        // Az i. elem felbuborékoltatása
        private void KulcsotFelvisz(int i)
        {
            int sz = Szulo(i);  // a szülő indexe
            if (i > 0 && nagyobb(E[i], E[sz]))  // felfelé cserélgetés
            {
                T csere = E[sz];  // csere segédváltozó
                E[sz] = E[i];
                E[i] = csere;
                KulcsotFelvisz(sz);
            }
        }

        // Új elem a sorba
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

        // A legnagyobb prioritású kivétele
        public T Sorbol()
        {
            if (!Ures)
            {
                T max = E[0];  // a kivett elem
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

        // A legnagyobb prioritású (kivétel nélkül)
        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return E[0];
        }

        // Megváltozott prioritású elem helyreállítása
        public void Frissit(T ertek)
        {
            int i = 0;  // az elem indexe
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
