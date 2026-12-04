using System;

namespace OE.ALGA.Optimalizalas
{
    // Általános visszalépéses optimalizálás
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;  // szintek (részfeladatok) száma
        protected int[] M;  // M[szint]: lehetőségek száma a szinten
        protected T[,] R;  // R[szint, i]: az i. lehetőség
        protected Func<int, T, bool> ft;  // önmagában választható-e
        protected Func<int, T, T[], bool> fk;  // összefér-e az eddigiekkel
        protected Func<T[], float> josag;  // teljes megoldás értéke

        // Kipróbált lehetőségek száma
        public int LepesSzam { get; protected set; }

        // Optimalizáló a megadott adatokkal
        public VisszalepesesOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft,
                                         Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            this.M = M;
            this.R = R;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        // A szint lehetőségeinek kipróbálása rekurzívan
        protected virtual void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;  // a kipróbált lehetőség sorszáma
            while (i < M[szint])
            {
                i++;
                LepesSzam++;

                if (ft(szint, R[szint, i - 1]))  // önmagában jó?
                {
                    if (fk(szint, R[szint, i - 1], E))  // összefér az eddigiekkel?
                    {
                        E[szint] = R[szint, i - 1];

                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                Array.Copy(E, O, n);  // jobb megoldás -> másolat
                            }
                            van = true;
                        }
                        else
                        {
                            Backtrack(szint + 1, E, ref van, O);  // lelépés a következő szintre
                        }
                    }
                }
            }
        }

        // A legjobb teljes megoldás
        public T[] OptimalisMegoldas()
        {
            LepesSzam = 0;
            T[] E = new T[n];  // az épülő megoldás
            T[] O = new T[n];  // az eddigi legjobb
            bool van = false;  // találtunk-e már megoldást

            if (n > 0)
            {
                Backtrack(0, E, ref van, O);
            }
            return O;
        }
    }

    // Hátizsák probléma visszalépéses kereséssel
    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;  // a megoldandó probléma

        // Kipróbált lehetőségek száma
        public int LepesSzam { get; protected set; }

        // Megoldó a problémához
        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        // M és R előállítása (igen/nem minden tárgyra)
        protected void BemenetKeszites(out int[] M, out bool[,] R)
        {
            M = new int[problema.n];
            R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }
        }

        // Belefér-e még a tárgy
        protected bool Fk(int szint, bool r, bool[] E)
        {
            int suly = 0;  // az eddig bepakolt súly
            for (int i = 0; i < szint; i++)
            {
                if (E[i])
                {
                    suly += problema.w[i];
                }
            }
            if (r)
            {
                suly += problema.w[szint];
            }
            return suly <= problema.Wmax;
        }

        // A legjobb pakolás
        public virtual bool[] OptimalisMegoldas()
        {
            BemenetKeszites(out int[] M, out bool[,] R);

            VisszalepesesOptimalizacio<bool> opt = new VisszalepesesOptimalizacio<bool>(  // az általános optimalizáló
                problema.n, M, R,
                (szint, r) => true,
                Fk,
                E => problema.OsszErtek(E));

            bool[] O = opt.OptimalisMegoldas();  // a legjobb pakolás
            LepesSzam = opt.LepesSzam;
            return O;
        }

        // A legjobb pakolás értéke
        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    // Visszalépéses keresés felső becsléses vágással
    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], float> fb;  // a maradék szintekből még elérhető érték becslése

        // Optimalizáló becslőfüggvénnyel
        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft,
                                                     Func<int, T, T[], bool> fk, Func<T[], float> josag,
                                                     Func<int, T[], float> fb)
            : base(n, M, R, ft, fk, josag)
        {
            this.fb = fb;
        }

        // Backtrack, de reménytelen ágra nem lép le
        protected override void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;  // a kipróbált lehetőség sorszáma
            while (i < M[szint])
            {
                i++;
                LepesSzam++;
                if (ft(szint, R[szint, i - 1]))
                {
                    if (fk(szint, R[szint, i - 1], E))
                    {
                        E[szint] = R[szint, i - 1];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                Array.Copy(E, O, n);
                            }
                            van = true;
                        }
                        else
                        {
                            if (josag(E) + fb(szint, E) > josag(O))  // vágás: csak ha jobb lehet
                            {
                                Backtrack(szint + 1, E, ref van, O);
                            }
                        }
                    }
                }
            }
        }
    }

    // Hátizsák szétválasztás és korlátozással
    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        // Megoldó a problémához
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        // A hátralévő tárgyak összértéke (felső becslés)
        protected float Fb(int szint, bool[] E)
        {
            float b = 0;  // a becslés
            for (int i = szint + 1; i <= problema.n; i++)
            {
                if (problema.OsszSuly(E) + problema.w[i - 1] <= problema.Wmax)
                {
                    b = b + problema.p[i - 1];
                }
            }
            return b;
        }

        // A legjobb pakolás vágással
        public override bool[] OptimalisMegoldas()
        {
            BemenetKeszites(out int[] M, out bool[,] R);

            SzetvalasztasEsKorlatozasOptimalizacio<bool> opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(  // a vágó optimalizáló
                problema.n, M, R,
                (szint, r) => true,
                Fk,
                E => problema.OsszErtek(E),
                Fb);

            bool[] O = opt.OptimalisMegoldas();  // a legjobb pakolás
            LepesSzam = opt.LepesSzam;
            return O;
        }
    }
}
