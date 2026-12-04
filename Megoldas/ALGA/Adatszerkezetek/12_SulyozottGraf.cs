using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public float Suly { get; }

        public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
        {
            Suly = suly;
        }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        private int n;
        private float[,] M;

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

        public int CsucsokSzama
        {
            get { return n; }
        }

        public int ElekSzama
        {
            get
            {
                int db = 0;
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

        public Halmaz<int> Csucsok
        {
            get
            {
                FaHalmaz<int> csucsok = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);
                }
                return csucsok;
            }
        }

        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<SulyozottEgeszGrafEl> elek = new FaHalmaz<SulyozottEgeszGrafEl>();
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

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }

        public float Suly(int honnan, int hova)
        {
            if (!VezetEl(honnan, hova))
            {
                throw new NincsElKivetel();
            }
            return M[honnan, hova];
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();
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

    public static class Utkereses
    {
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            Szotar<V, float> L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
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
                V u = S.Sorbol();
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

    public static class FeszitofaKereses
    {
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable<V>
        {
            Szotar<V, float> K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => K.Kiolvas(x) < K.Kiolvas(y));
            Halmaz<V> sorban = new FaHalmaz<V>();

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
                V u = S.Sorbol();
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

        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g)
            where E : SulyozottGrafEl<V>, IComparable<E>
        {
            Szotar<V, int> H = new HasitoSzotarTulcsordulasiTerulettel<V, int>(g.CsucsokSzama);
            PrioritasosSor<E> S = new KupacPrioritasosSor<E>(g.ElekSzama, (x, y) => x.Suly < y.Suly);
            Halmaz<E> A = new FaHalmaz<E>();

            int azonosito = 0;
            g.Csucsok.Bejar(x =>
            {
                H.Beir(x, azonosito);
                azonosito++;
            });

            g.Elek.Bejar(e => S.Sorba(e));

            while (!S.Ures)
            {
                E e = S.Sorbol();
                int hu = H.Kiolvas(e.Honnan);
                int hv = H.Kiolvas(e.Hova);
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
