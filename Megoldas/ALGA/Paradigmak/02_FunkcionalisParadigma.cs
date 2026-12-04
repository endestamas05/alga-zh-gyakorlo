using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        public Func<T, bool>? BejaroFeltetel { get; set; }

        public FeltetelesFeladatTarolo(int meret) : base(meret)
        {
        }

        public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }

        // ================= ZH GYAKORLÓ 2.1 =================

        public int Megszamol(Func<T, bool> feltetel)
        {
            int db = 0;
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    db++;
                }
            }
            return db;
        }

        public bool Mindegyik(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (!feltetel(tarolo[i]))
                {
                    return false;
                }
            }
            return true;
        }

        public bool Van(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    return true;
                }
            }
            return false;
        }

        // ================= ZH GYAKORLÓ 2.2 =================

        public T Keres(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    return tarolo[i];
                }
            }
            throw new NincsElemKivetel();
        }

        public T[] Szur(Func<T, bool> feltetel)
        {
            T[] eredmeny = new T[Megszamol(feltetel)];  // előre tudjuk a méretet
            int j = 0;
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    eredmeny[j] = tarolo[i];
                    j++;
                }
            }
            return eredmeny;
        }

        public int FeltetelesVegrehajtasSzamolva(Func<T, bool> feltetel)
        {
            int db = 0;
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    tarolo[i].Vegrehajtas();
                    db++;
                }
            }
            return db;
        }

        // ================= ZH GYAKORLÓ 2.3 =================

        public void Vegrehajt(Func<T, bool> feltetel, Action<T> utana)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    tarolo[i].Vegrehajtas();
                    utana(tarolo[i]);
                }
            }
        }

        public TR Osszegez<TR>(TR kezdo, Func<TR, T, TR> lepes)
        {
            TR akkumulator = kezdo;
            for (int i = 0; i < n; i++)
            {
                akkumulator = lepes(akkumulator, tarolo[i]);  // az eddigi eredmény + a következő elem
            }
            return akkumulator;
        }

        // ================= ZH GYAKORLÓ 2.4 =================

        public void BejaroFeltetelHozzaad(Func<T, bool> uj)
        {
            Func<T, bool>? regi = BejaroFeltetel;
            if (regi == null)
            {
                BejaroFeltetel = uj;
            }
            else
            {
                BejaroFeltetel = x => regi(x) && uj(x);  // a régi ÉS az új feltétel
            }
        }

        public void BejaroFeltetelTorles()
        {
            BejaroFeltetel = null;
        }

        public void BejaroFeltetelTagadas()
        {
            Func<T, bool>? regi = BejaroFeltetel;
            if (regi == null)
            {
                BejaroFeltetel = x => false;
            }
            else
            {
                BejaroFeltetel = x => !regi(x);  // a régi tagadása
            }
        }

        // ================= ZH GYAKORLÓ 2.5 =================

        public Lekepezes<T, TR> Lekepez<TR>(Func<T, TR> f)
        {
            Func<T, bool> szuro = BejaroFeltetel ?? (x => true);  // a beállított szűrő is számít
            return new Lekepezes<T, TR>(tarolo, n, szuro, f);
        }

        public override IEnumerator<T> GetEnumerator()
        {
            Func<T, bool> kivalasztottFeltetel = BejaroFeltetel ?? (x => true);  // null -> minden elem jó

            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, kivalasztottFeltetel);
        }
    }

    public class FeltetelesFeladatTaroloBejaro<T> : FeladatTaroloBejaro<T> where T : IVegrehajthato
    {
        private Func<T, bool> feltetel;

        public FeltetelesFeladatTaroloBejaro(T[] tarolo, int n, Func<T, bool> feltetel)
            : base(tarolo, n)
        {
            this.feltetel = feltetel;
        }

        public override bool MoveNext()
        {
            while (base.MoveNext())  // addig lép, amíg megfelelőt nem talál
            {
                if (feltetel(Current))
                {
                    return true;
                }
            }
            return false;
        }
    }

    // ================= ZH GYAKORLÓ 2.5 =================

    public class LekepezoBejaro<T, TR> : IEnumerator<TR>
    {
        private T[] tarolo;
        private int n;
        private Func<T, bool> szuro;
        private Func<T, TR> lekepezes;
        private int aktualisIndex;
        private TR aktualis;

        public LekepezoBejaro(T[] tarolo, int n, Func<T, bool> szuro, Func<T, TR> lekepezes)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.szuro = szuro;
            this.lekepezes = lekepezes;
            aktualisIndex = -1;
            aktualis = default!;
        }

        public TR Current => aktualis;

        object IEnumerator.Current => Current!;

        public bool MoveNext()
        {
            while (aktualisIndex < n - 1)
            {
                aktualisIndex++;
                if (szuro(tarolo[aktualisIndex]))
                {
                    aktualis = lekepezes(tarolo[aktualisIndex]);  // a szűrőn átjutott elem képe
                    return true;
                }
            }
            return false;
        }

        public void Reset()
        {
            aktualisIndex = -1;
            aktualis = default!;
        }

        public void Dispose()
        {
        }
    }

    public class Lekepezes<T, TR> : IEnumerable<TR>
    {
        private T[] tarolo;
        private int n;
        private Func<T, bool> szuro;
        private Func<T, TR> lekepezes;

        public Lekepezes(T[] tarolo, int n, Func<T, bool> szuro, Func<T, TR> lekepezes)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.szuro = szuro;
            this.lekepezes = lekepezes;
        }

        public IEnumerator<TR> GetEnumerator()
        {
            return new LekepezoBejaro<T, TR>(tarolo, n, szuro, lekepezes);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
