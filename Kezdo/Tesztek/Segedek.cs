using System;
using System.Collections.Generic;
using OE.ALGA.Adatszerkezetek;
using OE.ALGA.Paradigmak;

namespace OE.ALGA.ZHGyakorlo
{
    /// <summary>
    /// Teszteléshez használt feladat: számolja, hányszor hajtották végre, és egy közös naplóba
    /// beírja a nevét, így a végrehajtás sorrendje is ellenőrizhető.
    /// Szándékosan nem a megoldásban lévő osztályokat használja, hogy a tesztek egymástól függetlenek legyenek.
    /// </summary>
    public class TesztFeladat : IVegrehajthato
    {
        public string Nev { get; }
        public int Ertek { get; }
        public int Vegrehajtva { get; private set; }
        private readonly List<string>? naplo;

        public TesztFeladat(string nev, int ertek = 0, List<string>? naplo = null)
        {
            Nev = nev;
            Ertek = ertek;
            this.naplo = naplo;
        }

        public void Vegrehajtas()
        {
            Vegrehajtva++;
            naplo?.Add(Nev);
        }

        public override string ToString() => Nev;
    }

    public static class Seged
    {
        /// <summary>Egy bejárható szerkezet elemeit listába gyűjti (foreach-csel).</summary>
        public static List<T> Elemek<T>(IEnumerable<T> forras)
        {
            List<T> eredmeny = new List<T>();
            foreach (T x in forras)
            {
                eredmeny.Add(x);
            }
            return eredmeny;
        }

        /// <summary>Lista&lt;T&gt; elemei a Bejar metódussal, sorrendben.</summary>
        public static List<T> BejarElemek<T>(Lista<T> lista)
        {
            List<T> eredmeny = new List<T>();
            lista.Bejar(x => eredmeny.Add(x));
            return eredmeny;
        }

        /// <summary>FaHalmaz elemei inorder (növekvő) sorrendben.</summary>
        public static List<T> Inorder<T>(FaHalmaz<T> fa) where T : IComparable<T>
        {
            List<T> eredmeny = new List<T>();
            fa.InorderBejaras(x => eredmeny.Add(x));
            return eredmeny;
        }

        /// <summary>A feladatlap "közös ellenőrző fája": 50, 30, 70, 20, 40, 60, 80, 35.</summary>
        public static FaHalmaz<int> KozosFa()
        {
            FaHalmaz<int> fa = new FaHalmaz<int>();
            foreach (int x in new[] { 50, 30, 70, 20, 40, 60, 80, 35 })
            {
                fa.Beszur(x);
            }
            return fa;
        }

        /// <summary>A feladatlap "közös ellenőrző gráfja": n = 6, 0→1, 0→2, 1→3, 2→3, 3→4, az 5 izolált.</summary>
        public static CsucsmatrixSulyozatlanEgeszGraf KozosGraf()
        {
            CsucsmatrixSulyozatlanEgeszGraf g = new CsucsmatrixSulyozatlanEgeszGraf(6);
            g.UjEl(0, 1);
            g.UjEl(0, 2);
            g.UjEl(1, 3);
            g.UjEl(2, 3);
            g.UjEl(3, 4);
            return g;
        }
    }
}
