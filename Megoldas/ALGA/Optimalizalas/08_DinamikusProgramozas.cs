using System;

namespace OE.ALGA.Optimalizalas
{
    public class DinamikusHatizsakPakolas
    {
        private HatizsakProblema problema;

        public int LepesSzam { get; private set; }

        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        private float[,] TablazatFeltoltes()
        {
            int n = problema.n;
            int Wmax = problema.Wmax;

            float[,] F = new float[n + 1, Wmax + 1];
            LepesSzam = 0;

            for (int t = 0; t <= n; t++)
            {
                F[t, 0] = 0;
            }
            for (int h = 1; h <= Wmax; h++)
            {
                F[0, h] = 0;
            }

            for (int t = 1; t <= n; t++)
            {
                int wt = problema.w[t - 1];
                float pt = problema.p[t - 1];

                for (int h = 1; h <= Wmax; h++)
                {
                    LepesSzam++;
                    if (h >= wt)
                    {
                        F[t, h] = Math.Max(F[t - 1, h], F[t - 1, h - wt] + pt);  // nem rakjuk be / berakjuk
                    }
                    else
                    {
                        F[t, h] = F[t - 1, h];  // nem fér be
                    }
                }
            }
            return F;
        }

        public float OptimalisErtek()
        {
            float[,] F = TablazatFeltoltes();
            return F[problema.n, problema.Wmax];
        }

        public bool[] OptimalisMegoldas()
        {
            float[,] F = TablazatFeltoltes();

            bool[] O = new bool[problema.n];
            int t = problema.n;
            int h = problema.Wmax;

            while (t > 0 && h > 0)
            {
                if (F[t, h] != F[t - 1, h])  // változott -> a t. tárgy benne van
                {
                    O[t - 1] = true;
                    h -= problema.w[t - 1];
                }
                t--;
            }
            return O;
        }
    }
}
