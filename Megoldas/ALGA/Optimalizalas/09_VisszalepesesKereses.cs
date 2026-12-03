using System;

namespace OE.ALGA.Optimalizalas
{
    /// <summary>
    /// Általános visszalépéses keresésen alapuló optimalizálás
    /// (jegyzet 10.10. algoritmus: "Optimális megoldást visszaadó visszalépéses keresés").
    /// </summary>
    /// <typeparam name="T">Egy részmegoldás típusa; a teljes megoldás egy T[] tömb (szintenként egy elem).</typeparam>
    // ALAPÖTLET: a feladatot n részfeladatra (szintre) bontjuk. Minden szinten végigpróbáljuk a
    //   lehetséges részmegoldásokat; ha egy választható, rögzítjük és továbblépünk a következő szintre.
    //   Ha egy szinten elfogynak a lehetőségek, a rekurzió visszatér = visszalépünk az előző szintre.
    //   Optimalizálásnál az első teljes megoldás után sem állunk meg, hanem a legjobbat keressük.
    public class VisszalepesesOptimalizacio<T>
    {
        // MIÉRT protected (és nem private): a SzetvalasztasEsKorlatozasOptimalizacio leszármazott
        //   felülírja a Backtrack-et, és ehhez el kell érnie ezeket a mezőket.
        protected int n;                            // szintek (részfeladatok) száma
        protected int[] M;                          // M[szint] = hány részmegoldás van az adott szinten
        protected T[,] R;                           // R[szint, i] = az adott szint i. részmegoldása
        protected Func<int, T, bool> ft;            // ft(szint, r): r önmagában választható-e ezen a szinten
        protected Func<int, T, T[], bool> fk;       // fk(szint, r, E): r választható-e az eddigi E választások mellett
        protected Func<T[], float> josag;           // egy teljes megoldás értéke (nagyobb = jobb)

        /// <summary>A Backtrack során végzett próbálkozások száma.</summary>
        // MIÉRT protected set: kívülről csak olvasható, de a leszármazott Backtrack-je is növeli.
        public int LepesSzam { get; protected set; }

        /// <summary>Létrehozza az optimalizálót a feladatot leíró adatokkal és függvényekkel.</summary>
        // MIÉRT FÜGGVÉNYEKET KAP: maga a keresési algoritmus minden feladatnál ugyanaz,
        //   csak a bemenet (n, M, R) és a feltételek (ft, fk, josag) változnak.
        public VisszalepesesOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft,
                                         Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            this.M = M;
            this.R = R;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        /// <summary>
        /// Rekurzív visszalépéses keresés egy szinten (jegyzet 10.10. algoritmus).
        /// A szinteket itt 0-tól számozzuk, ezért az utolsó szint n-1 (a jegyzetben 1..n).
        /// </summary>
        /// <param name="szint">Az aktuálisan vizsgált szint.</param>
        /// <param name="E">Az eddig választott részmegoldások (ezt töltjük ki menet közben).</param>
        /// <param name="van">Találtunk-e már teljes megoldást.</param>
        /// <param name="O">Az eddigi legjobb teljes megoldás.</param>
        // MIÉRT ref A van-NÁL: a jegyzetben "címszerint" adjuk át, vagyis a rekurzív hívásban beállított
        //   értéket a hívónak is látnia kell. A bool értéktípus, ezért ehhez ref kell.
        //   Az E és O tömbök referenciatípusok, azokat a hívott metódus ref nélkül is módosítja.
        protected virtual void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;
            // MIÉRT NINCS "¬van" A FELTÉTELBEN: az alap backtrack az első megoldásnál leállna, de
            //   optimumot keresünk, ezért minden lehetőséget végig kell nézni (jegyzet 10.10.).
            while (i < M[szint])
            {
                i++;
                LepesSzam++;                        // minden kipróbált részmegoldás egy próbálkozás

                // MIÉRT R[szint, i - 1]: a jegyzetben i 1..M[szint], a C# tömb viszont 0-tól indexel.
                // MIÉRT KÉT FELTÉTEL: ft azt nézi, hogy r egyáltalán szóba jöhet-e ezen a szinten,
                //   fk azt, hogy nem ütközik-e az előző szinteken már választottakkal.
                if (ft(szint, R[szint, i - 1]))
                {
                    if (fk(szint, R[szint, i - 1], E))
                    {
                        E[szint] = R[szint, i - 1];     // rögzítjük a részmegoldást

                        // MIÉRT n - 1: a szinteket 0-tól számozzuk, így az utolsó szint n-1 (a jegyzetben n).
                        if (szint == n - 1)
                        {
                            // Utolsó szint = teljes megoldás. MIÉRT ¬van: ha ez az első megoldás, nincs mihez
                            //   hasonlítani, ezért mindenképp ez lesz az eddigi legjobb.
                            if (!van || josag(E) > josag(O))
                            {
                                // MIÉRT MÁSOLÁS ÉS NEM O = E: az E tömböt a keresés tovább módosítja,
                                //   egy egyszerű értékadás után O is vele változna (ugyanarra a tömbre mutatna).
                                Array.Copy(E, O, n);
                            }
                            van = true;
                        }
                        else
                        {
                            // Még nem értünk a végére -> a következő szint részfeladatát oldjuk meg.
                            // Ha ott nem talál folytatást, a hívás visszatér, és itt próbáljuk a következő i-t.
                            Backtrack(szint + 1, E, ref van, O);
                        }
                    }
                }
            }
        }

        /// <summary>Lefuttatja a keresést, és visszaad egy optimális megoldást.</summary>
        public T[] OptimalisMegoldas()
        {
            LepesSzam = 0;
            T[] E = new T[n];
            T[] O = new T[n];
            bool van = false;

            // MIÉRT A FELTÉTEL: 0 szintnél nincs mit keresni, és M[0] nem is létezne (túlcímzés).
            if (n > 0)
            {
                Backtrack(0, E, ref van, O);        // a keresés a legelső szinttől indul
            }
            return O;
        }
    }

    /// <summary>A 0-1 hátizsák probléma megoldása visszalépéses kereséssel (jegyzet 10.11. algoritmus).</summary>
    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;

        /// <summary>Az utolsó optimalizálás próbálkozásainak száma.</summary>
        public int LepesSzam { get; protected set; }

        /// <summary>Létrehozza a megoldót a megadott problémához.</summary>
        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        /// <summary>Előállítja a keresés bemenetét: n szint, mindegyiken 2 lehetőség (igaz / hamis).</summary>
        // MIÉRT ÍGY: minden tárgy egy szint, és ott egyetlen döntés van: berakjuk (igaz) vagy nem (hamis).
        //   MIÉRT ELŐSZÖR AZ igaz: így gyorsabban jutunk jó (sok tárgyat tartalmazó) pakoláshoz.
        protected void BemenetKeszites(out int[] M, out bool[,] R)
        {
            M = new int[problema.n];
            R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }
        }

        /// <summary>fk: a szint. tárgyról hozott r döntés mellett belefér-e minden a zsákba.</summary>
        // MIÉRT CSAK AZ ELSŐ szint DARAB ELEMET NÉZZÜK: az E tömb későbbi elemei még nem eldöntött
        //   (vagy egy korábbi próbálkozásból ottmaradt) értékek, azok nem számíthatnak bele.
        protected bool Fk(int szint, bool r, bool[] E)
        {
            int suly = 0;
            for (int i = 0; i < szint; i++)
            {
                if (E[i])
                {
                    suly += problema.w[i];
                }
            }
            if (r)
            {
                suly += problema.w[szint];          // ha most berakjuk, az ő súlya is számít
            }
            return suly <= problema.Wmax;
        }

        /// <summary>Megkeresi az optimális pakolást visszalépéses kereséssel.</summary>
        public virtual bool[] OptimalisMegoldas()
        {
            BemenetKeszites(out int[] M, out bool[,] R);

            VisszalepesesOptimalizacio<bool> opt = new VisszalepesesOptimalizacio<bool>(
                problema.n, M, R,
                (szint, r) => true,                 // MIÉRT MINDIG IGAZ: bármelyik tárgyat önmagában be lehet rakni vagy ki lehet hagyni
                Fk,                                 // a korlát a zsák kapacitása
                E => problema.OsszErtek(E));        // a pakolás jósága az összértéke

            bool[] O = opt.OptimalisMegoldas();
            // MIÉRT ELMENTJÜK: az opt objektum a metódus végén megszűnik, a lépésszám csak így marad meg.
            LepesSzam = opt.LepesSzam;
            return O;
        }

        /// <summary>Az optimális pakolás összértéke.</summary>
        public float OptimalisErtek()
        {
            // MIÉRT HÍVJA AZ OptimalisMegoldas-t: önmagában is hívható, ezért előbb ki kell számolni a pakolást.
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    /// <summary>
    /// Visszalépéses optimalizálás szétválasztás és korlátozás kiegészítéssel (jegyzet 10.13. algoritmus).
    /// </summary>
    // ALAPÖTLET: mielőtt lelépnénk a következő szintre, megbecsüljük, hogy azon az ágon mennyi
    //   lehet még a legjobb elérhető érték. Ha még a becsült legjobb sem jobb az eddigi optimumnál,
    //   azt az egész ágat kihagyjuk (levágjuk), így sok felesleges lépést megspórolunk.
    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        // fb(szint, E): felső becslés arra, hogy a szint utáni részfeladatokból MÉG mennyi érték jöhet.
        protected Func<int, T[], float> fb;

        /// <summary>Létrehozza az optimalizálót; az ős mezői mellett az fb becslő függvényt is megkapja.</summary>
        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft,
                                                     Func<int, T, T[], bool> fk, Func<T[], float> josag,
                                                     Func<int, T[], float> fb)
            : base(n, M, R, ft, fk, josag)
        {
            this.fb = fb;
        }

        /// <summary>A Backtrack, kiegészítve a felső becslésen alapuló vágással (jegyzet 10.13. algoritmus).</summary>
        protected override void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                i++;
                LepesSzam++;
                if (ft(szint, R[szint, i - 1]))
                {
                    if (fk(szint, R[szint, i - 1], E))
                    {
                        E[szint] = R[szint, i - 1];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                Array.Copy(E, O, n);
                            }
                            van = true;
                        }
                        else
                        {
                            // EZ AZ EGYETLEN ÚJ FELTÉTEL AZ ŐSHÖZ KÉPEST (jegyzet 10.13. algoritmus 14. sora).
                            // MIÉRT josag(E) + fb(szint, E): az eddig rögzített rész értéke + amennyi a maradékból
                            //   legfeljebb még jöhet = ennyi az ágon elérhető legjobb. Ha ez sem nagyobb az eddigi
                            //   legjobbnál (josag(O)), ezen az ágon biztosan nincs jobb megoldás -> nem lépünk le.
                            if (josag(E) + fb(szint, E) > josag(O))
                            {
                                Backtrack(szint + 1, E, ref van, O);
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>A 0-1 hátizsák probléma megoldása szétválasztás és korlátozás technikával (jegyzet 10.14. algoritmus).</summary>
    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        /// <summary>Létrehozza a megoldót; a problémát továbbadja az ősnek.</summary>
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        /// <summary>fb: felső becslés a hátralévő tárgyakból még elérhető értékre (jegyzet 10.14. algoritmus).</summary>
        // MIÉRT EZ FELSŐ BECSLÉS: minden hátralévő tárgyat beszámolunk, amelyik ÖNMAGÁBAN még befér
        //   a maradék helyre. Valójában együtt nem biztos, hogy mind befér, tehát a tényleges érték
        //   ennél csak kevesebb lehet, több soha -> így biztosan nem vágunk le jó ágat.
        // MIÉRT OsszSuly(E): az E-ben a még el nem döntött elemek hamisak, így ez a már berakott tárgyak súlya.
        // MIÉRT i ← szint+1-től n-ig ÉS w[i - 1]: betűre a jegyzet ciklusa, ahol a tárgyak 1-től számozódnak,
        //   ezért a C# tömb indexe i - 1. Mivel nálunk a szint 0-tól indul, így az aktuális (szint.) tárgy is
        //   beleszámít: ez kicsit lazább becslés, de továbbra is felső becslés, tehát helyes.
        //   (A tanszéki teszt lépésszáma - 62 és 618 - pont erre a változatra jön ki.)
        protected float Fb(int szint, bool[] E)
        {
            float b = 0;
            for (int i = szint + 1; i <= problema.n; i++)
            {
                if (problema.OsszSuly(E) + problema.w[i - 1] <= problema.Wmax)
                {
                    b = b + problema.p[i - 1];
                }
            }
            return b;
        }

        /// <summary>Megkeresi az optimális pakolást szétválasztás és korlátozás technikával.</summary>
        // MIÉRT override: minden ugyanaz, mint az ősben, csak a keresést a vágást is végző
        //   SzetvalasztasEsKorlatozasOptimalizacio végzi, ami megkapja az Fb becslő függvényt is.
        public override bool[] OptimalisMegoldas()
        {
            BemenetKeszites(out int[] M, out bool[,] R);

            SzetvalasztasEsKorlatozasOptimalizacio<bool> opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(
                problema.n, M, R,
                (szint, r) => true,
                Fk,
                E => problema.OsszErtek(E),
                Fb);

            bool[] O = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;
            return O;
        }
    }
}
