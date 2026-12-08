# Security & Privacy Policy

<p align="center">
  <strong>English</strong> •
  <a href="SECURITY.ca.md">Català</a> •
  <a href="SECURITY.es.md">Español</a>
</p>

## Privacy by Design (0% Telemetry)

- **Zero network activity:** Neither the macOS app, the Windows WinUI 3 app, nor the background agent makes any outbound Internet requests.
- **No keystroke logging:** On Windows, [`KeyboardHookEngine.cs`](windows/Agent/KeyboardHookEngine.cs) and [`AppleHidRawInput.cs`](windows/Agent/Hid/AppleHidRawInput.cs) operate exclusively in volatile memory to translate modifiers (`Command ⌘`, `Option ⌥`), ISO keys (`[º ª \]` ↔ `[< >]`), and Mac navigation shortcuts in real time only when input comes from Apple hardware (`VID_05AC` / `004C`). No keystrokes are ever stored on disk or in the Windows Registry.
- **Local non-admin kernel sync:** When Apple's Boot Camp keyboard drivers are active, [`BootCampKeyboardDriverBridge.cs`](windows/Shared/BootCampKeyboardDriverBridge.cs) communicates locally with the driver control device via standard Windows `DeviceIoControl` calls (no admin rights required) to synchronize `OSXFnBehavior` and native `F1`/`F2` HID brightness.

## Boot Camp Driver Import & Removal Integrity

Magic Keyboard Suite never bundles proprietary Apple binaries and strictly validates every user-supplied Boot Camp artifact in [`BootCampDriverService.cs`](windows/WinUI3App/Services/BootCampDriverService.cs):

- **17 keyboard layout DLLs (`*A.dll`):** Each DLL is verified with both `WinVerifyTrust` and `Get-AuthenticodeSignature` to confirm a valid digital signature from **Apple Inc.** or **Microsoft Corporation** before installation into `System32` and `HKLM`.
- **Optional Windows x64 kernel `Fn` drivers (`Keymagic2.inf` / `Keymagic64.inf`):** Validates INF metadata (`Apple Inc.`, expected catalog and `.sys`), verifies the WHQL / Apple `.cat` signature via `WinVerifyTrust` + `X509Certificate2`, checks that the `.sys` binary is a valid Windows x64 PE (`0x8664`), and uses Windows `pnputil.exe` for both Driver Store installation and clean uninstallation.
- **Race-condition protection (Anti-TOCTOU):** The elevated bootstrap script creates a fresh, randomly named staging directory inside `%SystemRoot%\Temp` inside the elevated process with a protected DACL accessible only to `SYSTEM` and `Administrators`, copies the verified files there, and re-validates their exact `SHA-256` hashes and Authenticode signatures before installation.

## Transparent Builds

Official release artifacts (`.dmg`, `.msi`, and `SHA256SUMS.txt`) are compiled automatically in GitHub Actions ([`.github/workflows/build.yml`](.github/workflows/build.yml)) with least-privilege permissions (`contents: read` during build jobs) directly from this public source code.

## Reporting Vulnerabilities

If you discover a security vulnerability, please report it privately using **GitHub Security Advisories** under the repository's *Security* tab.
