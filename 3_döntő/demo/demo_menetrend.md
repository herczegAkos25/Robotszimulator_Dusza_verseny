# Élő demó: fő demó és hibás demó (kb. 6 perc)

Két program van, ebben a mappában:

- `fo_demo.txt`: hibátlan program, ezzel mutatjátok be az egész felületet.
- `demo_hiba.txt`: négy szint mély program, a blokk nézet nem tudja megjeleníteni; kijavítjátok, elmentitek, és a végén futási hibát ad.

A régi `01`–`04` fájlok tartalékok, nem kellenek.

A várt értékeket egy kis szimulátorral számoltam ki, nem az igazi appal. Futtassátok le mindkettőt egyszer előre, és vessétek össze.

## 1. Fő demó (3:30)

Térkép: egy 9 mezős folyosó, három aranyérccel. A robot a bal szélen áll, a töltőállomás a kiindulási mezőn van.

| Lépés | Mit csináltok | Mit mondjatok |
|---|---|---|
| 1 | **Betöltés** gomb, `fo_demo.txt` | „Fent a gombok, bal oldalt a program, középen a térkép, jobbra az állapot, lent a konzol, a napló, az energianapló és a változók, legalul az állapotsor.” |
| 2 | Szöveg nézet, majd váltás **blokk nézetre** és vissza | „Ugyanaz a program kétféleképp. Három szint mély, ennyit enged a blokk nézet.” |
| 3 | **Nyomkövetés** be, **Léptetés** néhányszor | „Most a `while` ciklusban vagyunk. A `get type` megnézi, mi van a robot előtt, a `furhato` igaz, ezért az `if` törzse fut.” Mutassatok: a térképen eltűnik a kő, a változók panelen nő a lista, a naplóban új sor. |
| 4 | Állapotpanel | „Fogy az energia, kopik a fúrófej, nő az arany, látjuk, merre néz a robot és mit lát a szenzor.” |
| 5 | Visszalépés a nyilakkal | „Ez a pillanatképeknek köszönhető, az idő visszafordul.” |
| 6 | **Lassú mód** vagy **Futtatás** a végéig | „A robot kifúrja a folyosót, támaszt rak, bányássza az aranyat, visszamegy a töltőhöz, tölt és új fúrófejet vesz.” |
| 7 | **Beállítások** (akkumulátor) | „Itt az árak és a kapacitás állítható. Ha futás közben módosítjuk, újraindul a futtatás.” Ezt előbb próbáljátok ki, hogy tényleg így viselkedik-e. |
| 8 | Kézi vezérlés egy mondatra kinyitva, aztán becsukva | „Ha kézzel akarjuk mozgatni a robotot, itt lehet. Alapból zárva van.” |

Várható végeredmény (szimuláció szerint):

- **Konzol:** `4`, `3`, `20`, `6800` (a töltőmező típusa 4, 3 arany, új fúrófej 20 élettartammal, 6800 Wh energia).
- **Energianapló:** 9 fúrás (−500), 9 támasz (−300), `charge` (+5000), `buy drill` (−1000).
- **Utasítások száma:** kb. 164, jóval a limit alatt.

## 2. Hibás demó (2:30)

| Lépés | Mit csináltok | Mit mondjatok |
|---|---|---|
| 1 | **Betöltés**: `demo_hiba.txt` (mentéshez másolatot használjatok!) | „Ez a program négy szint mély.” |
| 2 | Váltás blokk nézetre | „A blokk nézet nem jelenik meg, az állapotsor megmondja az okot, a Szöveg nézet marad. A kiírás szerint legfeljebb 3 szint lehet.” |
| 3 | Javítás a szövegben: töröljétek a `      if megy` sort, és a `        mine here` sorból vegyetek ki 2 szóközt | „A szöveg nézetben szabadon szerkeszthető. Kivesszük az egyik felesleges `if`-et.” |
| 4 | Váltás blokk nézetre | „Most már megjelenik. Ez a javítás eredménye.” |
| 5 | **Mentés** (Ctrl+S), utána nyissátok meg a fájlt szövegszerkesztőben, vagy töltsétek be újra | „Ténylegesen elmentődött a fájlra.” |
| 6 | **Futtatás** | „A program lefut, kiírja a 3 aranyat, és a végén nekimegy a falnak.” Mutassátok: piros állapotsor, kiemelt hibás sor, a naplósor végén a `E_BEDROCK_HIT`, a napló végén az `EOR`. |

Várható végeredmény (szimuláció szerint):

- **Konzol:** `3`.
- **Hiba:** a 18. sor `step forward 1`, `E_BEDROCK_HIT`.
- **Energianapló:** 9 fúrás (−500).

## Előtte ellenőrizzétek

- A `Ctrl+S` tényleg mentést csinál-e, és melyik fájlt írja felül.
- A Beállítások módosítása futás közben tényleg újraindítja-e a futtatást.
- A blokk nézet üzenete a négy szintes programnál.
- A két demó végeredménye egyezik-e a fentivel.

## Utána: weboldal

A hibás demó után váltás a weboldalra (Alt+Tab): Architektúra, Nehézségek, Tanulság, C# eszközök, Köszönjük.
