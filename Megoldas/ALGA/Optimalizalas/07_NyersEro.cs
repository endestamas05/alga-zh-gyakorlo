using System;

namespace OE.ALGA.Optimalizalas
{
    // A 0-1 hátizsák probléma adatai
    public class HatizsakProblema
    {
        // Tárgyak száma
        public int n { get; }

        // A zsák teherbírása
        public int Wmax { get; }

        // A tárgyak súlyai
        public int[] w { get; }

        // A tárgyak értékei
        public float[] p { get; }

        // A probléma megadása
        public HatizsakProblema(int n, int Wmax, int[] w, float[] p)
        {
            this.n = n;
            this.Wmax = Wmax;
            this.w = w;
            this.p = p;
        }

        // A bepakolt tárgyak súlya
        public int OsszSuly(bool[] pakolas)
        {
            int osszeg = 0;  // eddigi összsúly
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    osszeg += w[i];
                }
            }
            return osszeg;
        }

        // A bepakolt tárgyak értéke
        public float OsszErtek(bool[] pakolas)
        {
            float osszeg = 0;  // eddigi összérték
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    osszeg += p[i];
                }
            }
            return osszeg;
        }

        // Belefér-e a zsákba
        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= Wmax;
        }
    }

    // Általános nyers erő: a legjobb az m jelölt közül
    public class NyersEro<T>
    {
        private int m;  // jelöltek száma
        private Func<int, T> generator;  // i -> az i. jelölt
        private Func<T, float> josag;  // jelölt -> mennyire jó

        // Az összehasonlítások száma
        public int LepesSzam { get; private set; }

        // Optimalizáló a megadott függvényekkel
        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }

        // A legjobb jelölt
        public T OptimalisMegoldas()
        {
            LepesSzam = 0;

            T o = generator(1);  // az eddigi legjobb

            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);  // az i. jelölt
                LepesSzam++;

                if (josag(x) > josag(o))  // jobb -> ez az új legjobb
                {
                    o = x;
                }
            }
            return o;
        }
    }

    // Hátizsák probléma nyers erővel
    public class NyersEroHatizsakPakolas
    {
        private HatizsakProblema problema;  // a megoldandó probléma

        // Az összehasonlítások száma
        public int LepesSzam { get; private set; }

        // Megoldó a problémához
        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        // Az i. pakolás (i = 1..2^n)
        public bool[] Generator(int i)
        {
            int szam = i - 1;  // az i-1 bitjei adják a pakolást
            bool[] K = new bool[problema.n];  // a pakolás
            for (int j = 0; j < problema.n; j++)
            {
                K[j] = (szam / (1 << j)) % 2 == 1;  // a j. bit
            }
            return K;
        }

        // A pakolás értéke (érvénytelen: -1)
        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;  // érvénytelen pakolás: rosszabb bárminél
            }
            return problema.OsszErtek(pakolas);
        }

        // A legjobb pakolás
        public bool[] OptimalisMegoldas()
        {
            NyersEro<bool[]> megoldo = new NyersEro<bool[]>(1 << problema.n, Generator, Josag);  // általános optimalizáló 2^n jelölttel
            bool[] optimalis = megoldo.OptimalisMegoldas();  // a legjobb pakolás

            LepesSzam = megoldo.LepesSzam;
            return optimalis;
        }

        // A legjobb pakolás értéke
        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }
}
