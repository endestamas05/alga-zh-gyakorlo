using System;

namespace OE.ALGA.Optimalizalas
{
    /// <summary>
    /// A 0-1 hátizsák probléma adatai és segédműveletei (jegyzet 8.1.2.).
    /// n tárgy van, mindegyiknek súlya (w) és értéke (p); a zsákba legfeljebb Wmax súly fér.
    /// Egy pakolás egy n hosszú logikai tömb: pakolas[i] = igaz, ha az i. tárgy a zsákban van.
    /// </summary>
    public class HatizsakProblema
    {
        /// <summary>A tárgyak száma.</summary>
        public int n { get; }

        /// <summary>A hátizsák mérete (a belepakolható maximális összsúly).</summary>
        public int Wmax { get; }

        /// <summary>A tárgyak súlyai (n elemű).</summary>
        public int[] w { get; }

        /// <summary>A tárgyak értékei (n elemű).</summary>
        public float[] p { get; }

        // MIÉRT CSAK get: a feladat csak olvasható tulajdonságokat kér; a probléma adatai
        //   létrehozás után nem változhatnak, ezért csak a konstruktor adhat nekik értéket.
        /// <summary>Létrehozza a problémát a megadott adatokkal.</summary>
        public HatizsakProblema(int n, int Wmax, int[] w, float[] p)
        {
            this.n = n;
            this.Wmax = Wmax;
            this.w = w;
            this.p = p;
        }

        /// <summary>A pakolásban lévő tárgyak összsúlya (jegyzet 8.2. algoritmus).</summary>
        /// <param name="pakolas">n elemű logikai tömb, igaz = a tárgy a zsákban van.</param>
        public int OsszSuly(bool[] pakolas)
        {
            int osszeg = 0;
            // MIÉRT n-ig és nem pakolas.Length-ig: a tárgyak száma n, csak az első n elem
            //   tartozik tárgyhoz (a teszt n = 0 mellett is 6 elemű tömböt ad át, ott 0 a helyes eredmény).
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    osszeg += w[i];
                }
            }
            return osszeg;
        }

        /// <summary>A pakolásban lévő tárgyak összértéke (jegyzet 8.1. algoritmus).</summary>
        /// <param name="pakolas">n elemű logikai tömb, igaz = a tárgy a zsákban van.</param>
        public float OsszErtek(bool[] pakolas)
        {
            float osszeg = 0;
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    osszeg += p[i];
                }
            }
            return osszeg;
        }

        /// <summary>Igaz, ha a pakolás belefér a zsákba (összsúlya ≤ Wmax).</summary>
        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= Wmax;
        }
    }

    /// <summary>
    /// Általános "nyers erő" optimalizáló (jegyzet 8.3. algoritmus): az összes (m darab)
    /// lehetséges megoldást előállítja, és a legjobb jóságút választja ki.
    /// </summary>
    /// <typeparam name="T">Egy lehetséges megoldás típusa.</typeparam>
    public class NyersEro<T>
    {
        private int m;                          // lehetséges megoldások száma
        private Func<int, T> generator;         // i -> az i. lehetséges megoldás (i = 1..m)
        private Func<T, float> josag;           // megoldás -> mennyire jó (nagyobb = jobb)

        /// <summary>Az optimalizálás során végzett összehasonlítások száma.</summary>
        // MIÉRT private set: kívülről csak olvasható, értéket csak az OptimalisMegoldas ad neki.
        public int LepesSzam { get; private set; }

        // MIÉRT FÜGGVÉNYEKET KAP: a nyers erő módszer független a konkrét feladattól.
        //   A feladatot a generátor (mik a jelöltek) és a jóság (melyik a jobb) írja le,
        //   így ugyanez az osztály hátizsákra, tömb maximumra vagy bármi másra használható.
        /// <summary>Létrehozza az optimalizálót.</summary>
        /// <param name="m">A lehetséges megoldások száma.</param>
        /// <param name="generator">Visszaadja az i. lehetséges megoldást (1-től számozva).</param>
        /// <param name="josag">Megadja egy megoldás jóságát.</param>
        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }

        /// <summary>Végignézi mind az m megoldást, és visszaad egy optimálisat (jegyzet 8.3. algoritmus).</summary>
        public T OptimalisMegoldas()
        {
            LepesSzam = 0;

            // MIÉRT generator(1)-gyel indul: kell egy kiinduló "eddigi legjobb", amihez a többit
            //   hasonlítjuk (maximumkiválasztás tétele). Az első jelölt erre pont jó.
            T o = generator(1);

            // MIÉRT 2-től: az 1. jelölt már az o-ban van, azt nem kell önmagával összehasonlítani.
            //   Ezért m jelöltnél m-1 összehasonlítás történik (pl. 6 elemnél 5 lépés).
            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);
                LepesSzam++;

                // MIÉRT > és nem >=: egyenlő jóságnál az elsőként talált megoldás marad,
                //   ahogy a jegyzet algoritmusában is.
                if (josag(x) > josag(o))
                {
                    o = x;
                }
            }
            return o;
        }
    }

    /// <summary>
    /// A 0-1 hátizsák probléma megoldása a NyersEro osztállyal (jegyzet 8.4.-8.5. algoritmus).
    /// </summary>
    public class NyersEroHatizsakPakolas
    {
        private HatizsakProblema problema;

        /// <summary>Az utolsó optimalizálás összehasonlításainak száma.</summary>
        public int LepesSzam { get; private set; }

        /// <summary>Létrehozza a megoldót a megadott problémához.</summary>
        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        /// <summary>
        /// Visszaadja az i. lehetséges pakolást (jegyzet 8.4. algoritmus). i = 1..2^n.
        /// </summary>
        // ÖTLET: minden tárgyról igen/nem döntés van, ez pont egy n bites bináris szám.
        //   Az (i-1) kettes számrendszerbeli alakjának j. bitje mondja meg, hogy a j. tárgy a zsákban van-e.
        //   Pl. n = 3, i-1 = 5 = 101 (bin) -> 0. és 2. tárgy benne, 1. nem.
        public bool[] Generator(int i)
        {
            // MIÉRT i-1: a feladat szerint a generátor 1-től számoz, de a pakolásokat a
            //   0..2^n-1 számok bitjei adják (0 = üres zsák), ezért eggyel visszatolunk.
            int szam = i - 1;
            bool[] K = new bool[problema.n];
            for (int j = 0; j < problema.n; j++)
            {
                // MIÉRT (szam / 2^j) % 2: a 2^j-vel osztás "lecsúsztatja" a j. bitet a legalsó helyre,
                //   a % 2 pedig kiveszi ezt a legalsó bitet (0 vagy 1).
                //   (1 << j) = 2^j, csak gyorsabban számolva.
                K[j] = (szam / (1 << j)) % 2 == 1;
            }
            return K;
        }

        /// <summary>Egy pakolás jósága: érvénytelen esetén -1, különben az összértéke.</summary>
        // MIÉRT -1: a nyers erő csak a jóságot hasonlítja, nem tudja, mi az "érvényes".
        //   A -1 kisebb minden érvényes pakolás értékénél (azok ≥ 0), így túlsúlyos pakolás
        //   sosem lehet optimális, és az üres zsák (0) mindig jobb nála.
        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;
            }
            return problema.OsszErtek(pakolas);
        }

        /// <summary>Megkeresi az optimális pakolást a nyers erő módszerrel.</summary>
        public bool[] OptimalisMegoldas()
        {
            // MIÉRT 2^n (1 << n): n tárgy, mindegyik vagy benne van, vagy nem -> 2*2*...*2 = 2^n pakolás.
            // MIÉRT Generator és Josag név zárójel nélkül: magát a függvényt adjuk át (nem hívjuk meg),
            //   a NyersEro majd ő hívja meg őket a ciklusában.
            NyersEro<bool[]> megoldo = new NyersEro<bool[]>(1 << problema.n, Generator, Josag);
            bool[] optimalis = megoldo.OptimalisMegoldas();

            // MIÉRT ELMENTJÜK: a megoldo objektum a metódus végén megszűnik, a lépésszámot
            //   csak így tudjuk kívülről lekérdezni.
            LepesSzam = megoldo.LepesSzam;
            return optimalis;
        }

        /// <summary>Az optimális pakolás összértéke.</summary>
        // MIÉRT HÍVJA AZ OptimalisMegoldas-t: önmagában is hívható (a teszt is így használja),
        //   ezért előbb ki kell számolni az optimális pakolást, és annak az értékét adjuk vissza.
        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }
}
