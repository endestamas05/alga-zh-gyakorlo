using System;
using System.Collections.Generic;
using OE.ALGA.Adatszerkezetek;

namespace OE.ALGA.ZHGyakorlo
{
#if F5_1
    [TestFixture(Category = "5. hét", TestName = "5.1 Elemszam, Magassag, Minimum, Maximum")]
    public class F5_1_Tesztek
    {
        [Test]
        public void KozosFa()
        {
            FaHalmaz<int> fa = Seged.KozosFa();
            Assert.That(fa.Elemszam(), Is.EqualTo(8));
            Assert.That(fa.Magassag(), Is.EqualTo(4));
            Assert.That(fa.Minimum(), Is.EqualTo(20));
            Assert.That(fa.Maximum(), Is.EqualTo(80));
        }

        [Test]
        public void UresEsEgyelemu()
        {
            FaHalmaz<int> fa = new FaHalmaz<int>();
            Assert.That(fa.Elemszam(), Is.EqualTo(0));
            Assert.That(fa.Magassag(), Is.EqualTo(0));
            Assert.Throws<NincsElemKivetel>(() => fa.Minimum());
            Assert.Throws<NincsElemKivetel>(() => fa.Maximum());
            fa.Beszur(5);
            Assert.That(fa.Magassag(), Is.EqualTo(1));
            Assert.That(fa.Minimum(), Is.EqualTo(5));
            Assert.That(fa.Maximum(), Is.EqualTo(5));
        }

        [Test]
        public void DuplikatumNemSzamit()
        {
            FaHalmaz<int> fa = Seged.KozosFa();
            fa.Beszur(50);
            Assert.That(fa.Elemszam(), Is.EqualTo(8));
        }
    }
#endif

#if F5_2
    [TestFixture(Category = "5. hét", TestName = "5.2 Levelek, szintek, inorder tömb")]
    public class F5_2_Tesztek
    {
        [Test]
        public void LevelekEsSzintek()
        {
            FaHalmaz<int> fa = Seged.KozosFa();
            Assert.That(fa.LevelekSzama(), Is.EqualTo(4));
            Assert.That(fa.SzintenLevok(0), Is.EqualTo(1));
            Assert.That(fa.SzintenLevok(1), Is.EqualTo(2));
            Assert.That(fa.SzintenLevok(2), Is.EqualTo(4));
            Assert.That(fa.SzintenLevok(3), Is.EqualTo(1));
            Assert.That(fa.SzintenLevok(5), Is.EqualTo(0));
        }

        [Test]
        public void InOrderTombbe()
        {
            Assert.That(Seged.KozosFa().InOrderTombbe(), Is.EqualTo(new[] { 20, 30, 35, 40, 50, 60, 70, 80 }));
            Assert.That(new FaHalmaz<int>().InOrderTombbe(), Is.Empty);
        }
    }
#endif

#if F5_3
    [TestFixture(Category = "5. hét", TestName = "5.3 Intervallum, Melyseg")]
    public class F5_3_Tesztek
    {
        [Test]
        public void Intervallum()
        {
            List<int> e = new List<int>();
            Seged.KozosFa().IntervallumBejaras(33, 65, x => e.Add(x));
            Assert.That(e, Is.EqualTo(new[] { 35, 40, 50, 60 }));
        }

        [Test]
        public void IntervallumHatarokkal()
        {
            List<int> e = new List<int>();
            Seged.KozosFa().IntervallumBejaras(20, 40, x => e.Add(x));
            Assert.That(e, Is.EqualTo(new[] { 20, 30, 35, 40 }), "A határok is beletartoznak.");
            List<int> ures = new List<int>();
            Seged.KozosFa().IntervallumBejaras(81, 99, x => ures.Add(x));
            Assert.That(ures, Is.Empty);
        }

        [Test]
        public void IntervallumNemJarFolosleges()
        {
            // a feladat szerint olyan részfába ne lépjen, ahol biztos nincs találat:
            // ezt egy összehasonlításokat számláló kulcstípussal ellenőrizzük
            Szamlalo.Osszehasonlitasok = 0;
            FaHalmaz<Szamlalo> fa = new FaHalmaz<Szamlalo>();
            for (int i = 1; i <= 127; i++)
            {
                // kiegyensúlyozott fát építünk: középső elem először
                fa.Beszur(new Szamlalo(Kozep(i)));
            }
            Szamlalo.Osszehasonlitasok = 0;
            List<int> e = new List<int>();
            fa.IntervallumBejaras(new Szamlalo(10), new Szamlalo(12), x => e.Add(x.Ertek));
            Assert.That(e, Is.EqualTo(new[] { 10, 11, 12 }));
            Assert.That(Szamlalo.Osszehasonlitasok, Is.LessThan(100), "Túl sok összehasonlítás: a bejárás nem vág le ágakat.");
        }

        // 1..127 számok egy olyan sorrendje, amivel beszúrva teljes kiegyensúlyozott fa lesz
        private static int Kozep(int i)
        {
            List<int> sorrend = new List<int>();
            Sorrend(1, 127, sorrend);
            return sorrend[i - 1];
        }

        private static void Sorrend(int a, int b, List<int> eredmeny)
        {
            Queue<(int, int)> q = new Queue<(int, int)>();
            q.Enqueue((a, b));
            while (q.Count > 0)
            {
                var (x, y) = q.Dequeue();
                if (x > y) continue;
                int k = (x + y) / 2;
                eredmeny.Add(k);
                q.Enqueue((x, k - 1));
                q.Enqueue((k + 1, y));
            }
        }

        [Test]
        public void Melyseg()
        {
            FaHalmaz<int> fa = Seged.KozosFa();
            Assert.That(fa.Melyseg(50), Is.EqualTo(0));
            Assert.That(fa.Melyseg(70), Is.EqualTo(1));
            Assert.That(fa.Melyseg(35), Is.EqualTo(3));
            Assert.Throws<NincsElemKivetel>(() => fa.Melyseg(36));
        }
    }

    public class Szamlalo : IComparable<Szamlalo>
    {
        public static int Osszehasonlitasok;
        public int Ertek { get; }
        public Szamlalo(int ertek) { Ertek = ertek; }
        public int CompareTo(Szamlalo? masik)
        {
            Osszehasonlitasok++;
            return Ertek.CompareTo(masik!.Ertek);
        }
    }
#endif

#if F5_4
    [TestFixture(Category = "5. hét", TestName = "5.4 KovetkezoNagyobb, KiegyensulyozottE")]
    public class F5_4_Tesztek
    {
        [Test]
        public void KovetkezoNagyobb()
        {
            FaHalmaz<int> fa = Seged.KozosFa();
            Assert.That(fa.KovetkezoNagyobb(40), Is.EqualTo(50));
            Assert.That(fa.KovetkezoNagyobb(45), Is.EqualTo(50));
            Assert.That(fa.KovetkezoNagyobb(36), Is.EqualTo(40));
            Assert.That(fa.KovetkezoNagyobb(35), Is.EqualTo(40));
            Assert.That(fa.KovetkezoNagyobb(10), Is.EqualTo(20));
            Assert.That(fa.KovetkezoNagyobb(70), Is.EqualTo(80));
            Assert.Throws<NincsElemKivetel>(() => fa.KovetkezoNagyobb(80));
            Assert.Throws<NincsElemKivetel>(() => new FaHalmaz<int>().KovetkezoNagyobb(1));
        }

        [Test]
        public void Kiegyensulyozott()
        {
            FaHalmaz<int> fa = Seged.KozosFa();
            Assert.That(fa.KiegyensulyozottE(), Is.True);
            fa.Beszur(36);
            Assert.That(fa.KiegyensulyozottE(), Is.False);
            Assert.That(new FaHalmaz<int>().KiegyensulyozottE(), Is.True);
        }

        [Test]
        public void LancNemKiegyensulyozott()
        {
            FaHalmaz<int> fa = new FaHalmaz<int>();
            fa.Beszur(1);
            fa.Beszur(2);
            Assert.That(fa.KiegyensulyozottE(), Is.True);
            fa.Beszur(3);
            Assert.That(fa.KiegyensulyozottE(), Is.False);
        }
    }
#endif

#if F5_5
    [TestFixture(Category = "5. hét", TestName = "5.5 Unio, Metszet, Reszhalmaza, TorolHa")]
    public class F5_5_Tesztek
    {
        private static FaHalmaz<int> Halmaz(params int[] elemek)
        {
            FaHalmaz<int> h = new FaHalmaz<int>();
            foreach (int x in elemek)
            {
                h.Beszur(x);
            }
            return h;
        }

        [Test]
        public void UnioMetszet()
        {
            FaHalmaz<int> a = Halmaz(1, 2, 3, 4);
            FaHalmaz<int> b = Halmaz(3, 4, 5);
            Assert.That(Seged.Inorder(a.Unio(b)), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
            Assert.That(Seged.Inorder(a.Metszet(b)), Is.EqualTo(new[] { 3, 4 }));
            Assert.That(Seged.Inorder(a), Is.EqualTo(new[] { 1, 2, 3, 4 }), "A bemenet nem változhat.");
            Assert.That(Seged.Inorder(b), Is.EqualTo(new[] { 3, 4, 5 }));
        }

        [Test]
        public void Reszhalmaza()
        {
            Assert.That(Halmaz(3, 4).Reszhalmaza(Halmaz(3, 4, 5)), Is.True);
            Assert.That(Halmaz(3, 6).Reszhalmaza(Halmaz(3, 4, 5)), Is.False);
            Assert.That(new FaHalmaz<int>().Reszhalmaza(Halmaz(1)), Is.True);
        }

        [Test]
        public void TorolHa()
        {
            FaHalmaz<int> fa = Seged.KozosFa();
            Assert.That(fa.TorolHa(x => x % 20 == 0), Is.EqualTo(4));
            Assert.That(Seged.Inorder(fa), Is.EqualTo(new[] { 30, 35, 50, 70 }));
            Assert.That(fa.TorolHa(x => true), Is.EqualTo(4));
            Assert.That(Seged.Inorder(fa), Is.Empty);
        }
    }
#endif
}
