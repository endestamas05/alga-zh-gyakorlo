# ALGA gyakorló ZH feladatok (1–6. és 10. hét)

35 gyakorló feladat, hetenként 5, a minta ZH formájában: egy meglévő osztályt kell bővíteni vagy leszármaztatni, a részfeladatok mellett zárójelben a pontszám áll. A 7–9. hét (optimalizálás) kimaradt. Minden hétnél az 1–3. feladat alap vagy közepes nehézségű, a 4–5. (★) nehezebb.

- A neveket a labor feladatlap szerint, ékezet nélkül írd (pl. `FaHalmaz`, `HibasIndexKivetel`). Az indexelés 0-tól megy.
- Ha egy kivétel már szerepel az `ADT.cs`-ben, azt használd. Új kivétel: üres `public class X : Exception { }` ugyanabban a fájlban és névtérben.
- Ha leszármazottban kell felülírni valamit, az ősön a minimális módosítás megengedett: `virtual` a metódusra, `protected` a mezőre.
- Minden feladat mellett ott a **teszt kapcsolója** (pl. `F3_1`). A `Kezdo/Tesztek/Tesztek.csproj` fájlban kapcsold be, ha megoldottad (lásd `README.md`).
- A kiinduló kódban minden osztály, metódus, property, mező és helyi változó mellett rövid komment áll arról, mire való. Ha nem tudod, mit tárol egy mező (pl. `n`, `E`, `U`), ott nézd meg.
- Fordítható, részben kész megoldás többet ér, mint egy félbehagyott teljes. Minden részfeladat után fordíts.

---

## 1. hét – Imperatív paradigma

Fájl: `01_ImperativParadigma.cs`, névtér: `OE.ALGA.Paradigmak`. Alap: `FeladatTarolo<T>`, `FuggoFeladatTarolo<T>`, `IVegrehajthato`, `IFuggo`, `FeladatTaroloBejaro<T>`.

### 1.1 Feladat (8 pont) — kapcsoló: `F1_1`

Bővítsd ki a **FeladatTarolo&lt;T&gt;** osztályt:

- Legyen egy csak olvasható **Elemszam** tulajdonsága, ami a tárolt feladatok számát adja vissza (1)
- Legyen egy csak olvasható **Ures** tulajdonsága (1)
- Legyen egy **Kiurit()** metódusa, ami után a tároló üres, és újra feltölthető (1)
- Legyen egy **Torol(int index)** metódusa, ami kiveszi az adott indexű feladatot úgy, hogy a többi sorrendje megmarad (a mögötte lévők eggyel előrébb csúsznak). Hibás indexnél dobjon **HibasIndexKivetel**-t (5)

*Ellenőrző példa:* A, B, C felvétele, majd Torol(0) → Elemszam = 2, a bejárás sorrendje B, C. Ha a tároló mérete 3, ezután már csak egy elem fér bele, a következő felvétel **TaroloMegteltKivetel**.

### 1.2 Feladat (9 pont) — kapcsoló: `F1_2`

- Készíts egy **SzamlaloFeladat** osztályt, ami megvalósítja az **IVegrehajthato** interfészt. Legyen egy kívülről csak olvasható **Vegrehajtva** egész tulajdonsága, amit a **Vegrehajtas** minden hívása eggyel növel (3)
- A **FeladatTarolo&lt;T&gt;** kapjon egy **MindentVegrehajt(int ismetles)** túlterhelést, ami minden elemet *ismetles*-szer hajt végre. Ha ismetles &lt; 1, dobjon **ArgumentException**-t (3)
- Készíts egy **SzamlaloFeladatTarolo** osztályt, ami a **FeladatTarolo&lt;SzamlaloFeladat&gt;** leszármazottja, és van egy **OsszesVegrehajtas()** metódusa, ami a tárolt feladatok Vegrehajtva értékeinek összegét adja vissza (3)

*Ellenőrző példa:* 2 feladat, MindentVegrehajt(3), majd MindentVegrehajt() → OsszesVegrehajtas() = 8.

### 1.3 Feladat (10 pont) — kapcsoló: `F1_3`

Hozz létre egy **KorlatosFeladatTarolo&lt;T&gt;** osztályt (T : IVegrehajthato), ami a **FeladatTarolo&lt;T&gt;** leszármazottja:

- A konstruktor a méret mellett egy **maxFuttatas** egészet is kapjon, és tárolja el (2)
- Írd felül a **MindentVegrehajt** metódust: számolja, hányszor hívták, és ha a hívás túllépné a maxFuttatas-t, akkor egyik elemet se hajtsa végre, hanem dobjon egy új **TulSokFuttatasKivetel**-t (hozd létre!). Egyébként az ős metódusa fusson (hívd meg!) (5)
- Legyen egy **HatralevoFuttatas** csak olvasható tulajdonsága (1)
- Szükség szerint módosítsd minimálisan az őst (2)

*Ellenőrző példa:* maxFuttatas = 2 → az első két MindentVegrehajt rendben lefut, a harmadik kivételt dob, HatralevoFuttatas = 0.

### 1.4 Feladat ★ (12 pont) — kapcsoló: `F1_4`

Hozz létre egy **ForditottFeladatTarolo&lt;T&gt;** osztályt (T : IVegrehajthato), ami a **FeladatTarolo&lt;T&gt;** leszármazottja, és a bejárása visszafelé adja az elemeket:

- Készíts egy **ForditottFeladatTaroloBejaro&lt;T&gt;** osztályt (konstruktora: `(T[] tarolo, int n)`), ami megvalósítja az **IEnumerator&lt;T&gt;** interfészt, és az utoljára felvett elemtől az elsőig halad. A **Reset** után újra az elejéről (azaz az utolsó elemtől) induljon (6)
- A **ForditottFeladatTarolo&lt;T&gt;** bejárása (foreach) ezt a bejárót használja (4)
- A **MindentVegrehajt** is fordított sorrendben hajtsa végre az elemeket, és ehhez a saját bejáróját használja (foreach) (2)

*Ellenőrző példa:* A, B, C felvétele → foreach: C, B, A. Üres tárolón a foreach egyszer se fut le.

<details><summary>Tipp</summary>

Az ős GetEnumerator metódusa legyen virtual. Mivel az IEnumerable&lt;T&gt; és a nem generikus IEnumerable is GetEnumerator-t kér, mindkettőt kezeld. A bejáró aktuálisIndex kezdőértéke itt n legyen, és a MoveNext csökkentse.

</details>

### 1.5 Feladat ★ (13 pont) — kapcsoló: `F1_5`

- Készíts egy **ElofeltetelesFeladat** osztályt, ami megvalósítja az **IVegrehajthato** és **IFuggo** interfészt. A konstruktor kapjon egy másik ElofeltetelesFeladat-ot (lehet null). Legyen egy csak olvasható **Kesz** logikai tulajdonsága, amit a Vegrehajtas igazra állít. A **FuggosegTeljesul** akkor igaz, ha nincs előfeltétel, vagy az előfeltétel már kész (3)
- Hozz létre egy **TobbkorosFeladatTarolo&lt;T&gt;** osztályt (T : IVegrehajthato, IFuggo), ami a **FuggoFeladatTarolo&lt;T&gt;** leszármazottja. Legyen egy **TobbkorosVegrehajtas()** metódusa, ami körökben halad végig az elemeken: egy körben minden olyan elemet végrehajt, amit még nem hajtott végre és a függősége teljesül. Akkor áll meg, ha egy körben semmit nem hajtott végre. Minden elem legfeljebb egyszer fut le. Visszatérési értéke a végrehajtott elemek száma (7)
- Legyen egy **Elakadtak()** metódusa, ami egy tömbben visszaadja a végrehajtatlanul maradt elemeket, a felvétel sorrendjében (3)

*Ellenőrző példa:* A (nincs előfeltétel), B (előfeltétele A), C (előfeltétele B), felvétel sorrendje C, B, A → TobbkorosVegrehajtas() = 3 (körönként A, majd B, majd C, plusz egy üres kör). Ha egy D előfeltétele egy fel nem vett E, akkor D az Elakadtak között marad.

<details><summary>Tipp</summary>

Kell egy n méretű bool tömb, ami jelzi, melyik elem futott már. A külső ciklus egy do-while, ami addig megy, amíg az adott körben volt végrehajtás.

</details>

---

## 2. hét – Funkcionális paradigma

Fájl: `02_FunkcionalisParadigma.cs`, névtér: `OE.ALGA.Paradigmak`. Alap: `FeltetelesFeladatTarolo<T>` (a `FeladatTarolo<T>` leszármazottja), `FeltetelesVegrehajtas`, `BejaroFeltetel`, `FeltetelesFeladatTaroloBejaro<T>`.

### 2.1 Feladat (8 pont) — kapcsoló: `F2_1`

Bővítsd ki a **FeltetelesFeladatTarolo&lt;T&gt;** osztályt:

- Legyen egy **Megszamol(Func&lt;T, bool&gt; feltetel)** metódusa, ami visszaadja, hány elemre igaz a feltétel (3)
- Legyen egy **Mindegyik(Func&lt;T, bool&gt; feltetel)** metódusa, ami akkor ad igazat, ha minden elemre teljesül a feltétel (üres tárolóra igaz) (3)
- Legyen egy **Van(Func&lt;T, bool&gt; feltetel)** metódusa, ami akkor igaz, ha legalább egy elemre teljesül (2)

*Ellenőrző példa:* 3 SzamlaloFeladat (az 1.2-ből), az elsőt kétszer végrehajtod → Megszamol(x => x.Vegrehajtva > 0) = 1, Mindegyik(x => x.Vegrehajtva == 0) = hamis.

### 2.2 Feladat (9 pont) — kapcsoló: `F2_2`

- Legyen egy **Keres(Func&lt;T, bool&gt; feltetel)** metódusa, ami az első, feltételnek megfelelő elemet adja vissza. Ha nincs ilyen, dobjon **NincsElemKivetel**-t (3)
- Legyen egy **Szur(Func&lt;T, bool&gt; feltetel)** metódusa, ami egy új, **pontosan akkora** T[] tömböt ad vissza, ahány elem megfelel a feltételnek, a tárolás sorrendjében (4)
- Legyen egy **FeltetelesVegrehajtasSzamolva(Func&lt;T, bool&gt; feltetel)** metódusa, ami úgy működik, mint a FeltetelesVegrehajtas, de visszaadja, hány elemet hajtott végre (2)

### 2.3 Feladat (10 pont) — kapcsoló: `F2_3`

- Legyen egy **Vegrehajt(Func&lt;T, bool&gt; feltetel, Action&lt;T&gt; utana)** metódusa: minden feltételnek megfelelő elemre meghívja a Vegrehajtas-t, majd rögtön utána az *utana* eljárást az adott elemmel (4)
- Legyen egy generikus **Osszegez&lt;TR&gt;(TR kezdo, Func&lt;TR, T, TR&gt; lepes)** metódusa, ami a *kezdo* értékből indulva sorban minden elemre alkalmazza a lépést (akkumulátor), és a végeredményt adja vissza (4)
- Az Osszegez segítségével (ciklus nélkül!) írj egy FeltetelesFeladatTarolo&lt;SzamlaloFeladat&gt; objektumra hívható kifejezést, ami az összes végrehajtás számát adja (2)

*Ellenőrző példa:* Osszegez(0, (acc, x) => acc + 1) = Elemszam.

### 2.4 Feladat ★ (11 pont) — kapcsoló: `F2_4`

Bővítsd ki a **FeltetelesFeladatTarolo&lt;T&gt;** bejárását:

- Legyen egy **BejaroFeltetelHozzaad(Func&lt;T, bool&gt; uj)** metódusa. Ha a BejaroFeltetel még nincs beállítva, akkor egyszerűen *uj* legyen. Ha már van, akkor az új feltétel a régi **ÉS** az új legyen (a bejárás csak azokat adja, amire mindkettő igaz) (6)
- Legyen egy **BejaroFeltetelTorles()** metódusa, ami után a bejárás ismét minden elemet visszaad (1)
- Legyen egy **BejaroFeltetelTagadas()** metódusa, ami az aktuális feltételt az ellentettjére cseréli (ha nincs feltétel, akkor utána egyetlen elemet se adjon vissza a bejárás) (4)

*Ellenőrző példa:* 1..10 végrehajtásszámú feladatok, BejaroFeltetelHozzaad(x => x.Vegrehajtva > 3), majd BejaroFeltetelHozzaad(x => x.Vegrehajtva % 2 == 0) → foreach: 4, 6, 8, 10. Tagadás után: 1, 2, 3, 5, 7, 9.

<details><summary>Tipp</summary>

Csapda: a `BejaroFeltetel = x => BejaroFeltetel(x) && uj(x)` végtelen rekurziót okoz, mert a lambda a mezőt olvassa futáskor, nem a régi értékét. Előbb mentsd a régi függvényt egy lokális változóba (`var regi = BejaroFeltetel;`), és a lambdában azt használd.

</details>

### 2.5 Feladat ★ (13 pont) — kapcsoló: `F2_5`

Készíts lusta leképezést a tárolóhoz, **yield nélkül**:

- Hozz létre egy **LekepezoBejaro&lt;T, TR&gt;** osztályt, ami az **IEnumerator&lt;TR&gt;** interfészt valósítja meg. A konstruktor kapja meg a tároló tömbjét, az elemszámot, egy Func&lt;T, bool&gt; szűrőt és egy Func&lt;T, TR&gt; leképezést (ebben a sorrendben). A bejárás a szűrőnek megfelelő elemekre a leképezés eredményét adja (6)
- A leképezés az elemre csak akkor fusson le, amikor a bejárás odaér (lusta kiértékelés), és elemenként legfeljebb egyszer: a **Current** többszöri olvasása ne hívja újra (3)
- Hozz létre egy **Lekepezes&lt;T, TR&gt;** osztályt, ami **IEnumerable&lt;TR&gt;**, és a **FeltetelesFeladatTarolo&lt;T&gt;** kapjon egy **Lekepez&lt;TR&gt;(Func&lt;T, TR&gt; f)** metódust, ami ilyet (Lekepezes&lt;T, TR&gt;) ad vissza. Szűrőként a BejaroFeltetel-t használja, ha be van állítva, egyébként mindent engedjen át (4)

*Ellenőrző példa:* számláló lambdával ellenőrizd: a Lekepez hívása után a leképezés még 0-szor futott, egy foreach után pontosan annyiszor, ahány elem átment a szűrőn.

---

## 3. hét – Tömb alapú implementációk

Fájl: `03_TombImplementacio.cs`, névtér: `OE.ALGA.Adatszerkezetek`. Alap: `TombVerem<T>` (E, n), `TombSor<T>` (E, e, u, n, körkörös), `TombLista<T>` (dinamikusan duplázódó tömb).

### 3.1 Feladat (8 pont) — kapcsoló: `F3_1`

Bővítsd ki a **TombVerem&lt;T&gt;** osztályt:

- Legyen egy csak olvasható **Elemszam** és egy **Tele** tulajdonsága (2)
- Legyen egy **Kiurit()** metódusa (1)
- Legyen egy **Felso(int k)** túlterhelése, ami kivétel nélkül visszaadja a tetejétől számított k. elemet (k = 0 a legfelső). Hibás k esetén dobjon **HibasIndexKivetel**-t (3)
- Legyen egy **Tartalmaz(T ertek)** metódusa (Equals alapján) (2)

*Ellenőrző példa:* Verembe 1, 2, 3 → Felso(0) = 3, Felso(2) = 1, Felso(3) kivétel, Elemszam továbbra is 3.

### 3.2 Feladat (9 pont) — kapcsoló: `F3_2`

Bővítsd ki a **TombLista&lt;T&gt;** osztályt:

- Legyen egy **Keres(T ertek)** metódusa, ami az első előfordulás indexét adja, vagy -1-et, ha nincs benne (3)
- Legyen egy **TorolIndex(int index)** metódusa, ami az adott indexű elemet törli, a mögötte lévőket előrébb csúsztatja. Hibás indexnél **HibasIndexKivetel** (4)
- Legyen egy csak olvasható **Kapacitas** tulajdonsága, ami a belső tömb aktuális méretét adja (2)

*Ellenőrző példa:* kezdeti méret 2, Hozzafuz 1, 2, 3 → Kapacitas = 4. TorolIndex(0) → Kiolvas(0) = 2, Elemszam = 2.

### 3.3 Feladat (10 pont) — kapcsoló: `F3_3`

Hozz létre egy **TombKetvegusor&lt;T&gt;** osztályt, ami a **TombSor&lt;T&gt;** leszármazottja (a tömb továbbra is körkörös):

- A konstruktor a méretet adja tovább az ősnek (1)
- Legyen egy **ElejereBeszur(T ertek)** metódusa, ami a sor elejére tesz elemet (ez lesz a következő **Sorbol** eredménye). Ha nincs hely, **NincsHelyKivetel** (4)
- Legyen egy **VegerolKivesz()** metódusa, ami a legutoljára bekerült elemet veszi ki. Üres sornál **NincsElemKivetel** (4)
- Szükség szerint módosítsd minimálisan az őst (1)

*Ellenőrző példa:* méret 3, Sorba(1), Sorba(2), ElejereBeszur(0) → Sorbol = 0, VegerolKivesz = 2, Sorbol = 1.

<details><summary>Tipp</summary>

Az index csökkentésénél a körkörösség miatt `(e - 1 + E.Length) % E.Length` kell, mert C#-ban a negatív szám maradéka negatív.

</details>

### 3.4 Feladat ★ (12 pont) — kapcsoló: `F3_4`

Hozz létre egy **RendezettTombLista&lt;T&gt;** osztályt (T : IComparable&lt;T&gt;), ami a **TombLista&lt;T&gt;** leszármazottja, és mindig növekvő sorrendben tárolja az elemeket:

- A konstruktor a kezdeti méretet adja tovább (1)
- Írd felül a **Hozzafuz** metódust: az új elem a rendezettségnek megfelelő helyre kerüljön (egyenlő elemek közül az újabb hátrébb). A beszúráshoz az ős **Beszur** metódusát hívd! (5)
- A **Beszur(index, ertek)** és **Modosit(index, ertek)** dobjon egy új **RendezettsegSertesKivetel**-t (hozd létre), ha a művelet után a lista nem lenne rendezett, egyébként az ős művelete fusson (4)
- Szükség szerint módosítsd minimálisan az őst (2)

*Ellenőrző példa:* Hozzafuz 5, 1, 4, 1 → 1, 1, 4, 5. Modosit(2, 2) rendben (1, 1, 2, 5), Modosit(0, 9) kivétel.

### 3.5 Feladat ★ (13 pont) — kapcsoló: `F3_5`

Hozz létre egy **MinimumVerem&lt;T&gt;** osztályt (T : IComparable&lt;T&gt;), ami megvalósítja a **Verem&lt;T&gt;** interfészt:

- Belül **két TombVerem&lt;T&gt;** objektumot használjon (kompozíció, nem leszármazás): az egyik az elemeket, a másik a mindenkori minimumokat tárolja. A konstruktor egy *meret* paramétert kap, ekkora legyen mindkét verem (3)
- Valósítsd meg a Verembe, Verembol, Felso, Ures műveleteket (5)
- Legyen egy **Minimum()** metódusa, ami **O(1)** időben adja vissza a veremben lévő legkisebb elemet. Üres veremnél **NincsElemKivetel** (5)

*Ellenőrző példa:* Verembe 5, 3, 7, 3 → Minimum = 3. Verembol (3) → Minimum = 3. Verembol (7) → 3. Verembol (3) → 5.

<details><summary>Tipp</summary>

A minimum verembe akkor tegyél, ha az új elem **kisebb vagy egyenlő** a mostani minimumnál, és akkor vegyél ki belőle, ha a kivett elem egyenlő a tetejével. Szigorú kisebb esetén az ellenőrző példa két 3-asa elrontja.

</details>

---

## 4. hét – Láncolt implementációk

Fájl: `04_LancoltImplementacio.cs`, névtér: `OE.ALGA.Adatszerkezetek`. Alap: `LancElem<T>` (tart, kov), `LancoltVerem<T>` (fej), `LancoltSor<T>` (fej, vege), `LancoltLista<T>` (fej), `LancoltListaBejaro<T>`.

Ahol a feladat „új LancElem létrehozása nélkül” kér valamit, ott csak a meglévő elemek *kov* mutatóit szabad átállítani.

### 4.1 Feladat (8 pont) — kapcsoló: `F4_1`

Bővítsd ki a **LancoltSor&lt;T&gt;** és a **LancoltVerem&lt;T&gt;** osztályt:

- Mindkettőnek legyen egy csak olvasható **Elemszam** tulajdonsága, ami a láncot végigjárva számol (2)
- A sornak legyen egy **Utolso()** metódusa, ami kivétel nélkül visszaadja a legutoljára berakott elemet. Üres sornál **NincsElemKivetel** (2)
- Mindkettőnek legyen egy **Kiurit()** metódusa (sornál a *vege* mutatóra is figyelj!) (2)
- A veremnek legyen egy **Masolat()** metódusa, ami egy új LancoltVerem&lt;T&gt;-et ad vissza ugyanazokkal az elemekkel, ugyanabban a sorrendben (a másolat Verembol-je ugyanazt adja, mint az eredetié) (2)

*Ellenőrző példa:* Sorba 1, 2, 3, Kiurit, Sorba 9 → Elso = 9 és Utolso = 9.

### 4.2 Feladat (9 pont) — kapcsoló: `F4_2`

Bővítsd ki a **LancoltLista&lt;T&gt;** osztályt:

- Legyen egy **Keres(T ertek)** metódusa, ami az első előfordulás indexét adja, vagy -1-et (3)
- Legyen egy **TorolIndex(int index)** metódusa, hibás indexnél **HibasIndexKivetel**. Figyelj a 0. elem törlésére (fej változik)! (4)
- Legyen egy **TombbeMasol()** metódusa, ami egy pontosan Elemszam méretű T[] tömbben adja vissza az elemeket (2)

### 4.3 Feladat (10 pont) — kapcsoló: `F4_3`

Bővítsd ki a **LancoltLista&lt;T&gt;** osztályt:

- Legyen egy **Megfordit()** metódusa, ami helyben megfordítja a listát, **új LancElem létrehozása nélkül** (5)
- Legyen egy **UtolsoElotti()** metódusa, ami az utolsó előtti elemet adja vissza, ha nincs ilyen, **NincsElemKivetel** (2)
- Legyen egy **Kozepso()** metódusa, ami egyetlen bejárással (két mutató: egy lassú és egy dupla sebességű) adja vissza a középső elemet. Páros elemszámnál a két középső közül a másodikat. Üres listánál **NincsElemKivetel** (3)

*Ellenőrző példa:* 1, 2, 3, 4 → Megfordit után 4, 3, 2, 1, Kozepso = 2, UtolsoElotti = 2.

<details><summary>Tipp</summary>

Megfordítás három mutatóval: `elozo = null`, `akt = fej`. Ciklusban: `kov = akt.kov; akt.kov = elozo; elozo = akt; akt = kov;`. A végén `fej = elozo`.

</details>

### 4.4 Feladat ★ (12 pont) — kapcsoló: `F4_4`

- Bővítsd ki a **LancoltLista&lt;T&gt;** osztályt egy **DuplikatumokTorlese()** metódussal, ami minden értéknek csak az első előfordulását hagyja meg (Equals alapján), az elemek sorrendje nem változik. A törlés a lánc átláncolásával történjen. Visszatérési értéke a törölt elemek száma (6)
- Készíts egy **ListaMuveletek** statikus osztályt, benne egy **Osszefesul&lt;T&gt;(LancoltLista&lt;T&gt; a, LancoltLista&lt;T&gt; b)** metódussal (T : IComparable&lt;T&gt;). A két bemenet növekvően rendezett, az eredmény egy új, rendezett lista mindkét lista összes elemével. A bemenetek ne változzanak. A bejáráshoz a lista bejáróját használd, ne a Kiolvas-t (6)

*Ellenőrző példa:* 3, 1, 3, 2, 1 → DuplikatumokTorlese = 2, marad 3, 1, 2. Osszefesul(1, 4, 6 ; 2, 4, 5, 9) → 1, 2, 4, 4, 5, 6, 9.

<details><summary>Tipp</summary>

A Kiolvas(i) egy láncolt listán O(i), ciklusban használva O(n²). Két IEnumerator-ral (MoveNext / Current) egyszerre léptetheted a két listát.

</details>

### 4.5 Feladat ★ (13 pont) — kapcsoló: `F4_5`

Bővítsd ki a **LancoltSor&lt;T&gt;** osztályt:

- Legyen egy **Forgat(int k)** metódusa, ami az első k elemet a sor végére teszi (sorrendjük megmarad), **új LancElem létrehozása nélkül**, pusztán a mutatók átállításával. Ha k nagyobb az elemszámnál, k mod Elemszam lépést forgasson; negatív k-ra **ArgumentException** (6)
- Legyen egy **Hozzafuz(LancoltSor&lt;T&gt; masik)** metódusa, ami O(1) időben a sor végére láncolja a másik sor összes elemét, majd a másik sort kiüríti. Kezeld, ha bármelyik üres! (5)
- Üres sorra a Forgat ne csináljon semmit (2)

*Ellenőrző példa:* 1, 2, 3, 4, 5 → Forgat(2) után 3, 4, 5, 1, 2. Forgat(7) ugyanazt adja, mint Forgat(2). (1, 2) Hozzafuz (3) → 1, 2, 3, utána Sorba(4) a végére kerül, a másik sor Ures = igaz.

<details><summary>Tipp</summary>

Forgat: lépj el a k. elemig (új utolsó), `vege.kov = fej`, az új fej a k. elem rákövetkezője, majd az új utolsó kov-ja null. Ha k mod n = 0, ne nyúlj semmihez. Hozzafuz után a *vege* mutató a másik sor *vege* legyen.

</details>

---

## 5. hét – Bináris keresőfa

Fájl: `05_BinarisKeresoFa.cs`, névtér: `OE.ALGA.Adatszerkezetek`. Alap: `FaElem<T>`, `FaHalmaz<T>` (gyoker, beszúrás, keresés, törlés, Preorder / Inorder / Postorder bejárások). A jegyzetben a csúcs mezői `tart`, `bal`, `jobb`; a saját kódodban `Tartalom`, `Bal`, `Jobb`. A rekurzív részeket a jegyzet mintájára írd: egy publikus metódus + egy statikus `Reszfa...` segédmetódus.

**Közös ellenőrző fa** (így hivatkozunk rá lent): beszúrás sorrendje 50, 30, 70, 20, 40, 60, 80, 35.

### 5.1 Feladat (9 pont) — kapcsoló: `F5_1`

Bővítsd ki a **FaHalmaz&lt;T&gt;** osztályt:

- Legyen egy **Elemszam()** metódusa (rekurzívan, `ReszfaElemszam` segédmetódussal) (3)
- Legyen egy **Magassag()** metódusa: üres fa 0, egyetlen elem 1 (3)
- Legyen egy **Minimum()** és **Maximum()** metódusa, üres fánál **NincsElemKivetel** (3)

*Ellenőrző példa (közös fa):* Elemszam = 8, Magassag = 4, Minimum = 20, Maximum = 80.

### 5.2 Feladat (9 pont) — kapcsoló: `F5_2`

- Legyen egy **LevelekSzama()** metódusa (levél: nincs gyereke) (3)
- Legyen egy **SzintenLevok(int szint)** metódusa, ami megadja, hány csomópont van az adott mélységben (a gyökér a 0. szint) (3)
- Legyen egy **InOrderTombbe()** metódusa, ami egy pontosan Elemszam méretű tömbben, növekvő sorrendben adja vissza az elemeket. Használd a meglévő inorder bejárást egy lambdával! (3)

*Ellenőrző példa (közös fa):* LevelekSzama = 4 (20, 35, 60, 80), SzintenLevok(2) = 4, SzintenLevok(3) = 1, SzintenLevok(5) = 0.

### 5.3 Feladat (10 pont) — kapcsoló: `F5_3`

- Legyen egy **IntervallumBejaras(T also, T felso, Action&lt;T&gt; muvelet)** metódusa, ami növekvő sorrendben minden [also, felso] közé eső elemre meghívja a műveletet. Olyan részfába ne lépjen be, amelyikben biztosan nincs ilyen elem (6)
- Legyen egy **Melyseg(T ertek)** metódusa, ami megadja az elem szintjét (gyökér 0), ha nincs benne, **NincsElemKivetel** (4)

*Ellenőrző példa (közös fa):* [33, 65] → 35, 40, 50, 60. Melyseg(35) = 3, Melyseg(70) = 1.

<details><summary>Tipp</summary>

Vágás: balra csak akkor kell menni, ha `also < p.tart`, jobbra csak ha `p.tart < felso`. Az inorder sorrend: bal, aktuális (ha a határok közé esik), jobb. A teszt összehasonlítás-számlálással ellenőrzi, hogy tényleg vágsz.

</details>

### 5.4 Feladat ★ (12 pont) — kapcsoló: `F5_4`

- Legyen egy **KovetkezoNagyobb(T ertek)** metódusa, ami a halmaz legkisebb, *ertek*-nél **szigorúan nagyobb** elemét adja vissza (az *ertek*-nek nem kell a halmazban lennie). Ha nincs ilyen, **NincsElemKivetel**. Egyetlen gyökértől lefelé haladó úttal oldd meg, ne bejárással (6)
- Legyen egy **KiegyensulyozottE()** metódusa: igaz, ha minden csomópontnál a bal és jobb részfa magassága legfeljebb 1-gyel tér el (6)

*Ellenőrző példa (közös fa):* KovetkezoNagyobb(40) = 50, (45) = 50, (36) = 40, (10) = 20, (80) kivétel. KiegyensulyozottE = igaz. Ha beszúrod a 36-ot is → hamis (a 40-es csomópont bal részfája 2, jobb 0 magas).

<details><summary>Tipp</summary>

KovetkezoNagyobb: ha `ertek < p.tart`, akkor p jelölt, jegyezd meg, és menj balra (hátha van kisebb jelölt); egyébként menj jobbra. KiegyensulyozottE: egy segédfüggvény adja vissza a magasságot, vagy -1-et, ha a részfa már nem kiegyensúlyozott, így O(n) marad.

</details>

### 5.5 Feladat ★ (13 pont) — kapcsoló: `F5_5`

- Legyen egy **Unio(FaHalmaz&lt;T&gt; masik)** és egy **Metszet(FaHalmaz&lt;T&gt; masik)** metódusa, ami egy **új** FaHalmaz&lt;T&gt;-t ad vissza, a két bemeneti halmaz ne változzon (5)
- Legyen egy **Reszhalmaza(FaHalmaz&lt;T&gt; masik)** metódusa: igaz, ha ennek a halmaznak minden eleme benne van a másikban (3)
- Legyen egy **TorolHa(Func&lt;T, bool&gt; feltetel)** metódusa, ami minden feltételnek megfelelő elemet töröl, és visszaadja a töröltek számát (5)

*Ellenőrző példa:* {1, 2, 3, 4} és {3, 4, 5} → Unio inorderben 1, 2, 3, 4, 5, Metszet 3, 4. A közös fán TorolHa(x => x % 20 == 0) = 4 (20, 40, 60, 80), és inorderben marad 30, 35, 50, 70.

<details><summary>Tipp</summary>

Bejárás közben ne törölj a fából, mert a törlés átállítja a mutatókat, és a bejárás eltévedhet. Előbb gyűjtsd ki a törlendőket (pl. a saját LancoltLista-dba), utána töröld őket egyesével.

</details>

---

## 6. hét – Szótár (hasító tábla túlcsordulási területtel)

Fájl: `06_Szotar.cs`, névtér: `OE.ALGA.Adatszerkezetek`. Alap: `SzotarElem<K, T>` (kulcs, tart), `HasitoSzotarTulcsordulasiTerulettel<K, T>` (E tömb, h függvény, U láncolt lista, KulcsKeres, Beir, Kiolvas, Torol).

Az ellenőrző példákhoz érdemes saját hasítófüggvényt adni, pl. `new HasitoSzotarTulcsordulasiTerulettel<int, string>(5, x => x)`, így tudod, melyik kulcs ütközik.

### 6.1 Feladat (8 pont) — kapcsoló: `F6_1`

Bővítsd ki a **HasitoSzotarTulcsordulasiTerulettel&lt;K, T&gt;** osztályt:

- Legyen egy **KiolvasVagyAlap(K kulcs, T alap)** metódusa, ami nem dob kivételt: ha nincs ilyen kulcs, az *alap* értéket adja vissza. Használd a KulcsKeres-t (2)
- Legyen egy csak olvasható **TulcsordultDarab** tulajdonsága: hány elem van az U listában (2)
- Legyen egy csak olvasható **Toltottseg** tulajdonsága (double): az E tömb foglalt helyeinek aránya (0 és 1 között) (2)
- Legyen egy **Kiurit()** metódusa (2)

*Ellenőrző példa:* méret 5, h(x) = x, Beir 1, 6, 11, 2 → TulcsordultDarab = 2, Toltottseg = 0,4.

### 6.2 Feladat (9 pont) — kapcsoló: `F6_2`

- Legyen egy **indexelője**: `public T this[K kulcs]`. Olvasáskor a Kiolvas, íráskor a Beir működjön (3)
- Legyen egy **Kulcsok()** metódusa, ami egy **LancoltLista&lt;K&gt;**-ban adja vissza az összes kulcsot: előbb az E tömbben lévőket index szerint, utána az U-ban lévőket (4)
- Legyen egy **Ertekek()** metódusa ugyanígy az értékekre, **LancoltLista&lt;T&gt;**-ban (2)

*Ellenőrző példa:* méret 5, h(x) = x, sz[7] = "a", sz[2] = "b", sz[3] = "c", sz[7] = "d" → Kulcsok: 7, 3, 2 (a 7 a 2-es helyre kerül, a 3 a 3-asra, a 2 a túlcsordulási területre), sz[7] = "d".

### 6.3 Feladat (10 pont) — kapcsoló: `F6_3`

- Legyen egy **Modosit(K kulcs, Func&lt;T, T&gt; f)** metódusa, ami a kulcshoz tartozó értéket f(régi érték)-re cseréli. Ha nincs ilyen kulcs, **HibasKulcsKivetel** (3)
- Legyen egy **BeirHaNincs(K kulcs, T ertek)** metódusa: csak akkor ír be, ha a kulcs még nem szerepel; visszatérési értéke, hogy történt-e beírás (3)
- Hozz létre egy **SzogyujtoSzotar** osztályt (konstruktora: `(int meret)`), ami a **HasitoSzotarTulcsordulasiTerulettel&lt;char, LancoltLista&lt;string&gt;&gt;** leszármazottja. Legyen egy **Felvesz(string szo)** metódusa, ami a szót a kezdőbetűje alatti listához fűzi (ha még nincs lista, létrehozza) (4)

*Ellenőrző példa:* Felvesz("alma"), Felvesz("bab"), Felvesz("ananasz") → Kiolvas('a').Elemszam = 2.

### 6.4 Feladat ★ (12 pont) — kapcsoló: `F6_4`

Javítsd a **Torol** működését, hogy a tömb ne maradjon feleslegesen üres:

- Ha a törölt elem az E tömbben volt, és az U listában van olyan elem, amelynek h(kulcs) értéke pont erre a helyre mutat, akkor az U-ban **legelöl** lévő ilyen elemet vedd ki a listából, és tedd a felszabadult tömbhelyre (7)
- A többi művelet (Kiolvas, Beir, KulcsKeres) ezután is helyesen működjön (2)
- Nem létező kulcs törlésekor továbbra is **HibasKulcsKivetel** (1)
- Legyen egy **TombbenVan(K kulcs)** metódusa, amivel ellenőrizhető, hogy egy kulcs az E tömbben van-e (2)

*Ellenőrző példa:* méret 5, h(x) = x, Beir 1, 6, 11 → Torol(1) után TombbenVan(6) = igaz, TulcsordultDarab = 1, Kiolvas(11) működik.

<details><summary>Tipp</summary>

A LancoltLista Torol(ertek) metódusa Equals alapján töröl. A SzotarElem-nek nincs saját Equals-e, ezért referencia szerint hasonlít: ha pontosan azt az objektumot adod át, amit bejárással megtaláltál, jól működik.

</details>

### 6.5 Feladat ★ (13 pont) — kapcsoló: `F6_5`

Valósíts meg újrahasítást (rehash):

- Tárold el egy mezőben a konstruktorban kapott eredeti *hasitoFuggveny*-t (1)
- Legyen egy **Atmeretez(int ujMeret)** metódusa: új E tömböt és üres U listát hoz létre, a h függvényt az új mérethez igazítja, majd minden korábbi elemet (tömbből és listából is) újra beír (6)
- A **Beir** automatikusan hívja meg az Atmeretez(2 · régi méret)-et, ha a beírás után a túlcsordulási területen több elem van, mint a tömbméret fele (4)
- Az átméretezés után minden kulcs kiolvasható maradjon a régi értékével (2)

*Ellenőrző példa:* méret 4, h(x) = x, Beir 0, 4, 8, 12 → a 12 beírása után az U-ban 3 elem lenne (> 2), ezért a méret 8 lesz. Utána a tömbben a 0 és a 4 van (0 és 4 index), az U-ban a 8 és a 12 (TulcsordultDarab = 2, ez nem több, mint 8 / 2), mind a 4 kulcs kiolvasható. (A teszt a 6.1-es TulcsordultDarab-ot is használja.)

<details><summary>Tipp</summary>

Figyelj, hogy a h függvény hogyan számolja a mod-ot: ha a lambda a `meret` paramétert zárta be, az átméretezés után is a régi mérettel osztana. Újra kell építeni az eredeti függvényből az új mérettel. Az újrabeírás közben ne induljon újabb átméretezés (pl. egy logikai jelzővel).

</details>

---

## 10. hét – Súlyozatlan gráf, bejárások

Fájl: `10_SulyozatlanGraf.cs`, névtér: `OE.ALGA.Adatszerkezetek`. Alap: `EgeszGrafEl` (Honnan, Hova), `CsucsmatrixSulyozatlanEgeszGraf` (n, M logikai mátrix, UjEl, VezetEl, Szomszedai), `GrafBejarasok` (SzelessegiBejaras, MelysegiBejaras, MelysegiBejarasRekurzio). A gráf irányított: az UjEl(a, b) csak az a → b élt veszi fel.

**Közös ellenőrző gráf:** n = 6, élek 0→1, 0→2, 1→3, 2→3, 3→4, az 5-ös csúcs izolált.

### 10.1 Feladat (8 pont) — kapcsoló: `F10_1`

Bővítsd ki a **CsucsmatrixSulyozatlanEgeszGraf** osztályt:

- Legyen egy **KiFok(int csucs)** és egy **BeFok(int csucs)** metódusa (2 + 2)
- Legyen egy **ElTorol(int honnan, int hova)** metódusa. Ha nincs ilyen él, dobjon **NincsElKivetel**-t (ez már az ADT.cs-ben van) (2)
- Legyen egy **IranyitatlanUjEl(int a, int b)** metódusa, ami mindkét irányú élt felveszi (1)
- Hibás csúcsszámnál (&lt; 0 vagy ≥ n) a KiFok és BeFok dobjon **HibasIndexKivetel**-t (1)

*Ellenőrző példa (közös gráf):* KiFok(0) = 2, BeFok(3) = 2, BeFok(0) = 0, KiFok(5) = 0. ElTorol(3, 4) után ElekSzama = 4.

### 10.2 Feladat (9 pont) — kapcsoló: `F10_2`

Bővítsd ki a **GrafBejarasok** osztályt:

- Legyen egy statikus generikus **Elerheto&lt;V, E&gt;(Graf&lt;V, E&gt; g, V honnan, V hova)** metódusa (V : IComparable&lt;V&gt;), ami a SzelessegiBejaras-t felhasználva mondja meg, hogy *hova* elérhető-e *honnan*-ból (3)
- Legyen egy statikus **ElertCsucsokSzama&lt;V, E&gt;(Graf&lt;V, E&gt; g, V start)** metódusa, ami a MelysegiBejaras művelet paraméterével (lambdával) számolja meg az elért csúcsokat (3)
- A gráfnak legyen egy **OsszefuggoE()** metódusa: irányítatlan (IranyitatlanUjEl-lel épített) gráfnál igaz, ha a 0-s csúcsból minden csúcs elérhető (3)

*Ellenőrző példa (közös gráf):* Elerheto(0, 4) = igaz, Elerheto(4, 0) = hamis, ElertCsucsokSzama(0) = 5, ElertCsucsokSzama(5) = 1.

### 10.3 Feladat (10 pont) — kapcsoló: `F10_3`

- A **GrafBejarasok** kapjon egy statikus **Tavolsagok(CsucsmatrixSulyozatlanEgeszGraf g, int start)** metódust, ami egy n méretű int[] tömbben adja vissza, hány élen keresztül érhető el minden csúcs a start-ból (start: 0, elérhetetlen: -1). A szint szerinti haladáshoz a saját sor osztályodat használd (TombSor vagy LancoltSor) (7)
- Legyen egy statikus **Excentricitas(g, start)** metódusa: a start-ból elérhető csúcsok közül a legtávolabbi távolsága (3)

*Ellenőrző példa (közös gráf):* Tavolsagok(0) = {0, 1, 1, 2, 3, -1}, Excentricitas(0) = 3.

<details><summary>Tipp</summary>

Ez a szélességi bejárás, csak a „látott” halmaz helyett a távolság tömb jelzi a látogatottságot (-1 = még nem láttuk). Amikor egy szomszédot először látsz, `d[szomszed] = d[aktualis] + 1`, és mehet a sorba.

</details>

### 10.4 Feladat ★ (12 pont) — kapcsoló: `F10_4`

- Legyen egy **LegrovidebbUt(CsucsmatrixSulyozatlanEgeszGraf g, int honnan, int hova)** statikus metódus a GrafBejarasok-ban, ami egy **LancoltLista&lt;int&gt;**-ben adja vissza a legkevesebb élből álló utat (az első elem honnan, az utolsó hova). Ha nincs út, üres listát adjon. Szélességi bejárás közben jegyezd fel minden csúcs elődjét, majd az elődökön visszafelé lépve építsd fel az utat (7)
- Legyen egy **KomponensekSzama()** metódusa a gráfnak (irányítatlan gráfra): ismételten indíts mélységi bejárást minden olyan csúcsból, amit még egyik bejárás sem ért el (5)

*Ellenőrző példa:* közös gráfon LegrovidebbUt(0, 4) 4 csúcsból áll (0, 1, 3, 4 vagy 0, 2, 3, 4 is jó), LegrovidebbUt(4, 0) üres. Irányítatlan gráf, n = 6, élek {0,1}, {1,2}, {3,4} → KomponensekSzama = 3.

<details><summary>Tipp</summary>

Az elődökön visszafelé haladva fordított sorrendet kapsz: vagy a lista elejére szúrj (Beszur(0, x)), vagy a végén fordítsd meg (4.3 Megfordit).

</details>

### 10.5 Feladat ★ (13 pont) — kapcsoló: `F10_5`

- Legyen egy **VanKor()** metódusa az irányított gráfnak. Mélységi bejárással dolgozz, háromféle állapottal: még nem látott, feldolgozás alatt (a rekurziós veremben van), kész. Kör van, ha él vezet egy „feldolgozás alatt” állapotú csúcsba (6)
- Legyen egy **TopologikusSorrend()** metódusa, ami int[] tömbben adja vissza a csúcsokat úgy, hogy minden a → b élnél a előbb szerepel, mint b. Ha a gráfban kör van, dobjon egy új **KorTalalhatoKivetel**-t (hozd létre) (7)

*Ellenőrző példa (közös gráf):* VanKor = hamis. Egy helyes topologikus sorrend: 5, 0, 2, 1, 3, 4 (több is helyes; a teszt azt nézi, hogy minden él előre mutat-e). A 4→0 él felvétele után VanKor = igaz, és a TopologikusSorrend kivételt dob.

<details><summary>Tipp</summary>

Topologikus sorrend mélységi bejárással: amikor egy csúcs „kész” lesz (minden szomszédját feldolgoztad), tedd a kimenet **elejére** (vagy egy verembe, és a végén ürítsd ki). Ezt minden még nem látott csúcsból indítsd el, különben az izolált csúcsok kimaradnak.

</details>
