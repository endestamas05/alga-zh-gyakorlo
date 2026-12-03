using System;

namespace OE.ALGA.Adatszerkezetek
{
    /// <summary>
    /// A bináris keresőfa egyetlen csomópontját képviselő generikus osztály.
    /// A T típusnak meg kell valósítania az IComparable megkötést az összehasonlíthatóság miatt.
    /// </summary>
    public class FaElem<T> where T : IComparable<T>
    {
        // A csomópontban tárolt érték
        public T Tartalom { get; set; }

        // Mutató a bal oldali gyermekcsomópontra (kisebb értékek)
        public FaElem<T> Bal { get; set; }

        // Mutató a jobb oldali gyermekcsomópontra (nagyobb értékek)
        public FaElem<T> Jobb { get; set; }

        /// <summary>
        /// Konstruktor, amely beállítja a tárolandó értéket, 
        /// a gyermekek mutatóit pedig kezdetben null-ra állítja.
        /// </summary>
        public FaElem(T tartalom)
        {
            Tartalom = tartalom;
            Bal = null;
            Jobb = null;
        }
    }

    /// <summary>
    /// A Bináris Keresőfa (BST) alapján működő Halmaz adatszerkezet.
    /// Implementálja az OE.ALGA.Halmaz<T> interfészt.
    /// </summary>
    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {
        // A fa legfelső eleme, a gyökércsomópont
        private FaElem<T> gyoker;

        /// <summary>
        /// Konstruktor: üres fa létrehozása.
        /// </summary>
        public FaHalmaz()
        {
            gyoker = null;
        }

        #region Beszúrás (Beszur)

        /// <summary>
        /// Új elem beszúrása a halmazba (Halmaz<T> interfész tagja).
        /// </summary>
        public void Beszur(T ertek)
        {
            // A rekurzív hívás visszatérési értéke lesz az új (vagy módosított) gyökér
            gyoker = BeszurRekurziv(gyoker, ertek);
        }

        /// <summary>
        /// Rekurzív segédmetódus a beszúráshoz. Megkeresi az új elem megfelelő helyét.
        /// </summary>
        private FaElem<T> BeszurRekurziv(FaElem<T> elem, T ertek)
        {
            // Bázisest: Ha elértünk egy üres pozíciót (null), ott létrehozzuk az új csomópontot
            if (elem == null)
            {
                return new FaElem<T>(ertek);
            }

            // Összehasonlítjuk a beszúrandó értéket az aktuális csomópont tartalmával
            int komparalas = ertek.CompareTo(elem.Tartalom);

            if (komparalas < 0)
            {
                // Ha a beszúrandó érték kisebb, a bal részfába szúrjuk be
                elem.Bal = BeszurRekurziv(elem.Bal, ertek);
            }
            else if (komparalas > 0)
            {
                // Ha a beszúrandó érték nagyobb, a jobb részfába szúrjuk be
                elem.Jobb = BeszurRekurziv(elem.Jobb, ertek);
            }
            // Ha komparalas == 0 (az érték már létezik), halmaz tulajdonság miatt nem szúrjuk be újra!

            return elem;
        }

        #endregion

        #region Keresés (Eleme)

        /// <summary>
        /// Megvizsgálja, hogy egy adott érték szerepel-e a halmazban (Halmaz<T> interfész tagja).
        /// </summary>
        public bool Eleme(T ertek)
        {
            return ElemeRekurziv(gyoker, ertek);
        }

        /// <summary>
        /// Rekurzív kereső funkció, amely a BST tulajdonságait használja a logaritmikus kereséshez.
        /// </summary>
        private bool ElemeRekurziv(FaElem<T> elem, T ertek)
        {
            // Bázisest: Ha elértünk egy null mutatót, az elem nincs a fában
            if (elem == null)
            {
                return false;
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

            if (komparalas == 0)
            {
                // Megtaláltuk az elemet
                return true;
            }
            if (komparalas < 0)
            {
                // Kisebb érték esetén a bal részfában keresünk tovább
                return ElemeRekurziv(elem.Bal, ertek);
            }

            // Nagyobb érték esetén a jobb részfában keresünk tovább
            return ElemeRekurziv(elem.Jobb, ertek);
        }

        #endregion

        #region Törlés (Torol)

        /// <summary>
        /// Elem eltávolítása a halmazból (Halmaz<T> interfész tagja).
        /// </summary>
        public void Torol(T ertek)
        {
            gyoker = TorolRekurziv(gyoker, ertek);
        }

        /// <summary>
        /// Rekurzív törlő metódus, amely kezeli a 0, 1 és 2 gyermekkel rendelkező csomópontok törlését.
        /// Nem létező elem esetén NincsElemKivetel-t dob a jegyzet előírása szerint.
        /// </summary>
        private FaElem<T> TorolRekurziv(FaElem<T> elem, T ertek)
        {
            // Bázisest: Ha a fa üres vagy nem találtuk meg a törlendő elemet
            if (elem == null)
            {
                throw new NincsElemKivetel();
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

            if (komparalas < 0)
            {
                elem.Bal = TorolRekurziv(elem.Bal, ertek);
            }
            else if (komparalas > 0)
            {
                elem.Jobb = TorolRekurziv(elem.Jobb, ertek);
            }
            else
            {
                // Megtaláltuk a törlendő csomópontot

                // 1. és 2. eset: A csomópontnak legfeljebb egy gyermeke van
                if (elem.Bal == null)
                {
                    // Ha nincs bal gyermeke, a jobb gyermek veszi át a helyét (ami lehet null is)
                    return elem.Jobb;
                }
                if (elem.Jobb == null)
                {
                    // Ha nincs jobb gyermeke, a bal gyermek veszi át a helyét
                    return elem.Bal;
                }

                // 3. eset: A csomópontnak két gyermeke van
                // Megkeressük a jobb oldali részfa legkisebb elemét (inorder rákövetkező)
                elem.Tartalom = LegkisebbErtek(elem.Jobb);

                // Eltávolítjuk a jobb oldali részfából a helyettesítésre használt elemet
                elem.Jobb = TorolRekurziv(elem.Jobb, elem.Tartalom);
            }

            return elem;
        }

        /// <summary>
        /// Segédmetódus a törléshez: megkeresi a megadott részfa legkisebb értékét 
        /// (mindig a legbaloldalibb elemet követve).
        /// </summary>
        private T LegkisebbErtek(FaElem<T> elem)
        {
            T min = elem.Tartalom;
            while (elem.Bal != null)
            {
                min = elem.Bal.Tartalom;
                elem = elem.Bal;
            }
            return min;
        }

        #endregion

        #region Halmaz bejárása (Bejar)

        /// <summary>
        /// A halmaz elemeinek bejárása (Halmaz<T> interfész tagja).
        /// A jegyzet specifikációja alapján a standard Bejar metódus Preorder bejárást végez.
        /// </summary>
        public void Bejar(Action<T> akcio)
        {
            PreorderBejaras(akcio);
        }

        #endregion

        #region Fa Bejárások (Preorder, Inorder, Postorder)

        /// <summary>
        /// Preorder bejárás: Gyökér -> Bal részfa -> Jobb részfa.
        /// </summary>
        public void PreorderBejaras(Action<T> akcio)
        {
            PreorderRekurziv(gyoker, akcio);
        }

        private void PreorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                akcio(elem.Tartalom);              // Gyökér feldolgozása
                PreorderRekurziv(elem.Bal, akcio);  // Bal részfa bejárása
                PreorderRekurziv(elem.Jobb, akcio); // Jobb részfa bejárása
            }
        }

        /// <summary>
        /// Inorder bejárás: Bal részfa -> Gyökér -> Jobb részfa.
        /// Ez a bejárási mód növekvő sorrendben dolgozza fel a keresőfa elemeit.
        /// </summary>
        public void InorderBejaras(Action<T> akcio)
        {
            InorderRekurziv(gyoker, akcio);
        }

        private void InorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                InorderRekurziv(elem.Bal, akcio);   // Bal részfa bejárása
                akcio(elem.Tartalom);              // Gyökér feldolgozása
                InorderRekurziv(elem.Jobb, akcio);  // Jobb részfa bejárása
            }
        }

        /// <summary>
        /// Postorder bejárás: Bal részfa -> Jobb részfa -> Gyökér.
        /// </summary>
        public void PostorderBejaras(Action<T> akcio)
        {
            PostorderRekurziv(gyoker, akcio);
        }

        private void PostorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                PostorderRekurziv(elem.Bal, akcio);  // Bal részfa bejárása
                PostorderRekurziv(elem.Jobb, akcio); // Jobb részfa bejárása
                akcio(elem.Tartalom);              // Gyökér feldolgozása
            }
        }

        #endregion
    }
}