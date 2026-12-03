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

        // ================= ZH GYAKORLÓ 1.1 =================

        // MIÉRT n: a tömb mérete a kapacitás, a ténylegesen tárolt elemek számát az n mutatja.
        public int Elemszam => n;

        public bool Ures => n == 0;

        public void Kiurit()
        {
            // MIÉRT nullázzuk a cellákat: a régi objektumokra ne maradjon hivatkozás
            //   (így a szemétgyűjtő felszabadíthatja őket). A működéshez elég lenne az n = 0.
            for (int i = 0; i < n; i++)
            {
                tarolo[i] = default!;
            }
            n = 0;
        }

        public void Torol(int index)
        {
            // MIÉRT index >= n és nem tarolo.Length: csak a 0..n-1 cellákban van valódi elem.
            if (index < 0 || index >= n)
            {
                throw new HibasIndexKivetel();
            }
            // MIÉRT balról jobbra másolunk: minden elem eggyel előrébb lép, így a sorrend megmarad.
            for (int i = index; i < n - 1; i++)
            {
                tarolo[i] = tarolo[i + 1];
            }
            n--;
            tarolo[n] = default!;   // az utolsó, már duplikált cella kiürítése
        }

        // ================= ZH GYAKORLÓ 1.2 =================

        public void MindentVegrehajt(int ismetles)
        {
            if (ismetles < 1)
            {
                throw new ArgumentException("Az ismétlésszám legalább 1 kell legyen.");
            }
            // MIÉRT nem a MindentVegrehajt()-ot hívjuk ciklusban: az virtual, egy leszármazott
            //   (pl. KorlatosFeladatTarolo) másképp működtethetné; itt pontosan ismetles-szer
            //   kell minden elemet végrehajtani.
            for (int k = 0; k < ismetles; k++)
            {
                for (int i = 0; i < n; i++)
                {
                    tarolo[i].Vegrehajtas();
                }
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

    // ================= ZH GYAKORLÓ 1.2 =================

    public class SzamlaloFeladat : IVegrehajthato
    {
        // MIÉRT private set: kívülről csak olvasni lehessen, növelni csak a Vegrehajtas tudja.
        public int Vegrehajtva { get; private set; }

        public void Vegrehajtas()
        {
            Vegrehajtva++;
        }
    }

    // MIÉRT FeladatTarolo<SzamlaloFeladat>: rögzített típusparaméter, így a leszármazott
    //   tudja, hogy minden elemnek van Vegrehajtva tulajdonsága.
    public class SzamlaloFeladatTarolo : FeladatTarolo<SzamlaloFeladat>
    {
        public SzamlaloFeladatTarolo(int meret) : base(meret)
        {
        }

        public int OsszesVegrehajtas()
        {
            int osszeg = 0;
            // MIÉRT férünk hozzá a tarolo / n mezőkhöz: az ősben protected-ek.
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
        private int futtatasok;   // eddigi sikeres MindentVegrehajt hívások száma

        public KorlatosFeladatTarolo(int meret, int maxFuttatas) : base(meret)
        {
            this.maxFuttatas = maxFuttatas;
            futtatasok = 0;
        }

        public int HatralevoFuttatas => maxFuttatas - futtatasok;

        // MIÉRT override: az ősben a MindentVegrehajt virtual (ez a "minimális módosítás" helye).
        public override void MindentVegrehajt()
        {
            // MIÉRT előbb ellenőrzünk: túllépésnél EGYIK elem se fusson le.
            if (futtatasok >= maxFuttatas)
            {
                throw new TulSokFuttatasKivetel();
            }
            futtatasok++;
            base.MindentVegrehajt();   // a feladat kéri: az ős működése fusson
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
            // MIÉRT n a kezdőérték (és nem n-1): az első MoveNext csökkenti, így elsőre n-1-re,
            //   azaz az utolsó elemre áll. Ez a -1-ről induló normál bejáró tükörképe.
            aktualisIndex = n;
        }

        public T Current => tarolo[aktualisIndex];

        object IEnumerator.Current => Current!;

        public bool MoveNext()
        {
            if (aktualisIndex > 0)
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

        // MIÉRT elég a generikus GetEnumerator felülírása: az ős nem generikus
        //   IEnumerable.GetEnumerator()-a ezt hívja, így a foreach mindkét úton a fordítottat kapja.
        public override IEnumerator<T> GetEnumerator()
        {
            return new ForditottFeladatTaroloBejaro<T>(tarolo, n);
        }

        public override void MindentVegrehajt()
        {
            // MIÉRT foreach: a feladat kéri, hogy a saját (fordított) bejáróját használja.
            foreach (T elem in this)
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

        // MIÉRT így: nincs előfeltétel -> mindig futhat; van -> csak ha az már lefutott.
        public bool FuggosegTeljesul => elofeltetel == null || elofeltetel.Kesz;

        public void Vegrehajtas()
        {
            Kesz = true;
        }
    }

    public class TobbkorosFeladatTarolo<T> : FuggoFeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {
        // MIÉRT mező: az Elakadtak-nak a TobbkorosVegrehajtas után is tudnia kell, ki futott le.
        private bool[]? lefutott;

        public TobbkorosFeladatTarolo(int meret) : base(meret)
        {
        }

        public int TobbkorosVegrehajtas()
        {
            lefutott = new bool[n];
            int db = 0;
            bool voltValtozas;
            // MIÉRT do-while: legalább egy kört mindig le kell futtatni, és addig ismétlünk,
            //   amíg egy körben történt végrehajtás (az új "Kesz" állapot újabb függőséget teljesíthet).
            do
            {
                voltValtozas = false;
                for (int i = 0; i < n; i++)
                {
                    // MIÉRT !lefutott[i]: minden elem legfeljebb egyszer futhat.
                    if (!lefutott[i] && tarolo[i].FuggosegTeljesul)
                    {
                        tarolo[i].Vegrehajtas();
                        lefutott[i] = true;
                        db++;
                        voltValtozas = true;
                    }
                }
            } while (voltValtozas);
            return db;
        }

        public T[] Elakadtak()
        {
            // MIÉRT két menet: először megszámoljuk, hogy pontos méretű tömböt foglalhassunk.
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

        // MIÉRT segédfüggvény: ha még nem volt végrehajtás (lefutott == null), vagy azóta új elem
        //   került be (i >= lefutott.Length), akkor az az elem biztosan nem futott le.
        private bool Lefutott(int i)
        {
            return lefutott != null && i < lefutott.Length && lefutott[i];
        }
    }
}
