using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // Verem fix méretű tömbben (LIFO)
    public class TombVerem<T> : Verem<T>
    {
        private T[] E;  // az elemek tömbje
        private int n;  // elemek száma

        // Igaz, ha üres
        public bool Ures => n == 0;

        // Üres verem meret férőhellyel
        public TombVerem(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        // Elem a verem tetejére
        public void Verembe(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[n] = ertek;
            n++;
        }

        // Legfelső elem kivétele
        public T Verembol()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            n--;  // a legfelső az n-1. helyen van
            return E[n];
        }

        // Legfelső elem (kivétel nélkül)
        public T Felso()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            return E[n - 1];
        }
    }

    // Sor körkörös tömbben (FIFO)
    public class TombSor<T> : Sor<T>
    {
        private T[] E;  // az elemek tömbje
        private int e;  // az első elem indexe
        private int u;  // a következő szabad hely
        private int n;  // üres és tele sornál is e == u, ezért kell

        // Igaz, ha üres
        public bool Ures => n == 0;

        // Üres sor meret férőhellyel
        public TombSor(int meret)
        {
            E = new T[meret];
            e = 0;
            u = 0;
            n = 0;
        }

        // Elem a sor végére
        public void Sorba(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[u] = ertek;
            u = (u + 1) % E.Length;  // körkörös léptetés
            n++;
        }

        // Az első elem kivétele
        public T Sorbol()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            T temp = E[e];  // a kivett elem
            e = (e + 1) % E.Length;  // körkörös léptetés
            n--;
            return temp;
        }

        // Az első elem (kivétel nélkül)
        public T Elso()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            return E[e];
        }
    }

    // Lista duplázódó tömbben
    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        private T[] E;  // az elemek tömbje
        private int n;  // elemek száma

        // Elemek száma
        public int Elemszam => n;

        // Üres lista meret kezdő kapacitással
        public TombLista(int meret = 10)
        {
            E = new T[meret > 0 ? meret : 1];
            n = 0;
        }

        // Az index. elem
        public T Kiolvas(int index)
        {
            if (index < 0 || index >= n) throw new HibasIndexKivetel();
            return E[index];
        }

        // Az index. elem felülírása
        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n) throw new HibasIndexKivetel();
            E[index] = ertek;
        }

        // Elem a lista végére
        public void Hozzafuz(T ertek)
        {
            if (n == E.Length)
            {
                Duplaz();
            }
            E[n] = ertek;
            n++;
        }

        // Elem beszúrása az index. helyre
        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n) throw new HibasIndexKivetel();

            if (n == E.Length)
            {
                Duplaz();
            }

            for (int i = n; i > index; i--)  // hátulról tolunk, hogy ne írjuk felül
            {
                E[i] = E[i - 1];
            }

            E[index] = ertek;
            n++;
        }

        // Az összes ilyen értékű elem törlése
        public void Torol(T ertek)
        {
            int db = 0;  // eddig talált törlendők
            var comparer = EqualityComparer<T>.Default;  // általános egyenlőségvizsgáló

            for (int i = 0; i < n; i++)
            {
                if (comparer.Equals(E[i], ertek))
                {
                    db++;
                }
                else
                {
                    E[i - db] = E[i];  // a megmaradók előrecsúsznak
                }
            }

            n -= db;  // a törlendőkkel rövidebb
        }

        // A művelet minden elemre
        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < n; i++)
            {
                muvelet(E[i]);
            }
        }

        // Kétszer akkora tömbbe másolás
        private void Duplaz()
        {
            int ujMeret = (E.Length == 0) ? 2 : E.Length * 2;  // betelt -> kétszeres méret
            T[] ujTomb = new T[ujMeret];  // az új tömb

            for (int i = 0; i < n; i++)
            {
                ujTomb[i] = E[i];
            }
            E = ujTomb;
        }

        // Bejáró a foreach-hez
        public IEnumerator<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, n);
        }

        // Nem generikus változat, továbbhív
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // A TombLista bejárója
    public class TombListaBejaro<T> : IEnumerator<T>
    {
        private T[] E;  // az elemek tömbje
        private int n;  // elemek száma
        private int aktualisIndex;  // az aktuális elem indexe

        // Az aktuális elem
        public T Current => E[aktualisIndex];

        // Nem generikus Current
        object IEnumerator.Current => Current;

        // Bejáró az első elem elé állítva
        public TombListaBejaro(T[] E, int n)
        {
            this.E = E;
            this.n = n;
            this.aktualisIndex = -1;  // az első MoveNext lépteti 0-ra
        }

        // Lépés a következőre; igaz, ha van
        public bool MoveNext()
        {
            if (aktualisIndex < n - 1)
            {
                aktualisIndex++;
                return true;
            }
            return false;
        }

        // Vissza az első elem elé
        public void Reset()
        {
            aktualisIndex = -1;
        }

        // Nincs mit felszabadítani
        public void Dispose()
        {
        }
    }
}
