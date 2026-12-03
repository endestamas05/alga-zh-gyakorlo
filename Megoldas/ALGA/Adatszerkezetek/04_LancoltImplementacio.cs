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

        // ================= ZH GYAKORLÓ 4.1 =================

        public int Elemszam
        {
            get
            {
                // MIÉRT bejárás: láncolt szerkezetben nincs tárolt darabszám, végig kell lépkedni.
                int db = 0;
                for (LancElem<T>? p = fej; p != null; p = p.kov)
                {
                    db++;
                }
                return db;
            }
        }

        public void Kiurit()
        {
            fej = null!;   // MIÉRT elég: a lánc többi elemére már senki nem hivatkozik, a GC felszabadítja
        }

        public LancoltVerem<T> Masolat()
        {
            LancoltVerem<T> masolat = new LancoltVerem<T>();
            LancElem<T>? utolso = null;
            // MIÉRT nem Verembe-vel másolunk: az megfordítaná a sorrendet (a fej mindig a legújabb).
            //   Ehelyett ugyanabban a sorrendben, a lánc végére fűzzük az új elemeket.
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                LancElem<T> uj = new LancElem<T>(p.tart, null!);
                if (utolso == null)
                {
                    masolat.fej = uj;   // MIÉRT elérhető: a private mező osztályon belül egy másik példányból is látszik
                }
                else
                {
                    utolso.kov = uj;
                }
                utolso = uj;
            }
            return masolat;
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

        // ================= ZH GYAKORLÓ 4.1 =================

        public int Elemszam
        {
            get
            {
                int db = 0;
                for (LancElem<T>? p = fej; p != null; p = p.kov)
                {
                    db++;
                }
                return db;
            }
        }

        public T Utolso()
        {
            if (Ures) throw new NincsElemKivetel();
            return vege.tart;   // MIÉRT nem kell bejárni: a vege mutató mindig az utolsó elemen áll
        }

        public void Kiurit()
        {
            fej = null!;
            vege = null!;   // MIÉRT ezt is: különben a következő Sorba a régi (kidobott) lánc végére fűzne
        }

        // ================= ZH GYAKORLÓ 4.5 =================

        public void Forgat(int k)
        {
            if (k < 0)
            {
                throw new ArgumentException("k nem lehet negatív.");
            }
            if (Ures)
            {
                return;
            }
            // MIÉRT mod: n lépés forgatás után ugyanaz a sor, így elég k mod n lépés.
            k = k % Elemszam;
            if (k == 0)
            {
                return;   // MIÉRT kilépünk: 0 lépésnél a lenti átláncolás körbe kötné a láncot
            }
            // p = a k. elem (1-től számolva), ez lesz az új utolsó
            LancElem<T> p = fej;
            for (int i = 1; i < k; i++)
            {
                p = p.kov;
            }
            vege.kov = fej;   // a régi vége után jön a régi eleje (átmenetileg kör)
            fej = p.kov;      // az új eleje a k. elem rákövetkezője
            p.kov = null!;    // itt vágjuk el a kört
            vege = p;
        }

        public void Hozzafuz(LancoltSor<T> masik)
        {
            if (masik == this)
            {
                throw new ArgumentException("Önmagához nem fűzhető.");
            }
            if (masik.Ures)
            {
                return;   // MIÉRT: üres láncnál a masik.vege null lenne, azt nem állíthatjuk be végnek
            }
            if (Ures)
            {
                fej = masik.fej;
            }
            else
            {
                vege.kov = masik.fej;   // O(1): nem kell bejárni, a vege mutató ott van
            }
            vege = masik.vege;
            // MIÉRT ürítjük a másikat: különben két sor osztozna ugyanazon a láncon,
            //   és az egyik módosítása elrontaná a másikat.
            masik.fej = null!;
            masik.vege = null!;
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

        // ================= ZH GYAKORLÓ 4.2 =================

        public int Keres(T ertek)
        {
            var comparer = EqualityComparer<T>.Default;
            int i = 0;
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                if (comparer.Equals(p.tart, ertek))
                {
                    return i;
                }
                i++;
            }
            return -1;
        }

        public void TorolIndex(int index)
        {
            if (index < 0 || fej == null)
            {
                throw new HibasIndexKivetel();
            }
            if (index == 0)
            {
                // MIÉRT külön eset: az első elemnek nincs előzője, itt a fej mutató változik.
                fej = fej.kov;
                return;
            }
            // MIÉRT az előzőt keressük: egyszeresen láncolt listában csak az előző kov mutatóján
            //   keresztül lehet "kiláncolni" egy elemet.
            LancElem<T> elozo = ElemKereses(index - 1);
            if (elozo.kov == null)
            {
                throw new HibasIndexKivetel();   // az index pont Elemszam volt: nincs ilyen elem
            }
            elozo.kov = elozo.kov.kov;
        }

        public T[] TombbeMasol()
        {
            T[] tomb = new T[Elemszam];
            int i = 0;
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                tomb[i] = p.tart;
                i++;
            }
            return tomb;
        }

        // ================= ZH GYAKORLÓ 4.3 =================

        public void Megfordit()
        {
            LancElem<T>? elozo = null;
            LancElem<T>? akt = fej;
            while (akt != null)
            {
                LancElem<T>? kov = akt.kov;   // MIÉRT mentjük: a következő sorban felülírjuk akt.kov-ot
                akt.kov = elozo!;             // a nyíl megfordítása
                elozo = akt;
                akt = kov;
            }
            fej = elozo!;   // MIÉRT elozo: a ciklus végén ez az eredeti utolsó elem, az új fej
        }

        public T UtolsoElotti()
        {
            if (fej == null || fej.kov == null)
            {
                throw new NincsElemKivetel();
            }
            LancElem<T> p = fej;
            // MIÉRT p.kov.kov: akkor állunk meg, amikor p után már csak egy elem van.
            while (p.kov.kov != null)
            {
                p = p.kov;
            }
            return p.tart;
        }

        public T Kozepso()
        {
            if (fej == null)
            {
                throw new NincsElemKivetel();
            }
            LancElem<T> lassu = fej;
            LancElem<T>? gyors = fej;
            // MIÉRT két mutató: amikor a dupla sebességű a végére ér, a lassú épp félúton jár,
            //   így egyetlen bejárás elég. Páros elemszámnál a két középső közül a másodiknál áll meg.
            while (gyors != null && gyors.kov != null)
            {
                lassu = lassu.kov;
                gyors = gyors.kov.kov;
            }
            return lassu.tart;
        }

        // ================= ZH GYAKORLÓ 4.4 =================

        public int DuplikatumokTorlese()
        {
            var comparer = EqualityComparer<T>.Default;
            int db = 0;
            // MIÉRT két ciklus: minden p elemhez a mögötte lévőkből kiláncoljuk a vele egyezőket,
            //   így az első előfordulás mindig megmarad.
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                LancElem<T> q = p;
                while (q.kov != null)
                {
                    if (comparer.Equals(q.kov.tart, p.tart))
                    {
                        q.kov = q.kov.kov;   // MIÉRT nem lépünk tovább: az új q.kov-ot is meg kell vizsgálni
                        db++;
                    }
                    else
                    {
                        q = q.kov;
                    }
                }
            }
            return db;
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

    // ================= ZH GYAKORLÓ 4.4 =================

    public static class ListaMuveletek
    {
        // MIÉRT a metóduson a megszorítás: a LancoltLista<T>-nek nincs IComparable megszorítása,
        //   az összefésüléshez viszont össze kell hasonlítani az elemeket.
        public static LancoltLista<T> Osszefesul<T>(LancoltLista<T> a, LancoltLista<T> b) where T : IComparable<T>
        {
            LancoltLista<T> eredmeny = new LancoltLista<T>();
            // MIÉRT bejáró és nem Kiolvas(i): a Kiolvas láncolt listán O(i), ciklusban O(n²) lenne.
            IEnumerator<T> ia = a.GetEnumerator();
            IEnumerator<T> ib = b.GetEnumerator();
            bool vanA = ia.MoveNext();
            bool vanB = ib.MoveNext();
            // MIÉRT <= : egyenlőségnél az "a" eleme kerül előre (stabil összefésülés).
            while (vanA && vanB)
            {
                if (ia.Current.CompareTo(ib.Current) <= 0)
                {
                    eredmeny.Hozzafuz(ia.Current);
                    vanA = ia.MoveNext();
                }
                else
                {
                    eredmeny.Hozzafuz(ib.Current);
                    vanB = ib.MoveNext();
                }
            }
            // MIÉRT kell a két maradék-ciklus: az egyik lista hamarabb elfogyhat, a másik maradékát még át kell venni.
            while (vanA)
            {
                eredmeny.Hozzafuz(ia.Current);
                vanA = ia.MoveNext();
            }
            while (vanB)
            {
                eredmeny.Hozzafuz(ib.Current);
                vanB = ib.MoveNext();
            }
            return eredmeny;
        }
    }
}
