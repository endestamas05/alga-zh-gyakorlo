using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    // 1. Feladat: IVégrehajtható interfész
    public interface IVegrehajthato
    {
        void Vegrehajtas();
    }

    // 3. Feladat: IFüggő interfész
    public interface IFuggo
    {
        bool FuggosegTeljesul { get; }
    }

    // Kivétel osztály a 2.c feladathoz
    public class TaroloMegteltKivetel : Exception
    {
        public TaroloMegteltKivetel()
        {
        }

        public TaroloMegteltKivetel(string? message) : base(message)
        {
        }
    }

    // 2. Feladat: FeladatTarolo<T> osztály
    public class FeladatTarolo<T> : IEnumerable<T> where T : IVegrehajthato
    {
        protected T[] tarolo;
        protected int n;

        public FeladatTarolo(int db)
        {
            tarolo = new T[db];
            n = 0;
        }

        public void Felvesz(T p)
        {
            if (n >= tarolo.Length)
            {
                throw new TaroloMegteltKivetel();
            }
            tarolo[n] = p;
            n++;
        }

        public virtual void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)
            {
                tarolo[i].Vegrehajtas();
            }
        }

        // 5. Feladat: Bejáró létrehozása
        public virtual IEnumerator<T> GetEnumerator()
        {
            return new FeladatTaroloBejaro<T>(tarolo, n);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // 4. Feladat: FuggoFeladatTarolo<T>
    public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {
        public FuggoFeladatTarolo(int meret) : base(meret)
        {
        }

        public override void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)
            {
                if (tarolo[i].FuggosegTeljesul)
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }
    }

    // 5. Feladat: Bejáró osztály
    public class FeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;
        private int n;
        private int aktualisIndex;

        public FeladatTaroloBejaro(T[] tarolo, int n)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.aktualisIndex = -1;
        }

        public T Current => tarolo[aktualisIndex];

        object IEnumerator.Current => Current;

        public virtual bool MoveNext()
        {
            if (aktualisIndex < n - 1)
            {
                aktualisIndex++;
                return true;
            }
            return false;
        }

        public virtual void Reset()
        {
            aktualisIndex = -1;
        }

        public virtual void Dispose()
        {
        }
    }
}