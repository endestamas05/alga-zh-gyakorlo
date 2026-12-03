using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // ==========================================
    // 1. Feladat: LÁNCELEM (A láncolt adatszerkezetek építőköve)
    // ==========================================
    public class LancElem<T>
    {
        public T tart;           // Az eltárolt adat
        public LancElem<T> kov;  // Mutató a következő láncelemre

        // Konstruktor, hogy ne lehessen üres (tartalom nélküli) elemet létrehozni
        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }

    // ==========================================
    // 2. Feladat: LÁNCOLT VEREM (LIFO - Last In, First Out)
    // ==========================================
    public class LancoltVerem<T> : Verem<T>
    {
        private LancElem<T> fej; // A verem tetejére mutat

        public bool Ures => fej == null;

        public LancoltVerem()
        {
            fej = null; // Kezdetben üres a lánc
        }

        // Elem betétele a verem tetejére (a lánc elejére szúrjuk be)
        public void Verembe(T ertek)
        {
            // Az új elem "kov" mutatója a régi fejre mutat, és az új elem lesz az új fej
            fej = new LancElem<T>(ertek, fej);
        }

        // Elem kivétele a verem tetejéről
        public T Verembol()
        {
            if (Ures) throw new NincsElemKivetel();

            T temp = fej.tart; // Kimentjük a legfelső értéket
            fej = fej.kov;     // A fejet átállítjuk a következő elemre (ezzel a régit "eldobjuk")
            return temp;
        }

        // Legfelső elem lekérdezése kivétel nélkül
        public T Felso()
        {
            if (Ures) throw new NincsElemKivetel();
            return fej.tart;
        }
    }

    // ==========================================
    // 3. Feladat: LÁNCOLT SOR (FIFO - First In, First Out)
    // ==========================================
    public class LancoltSor<T> : Sor<T>
    {
        private LancElem<T> fej;  // Innen veszünk ki (a lánc eleje)
        private LancElem<T> vege; // Ide rakunk be (a lánc vége, így gyors a beszúrás O(1))

        public bool Ures => fej == null;

        public LancoltSor()
        {
            fej = null;
            vege = null;
        }

        // Elem betétele a sor végére
        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null); // Az új elem lesz az utolsó, tehát a "kov" null

            if (Ures)
            {
                fej = uj; // Ha üres volt, ez az egyetlen elem, tehát ez a fej is
            }
            else
            {
                vege.kov = uj; // A jelenlegi utolsó elem mögé kötjük az újat
            }
            vege = uj; // Frissítjük a vége mutatót az új elemre
        }

        // Elem kivétele a sor elejéről
        public T Sorbol()
        {
            if (Ures) throw new NincsElemKivetel();

            T temp = fej.tart;
            fej = fej.kov; // A fejet léptetjük a következőre

            // Ha a kivétel után kiürült a sor, a "vege" mutatót is null-ra kell állítani!
            if (fej == null)
            {
                vege = null;
            }
            return temp;
        }

        // Első elem lekérdezése kivétel nélkül
        public T Elso()
        {
            if (Ures) throw new NincsElemKivetel();
            return fej.tart;
        }
    }

    // ==========================================
    // 4. Feladat: LÁNCOLT LISTA
    // ==========================================
    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        private LancElem<T> fej;

        // Az elemszámot dinamikusan számoljuk ki (végiglépkedünk a láncon)
        public int Elemszam
        {
            get
            {
                int db = 0;
                LancElem<T> p = fej;
                while (p != null)
                {
                    db++;
                    p = p.kov;
                }
                return db;
            }
        }

        public LancoltLista()
        {
            fej = null;
        }

        // PRIVÁT SEGÉDMETÓDUS: Adott indexű (0-tól induló) láncelem megkeresése
        private LancElem<T> ElemKereses(int index)
        {
            if (index < 0) throw new HibasIndexKivetel();

            LancElem<T> p = fej;
            int i = 0;

            // Lépkedünk előre, amíg el nem érjük az indexet, vagy a lánc végét
            while (p != null && i < index)
            {
                p = p.kov;
                i++;
            }

            // Ha p null lett, az index túlmutat a lista méretén
            if (p == null) throw new HibasIndexKivetel();

            return p;
        }

        public T Kiolvas(int index)
        {
            return ElemKereses(index).tart;
        }

        public void Modosit(int index, T ertek)
        {
            ElemKereses(index).tart = ertek;
        }

        // Hozzáfűzés a lánc végére
        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);

            if (fej == null)
            {
                fej = uj;
            }
            else
            {
                // Elmegyünk a legutolsó elemig
                LancElem<T> p = fej;
                while (p.kov != null)
                {
                    p = p.kov;
                }
                p.kov = uj; // Hozzákötjük a lánc végéhez
            }
        }

        // Beszúrás adott indexre
        public void Beszur(int index, T ertek)
        {
            if (index == 0) // Beszúrás a lánc elejére
            {
                fej = new LancElem<T>(ertek, fej);
            }
            else // Beszúrás a lánc belsejébe vagy végére
            {
                LancElem<T> elozo = ElemKereses(index - 1); // Megkeressük a megelőző elemet
                // Az új elem "kov" mutatója a megelőző eddigi következőjére mutat
                elozo.kov = new LancElem<T>(ertek, elozo.kov);
            }
        }
        // ==========================================
        // Láncolt lista megadott tartalmú elemeinek törlése (Jegyzet szerinti algoritmus 5.8)
        // ==========================================
        public void Torol(T ertek)
        {
            // p: az aktuálisan vizsgált elem (kezdetben a fej)
            LancElem<T> p = fej;

            // e: a 'p' előtti elem (kezdetben null/üres, mert a fejnek nincs megelőzője)
            LancElem<T> e = null;

            // Generikus típusok (T) biztonságos összehasonlításához szükséges eszköz, 
            // mivel a sima == vagy != operátor referenciatípusoknál nem az értéket vizsgálná.
            var comparer = EqualityComparer<T>.Default;

            // Külső ciklus: addig fut, amíg a lista végére nem érünk (hátultesztelő)
            do
            {
                // Belső ciklus: Keresés
                // Addig megyünk előre, amíg van elem (p != null) ÉS az elem tartalma NEM egyezik a törlendővel
                while (p != null && !comparer.Equals(p.tart, ertek))
                {
                    e = p;       // Az aktuális elem lesz az "előző"
                    p = p.kov;   // Lépünk a következő elemre
                }

                // Ha a keresés után a 'p' nem null, az azt jelenti, hogy megtaláltuk a törlendő elemet
                if (p != null)
                {
                    // q: a törlendő elem (p) utáni elem (ezt fogjuk bekötni a törlendő helyére)
                    LancElem<T> q = p.kov;

                    // Ha 'e' null, az azt jelenti, hogy rögtön a lista legelső elemét (fej) kell törölni
                    if (e == null)
                    {
                        fej = q; // A fej mostantól a második elemre (q) mutat
                    }
                    else
                    {
                        // Ha a lista belsejében vagyunk, az előző elem (e) "következő" mutatóját
                        // átugratjuk a törlendő elemen (p), és rákötjük a q-ra. Ezzel kifűzzük a p-t.
                        e.kov = q;
                    }

                    // (A pszeudókód szerinti Felszabadít(p) lépést a C# Garbage Collector-a automatikusan 
                    // elvégzi, amint az elemre már nem mutat hivatkozás, így azzal itt nincs dolgunk.)

                    // A 'p' mutatót ráállítjuk a kifűzött elem utáni elemre (q), 
                    // hogy onnan folytathassuk a keresést az esetleges további egyezések után.
                    p = q;
                }

            } while (p != null); // Addig ismételjük, amíg el nem érjük a lista legvégét
        }

        public void Bejar(Action<T> muvelet)
        {
            LancElem<T> p = fej;
            while (p != null)
            {
                muvelet(p.tart);
                p = p.kov;
            }
        }

        // --- C# beépített bejáró (IEnumerable<T>) megvalósítása ---
        public IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(fej);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // ==========================================
    // 5. Feladat: LÁNCOLT LISTA BEJÁRÓ (IEnumerator)
    // ==========================================
    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        private LancElem<T> fej;
        private LancElem<T> aktualisElem;
        private bool indult; // Nyilvántartja, hogy elkezdtük-e már a bejárást

        public T Current => aktualisElem.tart;
        object IEnumerator.Current => Current;

        public LancoltListaBejaro(LancElem<T> fej)
        {
            this.fej = fej;
            this.aktualisElem = null;
            this.indult = false;
        }

        public bool MoveNext()
        {
            if (!indult)
            {
                // Első lépés: ráállunk a fejre
                aktualisElem = fej;
                indult = true;
            }
            else if (aktualisElem != null)
            {
                // További lépések: megyünk a következő elemre
                aktualisElem = aktualisElem.kov;
            }

            // Ha van aktuális elem, akkor sikeres volt a lépés (true)
            return aktualisElem != null;
        }

        public void Reset()
        {
            aktualisElem = null;
            indult = false;
        }

        public void Dispose()
        {
            // Nincs nem felügyelt erőforrás
        }
    }
}