using System;

namespace OE.ALGA.Optimalizalas
{
    // Hátizsák probléma dinamikus programozással
    public class DinamikusHatizsakPakolas
    {
        private HatizsakProblema problema;  // a megoldandó probléma

        // Kitöltött cellák száma
        public int LepesSzam { get; private set; }

        // Megoldó a problémához
        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        // Az F táblázat kitöltése
        private float[,] TablazatFeltoltes()
        {
            int n = problema.n;  // tárgyak száma
            int Wmax = problema.Wmax;  // teherbírás

            float[,] F = new float[n + 1, Wmax + 1];  // F[t, h]: első t tárgy, h hely legjobbja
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
                int wt = problema.w[t - 1];  // a t. tárgy súlya
                float pt = problema.p[t - 1];  // a t. tárgy értéke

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

        // A legjobb elérhető érték
        public float OptimalisErtek()
        {
            float[,] F = TablazatFeltoltes();  // a kitöltött táblázat
            return F[problema.n, problema.Wmax];
        }

        // Az optimális pakolás visszafejtése
        public bool[] OptimalisMegoldas()
        {
            float[,] F = TablazatFeltoltes();  // a kitöltött táblázat

            bool[] O = new bool[problema.n];  // az eredmény pakolás
            int t = problema.n;  // az aktuális tárgy
            int h = problema.Wmax;  // a maradék hely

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
