using System;

namespace OE.ALGA.Optimalizalas
{
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;
        protected int[] M;
        protected T[,] R;
        protected Func<int, T, bool> ft;
        protected Func<int, T, T[], bool> fk;
        protected Func<T[], float> josag;

        public int LepesSzam { get; protected set; }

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

        protected virtual void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;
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

        public T[] OptimalisMegoldas()
        {
            LepesSzam = 0;
            T[] E = new T[n];
            T[] O = new T[n];
            bool van = false;

            if (n > 0)
            {
                Backtrack(0, E, ref van, O);
            }
            return O;
        }
    }

    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;

        public int LepesSzam { get; protected set; }

        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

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

        protected bool Fk(int szint, bool r, bool[] E)
        {
            int suly = 0;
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

        public virtual bool[] OptimalisMegoldas()
        {
            BemenetKeszites(out int[] M, out bool[,] R);

            VisszalepesesOptimalizacio<bool> opt = new VisszalepesesOptimalizacio<bool>(
                problema.n, M, R,
                (szint, r) => true,
                Fk,
                E => problema.OsszErtek(E));

            bool[] O = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;
            return O;
        }

        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], float> fb;

        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft,
                                                     Func<int, T, T[], bool> fk, Func<T[], float> josag,
                                                     Func<int, T[], float> fb)
            : base(n, M, R, ft, fk, josag)
        {
            this.fb = fb;
        }

        protected override void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;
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

    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        protected float Fb(int szint, bool[] E)
        {
            float b = 0;
            for (int i = szint + 1; i <= problema.n; i++)
            {
                if (problema.OsszSuly(E) + problema.w[i - 1] <= problema.Wmax)
                {
                    b = b + problema.p[i - 1];
                }
            }
            return b;
        }

        public override bool[] OptimalisMegoldas()
        {
            BemenetKeszites(out int[] M, out bool[,] R);

            SzetvalasztasEsKorlatozasOptimalizacio<bool> opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(
                problema.n, M, R,
                (szint, r) => true,
                Fk,
                E => problema.OsszErtek(E),
                Fb);

            bool[] O = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;
            return O;
        }
    }
}
