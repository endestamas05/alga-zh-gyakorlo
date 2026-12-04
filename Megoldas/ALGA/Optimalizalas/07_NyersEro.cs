using System;

namespace OE.ALGA.Optimalizalas
{
    public class HatizsakProblema
    {
        public int n { get; }

        public int Wmax { get; }

        public int[] w { get; }

        public float[] p { get; }

        public HatizsakProblema(int n, int Wmax, int[] w, float[] p)
        {
            this.n = n;
            this.Wmax = Wmax;
            this.w = w;
            this.p = p;
        }

        public int OsszSuly(bool[] pakolas)
        {
            int osszeg = 0;
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    osszeg += w[i];
                }
            }
            return osszeg;
        }

        public float OsszErtek(bool[] pakolas)
        {
            float osszeg = 0;
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    osszeg += p[i];
                }
            }
            return osszeg;
        }

        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= Wmax;
        }
    }

    public class NyersEro<T>
    {
        private int m;
        private Func<int, T> generator;
        private Func<T, float> josag;

        public int LepesSzam { get; private set; }

        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }

        public T OptimalisMegoldas()
        {
            LepesSzam = 0;

            T o = generator(1);  // az eddigi legjobb

            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);
                LepesSzam++;

                if (josag(x) > josag(o))  // jobb -> ez az új legjobb
                {
                    o = x;
                }
            }
            return o;
        }
    }

    public class NyersEroHatizsakPakolas
    {
        private HatizsakProblema problema;

        public int LepesSzam { get; private set; }

        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        public bool[] Generator(int i)
        {
            int szam = i - 1;  // az i-1 bitjei adják a pakolást
            bool[] K = new bool[problema.n];
            for (int j = 0; j < problema.n; j++)
            {
                K[j] = (szam / (1 << j)) % 2 == 1;  // a j. bit
            }
            return K;
        }

        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;  // érvénytelen pakolás: rosszabb bárminél
            }
            return problema.OsszErtek(pakolas);
        }

        public bool[] OptimalisMegoldas()
        {
            NyersEro<bool[]> megoldo = new NyersEro<bool[]>(1 << problema.n, Generator, Josag);
            bool[] optimalis = megoldo.OptimalisMegoldas();

            LepesSzam = megoldo.LepesSzam;
            return optimalis;
        }

        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }
}
