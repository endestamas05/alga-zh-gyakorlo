using System;
using System.Collections.Generic;
using OE.ALGA.Adatszerkezetek;

namespace OE.ALGA.ZHGyakorlo
{
#if F10_1
    [TestFixture(Category = "10. hét", TestName = "10.1 Fokszámok, éltörlés, irányítatlan él")]
    public class F10_1_Tesztek
    {
        [Test]
        public void Fokszamok()
        {
            var g = Seged.KozosGraf();
            Assert.That(g.KiFok(0), Is.EqualTo(2));
            Assert.That(g.BeFok(3), Is.EqualTo(2));
            Assert.That(g.BeFok(0), Is.EqualTo(0));
            Assert.That(g.KiFok(5), Is.EqualTo(0));
            Assert.Throws<HibasIndexKivetel>(() => g.KiFok(6));
            Assert.Throws<HibasIndexKivetel>(() => g.BeFok(-1));
        }

        [Test]
        public void ElTorol()
        {
            var g = Seged.KozosGraf();
            g.ElTorol(3, 4);
            Assert.That(g.ElekSzama, Is.EqualTo(4));
            Assert.That(g.VezetEl(3, 4), Is.False);
            Assert.Throws<NincsElKivetel>(() => g.ElTorol(3, 4));
            Assert.Throws<NincsElKivetel>(() => g.ElTorol(1, 0), "Fordított irányú él nincs.");
        }

        [Test]
        public void IranyitatlanUjEl()
        {
            var g = new CsucsmatrixSulyozatlanEgeszGraf(3);
            g.IranyitatlanUjEl(0, 2);
            Assert.That(g.VezetEl(0, 2) && g.VezetEl(2, 0), Is.True);
            Assert.That(g.ElekSzama, Is.EqualTo(2));
        }
    }
#endif

#if F10_2
    [TestFixture(Category = "10. hét", TestName = "10.2 Elérhetőség, összefüggőség")]
    public class F10_2_Tesztek
    {
        [Test]
        public void Elerheto()
        {
            var g = Seged.KozosGraf();
            Assert.That(GrafBejarasok.Elerheto(g, 0, 4), Is.True);
            Assert.That(GrafBejarasok.Elerheto(g, 4, 0), Is.False);
            Assert.That(GrafBejarasok.Elerheto(g, 0, 5), Is.False);
            Assert.That(GrafBejarasok.Elerheto(g, 5, 5), Is.True);
        }

        [Test]
        public void ElertCsucsokSzama()
        {
            var g = Seged.KozosGraf();
            Assert.That(GrafBejarasok.ElertCsucsokSzama(g, 0), Is.EqualTo(5));
            Assert.That(GrafBejarasok.ElertCsucsokSzama(g, 3), Is.EqualTo(2));
            Assert.That(GrafBejarasok.ElertCsucsokSzama(g, 5), Is.EqualTo(1));
        }

        [Test]
        public void OsszefuggoE()
        {
            var g = new CsucsmatrixSulyozatlanEgeszGraf(4);
            g.UjEl(0, 1);
            g.UjEl(1, 2);
            g.UjEl(2, 3);
            g.UjEl(3, 2);
            g.UjEl(2, 1);
            g.UjEl(1, 0);
            Assert.That(g.OsszefuggoE(), Is.True);
            var h = new CsucsmatrixSulyozatlanEgeszGraf(4);
            h.UjEl(0, 1);
            h.UjEl(1, 0);
            h.UjEl(2, 3);
            h.UjEl(3, 2);
            Assert.That(h.OsszefuggoE(), Is.False);
        }
    }
#endif

#if F10_3
    [TestFixture(Category = "10. hét", TestName = "10.3 Távolságok (szélességi bejárás)")]
    public class F10_3_Tesztek
    {
        [Test]
        public void Tavolsagok()
        {
            var g = Seged.KozosGraf();
            Assert.That(GrafBejarasok.Tavolsagok(g, 0), Is.EqualTo(new[] { 0, 1, 1, 2, 3, -1 }));
            Assert.That(GrafBejarasok.Tavolsagok(g, 3), Is.EqualTo(new[] { -1, -1, -1, 0, 1, -1 }));
        }

        [Test]
        public void RovidebbUtNyer()
        {
            // 0->1->2->3 hosszú út és egy 0->3 rövidítés: a távolság 1 kell legyen
            var g = new CsucsmatrixSulyozatlanEgeszGraf(4);
            g.UjEl(0, 1);
            g.UjEl(1, 2);
            g.UjEl(2, 3);
            g.UjEl(0, 3);
            Assert.That(GrafBejarasok.Tavolsagok(g, 0), Is.EqualTo(new[] { 0, 1, 2, 1 }));
        }

        [Test]
        public void Excentricitas()
        {
            var g = Seged.KozosGraf();
            Assert.That(GrafBejarasok.Excentricitas(g, 0), Is.EqualTo(3));
            Assert.That(GrafBejarasok.Excentricitas(g, 5), Is.EqualTo(0));
        }
    }
#endif

#if F10_4
    [TestFixture(Category = "10. hét", TestName = "10.4 Legrövidebb út, komponensek")]
    public class F10_4_Tesztek
    {
        [Test]
        public void LegrovidebbUt()
        {
            var g = Seged.KozosGraf();
            List<int> ut = Seged.BejarElemek(GrafBejarasok.LegrovidebbUt(g, 0, 4));
            Assert.That(ut.Count, Is.EqualTo(4));
            Assert.That(ut[0], Is.EqualTo(0));
            Assert.That(ut[3], Is.EqualTo(4));
            // minden szomszédos pár között valódi él kell legyen
            for (int i = 0; i < ut.Count - 1; i++)
            {
                Assert.That(g.VezetEl(ut[i], ut[i + 1]), Is.True, $"Nincs él: {ut[i]} -> {ut[i + 1]}");
            }
        }

        [Test]
        public void NincsUtVagyUgyanaz()
        {
            var g = Seged.KozosGraf();
            Assert.That(GrafBejarasok.LegrovidebbUt(g, 4, 0).Elemszam, Is.EqualTo(0));
            Assert.That(Seged.BejarElemek(GrafBejarasok.LegrovidebbUt(g, 2, 2)), Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void KomponensekSzama()
        {
            var g = new CsucsmatrixSulyozatlanEgeszGraf(6);
            g.IranyitatlanUjEl(0, 1);
            g.IranyitatlanUjEl(1, 2);
            g.IranyitatlanUjEl(3, 4);
            Assert.That(g.KomponensekSzama(), Is.EqualTo(3));
            Assert.That(new CsucsmatrixSulyozatlanEgeszGraf(3).KomponensekSzama(), Is.EqualTo(3));
        }
    }
#endif

#if F10_5
    [TestFixture(Category = "10. hét", TestName = "10.5 Körkeresés, topologikus sorrend")]
    public class F10_5_Tesztek
    {
        private static void HelyesSorrend(CsucsmatrixSulyozatlanEgeszGraf g, int[] sorrend)
        {
            Assert.That(sorrend.Length, Is.EqualTo(g.CsucsokSzama));
            int[] hely = new int[sorrend.Length];
            bool[] latott = new bool[sorrend.Length];
            for (int i = 0; i < sorrend.Length; i++)
            {
                Assert.That(latott[sorrend[i]], Is.False, "Egy csúcs kétszer szerepel.");
                latott[sorrend[i]] = true;
                hely[sorrend[i]] = i;
            }
            for (int a = 0; a < sorrend.Length; a++)
            {
                for (int b = 0; b < sorrend.Length; b++)
                {
                    if (g.VezetEl(a, b))
                    {
                        Assert.That(hely[a], Is.LessThan(hely[b]), $"A(z) {a} -> {b} él visszafelé mutat.");
                    }
                }
            }
        }

        [Test]
        public void KozosGrafTopologikus()
        {
            var g = Seged.KozosGraf();
            Assert.That(g.VanKor(), Is.False);
            HelyesSorrend(g, g.TopologikusSorrend());
        }

        [Test]
        public void KorEsetenKivetel()
        {
            var g = Seged.KozosGraf();
            g.UjEl(4, 0);
            Assert.That(g.VanKor(), Is.True);
            Assert.Throws<KorTalalhatoKivetel>(() => g.TopologikusSorrend());
        }

        [Test]
        public void KeresztelNemKor()
        {
            // 0->1, 0->2, 2->1: az 1-be két úton is eljutunk, de ez nem kör
            var g = new CsucsmatrixSulyozatlanEgeszGraf(3);
            g.UjEl(0, 1);
            g.UjEl(0, 2);
            g.UjEl(2, 1);
            Assert.That(g.VanKor(), Is.False);
            HelyesSorrend(g, g.TopologikusSorrend());
        }

        [Test]
        public void Hurokel()
        {
            var g = new CsucsmatrixSulyozatlanEgeszGraf(2);
            g.UjEl(1, 1);
            Assert.That(g.VanKor(), Is.True);
        }
    }
#endif
}
