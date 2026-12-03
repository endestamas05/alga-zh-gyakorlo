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
                E[h(kulcs)] = null;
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
    }
}
