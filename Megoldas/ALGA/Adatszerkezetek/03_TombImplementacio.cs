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

        // ================= ZH GYAKORLÓ 3.1 =================

        // Elemek száma
        public int Elemszam => n;

        // Igaz, ha tele
        public bool Tele => n == E.Length;

        // Minden elem törlése
        public void Kiurit()
        {
            n = 0;
        }

        // A tetőtől k. elem (0 = legfelső)
        public T Felso(int k)
        {
            if (k < 0 || k >= n)
            {
                throw new HibasIndexKivetel();
            }
            return E[n - 1 - k];  // k = 0 a legfelső
        }

        // Benne van-e az érték
        public bool Tartalmaz(T ertek)
        {
            var comparer = EqualityComparer<T>.Default;  // általános egyenlőségvizsgáló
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

    // Sor körkörös tömbben (FIFO)
    public class TombSor<T> : Sor<T>
    {
        // ZH GYAKORLÓ 3.3: private -> protected a leszármazott miatt
        protected T[] E;  // az elemek tömbje
        protected int e;  // az első elem indexe
        protected int u;  // a következő szabad hely
        protected int n;  // elemek száma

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

        // ZH GYAKORLÓ 3.4: virtual, hogy a RendezettTombLista felülírhassa.
        // Az index. elem felülírása
        public virtual void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n) throw new HibasIndexKivetel();
            E[index] = ertek;
        }

        // ZH GYAKORLÓ 3.4: virtual
        // Elem a lista végére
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
        // Elem beszúrása az index. helyre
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

        // ================= ZH GYAKORLÓ 3.2 =================

        // Az érték első indexe (-1, ha nincs)
        public int Keres(T ertek)
        {
            var comparer = EqualityComparer<T>.Default;  // általános egyenlőségvizsgáló
            for (int i = 0; i < n; i++)
            {
                if (comparer.Equals(E[i], ertek))
                {
                    return i;
                }
            }
            return -1;
        }

        // Az index. elem törlése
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

        // A tömb mérete
        public int Kapacitas => E.Length;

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

    // ================= ZH GYAKORLÓ 3.3 =================

    // Kétvégű sor: mindkét végén be/ki
    public class TombKetvegusor<T> : TombSor<T>
    {
        // Üres sor meret férőhellyel
        public TombKetvegusor(int meret) : base(meret)
        {
        }

        // Elem a sor elejére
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

        // Az utolsó elem kivétele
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

    // Rendezettséget sértő művelet
    public class RendezettsegSertesKivetel : Exception
    {
    }

    // Mindig növekvően rendezett lista
    public class RendezettTombLista<T> : TombLista<T> where T : IComparable<T>
    {
        // Üres rendezett lista
        public RendezettTombLista(int meret = 10) : base(meret)
        {
        }

        // Beszúrás a rendezett helyre
        public override void Hozzafuz(T ertek)
        {
            int i = 0;  // a beszúrás helye
            while (i < Elemszam && Kiolvas(i).CompareTo(ertek) <= 0)  // az első nagyobb elem elé
            {
                i++;
            }
            base.Beszur(i, ertek);  // base: különben a saját, ellenőrző Beszur hívódna
        }

        // Beszúrás, ha nem sérti a rendezettséget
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

        // Módosítás, ha nem sérti a rendezettséget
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

    // Verem, ami O(1)-ben tudja a minimumot
    public class MinimumVerem<T> : Verem<T> where T : IComparable<T>
    {
        private TombVerem<T> elemek;  // az elemek
        private TombVerem<T> minimumok;  // az eddigi minimumok

        // Üres verem meret férőhellyel
        public MinimumVerem(int meret)
        {
            elemek = new TombVerem<T>(meret);
            minimumok = new TombVerem<T>(meret);
        }

        // Igaz, ha üres
        public bool Ures => elemek.Ures;

        // Elem a verem tetejére
        public void Verembe(T ertek)
        {
            elemek.Verembe(ertek);
            if (minimumok.Ures || ertek.CompareTo(minimumok.Felso()) <= 0)  // új (vagy egyenlő) minimum
            {
                minimumok.Verembe(ertek);
            }
        }

        // Legfelső elem kivétele
        public T Verembol()
        {
            T ertek = elemek.Verembol();  // a kivett elem
            if (ertek.CompareTo(minimumok.Felso()) == 0)  // a minimum fogyott el
            {
                minimumok.Verembol();
            }
            return ertek;
        }

        // Legfelső elem (kivétel nélkül)
        public T Felso()
        {
            return elemek.Felso();
        }

        // A jelenlegi legkisebb elem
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
