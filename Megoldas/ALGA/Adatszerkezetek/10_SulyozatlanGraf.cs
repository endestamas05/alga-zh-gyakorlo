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

        // ================= ZH GYAKORLÓ 10.1 =================

        // Kivétel, ha nincs ilyen csúcs
        private void CsucsEllenorzes(int csucs)
        {
            if (csucs < 0 || csucs >= n)
            {
                throw new HibasIndexKivetel();
            }
        }

        // Kimenő élek száma
        public int KiFok(int csucs)
        {
            CsucsEllenorzes(csucs);
            int db = 0;  // számláló
            for (int j = 0; j < n; j++)
            {
                if (M[csucs, j])
                {
                    db++;
                }
            }
            return db;
        }

        // Befutó élek száma
        public int BeFok(int csucs)
        {
            CsucsEllenorzes(csucs);
            int db = 0;  // számláló
            for (int i = 0; i < n; i++)
            {
                if (M[i, csucs])  // befutó él: a csúcs oszlopa
                {
                    db++;
                }
            }
            return db;
        }

        // Él törlése
        public void ElTorol(int honnan, int hova)
        {
            if (!M[honnan, hova])
            {
                throw new NincsElKivetel();
            }
            M[honnan, hova] = false;
        }

        // Él mindkét irányba
        public void IranyitatlanUjEl(int a, int b)
        {
            UjEl(a, b);
            UjEl(b, a);  // mindkét irányba
        }

        // ================= ZH GYAKORLÓ 10.2 =================

        // Minden csúcs elérhető-e a 0-ból
        public bool OsszefuggoE()
        {
            if (n == 0)
            {
                return true;
            }
            int elert = 0;  // elért csúcsok száma
            GrafBejarasok.SzelessegiBejaras<int, EgeszGrafEl>(this, 0, x => elert++);
            return elert == n;  // mindenkit elértünk a 0-ból?
        }

        // ================= ZH GYAKORLÓ 10.4 =================

        // Összefüggő komponensek száma
        public int KomponensekSzama()
        {
            bool[] elert = new bool[n];  // melyik csúcsot értük már el
            int db = 0;  // számláló
            for (int i = 0; i < n; i++)
            {
                if (!elert[i])
                {
                    db++;
                    GrafBejarasok.MelysegiBejaras<int, EgeszGrafEl>(this, i, x => elert[x] = true);  // új komponens bejárása
                }
            }
            return db;
        }

        // ================= ZH GYAKORLÓ 10.5 =================

        // Van-e irányított kör
        public bool VanKor()
        {
            int[] allapot = new int[n];  // 0 = új, 1 = folyamatban, 2 = kész
            for (int i = 0; i < n; i++)
            {
                if (allapot[i] == 0 && KorKeres(i, allapot))
                {
                    return true;
                }
            }
            return false;
        }

        // Körkeresés mélységi bejárással k-ból
        private bool KorKeres(int k, int[] allapot)
        {
            allapot[k] = 1;  // 1 = folyamatban, 2 = kész
            for (int j = 0; j < n; j++)
            {
                if (M[k, j])
                {
                    if (allapot[j] == 1)  // folyamatban lévőbe vissza -> kör
                    {
                        return true;
                    }
                    if (allapot[j] == 0 && KorKeres(j, allapot))
                    {
                        return true;
                    }
                }
            }
            allapot[k] = 2;
            return false;
        }

        // Topologikus sorrend (körnél kivétel)
        public int[] TopologikusSorrend()
        {
            if (VanKor())
            {
                throw new KorTalalhatoKivetel();
            }
            bool[] kesz = new bool[n];  // bejárt csúcsok
            LancoltVerem<int> verem = new LancoltVerem<int>();  // elhagyási sorrend
            for (int i = 0; i < n; i++)
            {
                if (!kesz[i])
                {
                    TopologikusBejaras(i, kesz, verem);
                }
            }
            int[] sorrend = new int[n];  // az eredmény
            for (int i = 0; i < n; i++)
            {
                sorrend[i] = verem.Verembol();
            }
            return sorrend;
        }

        // Mélységi bejárás, elhagyáskor verembe
        private void TopologikusBejaras(int k, bool[] kesz, LancoltVerem<int> verem)
        {
            kesz[k] = true;
            for (int j = 0; j < n; j++)
            {
                if (M[k, j] && !kesz[j])
                {
                    TopologikusBejaras(j, kesz, verem);
                }
            }
            verem.Verembe(k);  // elhagyáskor verembe -> fordított sorrend
        }
    }

    // ZH GYAKORLÓ 10.5
    // A gráfban kör van
    public class KorTalalhatoKivetel : Exception
    {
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

        // ================= ZH GYAKORLÓ 10.2 =================

        // Elérhető-e hova a honnan csúcsból
        public static bool Elerheto<V, E>(Graf<V, E> g, V honnan, V hova) where V : IComparable<V>
        {
            Halmaz<V> elert = SzelessegiBejaras(g, honnan, x => { });  // üres művelet, csak az F kell
            return elert.Eleme(hova);
        }

        // Hány csúcs érhető el startból
        public static int ElertCsucsokSzama<V, E>(Graf<V, E> g, V start) where V : IComparable<V>
        {
            int db = 0;  // számláló
            MelysegiBejaras(g, start, x => db++);
            return db;
        }

        // ================= ZH GYAKORLÓ 10.3 =================

        // Élszám-távolság minden csúcsig (-1 = elérhetetlen)
        public static int[] Tavolsagok(CsucsmatrixSulyozatlanEgeszGraf g, int start)
        {
            int n = g.CsucsokSzama;  // csúcsok száma
            int[] d = new int[n];  // d[x]: távolság startból
            for (int i = 0; i < n; i++)
            {
                d[i] = -1;
            }
            d[start] = 0;
            Sor<int> S = new LancoltSor<int>();  // várakozó csúcsok
            S.Sorba(start);
            while (!S.Ures)
            {
                int k = S.Sorbol();  // a feldolgozandó csúcs
                g.Szomszedai(k).Bejar(x =>
                {
                    if (d[x] == -1)
                    {
                        d[x] = d[k] + 1;  // egy szinttel távolabb
                        S.Sorba(x);
                    }
                });
            }
            return d;
        }

        // A legtávolabbi elérhető csúcs távolsága
        public static int Excentricitas(CsucsmatrixSulyozatlanEgeszGraf g, int start)
        {
            int[] d = Tavolsagok(g, start);  // távolságok startból
            int max = 0;  // az eddigi legnagyobb
            for (int i = 0; i < d.Length; i++)
            {
                if (d[i] > max)
                {
                    max = d[i];
                }
            }
            return max;
        }

        // ================= ZH GYAKORLÓ 10.4 =================

        // Egy legrövidebb út csúcsai (üres, ha nincs)
        public static LancoltLista<int> LegrovidebbUt(CsucsmatrixSulyozatlanEgeszGraf g, int honnan, int hova)
        {
            int n = g.CsucsokSzama;  // csúcsok száma
            int[] elod = new int[n];  // elod[x]: honnan értük el x-et
            bool[] latott = new bool[n];  // elért csúcsok
            for (int i = 0; i < n; i++)
            {
                elod[i] = -1;
            }
            latott[honnan] = true;
            Sor<int> S = new LancoltSor<int>();  // várakozó csúcsok
            S.Sorba(honnan);
            while (!S.Ures)
            {
                int k = S.Sorbol();  // a feldolgozandó csúcs
                g.Szomszedai(k).Bejar(x =>
                {
                    if (!latott[x])
                    {
                        latott[x] = true;
                        elod[x] = k;  // honnan értük el
                        S.Sorba(x);
                    }
                });
            }
            LancoltLista<int> ut = new LancoltLista<int>();  // az út csúcsai
            if (!latott[hova])
            {
                return ut;
            }
            for (int v = hova; v != -1; v = elod[v])
            {
                ut.Beszur(0, v);  // visszafelé lépünk, ezért az elejére
            }
            return ut;
        }
    }
}
