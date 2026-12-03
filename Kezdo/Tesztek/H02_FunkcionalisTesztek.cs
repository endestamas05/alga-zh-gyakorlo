using System;
using System.Collections.Generic;
using OE.ALGA.Paradigmak;

namespace OE.ALGA.ZHGyakorlo
{
    public static class H02Seged
    {
        /// <summary>Tároló n darab feladattal, az i. feladat értéke (Ertek) i (1-től).</summary>
        public static FeltetelesFeladatTarolo<TesztFeladat> Tarolo(int n, List<string>? naplo = null)
        {
            FeltetelesFeladatTarolo<TesztFeladat> t = new FeltetelesFeladatTarolo<TesztFeladat>(n);
            for (int i = 1; i <= n; i++)
            {
                t.Felvesz(new TesztFeladat("F" + i, i, naplo));
            }
            return t;
        }
    }

#if F2_1
    [TestFixture(Category = "2. hét", TestName = "2.1 Megszamol, Mindegyik, Van")]
    public class F2_1_Tesztek
    {
        [Test]
        public void Megszamol()
        {
            var t = H02Seged.Tarolo(10);
            Assert.That(t.Megszamol(x => x.Ertek % 2 == 0), Is.EqualTo(5));
            Assert.That(t.Megszamol(x => x.Ertek > 100), Is.EqualTo(0));
        }

        [Test]
        public void Mindegyik()
        {
            var t = H02Seged.Tarolo(5);
            Assert.That(t.Mindegyik(x => x.Ertek > 0), Is.True);
            Assert.That(t.Mindegyik(x => x.Ertek < 5), Is.False);
            Assert.That(H02Seged.Tarolo(0).Mindegyik(x => false), Is.True, "Üres tárolóra igaz.");
        }

        [Test]
        public void Van()
        {
            var t = H02Seged.Tarolo(5);
            Assert.That(t.Van(x => x.Ertek == 3), Is.True);
            Assert.That(t.Van(x => x.Ertek == 6), Is.False);
            Assert.That(H02Seged.Tarolo(0).Van(x => true), Is.False);
        }
    }
#endif

#if F2_2
    [TestFixture(Category = "2. hét", TestName = "2.2 Keres, Szur")]
    public class F2_2_Tesztek
    {
        [Test]
        public void Keres()
        {
            var t = H02Seged.Tarolo(10);
            Assert.That(t.Keres(x => x.Ertek > 4).Nev, Is.EqualTo("F5"));
            Assert.Throws<NincsElemKivetel>(() => t.Keres(x => x.Ertek > 10));
        }

        [Test]
        public void SzurPontosMeret()
        {
            var t = H02Seged.Tarolo(10);
            TesztFeladat[] eredmeny = t.Szur(x => x.Ertek % 3 == 0);
            Assert.That(eredmeny.Length, Is.EqualTo(3));
            Assert.That(Array.ConvertAll(eredmeny, x => x.Ertek), Is.EqualTo(new[] { 3, 6, 9 }));
            Assert.That(t.Szur(x => false).Length, Is.EqualTo(0));
        }

        [Test]
        public void FeltetelesVegrehajtasSzamolva()
        {
            var t = H02Seged.Tarolo(10);
            Assert.That(t.FeltetelesVegrehajtasSzamolva(x => x.Ertek <= 4), Is.EqualTo(4));
            Assert.That(t.Megszamol(x => x.Vegrehajtva == 1), Is.EqualTo(4));
        }
    }
#endif

#if F2_3
    [TestFixture(Category = "2. hét", TestName = "2.3 Vegrehajt utana, Osszegez")]
    public class F2_3_Tesztek
    {
        [Test]
        public void VegrehajtUtana()
        {
            List<string> naplo = new List<string>();
            var t = H02Seged.Tarolo(4, naplo);
            t.Vegrehajt(x => x.Ertek % 2 == 1, x => naplo.Add("utana " + x.Nev));
            Assert.That(naplo, Is.EqualTo(new[] { "F1", "utana F1", "F3", "utana F3" }));
        }

        [Test]
        public void Osszegez()
        {
            var t = H02Seged.Tarolo(4);
            Assert.That(t.Osszegez(0, (acc, x) => acc + 1), Is.EqualTo(4));
            Assert.That(t.Osszegez(0, (acc, x) => acc + x.Ertek), Is.EqualTo(10));
            Assert.That(t.Osszegez("", (acc, x) => acc + x.Nev), Is.EqualTo("F1F2F3F4"));
        }
    }
#endif

#if F2_4
    [TestFixture(Category = "2. hét", TestName = "2.4 Összetett bejáró feltétel")]
    public class F2_4_Tesztek
    {
        private static List<int> Ertekek(FeltetelesFeladatTarolo<TesztFeladat> t)
        {
            return Seged.Elemek(t).ConvertAll(x => x.Ertek);
        }

        [Test]
        public void HozzaadEsTagadas()
        {
            var t = H02Seged.Tarolo(10);
            t.BejaroFeltetelHozzaad(x => x.Ertek > 3);
            t.BejaroFeltetelHozzaad(x => x.Ertek % 2 == 0);
            Assert.That(Ertekek(t), Is.EqualTo(new[] { 4, 6, 8, 10 }));
            t.BejaroFeltetelTagadas();
            Assert.That(Ertekek(t), Is.EqualTo(new[] { 1, 2, 3, 5, 7, 9 }));
        }

        [Test]
        public void ElsoHozzaadas()
        {
            var t = H02Seged.Tarolo(5);
            t.BejaroFeltetelHozzaad(x => x.Ertek < 3);
            Assert.That(Ertekek(t), Is.EqualTo(new[] { 1, 2 }));
        }

        [Test]
        public void Torles()
        {
            var t = H02Seged.Tarolo(5);
            t.BejaroFeltetelHozzaad(x => x.Ertek < 3);
            t.BejaroFeltetelTorles();
            Assert.That(Ertekek(t), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
        }

        [Test]
        public void TagadasFeltetelNelkul()
        {
            var t = H02Seged.Tarolo(5);
            t.BejaroFeltetelTagadas();
            Assert.That(Ertekek(t), Is.Empty);
        }
    }
#endif

#if F2_5
    [TestFixture(Category = "2. hét", TestName = "2.5 Lusta leképezés")]
    public class F2_5_Tesztek
    {
        [Test]
        public void LustaKiertekeles()
        {
            var t = H02Seged.Tarolo(6);
            t.BejaroFeltetel = x => x.Ertek % 2 == 0;
            int hivasok = 0;
            Lekepezes<TesztFeladat, int> l = t.Lekepez(x => { hivasok++; return x.Ertek * 10; });
            Assert.That(hivasok, Is.EqualTo(0), "A Lekepez hívásakor még semmi nem futhat le.");
            Assert.That(Seged.Elemek(l), Is.EqualTo(new[] { 20, 40, 60 }));
            Assert.That(hivasok, Is.EqualTo(3));
        }

        [Test]
        public void CurrentNemSzamolUjra()
        {
            var t = H02Seged.Tarolo(3);
            int hivasok = 0;
            IEnumerator<string> b = t.Lekepez(x => { hivasok++; return x.Nev; }).GetEnumerator();
            Assert.That(b.MoveNext(), Is.True);
            string elso = b.Current;
            string masodik = b.Current;
            Assert.That(elso, Is.EqualTo("F1"));
            Assert.That(masodik, Is.EqualTo("F1"));
            Assert.That(hivasok, Is.EqualTo(1));
        }

        [Test]
        public void SzuroNelkulMindent()
        {
            var t = H02Seged.Tarolo(3);
            Assert.That(Seged.Elemek(t.Lekepez(x => x.Nev)), Is.EqualTo(new[] { "F1", "F2", "F3" }));
        }

        [Test]
        public void BejaroKozvetlenul()
        {
            TesztFeladat[] tomb = { new TesztFeladat("A", 1), new TesztFeladat("B", 2), new TesztFeladat("C", 3) };
            LekepezoBejaro<TesztFeladat, int> b = new LekepezoBejaro<TesztFeladat, int>(tomb, 3, x => x.Ertek != 2, x => x.Ertek);
            List<int> eredmeny = new List<int>();
            while (b.MoveNext())
            {
                eredmeny.Add(b.Current);
            }
            Assert.That(eredmeny, Is.EqualTo(new[] { 1, 3 }));
            b.Reset();
            Assert.That(b.MoveNext(), Is.True);
            Assert.That(b.Current, Is.EqualTo(1));
        }
    }
#endif
}
