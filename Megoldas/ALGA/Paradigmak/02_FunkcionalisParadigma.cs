using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    // 2. heti labor feladat - Tesztek: 02_FunkcionálisParadigmaTesztek.cs

    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        // (a) Publikus, írható/olvasható BejaroFeltetel tulajdonság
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
            // MIÉRT az első rossz elemnél kilépünk: onnantól biztos a hamis (eldöntés tétele).
            //   Üres tárolón a ciklus le se fut, ezért igaz az eredmény.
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
            // MIÉRT kivétel és nem default: egy T típusnál nincs olyan érték, ami biztosan
            //   "nincs találat"-ot jelentene (a null / 0 is lehet érvényes elem).
            throw new NincsElemKivetel();
        }

        public T[] Szur(Func<T, bool> feltetel)
        {
            // MIÉRT előbb megszámoljuk: a feladat pontosan akkora tömböt kér, ahány találat van.
            T[] eredmeny = new T[Megszamol(feltetel)];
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
                    utana(tarolo[i]);   // MIÉRT itt: a feladat szerint közvetlenül az adott elem után
                }
            }
        }

        // MIÉRT generikus TR: az eredmény típusa független az elemek típusától
        //   (pl. T = feladat, TR = int összeg). Ez a funkcionális "fold / aggregate".
        public TR Osszegez<TR>(TR kezdo, Func<TR, T, TR> lepes)
        {
            TR akkumulator = kezdo;
            for (int i = 0; i < n; i++)
            {
                akkumulator = lepes(akkumulator, tarolo[i]);
            }
            return akkumulator;
        }

        // ================= ZH GYAKORLÓ 2.4 =================

        public void BejaroFeltetelHozzaad(Func<T, bool> uj)
        {
            // MIÉRT lokális másolat: ha a lambdában a BejaroFeltetel tulajdonságot olvasnánk,
            //   az futáskor már az ÚJ (önmagát hívó) függvény lenne -> végtelen rekurzió.
            //   A regi változó a hozzáadás pillanatának függvényét zárja be.
            Func<T, bool>? regi = BejaroFeltetel;
            if (regi == null)
            {
                BejaroFeltetel = uj;
            }
            else
            {
                BejaroFeltetel = x => regi(x) && uj(x);
            }
        }

        public void BejaroFeltetelTorles()
        {
            // MIÉRT null: a GetEnumerator null esetén x => true feltétellel dolgozik.
            BejaroFeltetel = null;
        }

        public void BejaroFeltetelTagadas()
        {
            Func<T, bool>? regi = BejaroFeltetel;   // ugyanaz a csapda, mint a Hozzaad-nál
            if (regi == null)
            {
                // MIÉRT x => false: a "nincs feltétel" a mindig igaz, ennek tagadása a mindig hamis.
                BejaroFeltetel = x => false;
            }
            else
            {
                BejaroFeltetel = x => !regi(x);
            }
        }

        // ================= ZH GYAKORLÓ 2.5 =================

        public Lekepezes<T, TR> Lekepez<TR>(Func<T, TR> f)
        {
            // MIÉRT itt döntünk a szűrőről: a Lekepez hívásakor érvényes feltétel számít.
            Func<T, bool> szuro = BejaroFeltetel ?? (x => true);
            return new Lekepezes<T, TR>(tarolo, n, szuro, f);
        }

        // (b) Az IEnumerable<T> interfész megvalósítása a megadott logikával
        public override IEnumerator<T> GetEnumerator()
        {
            // Ha a BejaroFeltetel nem kapott értéket (null), egy azonos igaz függvényt (x => true) adunk át
            // A ?? operátor azt jelenti: Ha a bal oldali érték NEM null, használd azt. Ha viszont null, akkor használd a jobb oldali értéket.
            Func<T, bool> kivalasztottFeltetel = BejaroFeltetel ?? (x => true);

            // Minden esetben a FeltetelesFeladatTaroloBejaro-t adjuk vissza
            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, kivalasztottFeltetel);
        }
    }

    // A feltételes bejáró osztály (a meglévő FeladatTaroloBejaro-ból örökölve)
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
            // Addig léptetjük az ős MoveNext-jét, míg olyan elemet nem találunk, ami megfelel a feltételnek
            while (base.MoveNext())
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

    // MIÉRT nincs T-re megszorítás: a lusta leképezésnek nem kell tudnia, hogy az elem végrehajtható.
    public class LekepezoBejaro<T, TR> : IEnumerator<TR>
    {
        private T[] tarolo;
        private int n;
        private Func<T, bool> szuro;
        private Func<T, TR> lekepezes;
        private int aktualisIndex;
        private TR aktualis;   // MIÉRT eltároljuk: a Current többszöri olvasása ne hívja újra a lekepezes-t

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
            // MIÉRT ciklus: a szűrőnek nem megfelelő elemeket átugorjuk, amíg találatot nem kapunk.
            while (aktualisIndex < n - 1)
            {
                aktualisIndex++;
                if (szuro(tarolo[aktualisIndex]))
                {
                    // MIÉRT itt hívjuk a lekepezes-t: ez a lusta kiértékelés, csak akkor fut le,
                    //   amikor a bejárás ténylegesen ide ér (és elemenként pontosan egyszer).
                    aktualis = lekepezes(tarolo[aktualisIndex]);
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

        // MIÉRT nem számolunk itt semmit: csak a bejáró létrehozásakor / léptetésekor dolgozunk.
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
