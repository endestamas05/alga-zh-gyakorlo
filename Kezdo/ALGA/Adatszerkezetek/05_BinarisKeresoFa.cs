using System;

namespace OE.ALGA.Adatszerkezetek
{
    // A keresőfa egy csúcsa
    public class FaElem<T> where T : IComparable<T>
    {
        // A tárolt érték
        public T Tartalom { get; set; }

        // Bal gyerek (kisebb értékek)
        public FaElem<T> Bal { get; set; }

        // Jobb gyerek (nagyobb értékek)
        public FaElem<T> Jobb { get; set; }

        // Gyerek nélküli csúcs
        public FaElem(T tartalom)
        {
            Tartalom = tartalom;
            Bal = null;
            Jobb = null;
        }
    }

    // Halmaz bináris keresőfával
    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {
        private FaElem<T> gyoker;  // a fa gyökere

        // Üres halmaz
        public FaHalmaz()
        {
            gyoker = null;
        }

        // Új elem beszúrása
        public void Beszur(T ertek)
        {
            gyoker = BeszurRekurziv(gyoker, ertek);
        }

        // Beszúrás a részfába; a részfa gyökerét adja
        private FaElem<T> BeszurRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return new FaElem<T>(ertek);  // üres hely -> ide kerül
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);  // <0 kisebb, 0 egyenlő, >0 nagyobb

            if (komparalas < 0)
            {
                elem.Bal = BeszurRekurziv(elem.Bal, ertek);  // kisebb -> balra
            }
            else if (komparalas > 0)
            {
                elem.Jobb = BeszurRekurziv(elem.Jobb, ertek);  // nagyobb -> jobbra
            }

            return elem;
        }

        // Benne van-e az érték
        public bool Eleme(T ertek)
        {
            return ElemeRekurziv(gyoker, ertek);
        }

        // Keresés a részfában
        private bool ElemeRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return false;
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);  // <0 kisebb, 0 egyenlő, >0 nagyobb

            if (komparalas == 0)
            {
                return true;
            }
            if (komparalas < 0)
            {
                return ElemeRekurziv(elem.Bal, ertek);  // kisebb -> csak balra lehet
            }

            return ElemeRekurziv(elem.Jobb, ertek);
        }

        // Elem törlése
        public void Torol(T ertek)
        {
            gyoker = TorolRekurziv(gyoker, ertek);
        }

        // Törlés a részfából; a részfa gyökerét adja
        private FaElem<T> TorolRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                throw new NincsElemKivetel();
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);  // <0 kisebb, 0 egyenlő, >0 nagyobb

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
                if (elem.Bal == null)
                {
                    return elem.Jobb;  // 0 vagy 1 gyerek: a gyerek kerül a helyére
                }
                if (elem.Jobb == null)
                {
                    return elem.Bal;
                }

                elem.Tartalom = LegkisebbErtek(elem.Jobb);  // 2 gyerek: jobb részfa legkisebbje jön ide

                elem.Jobb = TorolRekurziv(elem.Jobb, elem.Tartalom);  // az átmásolt eredeti törlése
            }

            return elem;
        }

        // A részfa legkisebb értéke
        private T LegkisebbErtek(FaElem<T> elem)
        {
            T min = elem.Tartalom;  // az eddigi legkisebb
            while (elem.Bal != null)
            {
                min = elem.Bal.Tartalom;
                elem = elem.Bal;
            }
            return min;
        }

        // A művelet minden elemre (preorder)
        public void Bejar(Action<T> akcio)
        {
            PreorderBejaras(akcio);
        }

        // Bejárás: gyökér, bal, jobb
        public void PreorderBejaras(Action<T> akcio)
        {
            PreorderRekurziv(gyoker, akcio);
        }

        // Preorder a részfán
        private void PreorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                akcio(elem.Tartalom);  // preorder: gyökér, bal, jobb
                PreorderRekurziv(elem.Bal, akcio);
                PreorderRekurziv(elem.Jobb, akcio);
            }
        }

        // Bejárás: bal, gyökér, jobb (növekvő)
        public void InorderBejaras(Action<T> akcio)
        {
            InorderRekurziv(gyoker, akcio);
        }

        // Inorder a részfán
        private void InorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                InorderRekurziv(elem.Bal, akcio);
                akcio(elem.Tartalom);  // inorder: bal, gyökér, jobb (növekvő sorrend)
                InorderRekurziv(elem.Jobb, akcio);
            }
        }

        // Bejárás: bal, jobb, gyökér
        public void PostorderBejaras(Action<T> akcio)
        {
            PostorderRekurziv(gyoker, akcio);
        }

        // Postorder a részfán
        private void PostorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                PostorderRekurziv(elem.Bal, akcio);
                PostorderRekurziv(elem.Jobb, akcio);
                akcio(elem.Tartalom);  // postorder: bal, jobb, gyökér
            }
        }
    }
}
