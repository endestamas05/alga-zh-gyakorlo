using System;
using System.Collections.Generic;
using OE.ALGA.Adatszerkezetek;

namespace OE.ALGA.ZHGyakorlo
{
    public static class H04Seged
    {
        public static LancoltLista<int> Lista(params int[] elemek)
        {
            LancoltLista<int> l = new LancoltLista<int>();
            foreach (int x in elemek)
            {
                l.Hozzafuz(x);
            }
            return l;
        }

        public static LancoltSor<int> Sor(params int[] elemek)
        {
            LancoltSor<int> s = new LancoltSor<int>();
            foreach (int x in elemek)
            {
                s.Sorba(x);
            }
            return s;
        }

        /// <summary>Kiüríti a sort, és sorrendben visszaadja az elemeit.</summary>
        public static List<int> Kiurit(LancoltSor<int> s)
        {
            List<int> eredmeny = new List<int>();
            while (!s.Ures)
            {
                eredmeny.Add(s.Sorbol());
            }
            return eredmeny;
        }
    }

#if F4_1
    [TestFixture(Category = "4. hét", TestName = "4.1 LancoltSor és LancoltVerem bővítés")]
    public class F4_1_Tesztek
    {
        [Test]
        public void SorElemszamUtolsoKiurit()
        {
            LancoltSor<int> s = H04Seged.Sor(1, 2, 3);
            Assert.That(s.Elemszam, Is.EqualTo(3));
            Assert.That(s.Utolso(), Is.EqualTo(3));
            s.Kiurit();
            Assert.That(s.Ures, Is.True);
            Assert.That(s.Elemszam, Is.EqualTo(0));
            Assert.Throws<NincsElemKivetel>(() => s.Utolso());
            s.Sorba(9);
            Assert.That(s.Elso(), Is.EqualTo(9));
            Assert.That(s.Utolso(), Is.EqualTo(9), "Kiürítés után a vege mutató is az új elemre kell mutasson.");
        }

        [Test]
        public void VeremElemszamKiurit()
        {
            LancoltVerem<int> v = new LancoltVerem<int>();
            v.Verembe(1);
            v.Verembe(2);
            Assert.That(v.Elemszam, Is.EqualTo(2));
            v.Kiurit();
            Assert.That(v.Ures, Is.True);
            Assert.That(v.Elemszam, Is.EqualTo(0));
        }

        [Test]
        public void VeremMasolat()
        {
            LancoltVerem<int> v = new LancoltVerem<int>();
            v.Verembe(1);
            v.Verembe(2);
            v.Verembe(3);
            LancoltVerem<int> m = v.Masolat();
            Assert.That(m.Verembol(), Is.EqualTo(3));
            Assert.That(m.Verembol(), Is.EqualTo(2));
            Assert.That(m.Verembol(), Is.EqualTo(1));
            Assert.That(m.Ures, Is.True);
            Assert.That(v.Elemszam, Is.EqualTo(3), "Az eredeti verem nem változhat.");
            Assert.That(v.Felso(), Is.EqualTo(3));
        }
    }
#endif

#if F4_2
    [TestFixture(Category = "4. hét", TestName = "4.2 LancoltLista Keres, TorolIndex, TombbeMasol")]
    public class F4_2_Tesztek
    {
        [Test]
        public void Keres()
        {
            LancoltLista<int> l = H04Seged.Lista(4, 7, 4);
            Assert.That(l.Keres(4), Is.EqualTo(0));
            Assert.That(l.Keres(7), Is.EqualTo(1));
            Assert.That(l.Keres(9), Is.EqualTo(-1));
        }

        [Test]
        public void TorolIndex()
        {
            LancoltLista<int> l = H04Seged.Lista(1, 2, 3, 4);
            l.TorolIndex(0);
            Assert.That(Seged.BejarElemek(l), Is.EqualTo(new[] { 2, 3, 4 }));
            l.TorolIndex(2);
            Assert.That(Seged.BejarElemek(l), Is.EqualTo(new[] { 2, 3 }));
            Assert.Throws<HibasIndexKivetel>(() => l.TorolIndex(2));
            Assert.Throws<HibasIndexKivetel>(() => l.TorolIndex(-1));
            Assert.Throws<HibasIndexKivetel>(() => new LancoltLista<int>().TorolIndex(0));
        }

        [Test]
        public void TombbeMasol()
        {
            Assert.That(H04Seged.Lista(3, 1, 2).TombbeMasol(), Is.EqualTo(new[] { 3, 1, 2 }));
            Assert.That(new LancoltLista<int>().TombbeMasol(), Is.Empty);
        }
    }
#endif

#if F4_3
    [TestFixture(Category = "4. hét", TestName = "4.3 Megfordit, UtolsoElotti, Kozepso")]
    public class F4_3_Tesztek
    {
        [Test]
        public void EllenorzoPelda()
        {
            LancoltLista<int> l = H04Seged.Lista(1, 2, 3, 4);
            l.Megfordit();
            Assert.That(Seged.BejarElemek(l), Is.EqualTo(new[] { 4, 3, 2, 1 }));
            Assert.That(l.Kozepso(), Is.EqualTo(2));
            Assert.That(l.UtolsoElotti(), Is.EqualTo(2));
        }

        [Test]
        public void MegforditSzelsoEsetek()
        {
            LancoltLista<int> ures = new LancoltLista<int>();
            ures.Megfordit();
            Assert.That(ures.Elemszam, Is.EqualTo(0));
            LancoltLista<int> egy = H04Seged.Lista(7);
            egy.Megfordit();
            Assert.That(Seged.BejarElemek(egy), Is.EqualTo(new[] { 7 }));
            // megfordítás után a lista továbbra is helyesen bővíthető (a régi fej kov-ja null lett)
            LancoltLista<int> l = H04Seged.Lista(1, 2, 3);
            l.Megfordit();
            l.Hozzafuz(0);
            Assert.That(Seged.BejarElemek(l), Is.EqualTo(new[] { 3, 2, 1, 0 }));
        }

        [Test]
        public void KozepsoParatlan()
        {
            Assert.That(H04Seged.Lista(1, 2, 3, 4, 5).Kozepso(), Is.EqualTo(3));
            Assert.That(H04Seged.Lista(1).Kozepso(), Is.EqualTo(1));
            Assert.That(H04Seged.Lista(1, 2).Kozepso(), Is.EqualTo(2));
        }

        [Test]
        public void UtolsoElottiHibak()
        {
            Assert.Throws<NincsElemKivetel>(() => H04Seged.Lista(1).UtolsoElotti());
            Assert.Throws<NincsElemKivetel>(() => new LancoltLista<int>().UtolsoElotti());
            Assert.That(H04Seged.Lista(1, 2).UtolsoElotti(), Is.EqualTo(1));
        }
    }
#endif

#if F4_4
    [TestFixture(Category = "4. hét", TestName = "4.4 DuplikatumokTorlese, Osszefesul")]
    public class F4_4_Tesztek
    {
        [Test]
        public void DuplikatumokTorlese()
        {
            LancoltLista<int> l = H04Seged.Lista(3, 1, 3, 2, 1);
            Assert.That(l.DuplikatumokTorlese(), Is.EqualTo(2));
            Assert.That(Seged.BejarElemek(l), Is.EqualTo(new[] { 3, 1, 2 }));
        }

        [Test]
        public void DuplikatumokEgymasUtan()
        {
            LancoltLista<int> l = H04Seged.Lista(5, 5, 5, 5);
            Assert.That(l.DuplikatumokTorlese(), Is.EqualTo(3));
            Assert.That(Seged.BejarElemek(l), Is.EqualTo(new[] { 5 }));
        }

        [Test]
        public void Osszefesul()
        {
            LancoltLista<int> a = H04Seged.Lista(1, 4, 6);
            LancoltLista<int> b = H04Seged.Lista(2, 4, 5, 9);
            LancoltLista<int> e = ListaMuveletek.Osszefesul(a, b);
            Assert.That(Seged.BejarElemek(e), Is.EqualTo(new[] { 1, 2, 4, 4, 5, 6, 9 }));
            Assert.That(Seged.BejarElemek(a), Is.EqualTo(new[] { 1, 4, 6 }), "A bemenet nem változhat.");
            Assert.That(Seged.BejarElemek(b), Is.EqualTo(new[] { 2, 4, 5, 9 }));
        }

        [Test]
        public void OsszefesulUressel()
        {
            LancoltLista<int> e = ListaMuveletek.Osszefesul(new LancoltLista<int>(), H04Seged.Lista(1, 2));
            Assert.That(Seged.BejarElemek(e), Is.EqualTo(new[] { 1, 2 }));
        }
    }
#endif

#if F4_5
    [TestFixture(Category = "4. hét", TestName = "4.5 LancoltSor Forgat, Hozzafuz")]
    public class F4_5_Tesztek
    {
        [Test]
        public void Forgat()
        {
            LancoltSor<int> s = H04Seged.Sor(1, 2, 3, 4, 5);
            s.Forgat(2);
            Assert.That(H04Seged.Kiurit(s), Is.EqualTo(new[] { 3, 4, 5, 1, 2 }));
            LancoltSor<int> s2 = H04Seged.Sor(1, 2, 3, 4, 5);
            s2.Forgat(7);
            Assert.That(H04Seged.Kiurit(s2), Is.EqualTo(new[] { 3, 4, 5, 1, 2 }));
        }

        [Test]
        public void ForgatUtanSorbaHelyes()
        {
            LancoltSor<int> s = H04Seged.Sor(1, 2, 3);
            s.Forgat(1);
            s.Sorba(4);   // a vege mutatónak az új utolsóra (1) kell mutatnia
            Assert.That(H04Seged.Kiurit(s), Is.EqualTo(new[] { 2, 3, 1, 4 }));
        }

        [Test]
        public void ForgatSzelsoEsetek()
        {
            LancoltSor<int> ures = new LancoltSor<int>();
            ures.Forgat(3);
            Assert.That(ures.Ures, Is.True);
            LancoltSor<int> s = H04Seged.Sor(1, 2, 3);
            s.Forgat(3);
            s.Forgat(0);
            Assert.That(H04Seged.Kiurit(s), Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.Throws<ArgumentException>(() => H04Seged.Sor(1).Forgat(-1));
        }

        [Test]
        public void Hozzafuz()
        {
            LancoltSor<int> a = H04Seged.Sor(1, 2);
            LancoltSor<int> b = H04Seged.Sor(3);
            a.Hozzafuz(b);
            Assert.That(b.Ures, Is.True);
            a.Sorba(4);
            Assert.That(H04Seged.Kiurit(a), Is.EqualTo(new[] { 1, 2, 3, 4 }));
        }

        [Test]
        public void HozzafuzUresekkel()
        {
            LancoltSor<int> a = new LancoltSor<int>();
            LancoltSor<int> b = H04Seged.Sor(1, 2);
            a.Hozzafuz(b);
            a.Sorba(3);
            Assert.That(H04Seged.Kiurit(a), Is.EqualTo(new[] { 1, 2, 3 }));
            LancoltSor<int> c = H04Seged.Sor(1);
            c.Hozzafuz(new LancoltSor<int>());
            c.Sorba(2);
            Assert.That(H04Seged.Kiurit(c), Is.EqualTo(new[] { 1, 2 }));
            // a kiürített másik sor újra használható
            b.Sorba(7);
            Assert.That(H04Seged.Kiurit(b), Is.EqualTo(new[] { 7 }));
        }
    }
#endif
}
