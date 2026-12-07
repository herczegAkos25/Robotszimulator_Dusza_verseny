# Élő demó – menetrend (kb. 7 perc a 12-ből)

A demó fájlok ebben a mappában vannak, mind a ti saját, már kipróbált példáitokból (a kézikönyv képeihez készült inputokból). A weboldal (bemutato.html) a demó UTÁN jön: Csapat, Architektúra, Tanulság, Köszönjük.

| Idő | Mit csináltok | Fájl | Mit mondjatok |
|---|---|---|---|
| 0:00–0:30 | Rövid bevezető, a főablak megnyitása | – | Mi ez: robot IDE, a robot fúr, támaszt, aranyat gyűjt, energiával gazdálkodik. |
| 0:30–2:00 | Betöltés, futtatás lépésenként | 01_alap_banyaszat.txt | `while`, `if`, `isThere`, `get type`, `drill`, `support here`, `mine here`, `print`. Mutassátok a térképet és a változók panelt. |
| 2:00–3:15 | Ugyanaz blokk nézetben, majd vissza szövegre | 01_alap_banyaszat.txt | A behúzás adja a blokkokat; legfeljebb 3 szint fér a blokk nézetbe. |
| 3:15–4:15 | Lista parancsok | 02_lista.txt | `list`, `push`, `put`, `delete`, `size`, `item`. Előre számoljátok ki a két `print` értékét, és ellenőrizzétek a naplóban. |
| 4:15–5:15 | Támasz és töltő | 03_tamasz_es_tolto.txt | A támasz megtart, a töltő energiát ad; mutassátok az energia panelt és a Beállítások ablakot (árak, kapacitás). |
| 5:15–6:15 | Fúrás és visszaút, hibakód | 04_fures_es_visszaut.txt | Lista bool-okkal jegyzi, hol volt arany; visszafelé csak ott bányász. Ha kell: hibakód és EOR a napló végén. |
| 6:15–7:00 | Csendes mód + kézi vezérlés / visszajátszás | – | `robot.exe -q input output`: a mag felület nélkül fut. Az állapot-pillanatképekkel lépésenként vissza lehet nézni. |
| 7:00 | Váltás a weboldalra (bemutato.html) | – | Csapat 1 perc, Architektúra 2–2,5 perc, Tanulság 1,5 perc, Köszönjük 0,5 perc. |

## Előtte (10 perccel a fellépés előtt)
- Mind a 4 fájlt futtassátok le egyszer, és írjátok fel a várt kimenetet (print értékek, hibakód).
- A bemutató laptopon legyen már megnyitva az app és a bemutato.html egy másik ablakban/fülben. Váltás: Alt+Tab.
- Ha valami elszáll: lépjetek tovább a következő sorra, a weboldal a mentőöv.
- Az időmérő a weboldalon: T indítja, R nulláz.
