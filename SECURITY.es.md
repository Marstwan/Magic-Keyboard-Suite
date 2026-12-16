# Política de Seguridad y Privacidad

<p align="center">
  <a href="SECURITY.md">English</a> •
  <a href="SECURITY.ca.md">Català</a> •
  <strong>Español</strong>
</p>

## Privacidad por diseño (0 % telemetría)

- **Sin conexión a red:** Ni la aplicación de macOS, ni la aplicación WinUI 3 de Windows, ni el agente en segundo plano realizan peticiones a Internet.
- **Sin registro de pulsaciones:** En Windows, [`KeyboardHookEngine.cs`](windows/Agent/KeyboardHookEngine.cs) y [`AppleHidRawInput.cs`](windows/Agent/Hid/AppleHidRawInput.cs) operan únicamente en memoria volátil para traducir en tiempo real los modificadores (`Command ⌘`, `Option ⌥`), las teclas ISO (`[º ª \]` ↔ `[< >]`) y los atajos de navegación solo cuando provienen de un teclado Apple (`VID_05AC` / `004C`). Ninguna pulsación se almacena en disco ni en el Registro.
- **Sincronización local sin privilegios de administrador:** Cuando los drivers de teclado Boot Camp de Apple están activos, [`BootCampKeyboardDriverBridge.cs`](windows/Shared/BootCampKeyboardDriverBridge.cs) se comunica localmente con el dispositivo de control del controlador mediante llamadas estándar `DeviceIoControl` (sin privilegios de administrador) para sincronizar `OSXFnBehavior` y el brillo HID nativo en `F1`/`F2`.

## Integridad en la importación y desinstalación de drivers Boot Camp

Magic Keyboard Suite no redistribuye binarios propietarios de Apple y valida estrictamente cada archivo Boot Camp proporcionado por el usuario en [`BootCampDriverService.cs`](windows/WinUI3App/Services/BootCampDriverService.cs):

- **17 librerías de disposición de teclado (`*A.dll`):** Cada librería se verifica con `WinVerifyTrust` y `Get-AuthenticodeSignature` para comprobar una firma digital válida de **Apple Inc.** o **Microsoft Corporation** antes de instalarla en `System32` y `HKLM`.
- **Controladores de kernel `Fn` opcionales para Windows x64 (`Keymagic2.inf` / `Keymagic64.inf`):** Valida los metadatos del archivo INF (`Apple Inc.`, catálogo y `.sys` esperados), comprueba la firma WHQL / Apple del catálogo `.cat` con `WinVerifyTrust` + `X509Certificate2`, verifica que el binario `.sys` sea un PE válido de Windows x64 (`0x8664`) y usa `pnputil.exe` tanto para la instalación en el Driver Store como para su desinstalación limpia.
- **Protección frente a condiciones de carrera (Anti-TOCTOU):** El arranque elevado crea un directorio temporal con nombre aleatorio dentro de `%SystemRoot%\Temp` desde el propio proceso elevado y con una DACL protegida accesible únicamente a `SYSTEM` y `Administrators`, copia allí los archivos verificados y revalida sus hashes `SHA-256` exactos y sus firmas Authenticode antes de instalarlos.

## Compilación transparente

Los artefactos oficiales de cada versión (`.dmg`, `.msi` y `SHA256SUMS.txt`) se compilan automáticamente en GitHub Actions ([`.github/workflows/build.yml`](.github/workflows/build.yml)) con permisos de mínimo privilegio (`contents: read` durante la compilación) directamente desde el código fuente público.

## Reporte de vulnerabilidades

Si encuentras algún fallo de seguridad, infórmalo de forma privada mediante **GitHub Security Advisories** en la pestaña *Security* del repositorio.
