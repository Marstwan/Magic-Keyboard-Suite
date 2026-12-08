# Magic Keyboard Suite

<p align="center">
  <img src="shared/assets/icon-1024.png" alt="Magic Keyboard Suite Icon" width="108" height="108" />
</p>

<p align="center">
  <strong>Utilitat nativa multiplataforma per a teclats Apple Magic Keyboard a macOS i Windows 11</strong>
</p>

<p align="center">
  <a href="README.md">English</a> •
  <strong>Català</strong> •
  <a href="README.es.md">Español</a> •
  <a href="CONTRIBUTING.md">Contributing</a> •
  <a href="SECURITY.ca.md">Security</a> •
  <a href="LICENSE">GPLv3</a>
</p>

---

**Magic Keyboard Suite** unifica l'experiència del teu **Apple Magic Keyboard** entre **macOS** i **Windows 10/11**: passa el teclat d'un ordinador a un altre sense esforç mantenint exactament la mateixa serigrafia, els símbols de tercer nivell amb `Option (⌥)`, les dreceres amb `Command (⌘)` i les tecles multimèdia.

## Què fa a cada sistema

| Funcionalitat | macOS (`13+`) | Windows (`10/11 x64`) |
| :--- | :---: | :---: |
| **Canvi ràpid per Bluetooth** (Alliberar i Connectar entre Mac i PC) | ✅ | ✅ |
| **Suport per cable USB** (Lightning / USB-C) | ✅ | ✅ |
| **Indicador de bateria en temps real** (`IORegistry` a macOS, PnP/GATT a Windows) | ✅ | ✅ |
| **Filtres de dispositius** (*Només teclats Apple*, *Tots els teclats*, *Tots*) i **Recordar teclats alliberats** | ✅ | ✅ |
| **Accés ràpid a la barra de menús / safata del sistema** i **Obrir a l'inici de sessió** | ✅ | ✅ |
| **17 disposicions oficials d'Apple** (canvi immediat) | ✅ Natiu (`Carbon TIS`) | ✅ Importador Boot Camp (verificat amb Authenticode) |
| **Intercanvi físic ISO** (`[º ª \]` al costat de l'`1`, `[< >]` al costat de `Majúscules` esquerre) | Natiu | ✅ Automàtic |
| **`Option (⌥)` esquerra per a símbols de tercer nivell** (`@ # € [ ] { } \ \| ~`) | Natiu | ✅ Automàtic a les 17 disposicions |
| **Dreceres de Mac, navegació i tecles multimèdia** (`⌘`, `⌥`, `F3–F12`) | Natiu | ✅ Només en maquinari Apple (`VID_05AC` / `004C`) |
| **Interfície nativa multiidioma** (`Català`, `English`, `Español`) i desinstal·lador integrat | ✅ SwiftUI | ✅ WinUI 3 (.NET 8) |

---

## Com funciona el canvi per Bluetooth

Els Apple Magic Keyboard només guarden **un únic aparellament Bluetooth actiu alhora**. Magic Keyboard Suite converteix el canvi entre ordinadors en un procés ràpid i repetible:

1. A l'ordinador actual, prem **Alliberar** a la targeta del teclat (l'app el desconnecta, n'oblida l'aparellament i en recorda l'adreça).
2. Apaga l'interruptor físic del teclat, espera 2 segons i **torna'l a encendre**.
3. A l'altre ordinador, prem **Connectar** (des de la finestra principal, la barra de menús de macOS o la safata del sistema de Windows).

---

## Motor de teclat a Windows

A Windows, un agent lleuger en segon pla (`WH_KEYBOARD_LL` + `RawInput`) aplica el comportament d'Apple **exclusivament a teclats d'Apple** (`VID_05AC` / `004C`), de manera que qualsevol altre teclat connectat manté el seu funcionament normal de Windows (configurable als ajustos):

- **3 modes de modificadors:**
  - **Mode Mac (recomanat):** `⌘ + C/V/X/Z/A/S/F/T/W` (i dreceres habituals d'edició/navegació), `⌘ + Tab` (canviador d'apps persistent mentre mantens `⌘`), `⌘ + Q` (`Alt + F4`) i `⌘ + Espai` (Cerca de Windows, `Win + S`).
  - **Intercanvi total (`⌘ ↔ Ctrl`):** Intercanvia les tecles Command i Control a tots dos costats.
  - **Estàndard Windows (`⌘ = Win`):** Manté el comportament estàndard de Windows.
- **Navegació i esborrat estil Mac:**
  - `⌘ + ← / →` (`Inici / Fi`) i `⌘ + ↑ / ↓` (`RePàg / AvPàg`).
  - `Option (⌥) + ← / →` (saltar paraula) i `Option (⌥) + Retrocés` (esborrar paraula).
  - `Fn + Retrocés` (o `Option dret / Ctrl dret / ⌘ dret + Retrocés`) per a `Supr`.
- **Correcció física ISO i símbols amb `Option (⌥)` esquerra:**
  - Intercanvia automàticament les tecles ISO perquè `[º ª \]` quedi al costat de l'`1` i `[< >]` al costat de `Majúscules` esquerre.
  - `Option (⌥)` esquerra actua dinàmicament com a `AltGr` per als símbols de tercer nivell (`@ # € [ ] { } \ | ~`) en qualsevol de les 17 disposicions d'Apple.
- **Tecles de funció i multimèdia (`F1–F12`):**
  - Permet triar entre tecles multimèdia per defecte (`F3` Vista de tasques, `F4` Cerca, `F5` Dictat, `F7–F9` reproducció, `F10–F12` volum) o tecles `F1–F12` estàndard.

### Limitacions conegudes a Windows

- **Tecla `Fn` física:** Windows bloqueja la tecla `Fn` física del Magic Keyboard en mode usuari pur sense un controlador de nucli (kernel):
  - **100 % en mode usuari (USB i Bluetooth, x64 i ARM64):** Tot funciona de sèrie sense drivers de nucli (inclosos els models Touch ID / USB-C 2021+ i Windows ARM64). Activa **Usar `Option (⌥)` dret com a tecla `Fn`** a *Dreceres i multimèdia* per utilitzar `Fn` (`Supr`, navegació i `F1–F12`) mantenint els símbols de tercer nivell a `Option` esquerra.
  - **Coexistència amb drivers de teclat Boot Camp (Windows x64, opcional):** Als Magic Keyboard 2 (`A1644`), teclat amb teclat numèric / iMac Pro (`A1843`) i models anteriors al 2015, pots instal·lar opcionalment els controladors WHQL oficials d'Apple (`KeyMagic2` / `KeyMagic`) a *Dreceres i multimèdia*. L'agent s'hi sincronitza automàticament sense privilegis d'Administrador (`OSXFnBehavior` + brillantor HID nadiua a `F1`/`F2`, mantenint `F3–F5` en mode usuari) i evita col·lisions.
- **Finestres d'Administrador (UIPI):** Quan l'agent s'executa sense privilegis d'Administrador i una finestra elevada està en primer pla, Windows bloqueja `SendInput` per UIPI. En aquest cas, l'agent deixa passar les tecles físiques de manera transparent per no bloquejar l'escriptura.

---

## Disposicions oficials d'Apple i tecla `Fn` física a Windows (Boot Camp)

A **macOS** les 17 disposicions ja venen integrades de sèrie. A **Windows**, el canvi per Bluetooth, les dreceres `⌘` i l'intercanvi ISO funcionen des del primer segon amb la disposició estàndard del sistema com a suport. Per tenir **exactament el 100 % de la serigrafia oficial d'Apple** (com ara el punt volat `·` a `Majúscules + 3` i tots els símbols exactes d'`Option`) o activar la **tecla `Fn` física a x64 (`A1644` / `A1843`)**, importa els paquets oficials de **Boot Camp** (no es redistribueixen al repositori per ser programari propietari d'Apple):

- **17 disposicions oficials d'Apple (i `Keymagic64.inf` per a models anteriors al 2015):** Baixa el paquet `.zip` oficial de **Boot Camp Support Software 5.1** directament des del Suport d'Apple: **[support.apple.com/106378](https://support.apple.com/106378)**.
- **Tecla `Fn` física per a Magic Keyboard 2 (`A1644`) i Numeric Keypad / iMac Pro (`A1843`) (`Keymagic2.inf`, Boot Camp 6.x):** El `.zip` 5.1 antic d'Apple no inclou `Keymagic2.inf`. Obtén un paquet Boot Camp 6.x des de l'**Assistent Boot Camp** en un Mac Intel o directament des dels servidors oficials d'actualitzacions d'Apple a Windows amb **[Brigadier](https://github.com/timsutton/brigadier)**:
  ```powershell
  brigadier.exe --model iMacPro1,1
  ```
  Després selecciona la carpeta descarregada a *Dreceres i multimèdia* (per al driver WHQL de `Fn`) i/o a *Disposició i idioma* (per a les 17 disposicions). Els teclats Touch ID i USB-C (2021+) i Windows ARM64 funcionen al 100 % en mode usuari sense controladors de nucli.
- **Important:** **No executis el `setup.exe` de Boot Camp** en un PC normal amb Windows (aquell instal·lador complet és exclusiu per a ordinadors Mac). Obre **Magic Keyboard Suite** i prem **«Triar .zip…»** o **«Triar carpeta…»**; l'aplicació extraurà i verificarà només els fitxers de teclat signats per Apple/Microsoft.
- **Desinstal·lació neta:** Tant les 17 disposicions d'Apple (*Disposició i idioma*) com el controlador de nucli `Fn` opcional de Boot Camp (*Dreceres i multimèdia*) es poden **desinstal·lar netament en qualsevol moment** des de la mateixa aplicació.

<details>
<summary>Disposicions de teclat Apple compatibles (17)</summary>

- Español / Català (Apple)
- United States (Apple)
- United States-International (Apple)
- United Kingdom (Apple)
- Français (Apple)
- Deutsch (Apple)
- Italiano (Apple)
- Português (Apple)
- Nederlands (Apple)
- Svenska (Apple)
- Dansk (Apple)
- Norsk (Apple)
- Suomi (Apple)
- Swiss (Apple)
- Belgian (Apple)
- Polski (Apple)
- Russian (Apple)

</details>

---

## Descàrrega o compilació des del codi font

### Instal·ladors a punt per utilitzar (GitHub Releases)

- **macOS (`macOS 13+`):** Baixa `MagicKeyboardSuite-macOS.dmg` des de **Releases**.
- **Windows (`Windows 10/11 x64`):** Baixa `MagicKeyboardSuite-Setup.msi` des de **Releases**.

### Compilar des del codi font

Totes dues apps natives comparteixen una única font de veritat per a tokens de disseny, ajustos, disposicions i traduccions a [`shared/`](shared/) (consulta [CONTRIBUTING.md](CONTRIBUTING.md) per a l'arquitectura i els tests).

```bash
# macOS (.app + .dmg) — requereix Xcode Command Line Tools i Python 3
./macos/build.sh --dmg
```

```powershell
# Windows 10/11 x64 (.msi) — requereix .NET 8 SDK, .NET Framework 4.8 targeting pack, WiX v5 i Python 3
powershell -ExecutionPolicy Bypass -File .\windows\build.ps1
```

---

## Avís legal

Projecte independent de codi obert sota llicència [GPLv3](LICENSE). No està afiliat, patrocinat ni avalat per Apple Inc. ni per Microsoft Corporation. *"Apple"*, *"Magic Keyboard"*, *"macOS"* i *"Boot Camp"* són marques registrades d'Apple Inc. *"Windows"* és marca registrada de Microsoft Corporation.
