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
}
