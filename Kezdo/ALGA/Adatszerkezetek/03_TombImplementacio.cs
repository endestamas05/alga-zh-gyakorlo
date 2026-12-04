using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class TombVerem<T> : Verem<T>
    {
        private T[] E;
        private int n;

        public bool Ures => n == 0;

        public TombVerem(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        public void Verembe(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[n] = ertek;
            n++;
        }

        public T Verembol()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            n--;  // a legfelső az n-1. helyen van
            return E[n];
        }

        public T Felso()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            return E[n - 1];
        }
    }

    public class TombSor<T> : Sor<T>
    {
        private T[] E;
        private int e;
        private int u;
        private int n;  // üres és tele sornál is e == u, ezért kell

        public bool Ures => n == 0;

        public TombSor(int meret)
        {
            E = new T[meret];
            e = 0;
            u = 0;
            n = 0;
        }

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

        public T Sorbol()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            T temp = E[e];
            e = (e + 1) % E.Length;  // körkörös léptetés
            n--;
            return temp;
        }

        public T Elso()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            return E[e];
        }
    }

    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        private T[] E;
        private int n;

        public int Elemszam => n;

        public TombLista(int meret = 10)
        {
            E = new T[meret > 0 ? meret : 1];
            n = 0;
        }

        public T Kiolvas(int index)
        {
            if (index < 0 || index >= n) throw new HibasIndexKivetel();
            return E[index];
        }

        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n) throw new HibasIndexKivetel();
            E[index] = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            if (n == E.Length)
            {
                Duplaz();
            }
            E[n] = ertek;
            n++;
        }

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

        public void Torol(T ertek)
        {
            int db = 0;
            var comparer = EqualityComparer<T>.Default;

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

        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < n; i++)
            {
                muvelet(E[i]);
            }
        }

        private void Duplaz()
        {
            int ujMeret = (E.Length == 0) ? 2 : E.Length * 2;  // betelt -> kétszeres méret
            T[] ujTomb = new T[ujMeret];

            for (int i = 0; i < n; i++)
            {
                ujTomb[i] = E[i];
            }
            E = ujTomb;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, n);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class TombListaBejaro<T> : IEnumerator<T>
    {
        private T[] E;
        private int n;
        private int aktualisIndex;

        public T Current => E[aktualisIndex];

        object IEnumerator.Current => Current;

        public TombListaBejaro(T[] E, int n)
        {
            this.E = E;
            this.n = n;
            this.aktualisIndex = -1;  // az első MoveNext lépteti 0-ra
        }

        public bool MoveNext()
        {
            if (aktualisIndex < n - 1)
            {
                aktualisIndex++;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            aktualisIndex = -1;
        }

        public void Dispose()
        {
        }
    }
}
