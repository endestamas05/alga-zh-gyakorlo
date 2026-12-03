using System;

namespace OE.ALGA.Adatszerkezetek
{
    /// <summary>
    /// Egész számokkal azonosított csúcsok közötti irányított él (Honnan -> Hova).
    /// </summary>
    // MIÉRT IComparable: az éleket FaHalmaz-ban adjuk vissza, a bináris keresőfa pedig csak
    //   összehasonlítható elemeket tud tárolni (különben nem tudná, balra vagy jobbra tegye).
    public class EgeszGrafEl : GrafEl<int>, IComparable<EgeszGrafEl>
    {
        /// <summary>Az él kiinduló csúcsa.</summary>
        public int Honnan { get; }

        /// <summary>Az él végpontja.</summary>
        public int Hova { get; }

        /// <summary>Létrehoz egy élt a honnan csúcsból a hova csúcsba.</summary>
        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        /// <summary>
        /// Két él sorrendje: előbb a Honnan dönt, ha az egyenlő, akkor a Hova.
        /// </summary>
        // MIÉRT ÍGY: a feladat így írja elő. Ha mindkettő egyenlő, 0-t adunk -> a két él "ugyanaz",
        //   ezért a halmaz Eleme(new EgeszGrafEl(0, 1)) megtalálja a gráfban lévő (0, 1) élt,
        //   pedig az egy másik objektum.
        public int CompareTo(EgeszGrafEl? other)
        {
            if (other == null)
            {
                return 1;                           // C#-ban a null mindennél kisebbnek számít
            }
            if (Honnan != other.Honnan)
            {
                return Honnan.CompareTo(other.Honnan);
            }
            return Hova.CompareTo(other.Hova);
        }
    }

    /// <summary>
    /// Súlyozatlan, irányított gráf csúcsmátrixos (szomszédsági mátrixos) tárolással.
    /// A csúcsok a 0..n-1 egész számok.
    /// </summary>
    // ALAPÖTLET: egy n×n-es logikai mátrix, ahol M[i, j] = igaz, ha vezet él az i. csúcsból a j.-be.
    //   Előnye: az él létezése 1 lépésben eldönthető. Hátránya: n² helyet foglal akkor is, ha kevés az él.
    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        private int n;                              // csúcsok száma
        private bool[,] M;                          // csúcsmátrix: M[honnan, hova]

        /// <summary>Létrehoz egy n csúcsú, él nélküli gráfot.</summary>
        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            // MIÉRT NINCS FELTÖLTÉS: C#-ban az új bool tömb minden eleme eleve false, vagyis
            //   kezdetben egyik csúcs között sincs él, pont ahogy a feladat kéri.
            M = new bool[n, n];
        }

        /// <summary>A csúcsok száma.</summary>
        public int CsucsokSzama
        {
            get { return n; }
        }

        /// <summary>Az élek száma = az igaz értékek száma a mátrixban.</summary>
        // MIÉRT SZÁMOLJUK ÉS NEM TÁROLJUK: az élek számát nem tartjuk külön mezőben, ezért minden
        //   lekérdezéskor végignézzük a mátrixot. Minden igaz cella pontosan egy élt jelent.
        public int ElekSzama
        {
            get
            {
                int db = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            db++;
                        }
                    }
                }
                return db;
            }
        }

        /// <summary>A gráf összes csúcsa egy halmazban (0..n-1).</summary>
        // MIÉRT ELÉG A 0..n-1 SZÁMOKAT BERAKNI: a csúcsok azonosítói pont ezek a számok,
        //   külön csúcs-adatot nem tárolunk.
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

        /// <summary>A gráf összes éle egy halmazban.</summary>
        // MIÉRT A MÁTRIXBÓL ÁLLÍTJUK ELŐ: él-objektumokat nem tárolunk, csak a mátrixot. Ahol igaz
        //   van, ott létrehozzuk a megfelelő EgeszGrafEl-t (sor = Honnan, oszlop = Hova).
        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<EgeszGrafEl> elek = new FaHalmaz<EgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            elek.Beszur(new EgeszGrafEl(i, j));
                        }
                    }
                }
                return elek;
            }
        }

        /// <summary>Felvesz egy élt a honnan csúcsból a hova csúcsba.</summary>
        // MIÉRT CSAK EGY CELLA: a gráf irányított, ezért csak M[honnan, hova] lesz igaz,
        //   M[hova, honnan] nem (a teszt is ezt nézi: VezetEl(1, 0) hamis marad).
        public void UjEl(int honnan, int hova)
        {
            M[honnan, hova] = true;
        }

        /// <summary>Igaz, ha vezet él a honnan csúcsból a hova csúcsba.</summary>
        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova];                 // pont ezt tárolja a mátrix, 1 lépésben megvan
        }

        /// <summary>Azok a csúcsok, ahová vezet él a megadott csúcsból.</summary>
        // MIÉRT A csúcs SORÁT NÉZZÜK: a mátrix csúcs. sora mondja meg, hová mennek ki élek a csúcsból.
        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();
            for (int j = 0; j < n; j++)
            {
                if (M[csucs, j])
                {
                    szomszedok.Beszur(j);
                }
            }
            return szomszedok;
        }

        // ================= ZH GYAKORLÓ 10.1 =================

        private void CsucsEllenorzes(int csucs)
        {
            if (csucs < 0 || csucs >= n)
            {
                throw new HibasIndexKivetel();
            }
        }

        public int KiFok(int csucs)
        {
            CsucsEllenorzes(csucs);
            // MIÉRT a sort számoljuk: M[csucs, j] == igaz pontosan akkor, ha csucs -> j él van.
            int db = 0;
            for (int j = 0; j < n; j++)
            {
                if (M[csucs, j])
                {
                    db++;
                }
            }
            return db;
        }

        public int BeFok(int csucs)
        {
            CsucsEllenorzes(csucs);
            // MIÉRT az oszlopot: a befelé mutató élek az M[i, csucs] cellákban vannak.
            int db = 0;
            for (int i = 0; i < n; i++)
            {
                if (M[i, csucs])
                {
                    db++;
                }
            }
            return db;
        }

        public void ElTorol(int honnan, int hova)
        {
            if (!M[honnan, hova])
            {
                throw new NincsElKivetel();   // az ADT.cs-ben már létezik
            }
            M[honnan, hova] = false;
        }

        public void IranyitatlanUjEl(int a, int b)
        {
            // MIÉRT két él: irányított mátrixban az irányítatlan élet mindkét irányban fel kell venni.
            UjEl(a, b);
            UjEl(b, a);
        }

        // ================= ZH GYAKORLÓ 10.2 =================

        public bool OsszefuggoE()
        {
            if (n == 0)
            {
                return true;
            }
            int elert = 0;
            // MIÉRT explicit <int, EgeszGrafEl>: így a fordítónak nem kell kitalálnia a típusparamétereket.
            GrafBejarasok.SzelessegiBejaras<int, EgeszGrafEl>(this, 0, x => elert++);
            // MIÉRT elég a 0-ból indulni: irányítatlan gráfban, ha 0-ból minden elérhető,
            //   akkor bármely kettő között van út (a 0-n keresztül).
            return elert == n;
        }

        // ================= ZH GYAKORLÓ 10.4 =================

        public int KomponensekSzama()
        {
            bool[] elert = new bool[n];
            int db = 0;
            for (int i = 0; i < n; i++)
            {
                // MIÉRT csak az el nem értekből indulunk: minden új indulás egy új komponenst fedez fel,
                //   a bejárás pedig a teljes komponensét megjelöli.
                if (!elert[i])
                {
                    db++;
                    GrafBejarasok.MelysegiBejaras<int, EgeszGrafEl>(this, i, x => elert[x] = true);
                }
            }
            return db;
        }

        // ================= ZH GYAKORLÓ 10.5 =================

        // Állapotok a mélységi bejáráshoz: 0 = még nem látott, 1 = feldolgozás alatt, 2 = kész.
        public bool VanKor()
        {
            int[] allapot = new int[n];
            for (int i = 0; i < n; i++)
            {
                // MIÉRT minden csúcsból: a gráf nem biztos, hogy egy pontból bejárható.
                if (allapot[i] == 0 && KorKeres(i, allapot))
                {
                    return true;
                }
            }
            return false;
        }

        private bool KorKeres(int k, int[] allapot)
        {
            allapot[k] = 1;   // k most a rekurzió aktuális útján van
            for (int j = 0; j < n; j++)
            {
                if (M[k, j])
                {
                    // MIÉRT kör: j még az aktuális úton van, tehát innen visszajutottunk egy elődbe.
                    if (allapot[j] == 1)
                    {
                        return true;
                    }
                    // MIÉRT nem lépünk a 2-esekbe: azokat már teljesen átnéztük, onnan nem indul kör.
                    if (allapot[j] == 0 && KorKeres(j, allapot))
                    {
                        return true;
                    }
                }
            }
            allapot[k] = 2;   // k minden leszármazottja kész, lekerül az útról
            return false;
        }

        public int[] TopologikusSorrend()
        {
            if (VanKor())
            {
                throw new KorTalalhatoKivetel();
            }
            bool[] kesz = new bool[n];
            // MIÉRT verem: a mélységi bejárás akkor teszi bele a csúcsot, amikor minden utódja kész;
            //   a veremből kivéve így minden csúcs az utódai ELŐTT jön.
            LancoltVerem<int> verem = new LancoltVerem<int>();
            for (int i = 0; i < n; i++)
            {
                if (!kesz[i])
                {
                    TopologikusBejaras(i, kesz, verem);   // MIÉRT mindenhonnan: az izolált csúcsok se maradjanak ki
                }
            }
            int[] sorrend = new int[n];
            for (int i = 0; i < n; i++)
            {
                sorrend[i] = verem.Verembol();
            }
            return sorrend;
        }

        private void TopologikusBejaras(int k, bool[] kesz, LancoltVerem<int> verem)
        {
            kesz[k] = true;
            for (int j = 0; j < n; j++)
            {
                if (M[k, j] && !kesz[j])
                {
                    TopologikusBejaras(j, kesz, verem);
                }
            }
            verem.Verembe(k);   // az összes utód után kerül be, így kivételkor elé kerül
        }
    }

    // ZH GYAKORLÓ 10.5
    public class KorTalalhatoKivetel : Exception
    {
    }

    /// <summary>Gráfbejárások (jegyzet 12.3.).</summary>
    // MIÉRT KÜLÖN STATIKUS OSZTÁLY: a bejárások csak a Graf interfész publikus műveleteit
    //   (Szomszedai) használják, így bármilyen gráf-megvalósításon működnek.
    // MIÉRT where V : IComparable<V>: az elért csúcsokat FaHalmaz-ban gyűjtjük, az pedig csak
    //   összehasonlítható elemeket tud tárolni.
    public static class GrafBejarasok
    {
        /// <summary>Szélességi bejárás (jegyzet 12.1. algoritmus).</summary>
        /// <returns>A start csúcsból elért csúcsok halmaza.</returns>
        // ALAPÖTLET: előbb a starthoz legközelebbi csúcsokat dolgozzuk fel, aztán a 2 élnyire lévőket, stb.
        //   Ezt egy SOR biztosítja: amit előbb értünk el, azt dolgozzuk fel előbb (FIFO).
        public static Halmaz<V> SzelessegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet)
            where V : IComparable<V>
        {
            Sor<V> S = new LancoltSor<V>();         // elért, de még fel nem dolgozott csúcsok
            Halmaz<V> F = new FaHalmaz<V>();        // az összes eddig elért csúcs

            S.Sorba(start);                         // S ⇐ start
            F.Beszur(start);                        // F ← {start}

            while (!S.Ures)                         // ciklus amíg S ≠ ø
            {
                V k = S.Sorbol();                   // k ⇐ S
                muvelet(k);

                // ciklus ∀ x ∈ g.Szomszédai(k)
                // MIÉRT Bejar ÉS LAMBDA: a halmazon nem tudunk indexelni, a Bejar minden elemére
                //   meghívja a megadott műveletet. A lambda így a pszeudokód belső ciklusmagja.
                g.Szomszedai(k).Bejar(x =>
                {
                    // MIÉRT AZ F-ET NÉZZÜK: ha x-et már elértük, már a sorban van vagy fel is dolgoztuk.
                    //   Enélkül egy csúcs többször is sorra kerülne, és körös gráfban végtelen ciklus lenne.
                    if (!F.Eleme(x))
                    {
                        S.Sorba(x);                 // S ⇐ x
                        // MIÉRT MÁR ITT RAKJUK F-BE (és nem feldolgozáskor): így ha egy másik csúcsnak
                        //   is szomszédja, nem kerül be még egyszer a sorba.
                        F.Beszur(x);                // F ← F ∪ {x}
                    }
                });
            }
            return F;
        }

        /// <summary>Mélységi bejárás (jegyzet 12.2. algoritmus, indító függvény).</summary>
        /// <returns>A start csúcsból elért csúcsok halmaza.</returns>
        // MIÉRT KÜLÖN INDÍTÓ FÜGGVÉNY: a rekurziónak kell egy közös F halmaz, amit itt hozunk
        //   létre üresen, és minden rekurzív hívás ugyanebbe gyűjt.
        public static Halmaz<V> MelysegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet)
            where V : IComparable<V>
        {
            Halmaz<V> F = new FaHalmaz<V>();        // F ← ø
            MelysegiBejarasRekurzio(g, start, F, muvelet);
            return F;
        }

        /// <summary>A mélységi bejárás rekurzív része (jegyzet 12.2. algoritmus).</summary>
        // ALAPÖTLET: egy úton addig megyünk előre, amíg lehet; ha egy csúcsnak nincs új szomszédja,
        //   a rekurzió visszatér, és az előző csúcs következő szomszédjával folytatjuk.
        //   (A sor helyett itt a rekurzió hívási verme jegyzi meg a bejárt utat.)
        // MIÉRT NEM KELL ref AZ F-HEZ: a jegyzetben "címszerint" adjuk át, de a halmaz objektum
        //   (referenciatípus), így minden hívás ugyanazt a halmazt bővíti ref nélkül is.
        public static void MelysegiBejarasRekurzio<V, E>(Graf<V, E> g, V k, Halmaz<V> F, Action<V> muvelet)
        {
            // MIÉRT ELŐBB AZ F-BE: ha a gráfban kör van, a szomszédok között visszajuthatunk k-ba,
            //   és ha k még nem lenne F-ben, újra belelépnénk -> végtelen rekurzió.
            F.Beszur(k);                            // F ← F ∪ {k}
            muvelet(k);

            g.Szomszedai(k).Bejar(x =>              // ciklus ∀ x ∈ g.Szomszédai(k)
            {
                if (!F.Eleme(x))
                {
                    // MIÉRT AZONNAL HÍVJUK (és nem tesszük sorba): ez a mélységi bejárás lényege,
                    //   az új csúcsra rögtön átlépünk, és onnan haladunk tovább.
                    MelysegiBejarasRekurzio(g, x, F, muvelet);
                }
            });
        }

        // ================= ZH GYAKORLÓ 10.2 =================

        public static bool Elerheto<V, E>(Graf<V, E> g, V honnan, V hova) where V : IComparable<V>
        {
            // MIÉRT a visszaadott halmaz: a SzelessegiBejaras az összes elért csúcsot visszaadja,
            //   így elég megnézni, benne van-e a cél. A művelet itt üres, nincs mit csinálni a csúcsokkal.
            Halmaz<V> elert = SzelessegiBejaras(g, honnan, x => { });
            return elert.Eleme(hova);
        }

        public static int ElertCsucsokSzama<V, E>(Graf<V, E> g, V start) where V : IComparable<V>
        {
            int db = 0;
            // MIÉRT lambda számlálóval: a Halmaz interfésznek nincs elemszáma, de a bejárás
            //   minden elért csúcsra pontosan egyszer hívja a műveletet.
            MelysegiBejaras(g, start, x => db++);
            return db;
        }

        // ================= ZH GYAKORLÓ 10.3 =================

        public static int[] Tavolsagok(CsucsmatrixSulyozatlanEgeszGraf g, int start)
        {
            int n = g.CsucsokSzama;
            int[] d = new int[n];
            for (int i = 0; i < n; i++)
            {
                d[i] = -1;   // MIÉRT -1: jelzi az "még nem láttuk / elérhetetlen" állapotot (a látott halmaz helyett)
            }
            d[start] = 0;
            Sor<int> S = new LancoltSor<int>();
            S.Sorba(start);
            // MIÉRT szélességi bejárás: szintenként halad, ezért amikor először látunk egy csúcsot,
            //   az pont a legkevesebb élből álló úton történik.
            while (!S.Ures)
            {
                int k = S.Sorbol();
                g.Szomszedai(k).Bejar(x =>
                {
                    if (d[x] == -1)
                    {
                        d[x] = d[k] + 1;
                        S.Sorba(x);
                    }
                });
            }
            return d;
        }

        public static int Excentricitas(CsucsmatrixSulyozatlanEgeszGraf g, int start)
        {
            int[] d = Tavolsagok(g, start);
            int max = 0;
            for (int i = 0; i < d.Length; i++)
            {
                if (d[i] > max)   // MIÉRT így: a -1-es (elérhetetlen) csúcsok sosem lesznek a maximum
                {
                    max = d[i];
                }
            }
            return max;
        }

        // ================= ZH GYAKORLÓ 10.4 =================

        public static LancoltLista<int> LegrovidebbUt(CsucsmatrixSulyozatlanEgeszGraf g, int honnan, int hova)
        {
            int n = g.CsucsokSzama;
            int[] elod = new int[n];
            bool[] latott = new bool[n];
            for (int i = 0; i < n; i++)
            {
                elod[i] = -1;
            }
            latott[honnan] = true;
            Sor<int> S = new LancoltSor<int>();
            S.Sorba(honnan);
            while (!S.Ures)
            {
                int k = S.Sorbol();
                g.Szomszedai(k).Bejar(x =>
                {
                    if (!latott[x])
                    {
                        latott[x] = true;
                        elod[x] = k;   // MIÉRT: x-et először k-ból értük el, ez a legrövidebb úton az előzője
                        S.Sorba(x);
                    }
                });
            }
            LancoltLista<int> ut = new LancoltLista<int>();
            if (!latott[hova])
            {
                return ut;   // nincs út: üres lista
            }
            // MIÉRT a lista elejére szúrunk: az elődökön visszafelé lépünk (hova -> honnan),
            //   így az elejére szúrással lesz az eredmény honnan -> hova sorrendű.
            for (int v = hova; v != -1; v = elod[v])
            {
                ut.Beszur(0, v);
            }
            return ut;
        }
    }
}
