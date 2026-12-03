using System;

namespace OE.ALGA.Adatszerkezetek
{
    /// <summary>
    /// Bináris kupac egy tömbben tárolva (jegyzet 11.1.). Minden elem "nagyobb prioritású",
    /// mint a gyerekei, így a legnagyobb prioritású elem mindig a gyökérben (E[0]) van.
    /// </summary>
    /// <typeparam name="T">A tárolt elemek típusa.</typeparam>
    // ALAPÖTLET: a fát nem láncolva tároljuk, hanem egy tömbben, szintenként balról jobbra.
    //   Így a szülő és a gyerekek indexe egyszerű képlettel számolható, nem kell mutató.
    // MIÉRT 0-TÓL INDEXELÜNK: a feladat (és a teszt) C# tömböt ad át, ami 0-tól indexel.
    //   A jegyzet 1-től indexel, ezért a képletek eltolódnak: Bal = 2i+1, Jobb = 2i+2, Szülő = (i-1)/2
    //   (a jegyzetben 2i, 2i+1 és ⌊i/2⌋).
    public class Kupac<T>
    {
        protected T[] E;                            // a kupac elemei (a tömb elején n darab)
        protected int n;                            // hány elem tartozik ténylegesen a kupachoz
        // MIÉRT FÜGGVÉNY ÉS NEM IComparable: így ugyanaz a kupac működhet max-kupacként (x > y),
        //   min-kupacként (x < y) vagy bármilyen saját szabállyal (pl. szöveghossz, gráfban távolság).
        protected Func<T, T, bool> nagyobb;         // nagyobb(x, y) = igaz, ha x prioritása nagyobb y-énál

        /// <summary>Létrehozza a kupacot a megadott tömbre, és kupaccá rendezi az első n elemét.</summary>
        // MIÉRT NEM MÁSOLJUK A TÖMBÖT: E ugyanarra a tömbre mutat, mint A, így a kupac közvetlenül
        //   abban dolgozik. A kupacrendezés emiatt helyben rendezi a kapott tömböt.
        public Kupac(T[] E, int n, Func<T, T, bool> nagyobbPrioritas)
        {
            this.E = E;
            this.n = n;
            this.nagyobb = nagyobbPrioritas;
            KupacotEpit();
        }

        /// <summary>Az i. elem bal gyerekének indexe.</summary>
        public static int Bal(int i)
        {
            return 2 * i + 1;
        }

        /// <summary>Az i. elem jobb gyerekének indexe.</summary>
        public static int Jobb(int i)
        {
            return 2 * i + 2;
        }

        /// <summary>Az i. elem szülőjének indexe.</summary>
        // MIÉRT (i-1)/2: az egész osztás lefelé kerekít, így a 2i+1 és a 2i+2 indexű gyerekből is i jön ki.
        public static int Szulo(int i)
        {
            return (i - 1) / 2;
        }

        /// <summary>
        /// Az i gyökerű részfát kupaccá alakítja, ha csak a gyökere rossz helyen van (jegyzet 11.2. algoritmus).
        /// </summary>
        // ALAPÖTLET: az i. elemet "lebillegtetjük": ha valamelyik gyereke nagyobb prioritású, helyet cserél
        //   a nagyobbikkal, és lent folytatjuk, amíg a helyére nem kerül.
        protected void Kupacol(int i)
        {
            int b = Bal(i);
            int j = Jobb(i);
            int max;

            // MIÉRT b < n: a gyerek csak akkor létezik, ha a kupacon belül van (a jegyzetben b ≤ n,
            //   de nálunk 0-tól indexelünk, így az utolsó elem indexe n-1).
            if (b < n && nagyobb(E[b], E[i]))
            {
                max = b;
            }
            else
            {
                max = i;
            }
            if (j < n && nagyobb(E[j], E[max]))
            {
                max = j;
            }

            // MIÉRT CSAK HA max ≠ i: ha az i. elem a legnagyobb a hármasból, már a helyén van, kész.
            if (max != i)
            {
                T csere = E[i];                     // E[i] ↔ E[max]
                E[i] = E[max];
                E[max] = csere;
                // MIÉRT A max HELYÉN FOLYTATJUK: a lecsúszott elem ott lehet, hogy megint kisebb
                //   a saját gyerekeinél, ezért azt a részfát is rendbe kell tenni.
                Kupacol(max);
            }
        }

        /// <summary>Tetszőleges tömbből kupacot épít (jegyzet 11.3. algoritmus).</summary>
        // MIÉRT n/2-1-TŐL VISSZAFELÉ: n/2-1 az utolsó belső csúcs, utána mind levél. A levelek önmagukban
        //   kupacok, ezért alulról felfelé haladva minden belső csúcsra elég egy Kupacol, mert az alatta
        //   lévő részfák addigra már rendezettek (a Kupacol épp ezt feltételezi).
        protected void KupacotEpit()
        {
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Kupacol(i);
            }
        }
    }

    /// <summary>Kupacrendezés (jegyzet 11.4. algoritmus): helyben, növekvő sorrendbe rendezi a tömböt.</summary>
    /// <typeparam name="T">Összehasonlítható elemtípus.</typeparam>
    public class KupacRendezes<T> : Kupac<T> where T : IComparable<T>
    {
        /// <summary>Létrehozza a rendezőt a megadott tömbre (a tömböt helyben fogja rendezni).</summary>
        // MIÉRT x.CompareTo(y) > 0: max-kupac kell (a legnagyobb a gyökérben), mert azt mindig a tömb
        //   végére tesszük, így a végén növekvő lesz a sorrend.
        public KupacRendezes(T[] A) : base(A, A.Length, (x, y) => x.CompareTo(y) > 0)
        {
        }

        /// <summary>Rendezi a tömböt.</summary>
        public void Rendezes()
        {
            KupacotEpit();
            for (int i = n - 1; i >= 1; i--)
            {
                // MIÉRT CSERE: a gyökérben (E[0]) van a legnagyobb, ezt a kupac végére tesszük,
                //   ott már a végleges helyén van.
                T csere = E[0];
                E[0] = E[i];
                E[i] = csere;
                // MIÉRT n-- : a kirakott elem már nem része a kupacnak (de a tömbben ott marad).
                n--;
                // MIÉRT Kupacol(0): a gyökérbe került elem rossz helyen lehet, a többi rész viszont kupac.
                Kupacol(0);
            }
        }
    }

    /// <summary>Prioritásos sor bináris kupaccal (jegyzet 11.3.).</summary>
    /// <typeparam name="T">A tárolt elemek típusa.</typeparam>
    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        /// <summary>Létrehoz egy üres, legfeljebb meret elemű prioritásos sort.</summary>
        // MIÉRT 0 ELEMMEL INDUL: a tömb csak a helyet adja, kezdetben egyik eleme sem része a sornak.
        public KupacPrioritasosSor(int meret, Func<T, T, bool> nagyobbPrioritas)
            : base(new T[meret], 0, nagyobbPrioritas)
        {
        }

        /// <summary>Igaz, ha nincs elem a sorban.</summary>
        public bool Ures
        {
            get { return n == 0; }
        }

        /// <summary>Az i. elemet addig viszi felfelé, amíg a szülője nagyobb prioritású nem lesz (jegyzet 11.5. algoritmus).</summary>
        // MIÉRT i > 0: a gyökérnek (i = 0) nincs szülője (a jegyzetben "sz ≥ 1" ugyanezt jelenti 1-től indexelve).
        private void KulcsotFelvisz(int i)
        {
            int sz = Szulo(i);
            if (i > 0 && nagyobb(E[i], E[sz]))
            {
                T csere = E[sz];                    // E[sz] ↔ E[i]
                E[sz] = E[i];
                E[i] = csere;
                KulcsotFelvisz(sz);                 // a szülő helyén is lehet, hogy tovább kell vinni
            }
        }

        /// <summary>Új elem felvétele (jegyzet 11.6. algoritmus).</summary>
        public void Sorba(T ertek)
        {
            if (n < E.Length)
            {
                // MIÉRT A VÉGÉRE ÉS FELFELÉ: a kupac végére téve csak a szülőjével sértheti a szabályt,
                //   ezért elég felfelé "buborékoztatni" (lefelé nincs gyereke).
                E[n] = ertek;
                n++;
                KulcsotFelvisz(n - 1);
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        /// <summary>Kiveszi a legnagyobb prioritású elemet (jegyzet 11.7. algoritmus).</summary>
        public T Sorbol()
        {
            if (!Ures)
            {
                T max = E[0];                       // a gyökér a legnagyobb prioritású
                // MIÉRT AZ UTOLSÓ KERÜL A GYÖKÉRBE: így a tömb végéről "eltűnik" egy elem (n--),
                //   és a lyukat a gyökérben egy Kupacol(0) gyorsan rendbe teszi.
                E[0] = E[n - 1];
                n--;
                Kupacol(0);
                return max;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        /// <summary>Visszaadja (de nem veszi ki) a legnagyobb prioritású elemet.</summary>
        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return E[0];
        }

        /// <summary>Egy már bent lévő elem prioritása megváltozott: helyreállítja a kupacot (jegyzet 11.8. algoritmus).</summary>
        // MIÉRT LINEÁRIS KERESÉS: a kupac rendezettsége nem segít egy adott elem megtalálásában.
        // MIÉRT KulcsotFelvisz ÉS Kupacol IS: nem tudjuk, nőtt vagy csökkent a prioritás. Ha nőtt, felfelé
        //   kell vinni, ha csökkent, lefelé. Az, amelyikre nincs szükség, egyszerűen nem csinál semmit.
        public void Frissit(T ertek)
        {
            int i = 0;
            // MIÉRT Equals ÉS NEM ==: T generikus, arra a == nem használható; az Equals objektumnál
            //   ugyanazt az objektumot keresi (a teszt is ugyanazt a módosított objektumot adja át).
            while (i < n && !Equals(E[i], ertek))
            {
                i++;
            }
            if (i < n)
            {
                KulcsotFelvisz(i);
                Kupacol(i);
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }
    }
}
