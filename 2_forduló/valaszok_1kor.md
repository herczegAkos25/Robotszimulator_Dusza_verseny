# Válaszok – 1. kérdezési kör

## 1. kérdés

> Hány kőzettípus van keménység szerint?

Háromféle kőzet van: átfúrható kőzet, aranyat tartalmazó átfúrható kőzet és nem átfúrható kőzet. Az átfúrható kőzetek
azonos keménységűek.

## 2. kérdés

> Hogyan látja a robot a kőzet keménységét: térképről vagy új érzékelő segítségével?

A robot kizárólag a saját érzékelőivel tájékozódik.

## 3. kérdés

> Hogyan kezeljük az új fúrás parancsot, amivel a kőzetet eltávolítjuk

A fúrás egy új Robot API utasítás.

## 4. kérdés

> Kőzet keménysége összefügg a fúrásnál felhasznált energia mennyiségével?

Minden átfúrható kőzet átfúrása ugyanannyi energiába kerül.

## 5. kérdés

> Mi számít „nagyon kiüregeltnek”: milyen szomszédsági vagy terület-küszöb váltja ki a beomlást?

Ha a robot fúrás után olyan mezőre kerül, amelynek 8 szomszédja közül legalább 6 üres, a bánya beomlik. Más esetben
nincs beomlás.

## 6. kérdés

> Mi a beomlás következménye a robotra, a mezőre és a naplóra?

A robot megsemmisül, és a program hibával leáll.

## 7. kérdés

> Mit véd a támasz (mezőt vagy környezetet), felhasználásának van-e költsége?

A támasztékkal ellátott mező a beomlás szempontjából nem számít üresnek.

## 8. kérdés

> Mi történik a kemény kőzet fúrásakor: hibakód és megáll a program, vagy folytatódik?

Ha a robot nem átfúrható kőzetet próbál fúrni, a program hibával leáll.

## 9. kérdés

> Programnak melyek a befejezési esetei? (Elfogy az eneriga, beomlás)

A program az első fordulóban ismertetett módon, és az új funkciókkal kapcsolatos hibák miatt állhat le.

## 10. kérdés

> Mi számít kockázatnak? (Elfogy az eneriga, beomlás)

A beomlás számít kockázatnak.
