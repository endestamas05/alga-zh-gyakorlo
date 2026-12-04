using System;

namespace OE.ALGA.Adatszerkezetek
{
    // Súlyozott, irányított él
    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        // Az él súlya
        public float Suly { get; }

        // Új súlyozott él
        public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
        {
            Suly = suly;
        }
    }

    // Súlyozott gráf csúcsmátrixszal
    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        private int n;  // csúcsok száma
        private float[,] M;  // M[honnan, hova] = súly vagy NaN

        // n csúcsú, él nélküli gráf
        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            M = new float[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    M[i, j] = float.NaN;  // NaN = nincs él
                }
            }
        }

        // Csúcsok száma
        public int CsucsokSzama
        {
            get { return n; }
        }

        // Élek száma (nem NaN cellák)
        public int ElekSzama
        {
            get
            {
                int db = 0;  // számláló
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            db++;
                        }
                    }
                }
                return db;
            }
        }

        // Az összes csúcs
        public Halmaz<int> Csucsok
        {
            get
            {
                FaHalmaz<int> csucsok = new FaHalmaz<int>();  // az eredményhalmaz
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);
                }
                return csucsok;
            }
        }

        // Az összes él
        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<SulyozottEgeszGrafEl> elek = new FaHalmaz<SulyozottEgeszGrafEl>();  // az eredményhalmaz
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            elek.Beszur(new SulyozottEgeszGrafEl(i, j, M[i, j]));
                        }
                    }
                }
                return elek;
            }
        }

        // Él felvétele súllyal
        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        // Van-e ilyen él
        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }

        // Az él súlya
        public float Suly(int honnan, int hova)
        {
            if (!VezetEl(honnan, hova))
            {
                throw new NincsElKivetel();
            }
            return M[honnan, hova];
        }

        // A csúcsból elérhető szomszédok
        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();  // az eredményhalmaz
            for (int j = 0; j < n; j++)
            {
                if (!float.IsNaN(M[csucs, j]))  // van él
                {
                    szomszedok.Beszur(j);
                }
            }
            return szomszedok;
        }
    }

    // Legrövidebb utak
    public static class Utkereses
    {
        // Legrövidebb úthossz startból minden csúcsba
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            Szotar<V, float> L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);  // L[x]: ismert legrövidebb út
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);  // P[x]: x előző csúcsa
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => L.Kiolvas(x) < L.Kiolvas(y));  // kisebb távolság = nagyobb prioritás

            g.Csucsok.Bejar(x =>
            {
                L.Beir(x, float.PositiveInfinity);
                S.Sorba(x);
            });

            L.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();  // a feldolgozandó csúcs
                g.Szomszedai(u).Bejar(x =>
                {
                    if (L.Kiolvas(u) + g.Suly(u, x) < L.Kiolvas(x))  // u-n át rövidebb?
                    {
                        L.Beir(x, L.Kiolvas(u) + g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);  // az L.Beir után
                    }
                });
            }
            return L;
        }
    }

    // Minimális feszítőfa
    public static class FeszitofaKereses
    {
        // Prim: melyik csúcsot melyikhez kötjük
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable<V>
        {
            Szotar<V, float> K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);  // K[x]: legolcsóbb bekötés
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);  // P[x]: x előző csúcsa
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => K.Kiolvas(x) < K.Kiolvas(y));  // be nem kötött csúcsok
            Halmaz<V> sorban = new FaHalmaz<V>();  // a sorban lévő csúcsok

            g.Csucsok.Bejar(x =>
            {
                K.Beir(x, float.PositiveInfinity);
                S.Sorba(x);
                sorban.Beszur(x);
            });

            K.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();  // a feldolgozandó csúcs
                sorban.Torol(u);  // u bekötése végleges
                g.Szomszedai(u).Bejar(x =>
                {
                    if (sorban.Eleme(x) && g.Suly(u, x) < K.Kiolvas(x))  // olcsóbban beköthető
                    {
                        K.Beir(x, g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);
                    }
                });
            }
            return P;
        }

        // Kruskal: a feszítőfa élei
        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g)
            where E : SulyozottGrafEl<V>, IComparable<E>
        {
            Szotar<V, int> H = new HasitoSzotarTulcsordulasiTerulettel<V, int>(g.CsucsokSzama);  // H[x]: x komponense
            PrioritasosSor<E> S = new KupacPrioritasosSor<E>(g.ElekSzama, (x, y) => x.Suly < y.Suly);  // élek súly szerint
            Halmaz<E> A = new FaHalmaz<E>();  // a feszítőfa élei

            int azonosito = 0;  // következő komponens-azonosító
            g.Csucsok.Bejar(x =>
            {
                H.Beir(x, azonosito);
                azonosito++;
            });

            g.Elek.Bejar(e => S.Sorba(e));

            while (!S.Ures)
            {
                E e = S.Sorbol();  // a legkisebb súlyú él
                int hu = H.Kiolvas(e.Honnan);  // a kezdőpont komponense
                int hv = H.Kiolvas(e.Hova);  // a végpont komponense
                if (hu != hv)  // különböző komponens -> nem zár kört
                {
                    A.Beszur(e);
                    g.Csucsok.Bejar(x =>
                    {
                        if (H.Kiolvas(x) == hv)  // komponensek összevonása
                        {
                            H.Beir(x, hu);
                        }
                    });
                }
            }
            return A;
        }
    }
}
