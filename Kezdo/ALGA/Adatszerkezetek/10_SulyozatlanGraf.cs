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
    }
}
