using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // ==========================================
    // 1. Feladat: TÖMB ALAPÚ VEREM (LIFO - Last In, First Out)
    // ==========================================
    public class TombVerem<T> : Verem<T>
    {
        private T[] E; // Az elemeket tároló tömb
        private int n; // A veremben lévő aktuális elemek száma (és a következő szabad hely indexe is egyben!)

        public bool Ures => n == 0; // Ha n=0, a verem üres

        public TombVerem(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        // Elem betétele a verem tetejére
        public void Verembe(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel(); // Ha betelt a fix méretű tömb
            }
            E[n] = ertek; // Elem berakása a legfelső szabad helyre
            n++;          // Darabszám növelése
        }

        // Elem kivétele a verem tetejéről (LIFO: amit utoljára beraktunk, azt vesszük ki)
        public T Verembol()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            n--;          // Először csökkentjük az elemszámot (így rámutatunk a legfelső elemre)
            return E[n];  // Visszaadjuk a legfelső elemet
        }

        // Legfelső elem lekérdezése kivétel (törlés) nélkül
        public T Felso()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            return E[n - 1]; // Az utolsó berakott elem indexe n-1
        }

        // ================= ZH GYAKORLÓ 3.1 =================

        public int Elemszam => n;

        // MIÉRT E.Length: a fix méretű tömb kapacitása; ha n elérte, nincs több hely.
        public bool Tele => n == E.Length;

        public void Kiurit()
        {
            n = 0;   // MIÉRT elég ennyi: a 0..n-1 cellák számítanak, a régi értékeket felülírja a Verembe
        }

        public T Felso(int k)
        {
            if (k < 0 || k >= n)
            {
                throw new HibasIndexKivetel();
            }
            // MIÉRT n - 1 - k: a tető az n-1. cellában van, onnan k-val lejjebb lépünk.
            return E[n - 1 - k];
        }

        public bool Tartalmaz(T ertek)
        {
            // MIÉRT EqualityComparer: generikus T-nél az == nem használható, ez null-biztos Equals.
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

    // ==========================================
    // 2. Feladat: TÖMB ALAPÚ SOR (FIFO - First In, First Out) - KÖRKÖRÖS TÖMBBEL!
    // ==========================================
    public class TombSor<T> : Sor<T>
    {
        // ZH GYAKORLÓ 3.3: private -> protected, hogy a TombKetvegusor leszármazott elérje (minimális módosítás).
        protected T[] E;
        protected int e; // Fej mutató: a sor ELSŐ elemének indexe (innen veszünk ki)
        protected int u; // Vége mutató: a következő SZABAD hely indexe (ide rakunk be)
        protected int n; // Aktuális elemek száma

        public bool Ures => n == 0;

        public TombSor(int meret)
        {
            E = new T[meret];
            e = 0;
            u = 0;
            n = 0;
        }

        // Elem berakása a sor végére
        public void Sorba(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[u] = ertek; // Berakjuk az u (szabad) helyre

            // KÖRKÖRÖS LÉPTETÉS: Ha u eléri a tömb végét, körbefordul a 0. indexre
            u = (u + 1) % E.Length;
            n++;
        }

        // Elem kivétele a sor elejéről
        public T Sorbol()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            T temp = E[e]; // Kimentjük az első elemet

            // KÖRKÖRÖS LÉPTETÉS: A fej mutatót is előre toljuk, ha a végén van, körbefordul
            e = (e + 1) % E.Length;
            n--;

            return temp;
        }

        // Első elem lekérdezése kivétel nélkül
        public T Elso()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            return E[e]; // A fej mutató mutat a legelsőre
        }
    }

    // ==========================================
    // 3. Feladat: TÖMB ALAPÚ LISTA (Dinamikusan növekvő tömb)
    // ==========================================
    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        private T[] E;
        private int n; // Aktuális elemek száma (0-tól n-1-ig vannak elemek)

        public int Elemszam => n;

        // Paraméteres konstruktor alapértelmezett értékkel (pl. ha nem adjuk meg, 10 elemű lesz)
        public TombLista(int meret = 10)
        {
            // Ternáris operátor (? :): Ha a megadott méret nagyobb, mint 0, akkor azt használjuk,
            // különben biztonsági okból legalább 1-es méretű tömböt hozunk létre (elkerülve a hibás 0 vagy negatív méretet).
            E = new T[meret > 0 ? meret : 1];

            n = 0; // Kezdetben a lista üres, az elemek száma 0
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

        // Elem hozzáfűzése a lista végére
        // ZH GYAKORLÓ 3.4: virtual
        public virtual void Hozzafuz(T ertek)
        {
            if (n == E.Length) // Ha betelt a tömb, nyújtani kell!
            {
                Duplaz();
            }
            E[n] = ertek; // Berakjuk a legvégére
            n++;
        }

        // Elem beszúrása egy adott indexre (a többit jobbra kell tolni)
        // ZH GYAKORLÓ 3.4: virtual
        public virtual void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n) throw new HibasIndexKivetel();

            if (n == E.Length) // Ha betelt, előbb nyújtunk
            {
                Duplaz();
            }

            // Hátulról indulva minden elemet egyel jobbra tolunk az indexig
            for (int i = n; i > index; i--)
            {
                E[i] = E[i - 1];
            }

            E[index] = ertek; // Beszúrjuk az új elemet a felszabadult helyre
            n++;
        }

        // Elem törlése érték alapján (hatékony, egymenetes in-place algoritmus)
        public void Torol(T ertek)
        {
            int db = 0; // Számlálja, hogy hány darab törlendő elemet találtunk eddig
            var comparer = EqualityComparer<T>.Default; // Biztonságos összehasonlító generikus típusokhoz

            // Végigmegyünk a lista minden aktív elemén (0-tól n-1-ig)
            for (int i = 0; i < n; i++)
            {
                // Ha az aktuális elem megegyezik a törlendő értékkel
                if (comparer.Equals(E[i], ertek))
                {
                    db++; // Növeljük a töröltek számát (ahelyett, hogy azonnal egyesével mozgatnánk az elemeket)
                }
                else
                {
                    // Ha NEM egyezik, akkor a megmaradó elemet visszább csúsztatjuk 
                    // annyi hellyel, ah nhiêu törlendő elemet eddig találtunk (i - db)
                    E[i - db] = E[i];
                }
            }

            // A ciklus végén a lista logikai méretét (n) csökkentjük a megtalált elemek számával
            n -= db;
        }

        // A listán végrehajt egy kapott műveletet minden elemre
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
                    return i;   // MIÉRT azonnal: az ELSŐ előfordulás kell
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
            // MIÉRT balról jobbra: a mögötte lévők eggyel előrébb csúsznak, felülírva a törölt elemet.
            for (int i = index; i < n - 1; i++)
            {
                E[i] = E[i + 1];
            }
            n--;
        }

        // MIÉRT E.Length: a belső tömb mérete, ami a Duplaz hatására nő (nem az elemszám!).
        public int Kapacitas => E.Length;

        // PRIVÁT SEGÉDMETÓDUS: Tömb méretének duplázása (mint a C# belső List-je)
        private void Duplaz()
        {
            int ujMeret = (E.Length == 0) ? 2 : E.Length * 2; // Ha 0 lenne a méret, 2-ről indulunk
            T[] ujTomb = new T[ujMeret];

            // Régi elemek átmásolása
            for (int i = 0; i < n; i++)
            {
                ujTomb[i] = E[i];
            }
            E = ujTomb; // Lecseréljük a régi tömböt az újra
        }

        // --- C# beépített bejáró (IEnumerable) visszadása ---
        public IEnumerator<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, n);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // ==========================================
    // 4. Feladat: TÖMB LISTA BEJÁRÓ (IEnumerator)
    // ==========================================
    public class TombListaBejaro<T> : IEnumerator<T>
    {
        private T[] E;
        private int n;
        private int aktualisIndex;

        // Az aktuális elem visszaadása
        public T Current => E[aktualisIndex];

        object IEnumerator.Current => Current;

        public TombListaBejaro(T[] E, int n)
        {
            this.E = E;
            this.n = n;
            this.aktualisIndex = -1; // VIZSGA TIPP: -1-ről indulunk, mert az első lépésnél a MoveNext rögtön 0-ra növeli!
        }

        // Lépteti a bejárót. Ha van még elem, true, ha elfogyott, false.
        public bool MoveNext()
        {
            if (aktualisIndex < n - 1) // n-1 az utolsó érvényes elem indexe
            {
                aktualisIndex++;
                return true;
            }
            return false;
        }

        // Alaphelyzetbe állítás
        public void Reset()
        {
            aktualisIndex = -1;
        }

        public void Dispose()
        {
            // Kötelező megvalósítani, de üres marad (nincs unmanaged erőforrásunk)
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
            // MIÉRT + E.Length: C#-ban a negatív szám maradéka negatív (-1 % 5 == -1),
            //   ezért előbb pozitívvá tesszük, így a 0. helyről visszafelé a tömb végére fordulunk.
            e = (e - 1 + E.Length) % E.Length;
            E[e] = ertek;   // MIÉRT e: a következő Sorbol az e helyről vesz ki, tehát ez jön először
            n++;
        }

        public T VegerolKivesz()
        {
            if (n == 0)
            {
                throw new NincsElemKivetel();
            }
            // MIÉRT előbb léptetünk: az u a következő SZABAD helyre mutat, az utolsó elem eggyel előtte van.
            u = (u - 1 + E.Length) % E.Length;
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
            // MIÉRT <= 0: egyenlő elemek közül az újabb kerül hátrébb, ezért az egyenlőket is átlépjük.
            int i = 0;
            while (i < Elemszam && Kiolvas(i).CompareTo(ertek) <= 0)
            {
                i++;
            }
            // MIÉRT base.Beszur: a feladat kéri; és a saját (felülírt) Beszur feleslegesen újra ellenőrizne.
            base.Beszur(i, ertek);
        }

        public override void Beszur(int index, T ertek)
        {
            if (index < 0 || index > Elemszam)
            {
                throw new HibasIndexKivetel();
            }
            // MIÉRT csak a két szomszéd: a lista eddig rendezett volt, így elég, ha az új elem
            //   nem kisebb a bal szomszédjánál és nem nagyobb a jobb szomszédjánál.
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
            // MIÉRT index+1 a jobb szomszéd (és nem index): módosításnál a régi elem helyére kerül az új.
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

    // MIÉRT kompozíció (két mező) és nem leszármazás: a MinimumVerem nem "egy fajta" TombVerem,
    //   hanem két vermet használ a működéséhez.
    public class MinimumVerem<T> : Verem<T> where T : IComparable<T>
    {
        private TombVerem<T> elemek;
        private TombVerem<T> minimumok;   // teteje mindig az aktuális minimum

        public MinimumVerem(int meret)
        {
            elemek = new TombVerem<T>(meret);
            // MIÉRT ugyanakkora: legrosszabb esetben (csökkenő sorozat) minden elem minimum is.
            minimumok = new TombVerem<T>(meret);
        }

        public bool Ures => elemek.Ures;

        public void Verembe(T ertek)
        {
            elemek.Verembe(ertek);
            // MIÉRT <= és nem <: két egyenlő minimum esetén mindkettőt nyilván kell tartani,
            //   különben az első kivételekor elveszne a még bent lévő másik.
            if (minimumok.Ures || ertek.CompareTo(minimumok.Felso()) <= 0)
            {
                minimumok.Verembe(ertek);
            }
        }

        public T Verembol()
        {
            T ertek = elemek.Verembol();   // üres veremnél ez dobja a NincsElemKivetel-t
            // MIÉRT csak egyezésnél: a minimumok tetején csak akkor van ez az elem, ha minimumként került be.
            if (ertek.CompareTo(minimumok.Felso()) == 0)
            {
                minimumok.Verembol();
            }
            return ertek;
        }

        public T Felso()
        {
            return elemek.Felso();
        }

        // MIÉRT O(1): nem keresünk, csak a minimumok verem tetejét olvassuk.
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
