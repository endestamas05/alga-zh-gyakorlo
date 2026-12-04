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

        // ================= ZH GYAKORLÓ 1.1 =================

        public int Elemszam => n;

        public bool Ures => n == 0;

        public void Kiurit()
        {
            for (int i = 0; i < n; i++)
            {
                tarolo[i] = default!;  // a referencia elengedése
            }
            n = 0;
        }

        public void Torol(int index)
        {
            if (index < 0 || index >= n)
            {
                throw new HibasIndexKivetel();
            }
            for (int i = index; i < n - 1; i++)  // a többit balra toljuk
            {
                tarolo[i] = tarolo[i + 1];
            }
            n--;
            tarolo[n] = default!;
        }

        // ================= ZH GYAKORLÓ 1.2 =================

        public void MindentVegrehajt(int ismetles)
        {
            if (ismetles < 1)
            {
                throw new ArgumentException("Az ismétlésszám legalább 1 kell legyen.");
            }
            for (int k = 0; k < ismetles; k++)  // ismétlésenként minden feladat
            {
                for (int i = 0; i < n; i++)
                {
                    tarolo[i].Vegrehajtas();
                }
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

    // ================= ZH GYAKORLÓ 1.2 =================

    public class SzamlaloFeladat : IVegrehajthato
    {
        public int Vegrehajtva { get; private set; }

        public void Vegrehajtas()
        {
            Vegrehajtva++;
        }
    }

    public class SzamlaloFeladatTarolo : FeladatTarolo<SzamlaloFeladat>
    {
        public SzamlaloFeladatTarolo(int meret) : base(meret)
        {
        }

        public int OsszesVegrehajtas()
        {
            int osszeg = 0;
            for (int i = 0; i < n; i++)
            {
                osszeg += tarolo[i].Vegrehajtva;
            }
            return osszeg;
        }
    }

    // ================= ZH GYAKORLÓ 1.3 =================

    public class TulSokFuttatasKivetel : Exception
    {
    }

    public class KorlatosFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        private int maxFuttatas;
        private int futtatasok;

        public KorlatosFeladatTarolo(int meret, int maxFuttatas) : base(meret)
        {
            this.maxFuttatas = maxFuttatas;
            futtatasok = 0;
        }

        public int HatralevoFuttatas => maxFuttatas - futtatasok;

        public override void MindentVegrehajt()
        {
            if (futtatasok >= maxFuttatas)  // elfogyott a keret
            {
                throw new TulSokFuttatasKivetel();
            }
            futtatasok++;
            base.MindentVegrehajt();
        }
    }

    // ================= ZH GYAKORLÓ 1.4 =================

    public class ForditottFeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;
        private int n;
        private int aktualisIndex;

        public ForditottFeladatTaroloBejaro(T[] tarolo, int n)
        {
            this.tarolo = tarolo;
            this.n = n;
            aktualisIndex = n;  // a végéről indulunk
        }

        public T Current => tarolo[aktualisIndex];

        object IEnumerator.Current => Current!;

        public bool MoveNext()
        {
            if (aktualisIndex > 0)  // visszafelé lépünk
            {
                aktualisIndex--;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            aktualisIndex = n;
        }

        public void Dispose()
        {
        }
    }

    public class ForditottFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        public ForditottFeladatTarolo(int meret) : base(meret)
        {
        }

        public override IEnumerator<T> GetEnumerator()
        {
            return new ForditottFeladatTaroloBejaro<T>(tarolo, n);
        }

        public override void MindentVegrehajt()
        {
            foreach (T elem in this)  // a fordított bejárót használja
            {
                elem.Vegrehajtas();
            }
        }
    }

    // ================= ZH GYAKORLÓ 1.5 =================

    public class ElofeltetelesFeladat : IVegrehajthato, IFuggo
    {
        private ElofeltetelesFeladat? elofeltetel;

        public bool Kesz { get; private set; }

        public ElofeltetelesFeladat(ElofeltetelesFeladat? elofeltetel)
        {
            this.elofeltetel = elofeltetel;
            Kesz = false;
        }

        public bool FuggosegTeljesul => elofeltetel == null || elofeltetel.Kesz;  // nincs előfeltétel vagy már kész

        public void Vegrehajtas()
        {
            Kesz = true;
        }
    }

    public class TobbkorosFeladatTarolo<T> : FuggoFeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {
        private bool[]? lefutott;

        public TobbkorosFeladatTarolo(int meret) : base(meret)
        {
        }

        public int TobbkorosVegrehajtas()
        {
            lefutott = new bool[n];
            int db = 0;
            bool voltValtozas;
            do
            {
                voltValtozas = false;
                for (int i = 0; i < n; i++)
                {
                    if (!lefutott[i] && tarolo[i].FuggosegTeljesul)
                    {
                        tarolo[i].Vegrehajtas();
                        lefutott[i] = true;
                        db++;
                        voltValtozas = true;
                    }
                }
            } while (voltValtozas);  // amíg egy körben még futott valami
            return db;
        }

        public T[] Elakadtak()
        {
            int db = 0;
            for (int i = 0; i < n; i++)
            {
                if (!Lefutott(i))
                {
                    db++;
                }
            }
            T[] eredmeny = new T[db];
            int j = 0;
            for (int i = 0; i < n; i++)
            {
                if (!Lefutott(i))
                {
                    eredmeny[j] = tarolo[i];
                    j++;
                }
            }
            return eredmeny;
        }

        private bool Lefutott(int i)
        {
            return lefutott != null && i < lefutott.Length && lefutott[i];
        }
    }
}
