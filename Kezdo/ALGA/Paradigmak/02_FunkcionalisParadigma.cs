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
}
