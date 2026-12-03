using System;

namespace OE.ALGA.Optimalizalas
{
    /// <summary>
    /// A 0-1 hátizsák probléma megoldása dinamikus programozással, táblázatos módszerrel
    /// (jegyzet 9.3.3.-9.3.4., 9.6. és 9.7. algoritmus).
    /// </summary>
    // ALAPÖTLET: F[t, h] = az első t tárgyból, h szabad helyen elérhető legjobb összérték.
    //   Ezt alulról felfelé, kis részfeladatokból töltjük ki, így minden részeredményt csak egyszer
    //   számolunk ki (a nyers erő 2^n lépése helyett csak n * Wmax lépés kell).
    public class DinamikusHatizsakPakolas
    {
        private HatizsakProblema problema;

        /// <summary>A táblázat kitöltésekor kiszámolt cellák száma.</summary>
        public int LepesSzam { get; private set; }

        /// <summary>Létrehozza a megoldót a megadott problémához.</summary>
        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        /// <summary>Kitölti az (n+1)×(Wmax+1) méretű F táblázatot (jegyzet 9.6. algoritmus).</summary>
        /// <returns>A kitöltött táblázat; F[n, Wmax] az optimális összérték.</returns>
        private float[,] TablazatFeltoltes()
        {
            int n = problema.n;
            int Wmax = problema.Wmax;

            // MIÉRT (n+1)×(Wmax+1): a 0. sor (0 tárgy) és a 0. oszlop (0 szabad hely) is kell,
            //   ezek a triviális esetek, ezért itt a jegyzet is kivételesen 0-tól indexel.
            float[,] F = new float[n + 1, Wmax + 1];
            LepesSzam = 0;

            // MIÉRT 0 A 0. OSZLOP: ha nincs szabad hely, semmit nem tudunk berakni -> érték 0.
            for (int t = 0; t <= n; t++)
            {
                F[t, 0] = 0;
            }
            // MIÉRT 0 A 0. SOR: ha nincs tárgy, akármekkora a zsák, az érték 0.
            // (C#-ban az új tömb eleve 0-kal van tele, de a jegyzet algoritmusa így írja, és így érthetőbb.)
            for (int h = 1; h <= Wmax; h++)
            {
                F[0, h] = 0;
            }

            // MIÉRT EBBEN A SORRENDBEN: F[t, h]-hoz csak a t-1. sor kell (F[t-1, h] és F[t-1, h-wt]),
            //   ezért soronként haladva mindig csak már kiszámolt cellákat használunk.
            for (int t = 1; t <= n; t++)
            {
                // MIÉRT t-1: a jegyzetben a tárgyak 1-től számozódnak, a w és p tömb viszont 0-tól.
                int wt = problema.w[t - 1];
                float pt = problema.p[t - 1];

                for (int h = 1; h <= Wmax; h++)
                {
                    LepesSzam++;
                    if (h >= wt)
                    {
                        // Belefér a t. tárgy -> két lehetőség, a jobbikat választjuk:
                        //   NEM rakjuk be: az első t-1 tárgy ugyanennyi helyen  -> F[t-1, h]
                        //   BERAKJUK: értéke pt, a maradék h-wt helyen pedig az első t-1 tárgy legjobbja
                        F[t, h] = Math.Max(F[t - 1, h], F[t - 1, h - wt] + pt);
                    }
                    else
                    {
                        // Nem fér be a t. tárgy -> az eredmény ugyanaz, mintha nem is lenne.
                        F[t, h] = F[t - 1, h];
                    }
                }
            }
            return F;
        }

        /// <summary>Az optimális pakolás összértéke (a táblázat jobb alsó cellája).</summary>
        public float OptimalisErtek()
        {
            float[,] F = TablazatFeltoltes();
            // MIÉRT F[n, Wmax]: ez az "összes tárgy, teljes zsák" részfeladat, vagyis maga a feladat.
            return F[problema.n, problema.Wmax];
        }

        /// <summary>
        /// Visszafejt egy optimális pakolást a kitöltött táblázatból (jegyzet 9.7. algoritmus).
        /// </summary>
        public bool[] OptimalisMegoldas()
        {
            float[,] F = TablazatFeltoltes();

            bool[] O = new bool[problema.n];   // kezdetben minden hamis = egyik tárgy sincs a zsákban
            int t = problema.n;
            int h = problema.Wmax;

            // MIÉRT A JOBB ALSÓ SAROKBÓL INDULUNK VISSZAFELÉ: ott van a teljes optimum, és lépésenként
            //   kiderítjük, melyik tárgy kellett hozzá.
            // MIÉRT ÁLL MEG t=0 VAGY h=0 ESETÉN: nincs több tárgy vagy nincs több hely, ott az érték 0,
            //   tehát már semmi nem került be.
            while (t > 0 && h > 0)
            {
                // MIÉRT EZ A FELTÉTEL: ha F[t, h] == F[t-1, h], akkor a t. tárgy nélkül is ugyanennyi
                //   elérhető, tehát nem kell. Ha különbözik, csak a t. tárgy berakásával jöhetett létre.
                if (F[t, h] != F[t - 1, h])
                {
                    O[t - 1] = true;                // a t. tárgy benne van (a tömb 0-tól indexel)
                    // MIÉRT h - wt: a tárgy elfoglal wt helyet, a többi tárgy a maradék helyen volt.
                    h -= problema.w[t - 1];
                }
                t--;                                // mindkét esetben a következő (előző) tárgyat vizsgáljuk
            }
            return O;
        }
    }
}
