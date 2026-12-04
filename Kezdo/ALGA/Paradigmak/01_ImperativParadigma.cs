using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    public interface IVegrehajthato
    {
        void Vegrehajtas();
    }

    public interface IFuggo
    {
        bool FuggosegTeljesul { get; }
    }

    public class TaroloMegteltKivetel : Exception
    {
        public TaroloMegteltKivetel()
        {
        }

        public TaroloMegteltKivetel(string? message) : base(message)
        {
        }
    }

    public class FeladatTarolo<T> : IEnumerable<T> where T : IVegrehajthato
    {
        protected T[] tarolo;
        protected int n;  // elemek száma = első szabad hely

        public FeladatTarolo(int db)
        {
            tarolo = new T[db];
            n = 0;
        }

        public void Felvesz(T p)
        {
            if (n >= tarolo.Length)  // tele van
            {
                throw new TaroloMegteltKivetel();
            }
            tarolo[n] = p;
            n++;
        }

        public virtual void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)  // csak a valódi n elem
            {
                tarolo[i].Vegrehajtas();
            }
        }

        public virtual IEnumerator<T> GetEnumerator()
        {
            return new FeladatTaroloBejaro<T>(tarolo, n);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {
        public FuggoFeladatTarolo(int meret) : base(meret)
        {
        }

        public override void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)
            {
                if (tarolo[i].FuggosegTeljesul)  // csak a teljesülők
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }
    }

    public class FeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;
        private int n;
        private int aktualisIndex;

        public FeladatTaroloBejaro(T[] tarolo, int n)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.aktualisIndex = -1;  // az első MoveNext lépteti 0-ra
        }

        public T Current => tarolo[aktualisIndex];

        object IEnumerator.Current => Current;

        public virtual bool MoveNext()
        {
            if (aktualisIndex < n - 1)  // van még elem?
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
