#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Win32.SafeHandles;

namespace MagicKeyboardSuite.Shared
{
    public enum BootCampKeyboardDriverKind
    {
        None = 0,
        KeyMagic2 = 1,
        KeyMagic = 2,
        AppleKeyboardInternalUsb = 3
    }

    public sealed class BootCampDriverStatus
    {
        public static readonly BootCampDriverStatus None = new BootCampDriverStatus(false, false, false, null, false);

        public bool KeyMagic2Active { get; }
        public bool KeyMagicActive { get; }
        public bool InternalUsbActive { get; }
        public BootCampKeyboardDriverKind ActiveDriver { get; }
        public bool IsAnyActive => ActiveDriver != BootCampKeyboardDriverKind.None;
        public bool? OsxFnBehavior { get; }
        public bool HidBrightnessSynced { get; }

        public string DriverDisplayName => ActiveDriver switch
        {
            BootCampKeyboardDriverKind.KeyMagic2 => "KeyMagic2",
            BootCampKeyboardDriverKind.KeyMagic => "KeyMagic",
            BootCampKeyboardDriverKind.AppleKeyboardInternalUsb => "AppleKeyboardInternalUSB",
            _ => ""
        };

        public BootCampDriverStatus(
            bool keyMagic2Active,
            bool keyMagicActive,
            bool internalUsbActive,
            bool? osxFnBehavior,
            bool hidBrightnessSynced)
        {
            KeyMagic2Active = keyMagic2Active;
            KeyMagicActive = keyMagicActive;
            InternalUsbActive = internalUsbActive;
            OsxFnBehavior = osxFnBehavior;
            HidBrightnessSynced = hidBrightnessSynced;

            if (keyMagic2Active)
            {
                ActiveDriver = BootCampKeyboardDriverKind.KeyMagic2;
            }
            else if (keyMagicActive)
            {
                ActiveDriver = BootCampKeyboardDriverKind.KeyMagic;
            }
            else if (internalUsbActive)
            {
                ActiveDriver = BootCampKeyboardDriverKind.AppleKeyboardInternalUsb;
            }
            else
            {
                ActiveDriver = BootCampKeyboardDriverKind.None;
            }
        }

        public bool IsDriverActive(BootCampKeyboardDriverKind kind)
        {
            return kind switch
            {
                BootCampKeyboardDriverKind.KeyMagic2 => KeyMagic2Active,
                BootCampKeyboardDriverKind.KeyMagic => KeyMagicActive,
                BootCampKeyboardDriverKind.AppleKeyboardInternalUsb => InternalUsbActive,
                _ => false
            };
        }
    }

    public readonly struct BootCampCoexistencePolicy
    {
        public static readonly BootCampCoexistencePolicy None = new BootCampCoexistencePolicy(false, false);

        public bool KernelHandlesMediaKeys { get; }
        public bool KernelHandlesIsoSwap { get; }

        public BootCampCoexistencePolicy(bool kernelHandlesMediaKeys, bool kernelHandlesIsoSwap)
        {
            KernelHandlesMediaKeys = kernelHandlesMediaKeys;
            KernelHandlesIsoSwap = kernelHandlesIsoSwap;
        }
    }

    /// <summary>
    /// Puente sin privilegios de Administrador con los drivers de teclado Boot Camp de Apple
    /// (KeyMagic2, KeyMagic y AppleKeyboardInternalUSB) para detectar instancias activas,
    /// sincronizar OSXFnBehavior y habilitar el brillo HID nativo sin Bootcamp.exe/KeyManager.sys.
    /// </summary>
    public static class BootCampKeyboardDriverBridge
    {
        public const string KeyMagic2DevicePath = @"\\.\AppleKeyMagic2Keyboard";
        public const string KeyMagicDevicePath = @"\\.\AppleKeyboard";
        public const string InternalUsbDevicePath = @"\\.\AppleKeyboardInternalUSB";

        public const uint IoctlGetOsxFnBehavior = 0xB4032018u;
        public const uint IoctlSetOsxFnBehavior = 0xB403201Cu;
        public const uint IoctlSetHidBrightness = 0xB4032048u;

        private const uint GenericRead = 0x80000000u;
        private const uint GenericWrite = 0x40000000u;
        private const uint FileShareRead = 0x00000001u;
        private const uint FileShareWrite = 0x00000002u;
        private const uint OpenExisting = 3u;

        private static readonly Regex PidInPathRegex = new Regex(
            @"(?:^|[\\#&_])PID(?:_|&)([0-9A-Fa-f]{4})(?=$|[^0-9A-Fa-f])",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly HashSet<uint> KeyMagic2ProductIds = new HashSet<uint>
        {
            0x0267u, 0x026Cu
        };

        private static readonly HashSet<uint> KeyMagicProductIds = new HashSet<uint>
        {
            0x0205u, 0x0208u, 0x0209u, 0x020Au, 0x020Bu, 0x020Cu, 0x020Du,
            0x0217u, 0x0218u, 0x0219u, 0x021Au, 0x021Bu, 0x021Cu, 0x021Du, 0x021Eu, 0x021Fu,
            0x0220u, 0x0221u, 0x0222u, 0x0223u, 0x0224u, 0x0225u, 0x0229u, 0x022Au, 0x022Bu,
            0x022Cu, 0x022Du, 0x022Eu, 0x0230u, 0x0231u, 0x0232u, 0x0236u, 0x0237u, 0x0238u,
            0x0239u, 0x023Au, 0x023Bu, 0x023Fu, 0x0240u, 0x0241u, 0x0242u, 0x0243u, 0x0244u,
            0x0245u, 0x0246u, 0x0247u, 0x0249u, 0x024Au, 0x024Bu, 0x024Cu, 0x024Du, 0x024Eu,
            0x024Fu, 0x0250u, 0x0251u, 0x0252u, 0x0253u, 0x0254u, 0x0255u, 0x0256u, 0x0257u,
            0x0259u, 0x025Au, 0x025Bu, 0x0262u, 0x0263u, 0x0264u, 0x0273u, 0x0274u, 0x0290u,
            0x0291u
        };

        private static readonly HashSet<uint> KeyMagicIsoProductIds = new HashSet<uint>
        {
            0x0205u, 0x0209u, 0x020Cu, 0x0218u, 0x021Bu, 0x021Eu, 0x0221u, 0x0224u,
            0x022Au, 0x022Du, 0x0231u, 0x0237u, 0x023Au, 0x0240u, 0x0243u, 0x0246u,
            0x024Au, 0x024Du, 0x0250u, 0x0253u, 0x0256u, 0x025Au, 0x0263u
        };

        private static readonly HashSet<uint> InternalUsbProductIds = new HashSet<uint>
        {
            0x0277u, 0x027Au, 0x027Bu, 0x027Cu, 0x027Du, 0x027Eu, 0x027Fu, 0x0280u, 0x0340u
        };

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFileW(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeviceIoControlIn(
            SafeFileHandle hDevice,
            uint dwIoControlCode,
            ref uint lpInBuffer,
            uint nInBufferSize,
            IntPtr lpOutBuffer,
            uint nOutBufferSize,
            out uint lpBytesReturned,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeviceIoControlOut(
            SafeFileHandle hDevice,
            uint dwIoControlCode,
            IntPtr lpInBuffer,
            uint nInBufferSize,
            out uint lpOutBuffer,
            uint nOutBufferSize,
            out uint lpBytesReturned,
            IntPtr lpOverlapped);

        public static bool TryExtractAppleProductId(string? devicePath, out uint productId)
        {
            productId = 0;
            if (!AppleHardwareMatcher.IsAppleDevicePath(devicePath) || devicePath == null)
            {
                return false;
            }

            Match match = PidInPathRegex.Match(devicePath);
            if (!match.Success)
            {
                return false;
            }

            return uint.TryParse(match.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out productId);
        }

        public static BootCampKeyboardDriverKind GetExpectedDriverForProductId(uint productId)
        {
            if (KeyMagic2ProductIds.Contains(productId))
            {
                return BootCampKeyboardDriverKind.KeyMagic2;
            }
            if (KeyMagicProductIds.Contains(productId))
            {
                return BootCampKeyboardDriverKind.KeyMagic;
            }
            if (InternalUsbProductIds.Contains(productId))
            {
                return BootCampKeyboardDriverKind.AppleKeyboardInternalUsb;
            }
            return BootCampKeyboardDriverKind.None;
        }

        public static BootCampKeyboardDriverKind GetExpectedDriverForDevicePath(string? devicePath)
        {
            if (!TryExtractAppleProductId(devicePath, out uint productId))
            {
                return BootCampKeyboardDriverKind.None;
            }
            return GetExpectedDriverForProductId(productId);
        }

        /// <summary>
        /// Los drivers de Boot Camp solo interceptan F1, F2 y F7–F12; F3–F6 quedan intactas para el agente en modo usuario.
        /// </summary>
        public static bool IsKernelDriverManagedKey(int vk)
        {
            return vk == 0x70 || vk == 0x71 || (vk >= 0x76 && vk <= 0x7B);
        }

        /// <summary>
        /// Teclas de función con acción multimedia implementada en modo usuario por el agente (F3–F5 y F7–F12).
        /// F1, F2 y F6 no tienen acción en modo usuario y deben pasar al siguiente hook.
        /// </summary>
        public static bool IsUserModeHandledMediaKey(int vk)
        {
            return (vk >= 0x72 && vk <= 0x74) || (vk >= 0x76 && vk <= 0x7B);
        }

        public static BootCampCoexistencePolicy EvaluateCoexistencePolicy(string? activeDevicePath, BootCampDriverStatus driverStatus)
        {
            if (driverStatus == null || !driverStatus.IsAnyActive)
            {
                return BootCampCoexistencePolicy.None;
            }

            if (string.IsNullOrWhiteSpace(activeDevicePath))
            {
                return new BootCampCoexistencePolicy(
                    kernelHandlesMediaKeys: true,
                    kernelHandlesIsoSwap: driverStatus.KeyMagic2Active);
            }

            if (!TryExtractAppleProductId(activeDevicePath, out uint productId))
            {
                return BootCampCoexistencePolicy.None;
            }

            BootCampKeyboardDriverKind expected = GetExpectedDriverForProductId(productId);
            return expected switch
            {
                BootCampKeyboardDriverKind.KeyMagic2 when driverStatus.KeyMagic2Active =>
                    new BootCampCoexistencePolicy(kernelHandlesMediaKeys: true, kernelHandlesIsoSwap: true),
                BootCampKeyboardDriverKind.KeyMagic when driverStatus.KeyMagicActive =>
                    new BootCampCoexistencePolicy(kernelHandlesMediaKeys: true, kernelHandlesIsoSwap: KeyMagicIsoProductIds.Contains(productId)),
                BootCampKeyboardDriverKind.AppleKeyboardInternalUsb when driverStatus.InternalUsbActive =>
                    new BootCampCoexistencePolicy(kernelHandlesMediaKeys: true, kernelHandlesIsoSwap: false),
                _ => BootCampCoexistencePolicy.None
            };
        }

        public static bool IsBootCampKernelInstallSupportedOnCurrentOs()
        {
            return IsBootCampKernelInstallSupported(
                RuntimeInformation.IsOSPlatform(OSPlatform.Windows),
                RuntimeInformation.OSArchitecture);
        }

        public static bool IsBootCampKernelInstallSupported(bool isWindows, Architecture osArchitecture)
        {
            return isWindows && osArchitecture == Architecture.X64;
        }

        private static readonly Regex KernelDriverStorePackageRegex = new Regex(
            @"^(keymagic2|keymagic64)\.inf_",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex KeyMagic2CatalogRegex = new Regex(
            @"^\s*CatalogFile(?:\.NTamd64)?\s*=\s*Keymagic2\.cat\s*(?:;[^\r\n]*)?\r?$",
            RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);

        private static readonly Regex KeyMagic64CatalogRegex = new Regex(
            @"^\s*CatalogFile(?:\.NTamd64)?\s*=\s*Keymagic64\.cat\s*(?:;[^\r\n]*)?\r?$",
            RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);

        public static string GetStandardFallbackKlid(string? preferredKlid)
        {
            if (preferredKlid != null && preferredKlid.Length == 8 && (preferredKlid[0] == 'a' || preferredKlid[0] == 'A'))
            {
                return "0" + preferredKlid.Substring(1).ToLowerInvariant();
            }
            return "00000409";
        }

        public static IReadOnlyList<string> ComputeRemainingPreloadKlids(IEnumerable<string>? existingKlids, string? preferredKlid)
        {
            var appleKlids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (AppleLayoutDefinition layout in AppleLayoutDefinition.All)
            {
                appleKlids.Add(layout.Klid);
            }

            var remaining = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (existingKlids != null)
            {
                foreach (string? rawKlid in existingKlids)
                {
                    string klid = (rawKlid ?? "").Trim();
                    if (klid.Length == 0 || appleKlids.Contains(klid))
                    {
                        continue;
                    }
                    if (seen.Add(klid))
                    {
                        remaining.Add(klid);
                    }
                }
            }

            if (remaining.Count == 0)
            {
                remaining.Add(GetStandardFallbackKlid(preferredKlid));
            }

            return remaining;
        }

        public static bool IsAppleBootCampKernelDriverStorePackage(string? packageFolderName)
        {
            if (string.IsNullOrWhiteSpace(packageFolderName))
            {
                return false;
            }
            return KernelDriverStorePackageRegex.IsMatch(packageFolderName!.Trim());
        }

        public static bool IsAppleBootCampKernelInfContent(string? infText)
        {
            if (string.IsNullOrWhiteSpace(infText))
            {
                return false;
            }
            string text = infText!;
            if (text.IndexOf("Apple Inc.", StringComparison.OrdinalIgnoreCase) < 0)
            {
                return false;
            }

            bool isKeyMagic2 = KeyMagic2CatalogRegex.IsMatch(text) &&
                               text.IndexOf("Keymagic2.sys", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isKeyMagic64 = KeyMagic64CatalogRegex.IsMatch(text) &&
                                text.IndexOf("Keymagic.sys", StringComparison.OrdinalIgnoreCase) >= 0;
            return isKeyMagic2 || isKeyMagic64;
        }

        public static BootCampDriverStatus ProbeActiveDrivers()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return BootCampDriverStatus.None;
            }

            try
            {
                bool? fnBehavior = null;
                bool km2 = ProbeDevice(KeyMagic2DevicePath, ref fnBehavior);
                bool km1 = ProbeDevice(KeyMagicDevicePath, ref fnBehavior);
                bool internalUsb = ProbeDevice(InternalUsbDevicePath, ref fnBehavior);

                if (!km2 && !km1 && !internalUsb)
                {
                    return BootCampDriverStatus.None;
                }

                return new BootCampDriverStatus(km2, km1, internalUsb, fnBehavior, hidBrightnessSynced: false);
            }
            catch
            {
                return BootCampDriverStatus.None;
            }
        }

        public static BootCampDriverStatus SyncWithSettings(bool mediaKeysDefault, bool enableHidBrightness = true)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return BootCampDriverStatus.None;
            }

            try
            {
                bool? fnBehavior = null;
                bool anyBrightnessSynced = false;
                bool anyWriteFailed = false;

                bool km2 = SyncDevice(KeyMagic2DevicePath, mediaKeysDefault, enableHidBrightness, ref fnBehavior, ref anyBrightnessSynced, ref anyWriteFailed);
                bool km1 = SyncDevice(KeyMagicDevicePath, mediaKeysDefault, enableHidBrightness, ref fnBehavior, ref anyBrightnessSynced, ref anyWriteFailed);
                bool internalUsb = SyncDevice(InternalUsbDevicePath, mediaKeysDefault, enableHidBrightness, ref fnBehavior, ref anyBrightnessSynced, ref anyWriteFailed);

                if (!km2 && !km1 && !internalUsb)
                {
                    return BootCampDriverStatus.None;
                }

                return new BootCampDriverStatus(
                    km2,
                    km1,
                    internalUsb,
                    fnBehavior,
                    hidBrightnessSynced: anyBrightnessSynced && !anyWriteFailed);
            }
            catch
            {
                return BootCampDriverStatus.None;
            }
        }

        private static SafeFileHandle? OpenControlDevice(string devicePath, bool writeAccess)
        {
            uint access = writeAccess ? (GenericRead | GenericWrite) : GenericRead;
            SafeFileHandle handle = CreateFileW(
                devicePath,
                access,
                FileShareRead | FileShareWrite,
                IntPtr.Zero,
                OpenExisting,
                0u,
                IntPtr.Zero);

            if (handle.IsInvalid)
            {
                handle.Dispose();
                return null;
            }
            return handle;
        }

        private static bool ProbeDevice(string devicePath, ref bool? fnBehavior)
        {
            using SafeFileHandle? handle = OpenControlDevice(devicePath, writeAccess: true)
                                          ?? OpenControlDevice(devicePath, writeAccess: false);
            if (handle == null)
            {
                return false;
            }

            if (fnBehavior == null && TryReadOsxFnBehavior(handle, out bool currentBehavior))
            {
                fnBehavior = currentBehavior;
            }
            return true;
        }

        private static bool SyncDevice(
            string devicePath,
            bool mediaKeysDefault,
            bool enableHidBrightness,
            ref bool? fnBehavior,
            ref bool anyBrightnessSynced,
            ref bool anyWriteFailed)
        {
            using SafeFileHandle? rwHandle = OpenControlDevice(devicePath, writeAccess: true);
            if (rwHandle != null)
            {
                uint fnVal = mediaKeysDefault ? 1u : 0u;
                if (!DeviceIoControlIn(rwHandle, IoctlSetOsxFnBehavior, ref fnVal, sizeof(uint), IntPtr.Zero, 0u, out _, IntPtr.Zero))
                {
                    anyWriteFailed = true;
                }

                uint brightVal = enableHidBrightness ? 1u : 0u;
                if (DeviceIoControlIn(rwHandle, IoctlSetHidBrightness, ref brightVal, sizeof(uint), IntPtr.Zero, 0u, out _, IntPtr.Zero))
                {
                    anyBrightnessSynced = true;
                }
                else
                {
                    anyWriteFailed = true;
                }

                if (fnBehavior == null && TryReadOsxFnBehavior(rwHandle, out bool readBack))
                {
                    fnBehavior = readBack;
                }
                return true;
            }

            using SafeFileHandle? roHandle = OpenControlDevice(devicePath, writeAccess: false);
            if (roHandle != null)
            {
                anyWriteFailed = true;
                if (fnBehavior == null && TryReadOsxFnBehavior(roHandle, out bool readBack))
                {
                    fnBehavior = readBack;
                }
                return true;
            }

            return false;
        }

        private static bool TryReadOsxFnBehavior(SafeFileHandle handle, out bool mediaKeysDefault)
        {
            mediaKeysDefault = false;
            if (!DeviceIoControlOut(handle, IoctlGetOsxFnBehavior, IntPtr.Zero, 0u, out uint rawValue, sizeof(uint), out uint bytesReturned, IntPtr.Zero))
            {
                return false;
            }
            if (bytesReturned < sizeof(uint))
            {
                return false;
            }
            mediaKeysDefault = rawValue != 0;
            return true;
        }
    }
}
