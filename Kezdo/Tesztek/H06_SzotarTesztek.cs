using System;
using System.Collections.Generic;
using OE.ALGA.Adatszerkezetek;

namespace OE.ALGA.ZHGyakorlo
{
    public static class H06Seged
    {
        /// <summary>Szótár h(x) = x hasítófüggvénnyel, így pontosan tudható, melyik kulcs ütközik.</summary>
        public static HasitoSzotarTulcsordulasiTerulettel<int, string> Szotar(int meret, params int[] kulcsok)
        {
            var sz = new HasitoSzotarTulcsordulasiTerulettel<int, string>(meret, x => x);
            foreach (int k in kulcsok)
            {
                sz.Beir(k, "e" + k);
            }
            return sz;
        }
    }

#if F6_1
    [TestFixture(Category = "6. hét", TestName = "6.1 KiolvasVagyAlap, TulcsordultDarab, Toltottseg, Kiurit")]
    public class F6_1_Tesztek
    {
        [Test]
        public void EllenorzoPelda()
        {
            var sz = H06Seged.Szotar(5, 1, 6, 11, 2);
            Assert.That(sz.TulcsordultDarab, Is.EqualTo(2));
            Assert.That(sz.Toltottseg, Is.EqualTo(0.4).Within(1e-9));
        }

        [Test]
        public void KiolvasVagyAlap()
        {
            var sz = H06Seged.Szotar(5, 1, 6);
            Assert.That(sz.KiolvasVagyAlap(1, "x"), Is.EqualTo("e1"));
            Assert.That(sz.KiolvasVagyAlap(6, "x"), Is.EqualTo("e6"), "A túlcsordulási területen lévőt is meg kell találni.");
            Assert.That(sz.KiolvasVagyAlap(3, "x"), Is.EqualTo("x"));
        }

        [Test]
        public void Kiurit()
        {
            var sz = H06Seged.Szotar(5, 1, 6, 11);
            sz.Kiurit();
            Assert.That(sz.TulcsordultDarab, Is.EqualTo(0));
            Assert.That(sz.Toltottseg, Is.EqualTo(0.0));
            Assert.Throws<HibasKulcsKivetel>(() => sz.Kiolvas(1));
            sz.Beir(6, "uj");
            Assert.That(sz.Kiolvas(6), Is.EqualTo("uj"));
        }
    }
#endif

#if F6_2
    [TestFixture(Category = "6. hét", TestName = "6.2 Indexelő, Kulcsok, Ertekek")]
    public class F6_2_Tesztek
    {
        [Test]
        public void EllenorzoPelda()
        {
            var sz = new HasitoSzotarTulcsordulasiTerulettel<int, string>(5, x => x);
            sz[7] = "a";
            sz[2] = "b";
            sz[3] = "c";
            sz[7] = "d";
            Assert.That(Seged.BejarElemek(sz.Kulcsok()), Is.EqualTo(new[] { 7, 3, 2 }));
            Assert.That(Seged.BejarElemek(sz.Ertekek()), Is.EqualTo(new[] { "d", "c", "b" }));
            Assert.That(sz[7], Is.EqualTo("d"));
            Assert.That(sz[2], Is.EqualTo("b"));
        }

        [Test]
        public void IndexeloHibasKulcs()
        {
            var sz = new HasitoSzotarTulcsordulasiTerulettel<int, string>(5, x => x);
            Assert.Throws<HibasKulcsKivetel>(() => { string _ = sz[1]; });
        }
    }
#endif

#if F6_3
    [TestFixture(Category = "6. hét", TestName = "6.3 Modosit, BeirHaNincs, SzogyujtoSzotar")]
    public class F6_3_Tesztek
    {
        [Test]
        public void Modosit()
        {
            var sz = new HasitoSzotarTulcsordulasiTerulettel<string, int>(10);
            sz.Beir("alma", 3);
            sz.Modosit("alma", x => x * 2);
            Assert.That(sz.Kiolvas("alma"), Is.EqualTo(6));
            Assert.Throws<HibasKulcsKivetel>(() => sz.Modosit("korte", x => x));
        }

        [Test]
        public void ModositTulcsordultElemen()
        {
            var sz = new HasitoSzotarTulcsordulasiTerulettel<int, int>(5, x => x);
            sz.Beir(1, 10);
            sz.Beir(6, 60);   // ütközik: a túlcsordulási területre kerül
            sz.Modosit(6, x => x + 1);
            Assert.That(sz.Kiolvas(6), Is.EqualTo(61));
        }

        [Test]
        public void BeirHaNincs()
        {
            var sz = new HasitoSzotarTulcsordulasiTerulettel<string, int>(10);
            Assert.That(sz.BeirHaNincs("a", 1), Is.True);
            Assert.That(sz.BeirHaNincs("a", 2), Is.False);
            Assert.That(sz.Kiolvas("a"), Is.EqualTo(1), "A meglévő értéket nem írhatja felül.");
        }

        [Test]
        public void SzogyujtoSzotar()
        {
            SzogyujtoSzotar sz = new SzogyujtoSzotar(10);
            sz.Felvesz("alma");
            sz.Felvesz("bab");
            sz.Felvesz("ananasz");
            Assert.That(sz.Kiolvas('a').Elemszam, Is.EqualTo(2));
            Assert.That(Seged.BejarElemek(sz.Kiolvas('a')), Is.EqualTo(new[] { "alma", "ananasz" }));
            Assert.That(sz.Kiolvas('b').Elemszam, Is.EqualTo(1));
        }
    }
#endif

#if F6_4
    [TestFixture(Category = "6. hét", TestName = "6.4 Torol javítása")]
    public class F6_4_Tesztek
    {
        [Test]
        public void EllenorzoPelda()
        {
            var sz = H06Seged.Szotar(5, 1, 6, 11);
            Assert.That(sz.TombbenVan(6), Is.False);
            sz.Torol(1);
            Assert.That(sz.TombbenVan(6), Is.True, "A 6-nak a felszabadult 1-es helyre kell kerülnie.");
            Assert.That(sz.TombbenVan(11), Is.False);
            Assert.That(sz.Kiolvas(6), Is.EqualTo("e6"));
            Assert.That(sz.Kiolvas(11), Is.EqualTo("e11"));
            Assert.Throws<HibasKulcsKivetel>(() => sz.Kiolvas(1));
        }

        [Test]
        public void CsakAzonosHelyreHasitoKerulAt()
        {
            var sz = H06Seged.Szotar(5, 1, 2, 7, 6);   // 7 a 2-es, 6 az 1-es helyre hasítana
            sz.Torol(1);
            Assert.That(sz.TombbenVan(6), Is.True);
            Assert.That(sz.TombbenVan(7), Is.False, "A 7 a 2-es helyre hasít, nem kerülhet az 1-esre.");
            Assert.That(sz.TombbenVan(2), Is.True);
        }

        [Test]
        public void TobbszorosTorles()
        {
            var sz = H06Seged.Szotar(5, 1, 6, 11);
            sz.Torol(1);
            sz.Torol(6);
            Assert.That(sz.TombbenVan(11), Is.True);
            sz.Torol(11);
            Assert.Throws<HibasKulcsKivetel>(() => sz.Torol(11));
            sz.Beir(16, "x");
            Assert.That(sz.TombbenVan(16), Is.True);
        }
    }
#endif

#if F6_5
    // Megjegyzés: ez a teszt a 6.1-es TulcsordultDarab tulajdonságot is használja.
    [TestFixture(Category = "6. hét", TestName = "6.5 Újrahasítás")]
    public class F6_5_Tesztek
    {
        [Test]
        public void EllenorzoPelda()
        {
            var sz = H06Seged.Szotar(4, 0, 4, 8);
            Assert.That(sz.TulcsordultDarab, Is.EqualTo(2), "2 elem még nem több a 4 fele-nél.");
            sz.Beir(12, "e12");
            // 3 > 2 lett volna, ezért 8-as méretre bővült: 0 és 4 a tömbben, 8 és 12 a listában
            Assert.That(sz.TulcsordultDarab, Is.EqualTo(2));
            foreach (int k in new[] { 0, 4, 8, 12 })
            {
                Assert.That(sz.Kiolvas(k), Is.EqualTo("e" + k));
            }
        }

        [Test]
        public void KezzelHivottAtmeretezes()
        {
            var sz = H06Seged.Szotar(2, 1, 2, 3);
            sz.Atmeretez(10);
            Assert.That(sz.TulcsordultDarab, Is.EqualTo(0), "10-es méretnél az 1, 2, 3 nem ütközik.");
            foreach (int k in new[] { 1, 2, 3 })
            {
                Assert.That(sz.Kiolvas(k), Is.EqualTo("e" + k));
            }
            sz.Beir(11, "e11");   // 11 mod 10 = 1 -> ütközik az 1-gyel
            Assert.That(sz.TulcsordultDarab, Is.EqualTo(1));
        }

        [Test]
        public void SokElemUtanIsMinden()
        {
            var sz = new HasitoSzotarTulcsordulasiTerulettel<int, int>(2, x => x);
            for (int i = 0; i < 200; i++)
            {
                sz.Beir(i * 7, i);
            }
            for (int i = 0; i < 200; i++)
            {
                Assert.That(sz.Kiolvas(i * 7), Is.EqualTo(i));
            }
        }
    }
#endif
}
