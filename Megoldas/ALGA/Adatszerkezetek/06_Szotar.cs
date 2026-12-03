using System;

namespace OE.ALGA.Adatszerkezetek
{
    /// <summary>
    /// Kulcs-tartalom pár. A kulcsot azért tároljuk, mert kulcsütközésnél
    /// az E[h(kulcs)] helyen másik kulcsú elem is lehet.
    /// </summary>
    /// <typeparam name="K">A kulcs típusa.</typeparam>
    /// <typeparam name="T">A tárolt tartalom típusa.</typeparam>
    public class SzotarElem<K, T>
    {
        /// <summary>Az elemet azonosító kulcs.</summary>
        public K kulcs;

        /// <summary>A kulcshoz tartozó tartalom.</summary>
        public T tart;

        /// <summary>Létrehoz egy elemet; kulcs és tartalom megadása kötelező.</summary>
        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    /// <summary>
    /// Hasító táblás szótár túlcsordulási területtel (jegyzet 7.5.3.).
    /// Kulcsütközésnél az elem az U listába kerül, ezért kereséskor
    /// mindig az E tömböt ÉS az U listát is meg kell nézni.
    /// </summary>
    /// <typeparam name="K">A kulcs típusa.</typeparam>
    /// <typeparam name="T">A tárolt tartalom típusa.</typeparam>
    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        // A "?" azért kell, mert a projektben be van kapcsolva a nullable ellenőrzés,
        // és az üres réseket null (= pszeudokód ø) jelöli.
        private SzotarElem<K, T>?[] E;             // hasító táblázat
        private Func<K, int> h;                    // kulcs -> tömbindex
        private Lista<SzotarElem<K, T>> U;         // túlcsordulási terület

        // ZH GYAKORLÓ 6.5: az eredeti hasítófüggvényt meg kell őrizni, hogy átméretezéskor
        //   az új tömbmérethez újra elkészíthessük belőle a h-t.
        private Func<K, int> eredetiHasito;
        // MIÉRT kell ez a jelző: átméretezés közben a Beir-t hívjuk az elemek újrabeírására,
        //   és nem szabad, hogy közben újabb átméretezés induljon (végtelen ciklus / elveszett elemek).
        private bool atmeretezesAlatt;

        /// <summary>Létrehoz egy szótárat a megadott méretű táblával és hasítófüggvénnyel.</summary>
        /// <param name="meret">Az E tömb mérete.</param>
        /// <param name="hasitoFuggveny">Kulcsból tetszőleges egész számot készítő függvény.</param>
        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            // Új tömbben minden elem automatikusan null, vagyis kezdetben minden rés üres.
            E = new SzotarElem<K, T>?[meret];
            U = new LancoltLista<SzotarElem<K, T>>();

            // h(x) = hasítóFüggvény(x) mod E.méret
            // MIÉRT MOD: a kapott hasítófüggvény bármekkora számot adhat (pl. a tesztben sum*sum),
            //   a tömb érvényes indexei viszont csak 0..E.Length-1. A maradékos osztás
            //   eredménye pont ebbe a tartományba esik, így sosem címezzük túl a tömböt.
            // MIÉRT +E.Length ÉS MÉG EGY MOD: C#-ban a % negatív számra negatívat ad (pl. -7 % 5 = -2),
            //   a GetHashCode() pedig lehet negatív -> negatív index -> IndexOutOfRangeException.
            //   A +E.Length pozitívvá teszi, a második % visszahozza a 0..E.Length-1 tartományba.
            h = x => ((hasitoFuggveny(x) % E.Length) + E.Length) % E.Length;

            eredetiHasito = hasitoFuggveny;   // ZH GYAKORLÓ 6.5
            atmeretezesAlatt = false;
        }

        /// <summary>Létrehoz egy szótárat; a hasítófüggvény a kulcs GetHashCode() értéke.</summary>
        /// <param name="meret">Az E tömb mérete.</param>
        // MIÉRT GetHashCode: minden C# objektumnak van ilyen metódusa, ami a tartalmából egy egész
        //   számot képez, így bármilyen K kulcstípussal működik. A ": this(...)" továbbadja a hívást
        //   a 2 paraméteres konstruktornak, így a mod-os burkolás itt is megtörténik.
        // A "!" csak a fordítónak szól ("itt nem lesz null"), különben figyelmeztetést ad.
        public HasitoSzotarTulcsordulasiTerulettel(int meret)
            : this(meret, x => x!.GetHashCode())
        {
        }

        /// <summary>Megkeresi a kulcsot tartalmazó elemet (jegyzet 7.11. algoritmus).</summary>
        /// <param name="kulcs">A keresett kulcs.</param>
        /// <returns>A megtalált elem, vagy null, ha nincs ilyen kulcs.</returns>
        private SzotarElem<K, T>? KulcsKeres(K kulcs)
        {
            SzotarElem<K, T>? e = null;
            SzotarElem<K, T>? x0 = E[h(kulcs)];

            // 1. tömb
            // MIÉRT KELL A KULCSOT IS NÉZNI: kulcsütközés miatt a h(kulcs) helyen lehet egy MÁSIK
            //   kulcsú elem is, amit a hasítófüggvény ugyanide képezett. Nem elég, hogy "van ott valami".
            // MIÉRT Equals(a, b) és nem ==: K generikus típus, arra a == nem használható biztonságosan;
            //   a statikus Equals tartalmat hasonlít és null értéknél sem dob kivételt.
            if (x0 != null && Equals(x0.kulcs, kulcs))
            {
                e = x0;
            }
            else
            {
                // 2. túlcsordulási terület
                // MIÉRT KELL IDE IS NÉZNI: a Beir az ütköző elemeket ide tette, nem a tömbbe.
                // MIÉRT e = x és nem return: a lambdán belüli return csak a lambdából lép ki,
                //   nem a KulcsKeres-ből, ezért egy külső változóba mentjük a találatot.
                U.Bejar(x =>
                {
                    if (Equals(x.kulcs, kulcs))
                    {
                        e = x;
                    }
                });
            }
            return e;   // null, ha egyik helyen sem volt -> ez nem hiba, a hívó dönti el, mi legyen
        }

        /// <summary>
        /// Beír egy kulcs-érték párt; ha a kulcs már szerepel, a tartalmát felülírja (jegyzet 7.12. algoritmus).
        /// </summary>
        public void Beir(K kulcs, T ertek)
        {
            // MIÉRT ELŐSZÖR KERESÉS: szótárban egy kulcs csak egyszer szerepelhet. Ha nem néznénk meg,
            //   ugyanaz a kulcs bekerülhetne kétszer (egyszer a tömbbe, egyszer a listába).
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                meglevo.tart = ertek;               // már van ilyen kulcs: csak a tartalmat írjuk felül
            }
            else
            {
                SzotarElem<K, T> uj = new SzotarElem<K, T>(kulcs, ertek);
                if (E[h(kulcs)] == null)
                {
                    E[h(kulcs)] = uj;               // szabad a rés -> közvetlenül a tömbbe (gyors eset)
                }
                else
                {
                    // Foglalt a rés = kulcsütközés -> túlcsordulási terület.
                    // MIÉRT A VÉGÉRE: a listában a sorrend nem számít, kereséskor úgyis az egészet bejárjuk.
                    U.Hozzafuz(uj);

                    // ZH GYAKORLÓ 6.5: automatikus újrahasítás.
                    // MIÉRT U.Elemszam * 2 > E.Length: ez a "több, mint a tömbméret fele" egész számokkal,
                    //   osztás (és kerekítés) nélkül. Csak itt kell vizsgálni, mert csak itt nő az U.
                    if (!atmeretezesAlatt && U.Elemszam * 2 > E.Length)
                    {
                        Atmeretez(2 * E.Length);
                    }
                }
            }
        }

        /// <summary>Kiolvassa a kulcshoz tartozó tartalmat (jegyzet 7.13. algoritmus).</summary>
        /// <exception cref="HibasKulcsKivetel">Ha nincs ilyen kulcs a szótárban.</exception>
        public T Kiolvas(K kulcs)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                return meglevo.tart;
            }
            else
            {
                // MIÉRT KIVÉTEL: T-ből nincs "üres" érték, amit visszaadhatnánk (pl. int-nél a 0 is valós adat),
                //   ezért a nem létező kulcsot kivétellel jelezzük, ahogy a Szótár interfész előírja.
                throw new HibasKulcsKivetel();
            }
        }

        /// <summary>Törli a kulcshoz tartozó elemet a tömbből vagy a listából (jegyzet 7.14. algoritmus).</summary>
        /// <exception cref="HibasKulcsKivetel">Ha nincs ilyen kulcs a szótárban.</exception>
        public void Torol(K kulcs)
        {
            // MIÉRT A NULL ELLENŐRZÉS: null kulcs nem lehet a szótárban, és az alapértelmezett
            //   hasítófüggvény (GetHashCode) null-ra NullReferenceException-t dobna. A teszt
            //   (TorlesNull) ilyenkor HibasKulcsKivetel-t vár.
            if (kulcs == null)
            {
                throw new HibasKulcsKivetel();
            }

            // MIÉRT NEM A KulcsKeres-t HASZNÁLJUK: az csak az elemet adja vissza, de itt azt is
            //   tudni kell, HOL van (tömb vagy lista), mert a kettőből máshogy kell törölni.
            SzotarElem<K, T>? x0 = E[h(kulcs)];
            if (x0 != null && Equals(x0.kulcs, kulcs))
            {
                // MIÉRT null: a null jelzi az üres rést, így egy későbbi Beir újra ide tehet elemet.
                int hely = h(kulcs);
                E[hely] = null;

                // ZH GYAKORLÓ 6.4: ha a túlcsordulási területen van olyan elem, ami ide hasít,
                //   a legelsőt áthozzuk a felszabadult helyre, hogy ne maradjon fölöslegesen a listában.
                SzotarElem<K, T>? athozando = null;
                U.Bejar(x =>
                {
                    // MIÉRT athozando == null feltétel: csak a LEGELSŐ ilyen elemet akarjuk.
                    if (athozando == null && h(x.kulcs) == hely)
                    {
                        athozando = x;
                    }
                });
                if (athozando != null)
                {
                    // MIÉRT működik a Torol(athozando): a SzotarElem-nek nincs saját Equals-e,
                    //   így referencia szerint hasonlít, és csak pontosan ezt az objektumot veszi ki.
                    U.Torol(athozando);
                    E[hely] = athozando;
                }
            }
            else
            {
                SzotarElem<K, T>? e = null;
                U.Bejar(x =>
                {
                    if (Equals(x.kulcs, kulcs))
                    {
                        e = x;
                    }
                });

                if (e != null)
                {
                    // MIÉRT e-t ADJUK ÁT: a lista Torol(érték) metódusa az adott elemet veszi ki,
                    //   ezért magát a megtalált SzotarElem objektumot kell átadni, nem a kulcsot.
                    U.Torol(e);
                }
                else
                {
                    throw new HibasKulcsKivetel();  // sem a tömbben, sem a listában nincs ilyen kulcs
                }
            }
        }

        // ================= ZH GYAKORLÓ 6.1 =================

        public T KiolvasVagyAlap(K kulcs, T alap)
        {
            // MIÉRT KulcsKeres és nem Kiolvas + try/catch: a KulcsKeres null-t ad, nem dob kivételt,
            //   így olcsóbb és egyszerűbb.
            SzotarElem<K, T>? elem = KulcsKeres(kulcs);
            return elem != null ? elem.tart : alap;
        }

        public int TulcsordultDarab => U.Elemszam;

        public double Toltottseg
        {
            get
            {
                int foglalt = 0;
                for (int i = 0; i < E.Length; i++)
                {
                    if (E[i] != null)
                    {
                        foglalt++;
                    }
                }
                // MIÉRT (double): két int osztása egész osztás lenne (2 / 5 == 0).
                return (double)foglalt / E.Length;
            }
        }

        public void Kiurit()
        {
            // MIÉRT új tömb ugyanakkora mérettel: a h a mindenkori E.Length-tel számol, így marad érvényes.
            E = new SzotarElem<K, T>?[E.Length];
            U = new LancoltLista<SzotarElem<K, T>>();
        }

        // ================= ZH GYAKORLÓ 6.2 =================

        // MIÉRT indexelő: így a szótár sz[kulcs] alakban is használható, olvasásra és írásra is.
        public T this[K kulcs]
        {
            get { return Kiolvas(kulcs); }
            set { Beir(kulcs, value); }
        }

        public LancoltLista<K> Kulcsok()
        {
            LancoltLista<K> kulcsok = new LancoltLista<K>();
            // MIÉRT ez a sorrend: a feladat előbb a tömb elemeit kéri index szerint, utána az U listát.
            for (int i = 0; i < E.Length; i++)
            {
                SzotarElem<K, T>? elem = E[i];
                if (elem != null)
                {
                    kulcsok.Hozzafuz(elem.kulcs);
                }
            }
            U.Bejar(x => kulcsok.Hozzafuz(x.kulcs));
            return kulcsok;
        }

        public LancoltLista<T> Ertekek()
        {
            LancoltLista<T> ertekek = new LancoltLista<T>();
            for (int i = 0; i < E.Length; i++)
            {
                SzotarElem<K, T>? elem = E[i];
                if (elem != null)
                {
                    ertekek.Hozzafuz(elem.tart);
                }
            }
            U.Bejar(x => ertekek.Hozzafuz(x.tart));
            return ertekek;
        }

        // ================= ZH GYAKORLÓ 6.3 =================

        public void Modosit(K kulcs, Func<T, T> f)
        {
            SzotarElem<K, T>? elem = KulcsKeres(kulcs);
            if (elem == null)
            {
                throw new HibasKulcsKivetel();
            }
            // MIÉRT közvetlenül az elemet írjuk: a KulcsKeres referenciát ad vissza, nem másolatot.
            elem.tart = f(elem.tart);
        }

        public bool BeirHaNincs(K kulcs, T ertek)
        {
            if (KulcsKeres(kulcs) != null)
            {
                return false;   // már van ilyen kulcs: nem írjuk felül
            }
            Beir(kulcs, ertek);
            return true;
        }

        // ================= ZH GYAKORLÓ 6.4 =================

        public bool TombbenVan(K kulcs)
        {
            // MIÉRT a kulcsot is nézzük: a h(kulcs) helyen egy másik, ütköző kulcs is ülhet.
            SzotarElem<K, T>? elem = E[h(kulcs)];
            return elem != null && Equals(elem.kulcs, kulcs);
        }

        // ================= ZH GYAKORLÓ 6.5 =================

        public void Atmeretez(int ujMeret)
        {
            // MIÉRT mentjük a régieket: az új tömb és lista létrehozása után innen írjuk vissza őket.
            SzotarElem<K, T>?[] regiE = E;
            Lista<SzotarElem<K, T>> regiU = U;

            E = new SzotarElem<K, T>?[ujMeret];
            U = new LancoltLista<SzotarElem<K, T>>();
            // MIÉRT újra a h: az eredeti hasítófüggvényből, az ÚJ mérettel számolva. (Ebben a kódban
            //   a h amúgy is az aktuális E.Length-et olvassa, de ha a meret paramétert zárta volna be,
            //   enélkül a régi mérettel osztana és rossz helyre tenné az elemeket.)
            Func<K, int> eredeti = eredetiHasito;
            h = x => ((eredeti(x) % E.Length) + E.Length) % E.Length;

            atmeretezesAlatt = true;
            // MIÉRT újra Beir és nem sima másolás: más méretnél más a h(kulcs), az elemek helye változik.
            for (int i = 0; i < regiE.Length; i++)
            {
                SzotarElem<K, T>? elem = regiE[i];
                if (elem != null)
                {
                    Beir(elem.kulcs, elem.tart);
                }
            }
            regiU.Bejar(x => Beir(x.kulcs, x.tart));
            atmeretezesAlatt = false;
        }
    }

    // ================= ZH GYAKORLÓ 6.3 =================

    // MIÉRT nincs saját mező: minden adatot az ős szótár tárol, ez csak egy kényelmi műveletet ad hozzá.
    public class SzogyujtoSzotar : HasitoSzotarTulcsordulasiTerulettel<char, LancoltLista<string>>
    {
        public SzogyujtoSzotar(int meret) : base(meret)
        {
        }

        public void Felvesz(string szo)
        {
            char kezdobetu = szo[0];
            // MIÉRT BeirHaNincs: ha még nincs lista ehhez a betűhöz, most jön létre; ha van, megmarad.
            BeirHaNincs(kezdobetu, new LancoltLista<string>());
            // MIÉRT működik a Kiolvas(...).Hozzafuz: a lista referencia, így a szótárban lévőt bővítjük.
            Kiolvas(kezdobetu).Hozzafuz(szo);
        }
    }
}
