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

        // ================= ZH GYAKORLÓ 1.1 =================

        // Elemek száma
        public int Elemszam => n;

        // Igaz, ha üres
        public bool Ures => n == 0;

        // Minden elem törlése
        public void Kiurit()
        {
            for (int i = 0; i < n; i++)
            {
                tarolo[i] = default!;  // a referencia elengedése
            }
            n = 0;
        }

        // Az index. elem törlése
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

        // Mindent ismetles-szer lefuttat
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

    // ================= ZH GYAKORLÓ 1.2 =================

    // Feladat, ami számolja a futásait
    public class SzamlaloFeladat : IVegrehajthato
    {
        // Hányszor futott le
        public int Vegrehajtva { get; private set; }

        // Futtatás: számláló növelése
        public void Vegrehajtas()
        {
            Vegrehajtva++;
        }
    }

    // Számláló feladatok tárolója
    public class SzamlaloFeladatTarolo : FeladatTarolo<SzamlaloFeladat>
    {
        // Üres tároló meret férőhellyel
        public SzamlaloFeladatTarolo(int meret) : base(meret)
        {
        }

        // Az összes futás összege
        public int OsszesVegrehajtas()
        {
            int osszeg = 0;  // eddigi összeg
            for (int i = 0; i < n; i++)
            {
                osszeg += tarolo[i].Vegrehajtva;
            }
            return osszeg;
        }
    }

    // ================= ZH GYAKORLÓ 1.3 =================

    // Elfogyott a futtatási keret
    public class TulSokFuttatasKivetel : Exception
    {
    }

    // Legfeljebb maxFuttatas-szor futtatható tároló
    public class KorlatosFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        private int maxFuttatas;  // megengedett futtatások
        private int futtatasok;  // eddigi futtatások

        // Tároló futtatási kerettel
        public KorlatosFeladatTarolo(int meret, int maxFuttatas) : base(meret)
        {
            this.maxFuttatas = maxFuttatas;
            futtatasok = 0;
        }

        // Még hány futtatás lehet
        public int HatralevoFuttatas => maxFuttatas - futtatasok;

        // Csak a teljesülő függőségűeket futtatja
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

    // Hátulról előre haladó bejáró
    public class ForditottFeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;  // a tároló tömbje
        private int n;  // elemek száma
        private int aktualisIndex;  // az aktuális elem indexe

        // Bejáró az utolsó elem mögé állítva
        public ForditottFeladatTaroloBejaro(T[] tarolo, int n)
        {
            this.tarolo = tarolo;
            this.n = n;
            aktualisIndex = n;  // a végéről indulunk
        }

        // Az aktuális elem
        public T Current => tarolo[aktualisIndex];

        // Nem generikus Current
        object IEnumerator.Current => Current!;

        // Lépés a következőre; igaz, ha van
        public bool MoveNext()
        {
            if (aktualisIndex > 0)  // visszafelé lépünk
            {
                aktualisIndex--;
                return true;
            }
            return false;
        }

        // Kezdőállapotba állítás
        public void Reset()
        {
            aktualisIndex = n;
        }

        // Nincs mit felszabadítani
        public void Dispose()
        {
        }
    }

    // Fordított sorrendben bejárt tároló
    public class ForditottFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        // Üres tároló meret férőhellyel
        public ForditottFeladatTarolo(int meret) : base(meret)
        {
        }

        // Fordított bejárót ad
        public override IEnumerator<T> GetEnumerator()
        {
            return new ForditottFeladatTaroloBejaro<T>(tarolo, n);
        }

        // Csak a teljesülő függőségűeket futtatja
        public override void MindentVegrehajt()
        {
            foreach (T elem in this)  // a fordított bejárót használja
            {
                elem.Vegrehajtas();
            }
        }
    }

    // ================= ZH GYAKORLÓ 1.5 =================

    // Feladat, ami egy másik után futhat
    public class ElofeltetelesFeladat : IVegrehajthato, IFuggo
    {
        private ElofeltetelesFeladat? elofeltetel;  // ennek kell előbb lefutnia (null = nincs)

        // Lefutott-e már
        public bool Kesz { get; private set; }

        // Feladat a megadott előfeltétellel
        public ElofeltetelesFeladat(ElofeltetelesFeladat? elofeltetel)
        {
            this.elofeltetel = elofeltetel;
            Kesz = false;
        }

        public bool FuggosegTeljesul => elofeltetel == null || elofeltetel.Kesz;  // nincs előfeltétel vagy már kész

        // Futtatás: számláló növelése
        public void Vegrehajtas()
        {
            Kesz = true;
        }
    }

    // Körökben futtat, amíg van futtatható
    public class TobbkorosFeladatTarolo<T> : FuggoFeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {
        private bool[]? lefutott;  // melyik feladat futott már le

        // Üres tároló meret férőhellyel
        public TobbkorosFeladatTarolo(int meret) : base(meret)
        {
        }

        // Körönként futtat; a lefutottak számát adja
        public int TobbkorosVegrehajtas()
        {
            lefutott = new bool[n];
            int db = 0;  // számláló
            bool voltValtozas;  // futott-e valami ebben a körben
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

        // A le nem futott feladatok
        public T[] Elakadtak()
        {
            int db = 0;  // számláló
            for (int i = 0; i < n; i++)
            {
                if (!Lefutott(i))
                {
                    db++;
                }
            }
            T[] eredmeny = new T[db];  // az eredménytömb
            int j = 0;  // következő szabad index az eredményben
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

        // Lefutott-e az i. feladat
        private bool Lefutott(int i)
        {
            return lefutott != null && i < lefutott.Length && lefutott[i];
        }
    }
}
