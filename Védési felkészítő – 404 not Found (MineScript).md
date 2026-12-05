# Védési felkészítő – 404 not Found (MineScript)

Dec 4, 2026 · @Zolcs

Ez a jegyzet azért van, hogy mindhárman MI nélkül is el tudjuk magyarázni, mit csinál a kódunk és miért úgy. Tanuláshoz készült, nem beadandó.

## Áttekintés

A MineScript IDE három rétegből áll: a `Core` mappa a logika (nincs benne WPF), a `UI` mappa és a `MainWindow` a felület, az `App.xaml.cs` pedig az indítás. Ez a szétválasztás a legfontosabb szakmai érvünk: a robot és az értelmező a felülettől függetlenül futtatható és tesztelhető.

1. **Beolvasás**: az input fájl első sora `sor oszlop`, utána a térkép, utána a program sorai (üres sorok kimaradnak).
2. **Értelmezés**: az `Interpreter` a behúzások alapján sorról sorra hajtja végre a programot.
3. **Robot és térkép**: minden utasítás a `Robot` egy metódusát hívja, ami a `Terkep`-et módosítja és az energiát számolja.
4. **Napló**: minden utasítás egy sort ír a naplóba, a végén `EOR` áll.
5. **Megjelenítés**: a felület a futás eredményét (vagy a lépésenkénti pillanatképeket) jeleníti meg.

Két indítási mód van: `robot.exe input output` felülettel, és `robot.exe -q input output` csendes módban, ami felület nélkül lefuttatja a programot és csak a naplófájlt írja. Argumentum nélkül az indulási ablak nyílik meg.

## Fájltérkép

| Fájl | Mit csinál | Miért külön |
| --- | --- | --- |
| `Core/Interpreter.cs` | A program végrehajtása: while/if/else, minden utasítás, hibakezelés, napló, pillanatképek | A nyelv szabályai egy helyen |
| `Core/Robot.cs` | Pozíció, irány, energia, fúrófej, arany; lépés, forgás, fúrás, támasz, töltő | A fizikai szabályok az értelmezőtől függetlenül |
| `Core/Terkep.cs` | A rács, a cellák jelei, a felderített térkép | Az adatmodell |
| `Core/Beolvas.cs` | Az input beolvasása, tiltott jelek ellenőrzése (`% $ = *`) | A bemenet validálása |
| `Core/Sor.cs` | Egy programsor: behúzás (szóközök száma) és szavak | Az értelmező erre épül |
| `Core/Lista.cs` | Típusos lista (`int` vagy `bool`): illeszkedés, másolat | A listák szabályai |
| `Core/Blokk.cs`, `BlokkProgram.cs`, `BlokkSor.cs` | A blokkszerkesztő fája és az oda-vissza átalakítás szöveggel | A blokk nézet a szöveg fölötti réteg |
| `Core/Futtato.cs` | Betöltés, indítás, kézi vezérlés, napló kiírása | A UI egyetlen belépési pontja a maghoz |
| `Core/EnergiaBeallitasok.cs` | Az árak, kapacitás, töltés, és ezek ellenőrzése | Beállítható szabályok |
| `Core/Allapot.cs` | Pillanatkép egy lépés utáni állapotról | A hibakereséshez |
| `Core/FutasHiba.cs`, `Kulcsszavak.cs` | Hibakód-kivétel; kulcsszavak és azonosító-ellenőrzés |  |
| `UI/*` | Beállítások, blokk-ablak, indulási ablak, mentés, térképképek, ikonok | A felület |
| `MainWindow.xaml(.cs)`, `MainWindow.Program.cs` | Fő ablak, szerkesztő, paletta, mentés |  |
| `App.xaml.cs` | Parancssori argumentumok, csendes mód |  |

### Backend felosztása két részre

A `Core` mappa két nagyjából egyforma félre oszlik: mindkét felet egy-egy ember tanulja meg alaposan, a másikét pedig dióhéjban. A felosztás a feladatok súlya szerint készült, a fájlok sorszámát nem láttam. Ha az egyik rész soknak tűnik, tegyetek át egy kisebb fájlt a másikba.

|  | **A rész: nyelv és futtatás** | **B rész: robot, térkép és blokkok** |
| --- | --- | --- |
| Fő fájl | `Interpreter.cs` (a legnagyobb) | `Robot.cs` (a második legnagyobb) |
| Többi fájl | `Sor.cs`, `Lista.cs`, `Kulcsszavak.cs`, `FutasHiba.cs`, `Allapot.cs` | `Terkep.cs`, `Beolvas.cs`, `EnergiaBeallitasok.cs`, `Futtato.cs`, `Blokk.cs`, `BlokkProgram.cs`, `BlokkSor.cs` |
| Ezt kell tudnia | Hogyan fut le egy sor, blokkvége a behúzásból, feltétel kiértékelés, típusok és hibakódok, napló és `EOR`, 1000 utasítás korlát, pillanatképek | Fúrás, beomlás, támasz, töltő, szenzorok, térkép jelei, energia-árak és ellenőrzésük, input beolvasása, blokk fa és szöveg oda-vissza |
| Élő feladatnál | Új utasítás: `Interpreter` switch, új hibakód | Új utasítás: `Robot` metódus, `Blokk` és `Futtato` módosítás, új energiaár |
| Fejezetek ebben a jegyzetben | Hogyan fut le egy program; Tervezési döntések (1–5. sor); zsűri-kérdések az értelmezőről | Robot-szabályok; Tervezési döntések (6–9. sor); Hová nyúljunk |

**Közös alap mindkettőnek:** az áttekintés és az, hogy a `Futtato` köti össze az `Interpreter`-t a `Robot`-tal. Egymásnak magyarázzátok el a saját felét kb. 15 percben, utána kérdezzetek vissza.

## Hogyan fut le egy program

Az `Interpreter` egy fabejáró értelmező: nem fordít le semmit, hanem a sorokat közvetlenül hajtja végre. A blokkok határát a behúzás adja.

- **Blokkvége**: a `BlokkVege(honnan, behuzas)` megkeresi az első sort, aminek a behúzása nem nagyobb a blokk fejlécénél. Ez adja a while/if/else törzsét.
- **Blokkvégrehajtás**: kezeli a `while`, `if` és `else` sorokat.
- **Feltétel**: a `FeltetelKiertekeles` egyetlen tokent vár, ami logikai érték kell legyen, különben `E_NON_BOOL_CONDITION`. Összetett feltételt előbb `set`-tel értékeljünk ki.
- **Egyszerű utasítások**: az `EgyszeruUtasitasVegrehajtas` nagy `switch`-e (print, turn by, step forward, mine here, drill, support/unsupport here, place/remove charger, charge, buy drill, list, push, put, delete, set).
- **Értékadás**: az `Olvas(token)` felismeri a `true/false` értéket, az egész számot (számjeggyel kezdődik) és a változókat; ismeretlen névre `E_UNINITIALIZED`, listára mint értékre `E_TYPE_MISMATCH`.
- **Típus**: a változó típusa az első értékadásnál dől el, később típusváltás `E_TYPE_MISMATCH`. A listák külön szótárban élnek, a névütés is `E_TYPE_MISMATCH`.
- **Műveletek**: számtani és összehasonlító művelethez egész kell, `and`/`or`-hoz logikai, `=` és `<>` azonos típust követel; hiba: `E_BAD_OPERAND`.

**Hibakezelés.** Minden utasítás `FutasHiba(kód)` kivételt dobhat. Az utasítás sorába bekerül a hibakód, a program leáll, de a napló végére mindig `EOR` kerül (a `finally` miatt). Két kivétel van: `E_DRILL_WORN` nem állítja le a programot, az utasításszám-korlát túllépésekor pedig `INSTRUCTION_COUNT_LIMIT_EXCEEDED` kerül a naplóba és nincs `EOR`.

**Utasításszám-korlát.** `UtasitasLimit = 1000`: végtelen ciklus ellen véd, ez egyúttal a hibakereső memóriahasználatát is korlátozza.

## Tervezési döntések és az indokaik

| Döntés | Indok (ezt mondjuk a zűrinek) |
| --- | --- |
| Behúzás alapú blokkok | Az I. forduló nyelvi szabálya ez; nincs zárójel, a szöveg és a blokk nézet egyszerűen átalakítható egymásba |
| `Core` külön a felülettől | Tesztelhető (60 saját teszt), és a `-q` csendes mód felület nélkül is futtatja a programot |
| Hibakeresés pillanatképekkel | A teljes futást előre kiszámoljuk, minden lépés után `Allapot`-ot mentünk, a felület visszajátssza. Visszalépés és előrelépés triviális; ár: memória, de az 1000 utasításos korlát miatt ez korlátos |
| Listák külön szótárban | Egy név nem lehet egyszerre változó és lista, úgy a típusellenőrzés egyszerű |
| Új kulcsszavak (`list`, `push`...) nincsenek a `Kulcsszavak.Lista`-ban | Visszafelé kompatibilitás: a régi programok változónévként használhatták ezeket |
| Energia-ellenőrzés az akció előtt | Ha nincs elég energia, az akció nem történik meg, és a hibakód egyértelmű |
| `E_DRILL_WORN` nem állítja le a programot | A program folytatható, például töltőnél új fúrófejet vehet. Az eredeti kiírásból ellenőrizzük, hogy ez az előírás-e, mielőtt ezt állítjuk |
| Blokkszerkesztő: legfeljebb 3 szint | A blokkok olvashatósága; ennél mélyebb programot a szöveg nézetben lehet írni, és ilyenkor a felület a szöveg nézetet mutatja üzenettel |
| Beállítások ellenőrzése (`Hiba()`) | Nincs negatív ár, minden ár legfeljebb a kapacitás fele, a töltés legfeljebb a kapacitás 80%-a: ésszerű, játszható értékek |

**Fontos:** a blokkokban a számliterál 0 és 100 között lehet (`SzamE`). Az indokot nem tudjuk fejből, ezt nézzük meg a kiírásban, mielőtt állítunk róla bármit.

## Robot-szabályok

**Irány és lépés.** Az `Irany` sorrendje Kelet, Észak, Nyugat, Dél, ezért a `turn by 1` negyedfordulat balra (K→É). A `Turn_by` modulo 4 adódik hozzá. A `Step_forward` cellánként ellenőriz energiát; térkép szélen vagy kőzetben `E_BEDROCK_HIT`, és előfordulhat, hogy a robot részben már lépett, mire hibát kap.

**Bányászás.** `mine here`: `@`→`.`, `$`→`%`, különben `E_NO_GOLD`.

**Fúrás (`drill`).** Sorrend a kódban: energia ellenőrzése, fúrófej kopottsága (`E_DRILL_WORN`, ha 0), a célcella `+` vagy `&` legyen (különben `E_CANNOT_DRILL`), energia és fúrófej fogyása, `&`→`@`, `+`→`.`, a robot **be is lép** a kifúrásba, végül beomlás-ellenőrzés.

**Beomlás.** Ha a robot 8 szomszédja közül legalább 6 üres, `E_COLLAPSE`. Üresnek számít: `.`, `@`, `=`. Nem üres: támaszos cella (`%`, `$`, `*`), kõ, és a térképen kívüli terület.

**Támasz.** `support here`: `.`→`%`, `@`→`$`, `=`→`*`; ha már támaszos, `E_CANNOT_SUPPORT`. `unsupport here` fordítva, hiba: `E_CANNOT_UNSUPPORT`.

**Töltő.** Lehelyezni csak `.` vagy `%` cellára lehet (`E_CANNOT_PLACE_CHARGER`), felvéve `E_CANNOT_REMOVE_CHARGER`. `charge` és `buy drill` csak töltőnál álló robotnak megy (`E_CANNOT_CHARGE`, `E_CANNOT_BUY_DRILL`); ha az energia + töltés meghaladja a kapacitást: `E_OVER_CHARGE`.

**Szenzorok.** `isThere n` (n = 0..2, különben `E_BAD_ARG`): 0 = üreg (`. % = *`), 1 = kő/fal (a térképen kívül is 1), 2 = arany (`@ $`). `get type`: 1 `#`, 2 `+`, 3 `&`, különben 0. `get here`: 1 `@`, 2 `%`, 3 `$`, 4 `=`, 5 `*`, különben 0. Továbbá `get energy` és `get durability`.

**Térképjelek.** `> < ^ v` robot induló helye (ott töltő lesz, `=`), `#` alapkőzet, `+` fúrásra alkalmas kő, `&` aranyat rejtő kő, `@` arany, `.` üreg, `%` támasz, `$` támasz+arany, `=` töltő, `*` töltő+támasz.

**Energia-alapértékek.** Kapacitás 10000, töltés 5000, fúrófej élettartama 20; árak: fúrás 500, támasz 300, támasz felvétel 300, töltő lerakása 1000, fúrófej vásárlása 1000; a lépés, forgás, bányászás, szenzorok ára 0, a töltő felvétele 0. Mind beállítható.

## Hová nyúljunk az élő feladatnál

A szakmai védésen valószínűleg új utasítást vagy új szabályt kell hozzáadni MI nélkül. Ez a bejárási sorrend, fájlnevekkel. A pontos sorokat a saját gépünkön érdemes átnézni és gyakorolni.

**Új utasítás (pl. `scan`):**

1. `Core/Robot.cs`: írunk egy metódust, ami az energiát ellenőrzi, végrehajtja a hatást, hiba esetén `FutasHiba`-t dob.
2. `Core/Interpreter.cs`: új `case` az `EgyszeruUtasitasVegrehajtas` switch-ben, ami hívja a robotot. Ha paramétere van, az `Olvas(token)`-nel olvassuk be.
3. Ha új hibakód kell: `FutasHiba("E_...")`, és kerüljön a hibalistára.
4. Blokk nézethez: `Core/Blokk.cs` (`BlokkTipus` enum, `SorSzavak`, `SzavakEllenorzes`, `VanParametere`), `Core/BlokkProgram.cs` (`UjBlokk`), `UI/BlokkAblak.cs` (a megfelelő `case`), `MainWindow.xaml` paletta-gomb `Tag="<BlokkTipus neve>"` (a `BtnPaletta_Click` az `Enum.Parse<BlokkTipus>`-szal kezeli).
5. Kézi vezérléshez: `Core/Futtato.cs` `Kezzi*` burkoló + gomb a `MainWindow`-ban.

**Új energiaár:** `Core/EnergiaBeallitasok.cs` (mező + `Hiba()` ellenőrzés) és `UI/BeallitasokAblak.cs`.

**Új térképjel:** `Core/Terkep.cs`, a megjelenítés `UI/TerkepKepek.cs`, ha a bevitelben tiltott, akkor `Core/Beolvas.cs` `TiltottJelEllenorzes`.

**Kulcsszó vagy azonosító szabály:** `Core/Kulcsszavak.cs` (`ErvenyesAzonosito`: ASCII betűvel kezdődik, betűk és számjegyek, nem kulcsszó).

**Gyakorlási feladatok** (Kerdések.txt-ből): `get energy percent`, töltő-fejlesztés, különböző fúrófejek, hiba sok töltő lerakásakor. Mindegyiket érdemes lemolni a saját gépen órával a zűri előtt.

## Várható zsűri-kérdések és válaszok

Ezeket mondjuk el hangosan, a saját szájunkkal. Ha egy válasz nem megy, a mellette lévő szakaszból tanuljuk meg.

**Hogyan hajtja végre a program a sorokat?** A sorokból `Sor` objektumot készítünk: a behúzás a sor elején lévő szóközök száma, a szavak a szóközök mentén szétvágva. Az `Interpreter` végigmegy a sorokon; `while`/`if` esetén a `BlokkVege` megkeresi a törzs végét a behúzás alapján, és a törzset rekurzívan hajtja végre.

**Mi történik hibánál?** Az utasítás `FutasHiba` kivételt dob, az értelmező elkapja, a hibakódot a naplósor végére írja, és leállítja a programot. A napló végén mindig `EOR` van, kivéve ha az 1000 utasításos korlát miatt állt le.

**Miért van korlát az utasítások számára?** Hogy a végtelen ciklus ne akassáa meg a programot, és a hibakereső pillanatképei se fogyasszanak végtelen memóriát.

**Hogyan működik a hibakereső?** A teljes futást előre lefuttatjuk, minden lépés után elmentjük az `Allapot`-ot (sor, változók, listák másolata, robot, térkép-másolat, energia, fúrófej, napló hossza, hiba). A felület csak visszajátssza ezeket, ezért a visszalépés egyszerű.

**Miért nincsenek a `list`, `push` stb. a lefoglalt kulcsszavak között?** Az I. fordulóban lehettek olyan programok, amik ezeket változónévnek használták. A nyelvi bővítés ne törje el a régi programokat.

**Hogyan hat a beomlás szabálya?** Fúrás után megnézzük a robot 8 szomszédját; ha legalább 6 üres (`.`, `@`, `=`), `E_COLLAPSE`. A támasz (`%`, `$`, `*`) nem számít üresnek, ezért `support here`-rel megelőzhető.

**Miért nem fut le a `drill` az energia elfogyásakor?** Az energiát az akció előtt ellenőrizzük; nem jelenik meg félig végrehajtott állapot (kivéve a lépést, ami cellánként ellenőriz, ezért részben mehet).

**Miért ez a blokkszerkesztő felépítés?** A blokkok egy `Blokk`-fa, amit a `BlokkProgram` alakít szöveggé és vissza. Ha a szöveg nem alakítható blokkokká (pl. 3 szintnél mélyebb behúzás), a felület a Szöveg nézetet mutatja üzenettel.

**Hogyan teszteltetek?** 60 saját teszt, kézi felületi tesztelés, fordítás Visual Studióban, a demo programokat a kézikönyvhez ténylegesen lefuttattuk és átnéztuk, hogy blokkokká alakíthatóak.

**Mit változtatnátok, ha lenne idő?** Gondolatok: blokkok mélységi korlátjának kivétele, szenzorok költségének finomhangolása, több töltő hiba (`E_LOT_`), energia százalékban. Mondjuk el, hogy ezek a csapatjegyzeteinkből vannak.

## MI-használat

A közös állításunk (ai.md): Claude Sonnet 5.5 és Gemini, a kód kb. 40%-át írta MI. Ezt őszintén és részletesen mondjuk el, mert a zsűri a megértést nézi, nem a tiltott dolgot keresi.

- **Mire használtuk:** tesztkészlet, a "Betöltés" gomb hibája, tervek, videó-forgatókönyv átnézése, a léptetési rendszer.
- **Hogyan ellenőriztem:** 60 saját teszt, kézi tesztelés a felületen, fordítás Visual Studióban, példaprogramok lefuttatása.
- **A kulcs:** minden részt értsen legalább egy csapattag, és tudja elmagyarázni. Ez a jegyzet ehhez van. A szakmai védésen MI nélkül dolgozunk, ezért a gyakorlás fontosabb a szöveg elolvasásánál.

## Tippek az előadáshoz és a szakmai védéshez

**12 perces előadás** (a kiírás szerint 12 perc + 5 perc kérdés; értékelés: felépítés, csapatbemutatás, munkafolyamat és tanulás, bemutató, előadásmód, szakmai kommunikáció):

1. Csapat és feladat, 1 perc.
2. Hogyan dolgoztunk, mit tanultunk (hibák is), 2 perc.
3. Élő bemutató a saját gépen: kifurás, támasz, energia, hibakereső, 5 perc.
4. Egy-két műszaki döntés indokkal (pillanatképek, visszafelé kompatibilitás), 2 perc.
5. Összegzés, 1 perc. Tartalék egy perc.

**Szakmai védés (MI nélkül, élő feladat):**

- Olvassuk el kétszer a feladatot, mondjuk el hangosan a zsűrinek, mit értünk belőle.
- Előbb a legkisebb működő változat, aztan finomítás; gyakran fordítsunk és futtassunk.
- Gondolkodjunk hangosan: a zsűri a gondolatmenetet is értékeli.
- Osztály: egy ember gépel, egy figyel és tesztel, egy a feladatot és a határeseteket olvassa.
- Gyakoroljunk legalább két kitalált feladatot az élő gépen, időmérővel.

**Készülés:** a gépen ellenőrizzük, hogy a fejlesztőkörnyezet fordít, a demo programok futnak, az áram és a töltő megvan, és a közbeni szövegünk nélkül is tudjuk, hol mi van.
