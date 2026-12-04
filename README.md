# ALGA ZH gyakorló

Gyakorló feladatok az *Algoritmusok és adatszerkezetek* ZH-ra (1–6. és 10. hét, az optimalizálás nélkül), NUnit tesztekkel és teljes megoldókulccsal.

## Mi hol van

| Mappa / fájl | Mire való |
| --- | --- |
| `FELADATOK.md` | A 35 feladat leírása (hetenként 5, a 4–5. a nehezebb), ellenőrző példákkal és lenyitható tippekkel. |
| `Kezdo/` | **Ebben dolgozz.** Az ALGA projekt a labor megoldásaimmal (kiindulási állapot), mellette a `Tesztek` NUnit projekt. Megnyitás: `Kezdo/Kezdo.sln`. |
| `Megoldas/` | **Megoldókulcs.** Ugyanez a projekt mind a 35 feladat megoldásával, rövid kommentekkel, és ugyanazokkal a tesztekkel, mind bekapcsolva (114 teszt, mind zöld). Megnyitás: `Megoldas/Megoldas.sln`. |

Mindkét projektben minden osztály, metódus és property fölött egy rövid komment mondja meg, mit csinál, a mezők és helyi változók sorvégén pedig az, hogy mire valók.

A megoldások a fájlokban `ZH GYAKORLÓ x.y` jelölésű blokkokban vannak, így könnyű megtalálni őket (pl. keresés: `ZH GYAKORLÓ 3.4`). Ahol egy feladat az ős minimális módosítását kérte (`virtual`, `protected`), ott ez is meg van jelölve.

## Hogyan gyakorolj

1. Nyisd meg a `Kezdo/Kezdo.sln`-t, és válassz egy feladatot a `FELADATOK.md`-ből.
2. Írd meg a megoldást a megfelelő fájlba (pl. `Kezdo/ALGA/Adatszerkezetek/03_TombImplementacio.cs`).
3. Kapcsold be a feladat tesztjét a `Kezdo/Tesztek/Tesztek.csproj` fájlban:

   ```xml
   <DefineConstants>$(DefineConstants);F3_1</DefineConstants>
   ```

   Több feladatnál pontosvesszővel elválasztva: `$(DefineConstants);F3_1;F3_2;F5_4`.
4. Futtasd a teszteket (Visual Studio: Test Explorer, vagy parancssorból):

   ```
   cd Kezdo
   dotnet test
   ```

5. Ha elakadsz vagy összevetnéd, nézd meg a `Megoldas/` mappában ugyanazt a fájlt.

**Miért kell kapcsoló?** A tesztek olyan metódusokra hivatkoznak, amik a feladat megoldásáig nem léteznek. Ha minden teszt alapból be lenne kapcsolva, a tesztprojekt addig le sem fordulna, amíg mind a 35 feladat kész. Így csak a már megírt feladatok tesztjei fordulnak be.

A tesztek egymástól függetlenek, egyetlen kivétellel: a 6.5-ös teszt a 6.1-es `TulcsordultDarab` tulajdonságot is használja.

## Tippek a ZH-hoz

- A neveket pontosan úgy írd, ahogy a feladat kéri (ékezet nélkül), különben az automatikus kiértékelés nem találja.
- Ha leszármazottban felülírsz valamit: az ősben `virtual`, a gyerekben `override`; ha a gyereknek ős mezőhöz kell hozzáférnie, `private` → `protected`.
- Saját kivétel: üres `public class X : Exception { }` ugyanabban a fájlban és névtérben.
- Fordítási hiba = 0 pont: minden részfeladat után fordíts.
