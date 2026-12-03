using System;
using System.Collections.Generic;
using OE.ALGA.Paradigmak;

namespace OE.ALGA.ZHGyakorlo
{
#if F1_1
    [TestFixture(Category = "1. hét", TestName = "1.1 FeladatTarolo bővítés")]
    public class F1_1_Tesztek
    {
        [Test]
        public void ElemszamUresKiurit()
        {
            FeladatTarolo<TesztFeladat> t = new FeladatTarolo<TesztFeladat>(3);
            Assert.That(t.Ures, Is.True);
            Assert.That(t.Elemszam, Is.EqualTo(0));
            t.Felvesz(new TesztFeladat("A"));
            t.Felvesz(new TesztFeladat("B"));
            Assert.That(t.Ures, Is.False);
            Assert.That(t.Elemszam, Is.EqualTo(2));
            t.Kiurit();
            Assert.That(t.Ures, Is.True);
            // kiürítés után újra feltölthető a teljes méretig
            t.Felvesz(new TesztFeladat("C"));
            t.Felvesz(new TesztFeladat("D"));
            t.Felvesz(new TesztFeladat("E"));
            Assert.That(t.Elemszam, Is.EqualTo(3));
        }

        [Test]
        public void TorolMegtartjaASorrendet()
        {
            FeladatTarolo<TesztFeladat> t = new FeladatTarolo<TesztFeladat>(3);
            t.Felvesz(new TesztFeladat("A"));
            t.Felvesz(new TesztFeladat("B"));
            t.Felvesz(new TesztFeladat("C"));
            t.Torol(0);
            Assert.That(t.Elemszam, Is.EqualTo(2));
            Assert.That(Seged.Elemek(t).ConvertAll(x => x.Nev), Is.EqualTo(new[] { "B", "C" }));
            t.Felvesz(new TesztFeladat("D"));
            Assert.Throws<TaroloMegteltKivetel>(() => t.Felvesz(new TesztFeladat("E")));
        }

        [Test]
        public void TorolHibasIndex()
        {
            FeladatTarolo<TesztFeladat> t = new FeladatTarolo<TesztFeladat>(3);
            t.Felvesz(new TesztFeladat("A"));
            Assert.Throws<HibasIndexKivetel>(() => t.Torol(1));
            Assert.Throws<HibasIndexKivetel>(() => t.Torol(-1));
        }
    }
#endif

#if F1_2
    [TestFixture(Category = "1. hét", TestName = "1.2 SzamlaloFeladat")]
    public class F1_2_Tesztek
    {
        [Test]
        public void SzamlaloFeladatSzamol()
        {
            SzamlaloFeladat f = new SzamlaloFeladat();
            Assert.That(f.Vegrehajtva, Is.EqualTo(0));
            f.Vegrehajtas();
            f.Vegrehajtas();
            Assert.That(f.Vegrehajtva, Is.EqualTo(2));
        }

        [Test]
        public void IsmeteltVegrehajtas()
        {
            SzamlaloFeladatTarolo t = new SzamlaloFeladatTarolo(5);
            t.Felvesz(new SzamlaloFeladat());
            t.Felvesz(new SzamlaloFeladat());
            t.MindentVegrehajt(3);
            t.MindentVegrehajt();
            Assert.That(t.OsszesVegrehajtas(), Is.EqualTo(8));
        }

        [Test]
        public void HibasIsmetles()
        {
            SzamlaloFeladatTarolo t = new SzamlaloFeladatTarolo(5);
            Assert.Throws<ArgumentException>(() => t.MindentVegrehajt(0));
        }
    }
#endif

#if F1_3
    [TestFixture(Category = "1. hét", TestName = "1.3 KorlatosFeladatTarolo")]
    public class F1_3_Tesztek
    {
        [Test]
        public void KorlatBetartasa()
        {
            KorlatosFeladatTarolo<TesztFeladat> t = new KorlatosFeladatTarolo<TesztFeladat>(3, 2);
            TesztFeladat a = new TesztFeladat("A");
            t.Felvesz(a);
            Assert.That(t.HatralevoFuttatas, Is.EqualTo(2));
            t.MindentVegrehajt();
            t.MindentVegrehajt();
            Assert.That(t.HatralevoFuttatas, Is.EqualTo(0));
            Assert.Throws<TulSokFuttatasKivetel>(() => t.MindentVegrehajt());
            // a sikertelen hívásnál egyik elem se futhatott le
            Assert.That(a.Vegrehajtva, Is.EqualTo(2));
        }

        [Test]
        public void OsKentIsMukodik()
        {
            // a felülírásnak polimorf módon, ős típusú referencián keresztül is érvényesülnie kell
            FeladatTarolo<TesztFeladat> t = new KorlatosFeladatTarolo<TesztFeladat>(3, 1);
            t.Felvesz(new TesztFeladat("A"));
            t.MindentVegrehajt();
            Assert.Throws<TulSokFuttatasKivetel>(() => t.MindentVegrehajt());
        }
    }
#endif

#if F1_4
    [TestFixture(Category = "1. hét", TestName = "1.4 ForditottFeladatTarolo")]
    public class F1_4_Tesztek
    {
        [Test]
        public void ForeachForditva()
        {
            ForditottFeladatTarolo<TesztFeladat> t = new ForditottFeladatTarolo<TesztFeladat>(5);
            t.Felvesz(new TesztFeladat("A"));
            t.Felvesz(new TesztFeladat("B"));
            t.Felvesz(new TesztFeladat("C"));
            Assert.That(Seged.Elemek(t).ConvertAll(x => x.Nev), Is.EqualTo(new[] { "C", "B", "A" }));
        }

        [Test]
        public void UresTarolo()
        {
            ForditottFeladatTarolo<TesztFeladat> t = new ForditottFeladatTarolo<TesztFeladat>(5);
            Assert.That(Seged.Elemek(t), Is.Empty);
        }

        [Test]
        public void BejaroReset()
        {
            ForditottFeladatTaroloBejaro<TesztFeladat> b = new ForditottFeladatTaroloBejaro<TesztFeladat>(
                new[] { new TesztFeladat("A"), new TesztFeladat("B"), new TesztFeladat("C") }, 2);
            Assert.That(b.MoveNext(), Is.True);
            Assert.That(b.Current.Nev, Is.EqualTo("B"));
            Assert.That(b.MoveNext(), Is.True);
            Assert.That(b.Current.Nev, Is.EqualTo("A"));
            Assert.That(b.MoveNext(), Is.False);
            b.Reset();
            Assert.That(b.MoveNext(), Is.True);
            Assert.That(b.Current.Nev, Is.EqualTo("B"));
        }

        [Test]
        public void MindentVegrehajtForditva()
        {
            List<string> naplo = new List<string>();
            ForditottFeladatTarolo<TesztFeladat> t = new ForditottFeladatTarolo<TesztFeladat>(5);
            t.Felvesz(new TesztFeladat("A", 0, naplo));
            t.Felvesz(new TesztFeladat("B", 0, naplo));
            t.Felvesz(new TesztFeladat("C", 0, naplo));
            t.MindentVegrehajt();
            Assert.That(naplo, Is.EqualTo(new[] { "C", "B", "A" }));
        }
    }
#endif

#if F1_5
    [TestFixture(Category = "1. hét", TestName = "1.5 TobbkorosFeladatTarolo")]
    public class F1_5_Tesztek
    {
        [Test]
        public void ElofeltetelesFeladat()
        {
            ElofeltetelesFeladat a = new ElofeltetelesFeladat(null);
            ElofeltetelesFeladat b = new ElofeltetelesFeladat(a);
            Assert.That(a.FuggosegTeljesul, Is.True);
            Assert.That(b.FuggosegTeljesul, Is.False);
            a.Vegrehajtas();
            Assert.That(a.Kesz, Is.True);
            Assert.That(b.FuggosegTeljesul, Is.True);
        }

        [Test]
        public void LancForditottSorrendben()
        {
            ElofeltetelesFeladat a = new ElofeltetelesFeladat(null);
            ElofeltetelesFeladat b = new ElofeltetelesFeladat(a);
            ElofeltetelesFeladat c = new ElofeltetelesFeladat(b);
            TobbkorosFeladatTarolo<ElofeltetelesFeladat> t = new TobbkorosFeladatTarolo<ElofeltetelesFeladat>(5);
            t.Felvesz(c);
            t.Felvesz(b);
            t.Felvesz(a);
            Assert.That(t.TobbkorosVegrehajtas(), Is.EqualTo(3));
            Assert.That(a.Kesz && b.Kesz && c.Kesz, Is.True);
            Assert.That(t.Elakadtak(), Is.Empty);
        }

        [Test]
        public void ElakadtFeladat()
        {
            ElofeltetelesFeladat e = new ElofeltetelesFeladat(null);   // nem kerül a tárolóba
            ElofeltetelesFeladat d = new ElofeltetelesFeladat(e);
            ElofeltetelesFeladat a = new ElofeltetelesFeladat(null);
            TobbkorosFeladatTarolo<ElofeltetelesFeladat> t = new TobbkorosFeladatTarolo<ElofeltetelesFeladat>(5);
            t.Felvesz(d);
            t.Felvesz(a);
            Assert.That(t.TobbkorosVegrehajtas(), Is.EqualTo(1));
            ElofeltetelesFeladat[] elakadt = t.Elakadtak();
            Assert.That(elakadt.Length, Is.EqualTo(1));
            Assert.That(elakadt[0], Is.SameAs(d));
        }

        [Test]
        public void MindenElemLegfeljebbEgyszer()
        {
            ElofeltetelesFeladat a = new ElofeltetelesFeladat(null);
            TobbkorosFeladatTarolo<ElofeltetelesFeladat> t = new TobbkorosFeladatTarolo<ElofeltetelesFeladat>(5);
            t.Felvesz(a);
            // ha minden kör újrafuttatná a már kész elemet, a ciklus sosem állna le
            Assert.That(t.TobbkorosVegrehajtas(), Is.EqualTo(1));
        }
    }
#endif
}
