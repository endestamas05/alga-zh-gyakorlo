using System;
using System.Collections.Generic;
using OE.ALGA.Adatszerkezetek;

namespace OE.ALGA.ZHGyakorlo
{
#if F3_1
    [TestFixture(Category = "3. hét", TestName = "3.1 TombVerem bővítés")]
    public class F3_1_Tesztek
    {
        [Test]
        public void ElemszamTele()
        {
            TombVerem<int> v = new TombVerem<int>(2);
            Assert.That(v.Elemszam, Is.EqualTo(0));
            Assert.That(v.Tele, Is.False);
            v.Verembe(1);
            v.Verembe(2);
            Assert.That(v.Elemszam, Is.EqualTo(2));
            Assert.That(v.Tele, Is.True);
            v.Kiurit();
            Assert.That(v.Ures, Is.True);
            Assert.That(v.Elemszam, Is.EqualTo(0));
        }

        [Test]
        public void FelsoK()
        {
            TombVerem<int> v = new TombVerem<int>(5);
            v.Verembe(1);
            v.Verembe(2);
            v.Verembe(3);
            Assert.That(v.Felso(0), Is.EqualTo(3));
            Assert.That(v.Felso(2), Is.EqualTo(1));
            Assert.Throws<HibasIndexKivetel>(() => v.Felso(3));
            Assert.Throws<HibasIndexKivetel>(() => v.Felso(-1));
            Assert.That(v.Elemszam, Is.EqualTo(3), "A Felso(k) nem vehet ki elemet.");
        }

        [Test]
        public void Tartalmaz()
        {
            TombVerem<string> v = new TombVerem<string>(5);
            v.Verembe("a");
            v.Verembe("b");
            Assert.That(v.Tartalmaz("a"), Is.True);
            Assert.That(v.Tartalmaz("c"), Is.False);
            v.Verembol();
            Assert.That(v.Tartalmaz("b"), Is.False, "A kivett elem már nincs benne.");
        }
    }
#endif

#if F3_2
    [TestFixture(Category = "3. hét", TestName = "3.2 TombLista bővítés")]
    public class F3_2_Tesztek
    {
        [Test]
        public void KeresEsKapacitas()
        {
            TombLista<int> l = new TombLista<int>(2);
            l.Hozzafuz(1);
            l.Hozzafuz(2);
            Assert.That(l.Kapacitas, Is.EqualTo(2));
            l.Hozzafuz(3);
            Assert.That(l.Kapacitas, Is.EqualTo(4));
            Assert.That(l.Keres(2), Is.EqualTo(1));
            Assert.That(l.Keres(9), Is.EqualTo(-1));
        }

        [Test]
        public void TorolIndex()
        {
            TombLista<int> l = new TombLista<int>(2);
            l.Hozzafuz(1);
            l.Hozzafuz(2);
            l.Hozzafuz(3);
            l.TorolIndex(0);
            Assert.That(l.Elemszam, Is.EqualTo(2));
            Assert.That(l.Kiolvas(0), Is.EqualTo(2));
            Assert.That(l.Kiolvas(1), Is.EqualTo(3));
            Assert.Throws<HibasIndexKivetel>(() => l.TorolIndex(2));
        }

        [Test]
        public void ElsoElofordulas()
        {
            TombLista<int> l = new TombLista<int>();
            l.Hozzafuz(5);
            l.Hozzafuz(7);
            l.Hozzafuz(5);
            Assert.That(l.Keres(5), Is.EqualTo(0));
        }
    }
#endif

#if F3_3
    [TestFixture(Category = "3. hét", TestName = "3.3 TombKetvegusor")]
    public class F3_3_Tesztek
    {
        [Test]
        public void EllenorzoPelda()
        {
            TombKetvegusor<int> s = new TombKetvegusor<int>(3);
            s.Sorba(1);
            s.Sorba(2);
            s.ElejereBeszur(0);
            Assert.That(s.Sorbol(), Is.EqualTo(0));
            Assert.That(s.VegerolKivesz(), Is.EqualTo(2));
            Assert.That(s.Sorbol(), Is.EqualTo(1));
            Assert.That(s.Ures, Is.True);
        }

        [Test]
        public void HelyEsElemHiany()
        {
            TombKetvegusor<int> s = new TombKetvegusor<int>(2);
            Assert.Throws<NincsElemKivetel>(() => s.VegerolKivesz());
            s.ElejereBeszur(1);
            s.ElejereBeszur(2);
            Assert.Throws<NincsHelyKivetel>(() => s.ElejereBeszur(3));
            Assert.That(s.Sorbol(), Is.EqualTo(2));
        }

        [Test]
        public void KorbefordulasVeremkentHasznalva()
        {
            // csak az elejéről be és ki: veremként viselkedik, közben többször körbefordul a tömbön
            TombKetvegusor<int> s = new TombKetvegusor<int>(3);
            for (int kor = 0; kor < 3; kor++)
            {
                s.ElejereBeszur(1);
                s.ElejereBeszur(2);
                s.Sorba(3);
                Assert.That(s.VegerolKivesz(), Is.EqualTo(3));
                Assert.That(s.Sorbol(), Is.EqualTo(2));
                Assert.That(s.Elso(), Is.EqualTo(1));
                Assert.That(s.VegerolKivesz(), Is.EqualTo(1));
            }
        }
    }
#endif

#if F3_4
    [TestFixture(Category = "3. hét", TestName = "3.4 RendezettTombLista")]
    public class F3_4_Tesztek
    {
        private static List<int> Elemek(TombLista<int> l)
        {
            return Seged.BejarElemek(l);
        }

        [Test]
        public void HozzafuzRendez()
        {
            RendezettTombLista<int> l = new RendezettTombLista<int>(2);
            foreach (int x in new[] { 5, 1, 4, 1 })
            {
                l.Hozzafuz(x);
            }
            Assert.That(Elemek(l), Is.EqualTo(new[] { 1, 1, 4, 5 }));
        }

        [Test]
        public void ModositEllenoriz()
        {
            RendezettTombLista<int> l = new RendezettTombLista<int>();
            foreach (int x in new[] { 5, 1, 4, 1 })
            {
                l.Hozzafuz(x);
            }
            l.Modosit(2, 2);
            Assert.That(Elemek(l), Is.EqualTo(new[] { 1, 1, 2, 5 }));
            Assert.Throws<RendezettsegSertesKivetel>(() => l.Modosit(0, 9));
            Assert.That(Elemek(l), Is.EqualTo(new[] { 1, 1, 2, 5 }), "Hibás módosítás nem változtathat.");
        }

        [Test]
        public void BeszurEllenoriz()
        {
            RendezettTombLista<int> l = new RendezettTombLista<int>();
            l.Hozzafuz(10);
            l.Hozzafuz(20);
            l.Beszur(1, 15);
            l.Beszur(0, 5);
            l.Beszur(4, 25);
            Assert.That(Elemek(l), Is.EqualTo(new[] { 5, 10, 15, 20, 25 }));
            Assert.Throws<RendezettsegSertesKivetel>(() => l.Beszur(0, 30));
            Assert.Throws<RendezettsegSertesKivetel>(() => l.Beszur(5, 1));
        }

        [Test]
        public void PolimorfHozzafuz()
        {
            // ős típusú referencián keresztül is a felülírt Hozzafuz fusson (virtual / override)
            TombLista<int> l = new RendezettTombLista<int>();
            l.Hozzafuz(3);
            l.Hozzafuz(1);
            Assert.That(Elemek(l), Is.EqualTo(new[] { 1, 3 }));
        }
    }
#endif

#if F3_5
    [TestFixture(Category = "3. hét", TestName = "3.5 MinimumVerem")]
    public class F3_5_Tesztek
    {
        [Test]
        public void EllenorzoPelda()
        {
            MinimumVerem<int> v = new MinimumVerem<int>(10);
            foreach (int x in new[] { 5, 3, 7, 3 })
            {
                v.Verembe(x);
            }
            Assert.That(v.Minimum(), Is.EqualTo(3));
            Assert.That(v.Verembol(), Is.EqualTo(3));
            Assert.That(v.Minimum(), Is.EqualTo(3), "A másik 3-as még bent van.");
            Assert.That(v.Verembol(), Is.EqualTo(7));
            Assert.That(v.Minimum(), Is.EqualTo(3));
            Assert.That(v.Verembol(), Is.EqualTo(3));
            Assert.That(v.Minimum(), Is.EqualTo(5));
        }

        [Test]
        public void VeremMuveletek()
        {
            Verem<int> v = new MinimumVerem<int>(3);
            Assert.That(v.Ures, Is.True);
            v.Verembe(2);
            v.Verembe(1);
            Assert.That(v.Felso(), Is.EqualTo(1));
            Assert.That(v.Verembol(), Is.EqualTo(1));
            Assert.That(v.Verembol(), Is.EqualTo(2));
            Assert.That(v.Ures, Is.True);
            Assert.Throws<NincsElemKivetel>(() => v.Verembol());
        }

        [Test]
        public void UresMinimum()
        {
            MinimumVerem<int> v = new MinimumVerem<int>(3);
            Assert.Throws<NincsElemKivetel>(() => v.Minimum());
        }

        [Test]
        public void CsokkenoSorozat()
        {
            MinimumVerem<int> v = new MinimumVerem<int>(5);
            foreach (int x in new[] { 5, 4, 3, 2, 1 })
            {
                v.Verembe(x);
            }
            for (int vart = 1; vart <= 5; vart++)
            {
                Assert.That(v.Minimum(), Is.EqualTo(vart));
                v.Verembol();
            }
        }
    }
#endif
}
