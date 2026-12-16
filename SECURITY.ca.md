# Política de Seguretat i Privadesa

<p align="center">
  <a href="SECURITY.md">English</a> •
  <strong>Català</strong> •
  <a href="SECURITY.es.md">Español</a>
</p>

## Privadesa per disseny (0 % telemetria)

- **Zero connexions de xarxa:** Ni l'app de macOS, ni l'app WinUI 3 de Windows, ni l'agent en segon pla fan peticions a Internet.
- **Sense registre de pulsacions:** A Windows, [`KeyboardHookEngine.cs`](windows/Agent/KeyboardHookEngine.cs) i [`AppleHidRawInput.cs`](windows/Agent/Hid/AppleHidRawInput.cs) operen únicament en memòria volàtil per traduir en temps real els modificadors (`Command ⌘`, `Option ⌥`), les tecles ISO (`[º ª \]` ↔ `[< >]`) i les dreceres de navegació només quan provenen d'un teclat Apple (`VID_05AC` / `004C`). No s'emmagatzema cap pulsació al disc ni al Registre.
- **Sincronització local sense privilegis d'administrador:** Quan els controladors de teclat Boot Camp d'Apple estan actius, [`BootCampKeyboardDriverBridge.cs`](windows/Shared/BootCampKeyboardDriverBridge.cs) es comunica localment amb el dispositiu de control del driver mitjançant crides estàndard `DeviceIoControl` (sense privilegis d'administrador) per sincronitzar `OSXFnBehavior` i la brillantor HID nativa a `F1`/`F2`.

## Integritat en la importació i desinstal·lació de drivers Boot Camp

Magic Keyboard Suite no inclou binaris propietaris d'Apple i valida estrictament cada fitxer Boot Camp seleccionat per l'usuari a [`BootCampDriverService.cs`](windows/WinUI3App/Services/BootCampDriverService.cs):

- **17 llibreries de disposició de teclat (`*A.dll`):** Cada llibreria es verifica amb `WinVerifyTrust` i `Get-AuthenticodeSignature` per confirmar una signatura digital vàlida d'**Apple Inc.** o **Microsoft Corporation** abans d'instal·lar-la a `System32` i `HKLM`.
- **Controladors de nucli `Fn` opcionals per a Windows x64 (`Keymagic2.inf` / `Keymagic64.inf`):** Valida les metadades de l'INF (`Apple Inc.`, catàleg i `.sys` esperats), comprova la signatura WHQL / Apple del catàleg `.cat` amb `WinVerifyTrust` + `X509Certificate2`, verifica que el binari `.sys` sigui un PE vàlid de Windows x64 (`0x8664`) i utilitza `pnputil.exe` tant per instal·lar al Driver Store com per desinstal·lar-los netament.
- **Protecció contra condicions de carrera (Anti-TOCTOU):** El script d'arrencada elevat crea un directori temporal amb nom aleatori dins de `%SystemRoot%\Temp` des del mateix procés elevat i amb una DACL protegida accessible només a `SYSTEM` i `Administrators`, hi copia els fitxers verificats i en revalida els hashes `SHA-256` exactes i les signatures Authenticode abans d'instal·lar-los.

## Compilació transparent

Els artefactes oficials de cada versió (`.dmg`, `.msi` i `SHA256SUMS.txt`) es compilen automàticament a GitHub Actions ([`.github/workflows/build.yml`](.github/workflows/build.yml)) amb permisos de mínim privilegi (`contents: read` durant la compilació) directament a partir del codi font públic.

## Notificació de vulnerabilitats

Si trobes qualsevol fallada de seguretat, informa'n de manera privada mitjançant **GitHub Security Advisories** a la pestanya *Security* del repositori.
