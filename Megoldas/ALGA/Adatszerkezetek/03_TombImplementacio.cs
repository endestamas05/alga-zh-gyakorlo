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

        // ================= ZH GYAKORLÓ 3.1 =================

        public int Elemszam => n;

        public bool Tele => n == E.Length;

        public void Kiurit()
        {
            n = 0;
        }

        public T Felso(int k)
        {
            if (k < 0 || k >= n)
            {
                throw new HibasIndexKivetel();
            }
            return E[n - 1 - k];  // k = 0 a legfelső
        }

        public bool Tartalmaz(T ertek)
        {
            var comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < n; i++)
            {
                if (comparer.Equals(E[i], ertek))
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class TombSor<T> : Sor<T>
    {
        // ZH GYAKORLÓ 3.3: private -> protected a leszármazott miatt
        protected T[] E;
        protected int e;
        protected int u;
        protected int n;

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

        // ZH GYAKORLÓ 3.4: virtual, hogy a RendezettTombLista felülírhassa.
        public virtual void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n) throw new HibasIndexKivetel();
            E[index] = ertek;
        }

        // ZH GYAKORLÓ 3.4: virtual
        public virtual void Hozzafuz(T ertek)
        {
            if (n == E.Length)
            {
                Duplaz();
            }
            E[n] = ertek;
            n++;
        }

        // ZH GYAKORLÓ 3.4: virtual
        public virtual void Beszur(int index, T ertek)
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

        // ================= ZH GYAKORLÓ 3.2 =================

        public int Keres(T ertek)
        {
            var comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < n; i++)
            {
                if (comparer.Equals(E[i], ertek))
                {
                    return i;
                }
            }
            return -1;
        }

        public void TorolIndex(int index)
        {
            if (index < 0 || index >= n)
            {
                throw new HibasIndexKivetel();
            }
            for (int i = index; i < n - 1; i++)  // a többit balra toljuk
            {
                E[i] = E[i + 1];
            }
            n--;
        }

        public int Kapacitas => E.Length;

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

    // ================= ZH GYAKORLÓ 3.3 =================

    public class TombKetvegusor<T> : TombSor<T>
    {
        public TombKetvegusor(int meret) : base(meret)
        {
        }

        public void ElejereBeszur(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            e = (e - 1 + E.Length) % E.Length;  // körkörösen visszalép
            E[e] = ertek;
            n++;
        }

        public T VegerolKivesz()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            u = (u - 1 + E.Length) % E.Length;  // az utolsó elem helye
            n--;
            return E[u];
        }
    }

    // ================= ZH GYAKORLÓ 3.4 =================

    public class RendezettsegSertesKivetel : Exception
    {
    }

    public class RendezettTombLista<T> : TombLista<T> where T : IComparable<T>
    {
        public RendezettTombLista(int meret = 10) : base(meret)
        {
        }

        public override void Hozzafuz(T ertek)
        {
            int i = 0;
            while (i < Elemszam && Kiolvas(i).CompareTo(ertek) <= 0)  // az első nagyobb elem elé
            {
                i++;
            }
            base.Beszur(i, ertek);  // base: különben a saját, ellenőrző Beszur hívódna
        }

        public override void Beszur(int index, T ertek)
        {
            if (index < 0 || index > Elemszam)
            {
                throw new HibasIndexKivetel();
            }
            if (index > 0 && Kiolvas(index - 1).CompareTo(ertek) > 0)
            {
                throw new RendezettsegSertesKivetel();
            }
            if (index < Elemszam && ertek.CompareTo(Kiolvas(index)) > 0)
            {
                throw new RendezettsegSertesKivetel();
            }
            base.Beszur(index, ertek);
        }

        public override void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= Elemszam)
            {
                throw new HibasIndexKivetel();
            }
            if (index > 0 && Kiolvas(index - 1).CompareTo(ertek) > 0)
            {
                throw new RendezettsegSertesKivetel();
            }
            if (index < Elemszam - 1 && ertek.CompareTo(Kiolvas(index + 1)) > 0)
            {
                throw new RendezettsegSertesKivetel();
            }
            base.Modosit(index, ertek);
        }
    }

    // ================= ZH GYAKORLÓ 3.5 =================

    public class MinimumVerem<T> : Verem<T> where T : IComparable<T>
    {
        private TombVerem<T> elemek;
        private TombVerem<T> minimumok;

        public MinimumVerem(int meret)
        {
            elemek = new TombVerem<T>(meret);
            minimumok = new TombVerem<T>(meret);
        }

        public bool Ures => elemek.Ures;

        public void Verembe(T ertek)
        {
            elemek.Verembe(ertek);
            if (minimumok.Ures || ertek.CompareTo(minimumok.Felso()) <= 0)  // új (vagy egyenlő) minimum
            {
                minimumok.Verembe(ertek);
            }
        }

        public T Verembol()
        {
            T ertek = elemek.Verembol();
            if (ertek.CompareTo(minimumok.Felso()) == 0)  // a minimum fogyott el
            {
                minimumok.Verembol();
            }
            return ertek;
        }

        public T Felso()
        {
            return elemek.Felso();
        }

        public T Minimum()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return minimumok.Felso();
        }
    }
}
