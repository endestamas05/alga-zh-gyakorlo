using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class FaElem<T> where T : IComparable<T>
    {
        public T Tartalom { get; set; }

        public FaElem<T> Bal { get; set; }

        public FaElem<T> Jobb { get; set; }

        public FaElem(T tartalom)
        {
            Tartalom = tartalom;
            Bal = null;
            Jobb = null;
        }
    }

    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {
        private FaElem<T> gyoker;

        public FaHalmaz()
        {
            gyoker = null;
        }

        public void Beszur(T ertek)
        {
            gyoker = BeszurRekurziv(gyoker, ertek);
        }

        private FaElem<T> BeszurRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return new FaElem<T>(ertek);  // üres hely -> ide kerül
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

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

        public bool Eleme(T ertek)
        {
            return ElemeRekurziv(gyoker, ertek);
        }

        private bool ElemeRekurziv(FaElem<T> elem, T ertek)
        {
            if (elem == null)
            {
                return false;
            }

            int komparalas = ertek.CompareTo(elem.Tartalom);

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

        public void Torol(T ertek)
        {
            gyoker = TorolRekurziv(gyoker, ertek);
        }

        private FaElem<T> TorolRekurziv(FaElem<T> elem, T ertek)
        {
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

        public void Bejar(Action<T> akcio)
        {
            PreorderBejaras(akcio);
        }

        public void PreorderBejaras(Action<T> akcio)
        {
            PreorderRekurziv(gyoker, akcio);
        }

        private void PreorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                akcio(elem.Tartalom);  // preorder: gyökér, bal, jobb
                PreorderRekurziv(elem.Bal, akcio);
                PreorderRekurziv(elem.Jobb, akcio);
            }
        }

        public void InorderBejaras(Action<T> akcio)
        {
            InorderRekurziv(gyoker, akcio);
        }

        private void InorderRekurziv(FaElem<T> elem, Action<T> akcio)
        {
            if (elem != null)
            {
                InorderRekurziv(elem.Bal, akcio);
                akcio(elem.Tartalom);  // inorder: bal, gyökér, jobb (növekvő sorrend)
                InorderRekurziv(elem.Jobb, akcio);
            }
        }

        public void PostorderBejaras(Action<T> akcio)
        {
            PostorderRekurziv(gyoker, akcio);
        }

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
