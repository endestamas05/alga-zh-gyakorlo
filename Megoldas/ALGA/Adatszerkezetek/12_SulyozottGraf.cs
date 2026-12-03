using System;

namespace OE.ALGA.Adatszerkezetek
{
    /// <summary>Súlyozott, irányított él egész csúcsok között.</summary>
    // MIÉRT AZ EgeszGrafEl LESZÁRMAZOTTJA: Honnan és Hova már ott van, csak a Súly új.
    // MIÉRT NEM KELL ÚJ CompareTo: két csúcs között legfeljebb egy él lehet (csúcsmátrix), ezért az élt
    //   a Honnan és a Hova már egyértelműen azonosítja; a súlynak nem kell számítania.
    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        /// <summary>Az él súlya.</summary>
        public float Suly { get; }

        /// <summary>Létrehoz egy súlyozott élt.</summary>
        public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
        {
            Suly = suly;
        }
    }

    /// <summary>
    /// Súlyozott, irányított gráf csúcsmátrixszal. M[honnan, hova] az él súlya, NaN ha nincs él.
    /// </summary>
    // MIÉRT NaN JELZI A HIÁNYZÓ ÉLT: a 0 vagy bármilyen szám lehet valódi súly is, a NaN viszont nem.
    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        private int n;                              // csúcsok száma
        private float[,] M;                         // csúcsmátrix: él súlya vagy NaN

        /// <summary>Létrehoz egy n csúcsú, él nélküli gráfot.</summary>
        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            M = new float[n, n];
            // MIÉRT KELL FELTÖLTENI: az új float tömb 0-kkal indul, ami 0 súlyú élt jelentene.
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    M[i, j] = float.NaN;
                }
            }
        }

        /// <summary>A csúcsok száma.</summary>
        public int CsucsokSzama
        {
            get { return n; }
        }

        /// <summary>Az élek száma = a nem NaN cellák száma.</summary>
        public int ElekSzama
        {
            get
            {
                int db = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            db++;
                        }
                    }
                }
                return db;
            }
        }

        /// <summary>A gráf összes csúcsa (0..n-1).</summary>
        public Halmaz<int> Csucsok
        {
            get
            {
                FaHalmaz<int> csucsok = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);
                }
                return csucsok;
            }
        }

        /// <summary>A gráf összes éle a súlyukkal együtt.</summary>
        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<SulyozottEgeszGrafEl> elek = new FaHalmaz<SulyozottEgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            elek.Beszur(new SulyozottEgeszGrafEl(i, j, M[i, j]));
                        }
                    }
                }
                return elek;
            }
        }

        /// <summary>Felvesz egy súlyozott élt a honnan csúcsból a hova csúcsba.</summary>
        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        /// <summary>Igaz, ha vezet él a honnan csúcsból a hova csúcsba.</summary>
        // MIÉRT float.IsNaN ÉS NEM == float.NaN: a NaN semmivel sem egyenlő, még önmagával sem,
        //   ezért az M[i, j] == float.NaN mindig hamis lenne.
        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }

        /// <summary>A honnan -> hova él súlya.</summary>
        /// <exception cref="NincsElKivetel">Ha nincs ilyen él.</exception>
        public float Suly(int honnan, int hova)
        {
            if (!VezetEl(honnan, hova))
            {
                throw new NincsElKivetel();
            }
            return M[honnan, hova];
        }

        /// <summary>Azok a csúcsok, ahová vezet él a megadott csúcsból.</summary>
        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();
            for (int j = 0; j < n; j++)
            {
                if (!float.IsNaN(M[csucs, j]))
                {
                    szomszedok.Beszur(j);
                }
            }
            return szomszedok;
        }
    }

    /// <summary>Legrövidebb utak keresése (jegyzet 13.2.).</summary>
    public static class Utkereses
    {
        /// <summary>
        /// Dijkstra algoritmusa (jegyzet 13.1. algoritmus): a start csúcsból minden csúcsba vezető legrövidebb út hossza.
        /// </summary>
        // ALAPÖTLET: mindig azt a még fel nem dolgozott csúcsot vesszük ki, amelyik a legközelebb van a starthoz.
        //   Az ő távolsága már végleges (negatív él nincs, kerülővel nem lehet rövidebb). A szomszédain
        //   megnézzük, nem rövidebb-e rajta keresztül az út, mint az eddig ismert.
        // MIÉRT CSAK L-ET ADUNK VISSZA: a feladat csak a hosszakat kéri. A P (előző csúcsok) is készül,
        //   ahogy a jegyzetben, abból lehetne visszafejteni magát az utat.
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            Szotar<V, float> L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            // MIÉRT x < y A "NAGYOBB PRIORITÁS": a kupacunk a legnagyobb prioritásút adja ki, nekünk viszont
            //   a legkisebb távolságú kell, ezért a kisebb L érték számít nagyobb prioritásnak.
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => L.Kiolvas(x) < L.Kiolvas(y));

            g.Csucsok.Bejar(x =>                    // ciklus ∀ x ∈ g.Csúcsok
            {
                L.Beir(x, float.PositiveInfinity);  // L[x] ← ∞ (még nem ismerünk utat)
                // P[x] ← ø: generikus V-hez (pl. int) nincs "üres" érték, ezért P-be csak akkor írunk,
                //   amikor ténylegesen találunk előző csúcsot.
                S.Sorba(x);
            });

            L.Beir(start, 0);                       // L[start] ← 0
            // MIÉRT Frissit: a start prioritása megváltozott, miután már a sorban volt, ezért a kupacot
            //   rendbe kell tenni (a jegyzet megjegyzése: "lehet, hogy S-t frissíteni kell").
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();                   // a legkisebb távolságú csúcs kivétele
                g.Szomszedai(u).Bejar(x =>
                {
                    // MIÉRT EZ A FELTÉTEL: ha u-n keresztül (u távolsága + az u->x él) rövidebb az út x-be,
                    //   mint az eddig ismert, akkor ezt az utat jegyezzük meg. Az ∞ miatt az első talált út
                    //   mindig jobb lesz.
                    if (L.Kiolvas(u) + g.Suly(u, x) < L.Kiolvas(x))
                    {
                        L.Beir(x, L.Kiolvas(u) + g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);               // x prioritása nőtt (kisebb lett a távolsága)
                    }
                });
            }
            return L;
        }
    }

    /// <summary>Minimális feszítőfa keresése (jegyzet 13.3.).</summary>
    public static class FeszitofaKereses
    {
        /// <summary>
        /// Prim algoritmusa (jegyzet 13.3. algoritmus). Az eredmény: melyik csúcsot melyik csúcson át kötöttük be a fába.
        /// </summary>
        // ALAPÖTLET: ugyanaz, mint a Dijkstra, csak a K[x] nem a teljes út hossza, hanem annak az egy élnek
        //   a súlya, amivel x-et be tudjuk kötni az eddig felépített fába.
        // MIÉRT where V : IComparable<V>: a sorban lévő csúcsokat egy FaHalmaz-ban is számon tartjuk.
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable<V>
        {
            Szotar<V, float> K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => K.Kiolvas(x) < K.Kiolvas(y));
            // MIÉRT KELL KÜLÖN HALMAZ: a pszeudokód "x ∈ S" feltételét a prioritásos sorunk nem tudja
            //   ellenőrizni, ezért egy halmazban is vezetjük, mi van éppen a sorban (a feladat is ezt javasolja).
            Halmaz<V> sorban = new FaHalmaz<V>();

            g.Csucsok.Bejar(x =>
            {
                K.Beir(x, float.PositiveInfinity);  // K[x] ← ∞ (még nem tudjuk bekötni)
                S.Sorba(x);
                sorban.Beszur(x);
            });

            K.Beir(start, 0);                       // a start a fa gyökere, "ingyen" bekötjük
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();
                sorban.Torol(u);                    // u bekötése innentől végleges
                g.Szomszedai(u).Bejar(x =>
                {
                    // MIÉRT x ∈ S: a már kivett csúcs bekötése végleges, azt nem írhatjuk felül.
                    // MIÉRT CSAK g.Suly(u, x) (és nem L[u] + súly, mint a Dijkstrában): itt nem utat keresünk,
                    //   csak azt, hogy x-et melyik éllel a legolcsóbb a fához kötni.
                    if (sorban.Eleme(x) && g.Suly(u, x) < K.Kiolvas(x))
                    {
                        K.Beir(x, g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);
                    }
                });
            }
            return P;
        }

        /// <summary>
        /// Kruskal algoritmusa (jegyzet 13.4. algoritmus). Az eredmény: a minimális feszítőfa élei.
        /// </summary>
        // ALAPÖTLET: az éleket súly szerint növekvő sorrendben nézzük. Egy élt akkor veszünk fel, ha két
        //   különböző komponenst köt össze (különben kört csinálna), majd a két komponenst összevonjuk.
        // MIÉRT NINCS start PARAMÉTER: a feladatleírás említ egyet, de a jegyzet algoritmusa és a tanszéki
        //   teszt is start nélkül hívja (a Kruskalnak nincs is szüksége kezdőpontra).
        // MIÉRT where E : ... IComparable<E>: a feszítőfa éleit FaHalmaz-ban gyűjtjük.
        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g)
            where E : SulyozottGrafEl<V>, IComparable<E>
        {
            // H[x] = annak a halmaznak (komponensnek) az azonosítója, amelyikben az x csúcs van.
            // MIÉRT SZÓTÁR ÉS NEM VALÓDI HALMAZOK: a jegyzet is így javasolja: elég csúcsonként egy
            //   azonosító, így a "Tartalmazó-Halmaz" csak egy kiolvasás.
            Szotar<V, int> H = new HasitoSzotarTulcsordulasiTerulettel<V, int>(g.CsucsokSzama);
            // MIÉRT x.Suly < y.Suly: a legkisebb súlyú élt akarjuk elsőként kivenni.
            PrioritasosSor<E> S = new KupacPrioritasosSor<E>(g.ElekSzama, (x, y) => x.Suly < y.Suly);
            Halmaz<E> A = new FaHalmaz<E>();

            int azonosito = 0;
            g.Csucsok.Bejar(x =>                    // Halmaz-Létrehozás(x): minden csúcs külön halmaz
            {
                H.Beir(x, azonosito);
                azonosito++;
            });

            g.Elek.Bejar(e => S.Sorba(e));          // minden él a prioritási sorba

            while (!S.Ures)
            {
                E e = S.Sorbol();                   // a legkisebb súlyú él
                int hu = H.Kiolvas(e.Honnan);
                int hv = H.Kiolvas(e.Hova);
                // MIÉRT KÜLÖNBÖZŐ HALMAZ KELL: ha a két végpont már egy komponensben van, az él kört zárna.
                if (hu != hv)
                {
                    A.Beszur(e);
                    // Halmaz-összevonás: minden csúcs, ami a hv halmazban volt, átkerül a hu-ba.
                    g.Csucsok.Bejar(x =>
                    {
                        if (H.Kiolvas(x) == hv)
                        {
                            H.Beir(x, hu);
                        }
                    });
                }
            }
            return A;
        }
    }
}
