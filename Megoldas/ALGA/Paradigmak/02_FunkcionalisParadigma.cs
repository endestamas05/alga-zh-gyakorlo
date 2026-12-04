using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    // Feltétel szerint futtató és bejáró tároló
    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        // A foreach szűrőfeltétele (null = mind)
        public Func<T, bool>? BejaroFeltetel { get; set; }

        // Üres tároló meret férőhellyel
        public FeltetelesFeladatTarolo(int meret) : base(meret)
        {
        }

        // Csak a feltételnek megfelelőket futtatja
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

        // Hány elem felel meg
        public int Megszamol(Func<T, bool> feltetel)
        {
            int db = 0;  // számláló
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    db++;
                }
            }
            return db;
        }

        // Minden elem megfelel-e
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

        // Van-e megfelelő elem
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

        // Az első megfelelő elem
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

        // A megfelelő elemek tömbje
        public T[] Szur(Func<T, bool> feltetel)
        {
            T[] eredmeny = new T[Megszamol(feltetel)];  // előre tudjuk a méretet
            int j = 0;  // következő szabad index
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

        // Feltételes futtatás; a futtatottak száma
        public int FeltetelesVegrehajtasSzamolva(Func<T, bool> feltetel)
        {
            int db = 0;  // számláló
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

        // Feltételes futtatás, utána a művelet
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

        // Elemek összegzése egy értékké
        public TR Osszegez<TR>(TR kezdo, Func<TR, T, TR> lepes)
        {
            TR akkumulator = kezdo;  // az eddigi eredmény
            for (int i = 0; i < n; i++)
            {
                akkumulator = lepes(akkumulator, tarolo[i]);  // az eddigi eredmény + a következő elem
            }
            return akkumulator;
        }

        // ================= ZH GYAKORLÓ 2.4 =================

        // Új feltétel hozzáadása ÉS-sel
        public void BejaroFeltetelHozzaad(Func<T, bool> uj)
        {
            Func<T, bool>? regi = BejaroFeltetel;  // az eddigi feltétel
            if (regi == null)
            {
                BejaroFeltetel = uj;
            }
            else
            {
                BejaroFeltetel = x => regi(x) && uj(x);  // a régi ÉS az új feltétel
            }
        }

        // Szűrő törlése
        public void BejaroFeltetelTorles()
        {
            BejaroFeltetel = null;
        }

        // A szűrő megfordítása
        public void BejaroFeltetelTagadas()
        {
            Func<T, bool>? regi = BejaroFeltetel;  // az eddigi feltétel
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

        // Az elemek f szerinti képei (foreach-csel)
        public Lekepezes<T, TR> Lekepez<TR>(Func<T, TR> f)
        {
            Func<T, bool> szuro = BejaroFeltetel ?? (x => true);  // a beállított szűrő is számít
            return new Lekepezes<T, TR>(tarolo, n, szuro, f);
        }

        // Szűrő bejárót ad
        public override IEnumerator<T> GetEnumerator()
        {
            Func<T, bool> kivalasztottFeltetel = BejaroFeltetel ?? (x => true);  // null -> minden elem jó

            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, kivalasztottFeltetel);
        }
    }

    // Csak a megfelelő elemeket adó bejáró
    public class FeltetelesFeladatTaroloBejaro<T> : FeladatTaroloBejaro<T> where T : IVegrehajthato
    {
        private Func<T, bool> feltetel;  // a szűrőfeltétel

        // Bejáró a megadott feltétellel
        public FeltetelesFeladatTaroloBejaro(T[] tarolo, int n, Func<T, bool> feltetel)
            : base(tarolo, n)
        {
            this.feltetel = feltetel;
        }

        // Lépés a következő megfelelő elemre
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

    // Szűr, majd leképez bejárás közben
    public class LekepezoBejaro<T, TR> : IEnumerator<TR>
    {
        private T[] tarolo;  // a tároló tömbje
        private int n;  // elemek száma
        private Func<T, bool> szuro;  // melyik elem kell
        private Func<T, TR> lekepezes;  // mivé alakítjuk
        private int aktualisIndex;  // az aktuális elem indexe
        private TR aktualis;  // az aktuális kép

        // Bejáró az első elem elé állítva
        public LekepezoBejaro(T[] tarolo, int n, Func<T, bool> szuro, Func<T, TR> lekepezes)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.szuro = szuro;
            this.lekepezes = lekepezes;
            aktualisIndex = -1;
            aktualis = default!;
        }

        // Az aktuális kép
        public TR Current => aktualis;

        // Nem generikus Current
        object IEnumerator.Current => Current!;

        // Lépés a következő megfelelő elemre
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

        // Kezdőállapotba állítás
        public void Reset()
        {
            aktualisIndex = -1;
            aktualis = default!;
        }

        // Nincs mit felszabadítani
        public void Dispose()
        {
        }
    }

    // Foreach-csel bejárható leképezés
    public class Lekepezes<T, TR> : IEnumerable<TR>
    {
        private T[] tarolo;  // a tároló tömbje
        private int n;  // elemek száma
        private Func<T, bool> szuro;  // melyik elem kell
        private Func<T, TR> lekepezes;  // mivé alakítjuk

        // Eltárolja az adatokat a bejáróhoz
        public Lekepezes(T[] tarolo, int n, Func<T, bool> szuro, Func<T, TR> lekepezes)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.szuro = szuro;
            this.lekepezes = lekepezes;
        }

        // Leképező bejárót ad
        public IEnumerator<TR> GetEnumerator()
        {
            return new LekepezoBejaro<T, TR>(tarolo, n, szuro, lekepezes);
        }

        // Nem generikus változat, továbbhív
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
