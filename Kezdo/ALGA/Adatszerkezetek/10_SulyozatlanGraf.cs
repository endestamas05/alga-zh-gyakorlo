using System;

namespace OE.ALGA.Adatszerkezetek
{
    // Irányított él két egész csúcs között
    public class EgeszGrafEl : GrafEl<int>, IComparable<EgeszGrafEl>
    {
        // Kiinduló csúcs
        public int Honnan { get; }

        // Végpont
        public int Hova { get; }

        // Új él
        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        // Sorrend: előbb Honnan, aztán Hova
        public int CompareTo(EgeszGrafEl? other)
        {
            if (other == null)
            {
                return 1;
            }
            if (Honnan != other.Honnan)
            {
                return Honnan.CompareTo(other.Honnan);
            }
            return Hova.CompareTo(other.Hova);  // azonos Honnan -> a Hova dönt
        }
    }

    // Súlyozatlan gráf csúcsmátrixszal
    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        private int n;  // csúcsok száma
        private bool[,] M;  // M[honnan, hova] = van-e él

        // n csúcsú, él nélküli gráf
        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            M = new bool[n, n];
        }

        // Csúcsok száma
        public int CsucsokSzama
        {
            get { return n; }
        }

        // Élek száma (igaz cellák)
        public int ElekSzama
        {
            get
            {
                int db = 0;  // számláló
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            db++;
                        }
                    }
                }
                return db;
            }
        }

        // Az összes csúcs (0..n-1)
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
        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<EgeszGrafEl> elek = new FaHalmaz<EgeszGrafEl>();  // az eredményhalmaz
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            elek.Beszur(new EgeszGrafEl(i, j));
                        }
                    }
                }
                return elek;
            }
        }

        // Él felvétele
        public void UjEl(int honnan, int hova)
        {
            M[honnan, hova] = true;
        }

        // Van-e ilyen él
        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova];
        }

        // A csúcsból elérhető szomszédok
        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();  // az eredményhalmaz
            for (int j = 0; j < n; j++)
            {
                if (M[csucs, j])  // a csúcs sora: kimenő élek
                {
                    szomszedok.Beszur(j);
                }
            }
            return szomszedok;
        }
    }

    // Szélességi és mélységi bejárás
    public static class GrafBejarasok
    {
        // Szélességi bejárás startból; az elért csúcsok
        public static Halmaz<V> SzelessegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet)
            where V : IComparable<V>
        {
            Sor<V> S = new LancoltSor<V>();  // várakozó csúcsok
            Halmaz<V> F = new FaHalmaz<V>();  // már elért csúcsok

            S.Sorba(start);
            F.Beszur(start);

            while (!S.Ures)
            {
                V k = S.Sorbol();  // a feldolgozandó csúcs
                muvelet(k);

                g.Szomszedai(k).Bejar(x =>
                {
                    if (!F.Eleme(x))  // még nem értük el
                    {
                        S.Sorba(x);
                        F.Beszur(x);  // már a sorba tételkor F-be
                    }
                });
            }
            return F;
        }

        // Mélységi bejárás startból; az elért csúcsok
        public static Halmaz<V> MelysegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet)
            where V : IComparable<V>
        {
            Halmaz<V> F = new FaHalmaz<V>();  // elért csúcsok
            MelysegiBejarasRekurzio(g, start, F, muvelet);
            return F;
        }

        // Mélységi bejárás rekurzív része k-ból
        public static void MelysegiBejarasRekurzio<V, E>(Graf<V, E> g, V k, Halmaz<V> F, Action<V> muvelet)
        {
            F.Beszur(k);  // előbb F-be, különben körben végtelen rekurzió
            muvelet(k);

            g.Szomszedai(k).Bejar(x =>
            {
                if (!F.Eleme(x))
                {
                    MelysegiBejarasRekurzio(g, x, F, muvelet);  // azonnal továbblépünk
                }
            });
        }
    }
}
