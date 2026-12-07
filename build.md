## Környezet
- Platform: Windows 10/11 (x64). A program WPF-es, ezért csak Windowson fordítható és futtatható.
- Fejlesztői környezet: Visual Studio 2026.
- Keretrendszer: .NET 10 (`net10.0-windows`), nyelv: C#, UI: WPF.
- Futtatáshoz a gépen telepítve kell lennie a **.NET 10 Desktop Runtime**-nak (x64). Visual Studio 2026 telepítésével ez általában megvan. Ha nincs, a program nem indul el. A parancssori fordításhoz a .NET 10 SDK kell.
- Minimális követelmény: Windows 10 vagy Windows 11 (x64), .NET 10 Desktop Runtime a futtatáshoz, .NET 10 SDK a fordításhoz.
- Futás közben a program nem használ internetet, a fordításon kívül nincs szükség hálózati kapcsolatra.
- Külső csomag: `WPF-UI` 4.3.0 (NuGet). Az első fordításkor a NuGet automatikusan letölti, ehhez internetkapcsolat kell. Lefordított változat nincs a beadott mappában, a `robot.exe` a fordítás után jön létre.

## Tesztelt konfiguráció
- Gép: Acer Nitro AN515-57 (laptop)
- Processzor: 11th Gen Intel Core i5-11400H, 2,70 GHz, 6 mag, 12 szál
- Memória: 32 GB RAM
- Operációs rendszer: Windows 11 Pro, 10.0.26300 (64 bites)
- Fordítás és futtatás: Visual Studio 2026, .NET 10

## Fordítás
Visual Studióból:
1. Nyisd meg a `Robotszimulator\Robotszimulator.slnx` fájlt.
2. Build > Rebuild Solution (Debug vagy Release).

Parancssorból (a repo gyökeréből):

    dotnet build Robotszimulator\Robotszimulator.csproj -c Release

A kimenet neve `robot.exe` (a `Robotszimulator.csproj`-ban `AssemblyName` = `robot`):
- Debug: `Robotszimulator\bin\Debug\net10.0-windows\robot.exe`
- Release: `Robotszimulator\bin\Release\net10.0-windows\robot.exe`

## Futtatás
- Grafikus felület (IDE), a megadott fájlokkal:

      robot.exe input_001.txt output_001.txt

  Az output fájlba a program minden új futtatáskor felülírja a naplót, nyomkövetésnél az aktuális lépésig.
  
- Csendes mód (felület nélkül, a napló kiírása után kilép):

      robot.exe -q input_001.txt output_001.txt

- Argumentum nélkül indítva vagy a `robot.exe`-re dupla kattintás után a Betöltés gombbal lehet fájlt választani.

## Mappaszerkezet
- `Robotszimulator\` – a program forráskódja (a lenti elemek mind ebben a mappában vannak)
- `Core\` – nyelv-értelmező (interpreter), robot, térkép, naplózás, blokkprogram modell
- `UI\` – segédablakok (blokk hozzáadása/szerkesztése, mentés, beállítások, indítóképernyő)
- `Képek\` – a térkép és a robot képei, a fordítás a kimeneti mappába másolja őket
- `MainWindow.*` – főablak (szimulátor, blokk- és szöveges szerkesztő, nyomkövetés, kézi vezérlés)
- `App.xaml.cs` – indítás, parancssori paraméterek, csendes mód
