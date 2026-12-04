using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    // Végrehajtható feladat
    public interface IVegrehajthato
    {
        // Lefuttatja a feladatot
        void Vegrehajtas();
    }

    // Feltételhez kötött feladat
    public interface IFuggo
    {
        // Igaz, ha a feladat futtatható
        bool FuggosegTeljesul { get; }
    }

    // Tele tárolóba felvételkor dobjuk
    public class TaroloMegteltKivetel : Exception
    {
        // Kivétel üzenet nélkül
        public TaroloMegteltKivetel()
        {
        }

        // Kivétel üzenettel
        public TaroloMegteltKivetel(string? message) : base(message)
        {
        }
    }

    // Fix méretű tömbben tárolt feladatok
    public class FeladatTarolo<T> : IEnumerable<T> where T : IVegrehajthato
    {
        protected T[] tarolo;  // a feladatok tömbje
        protected int n;  // elemek száma = első szabad hely

        // Üres tároló db férőhellyel
        public FeladatTarolo(int db)
        {
            tarolo = new T[db];
            n = 0;
        }

        // Feladat a tároló végére
        public void Felvesz(T p)
        {
            if (n >= tarolo.Length)  // tele van
            {
                throw new TaroloMegteltKivetel();
            }
            tarolo[n] = p;
            n++;
        }

        // Minden feladat lefuttatása sorban
        public virtual void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)  // csak a valódi n elem
            {
                tarolo[i].Vegrehajtas();
            }
        }

        // Bejáró a foreach-hez
        public virtual IEnumerator<T> GetEnumerator()
        {
            return new FeladatTaroloBejaro<T>(tarolo, n);
        }

        // Nem generikus változat, továbbhív
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // Csak a teljesülő feladatokat futtató tároló
    public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {
        // Üres tároló meret férőhellyel
        public FuggoFeladatTarolo(int meret) : base(meret)
        {
        }

        // Csak a teljesülő függőségűeket futtatja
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

    // A FeladatTarolo bejárója
    public class FeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;  // a tároló tömbje
        private int n;  // elemek száma
        private int aktualisIndex;  // az aktuális elem indexe

        // Bejáró az első elem elé állítva
        public FeladatTaroloBejaro(T[] tarolo, int n)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.aktualisIndex = -1;  // az első MoveNext lépteti 0-ra
        }

        // Az aktuális elem
        public T Current => tarolo[aktualisIndex];

        // Nem generikus Current
        object IEnumerator.Current => Current;

        // Lépés a következőre; igaz, ha van
        public virtual bool MoveNext()
        {
            if (aktualisIndex < n - 1)  // van még elem?
            {
                aktualisIndex++;
                return true;
            }
            return false;
        }

        // Vissza az első elem elé
        public virtual void Reset()
        {
            aktualisIndex = -1;
        }

        // Nincs mit felszabadítani
        public virtual void Dispose()
        {
        }
    }
}
