using System.Collections.Generic;
using System.Runtime.InteropServices;
using MagicKeyboardSuite.Shared;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace MagicKeyboardSuite.Tests
{
    public class BootCampKeyboardDriverBridgeTests
    {
        [Theory]
        [InlineData(@"\\?\HID#VID_05AC&PID_0267#7&1a2b3c4d&0&0000#{884b96c3-56ef-11d1-bc8c-00a0c91405dd}", true, 0x0267u)]
        [InlineData(@"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&0001004c_PID&026c#8&223344", true, 0x026Cu)]
        [InlineData(@"\\?\BTHENUM#{00001124-0000-1000-8000-00805f9b34fb}_VID&000205ac_PID&0256#8&223344", true, 0x0256u)]
        [InlineData(@"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&000105ac_PID&029c#8&223344", true, 0x029Cu)]
        [InlineData(@"\\?\HID#VID_05AC&PID_0320&MI_01#7&11223344&0&0000", true, 0x0320u)]
        // Non-Apple Vendor ID with an Apple PID must NOT match
        [InlineData(@"\\?\HID#VID_046D&PID_0267#7&1a2b3c4d&0&0000", false, 0u)]
        [InlineData("", false, 0u)]
        [InlineData(null, false, 0u)]
        public void TryExtractAppleProductId_ParsesApplePathsAndRejectsNonApple(string? path, bool expectedOk, uint expectedPid)
        {
            bool ok = BootCampKeyboardDriverBridge.TryExtractAppleProductId(path, out uint actualPid);
            Assert.Equal(expectedOk, ok);
            Assert.Equal(expectedPid, actualPid);
        }

        [Theory]
        [InlineData(0x0267u, BootCampKeyboardDriverKind.KeyMagic2)]
        [InlineData(0x026Cu, BootCampKeyboardDriverKind.KeyMagic2)]
        [InlineData(0x0256u, BootCampKeyboardDriverKind.KeyMagic)]
        [InlineData(0x0250u, BootCampKeyboardDriverKind.KeyMagic)]
        [InlineData(0x022Du, BootCampKeyboardDriverKind.KeyMagic)]
        [InlineData(0x0277u, BootCampKeyboardDriverKind.AppleKeyboardInternalUsb)]
        [InlineData(0x0340u, BootCampKeyboardDriverKind.AppleKeyboardInternalUsb)]
        [InlineData(0x029Au, BootCampKeyboardDriverKind.None)]
        [InlineData(0x029Cu, BootCampKeyboardDriverKind.None)]
        [InlineData(0x0320u, BootCampKeyboardDriverKind.None)]
        public void GetExpectedDriverForProductId_MapsBootCampFamiliesAccurately(uint pid, BootCampKeyboardDriverKind expected)
        {
            Assert.Equal(expected, BootCampKeyboardDriverBridge.GetExpectedDriverForProductId(pid));
        }

        [Theory]
        [InlineData(@"\\?\HID#VID_05AC&PID_0267&MI_01#7&1a2b3c4d", BootCampKeyboardDriverKind.KeyMagic2)]
        [InlineData(@"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&000205ac_PID&0256", BootCampKeyboardDriverKind.KeyMagic)]
        [InlineData(@"\\?\HID#VID_05AC&PID_0277&MI_01#7&1a2b3c4d", BootCampKeyboardDriverKind.AppleKeyboardInternalUsb)]
        [InlineData(@"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&000105ac_PID&029c", BootCampKeyboardDriverKind.None)]
        [InlineData(@"\\?\HID#VID_046D&PID_0267#7&1a2b3c4d", BootCampKeyboardDriverKind.None)]
        public void GetExpectedDriverForDevicePath_ResolvesExpectedDriver(string path, BootCampKeyboardDriverKind expected)
        {
            Assert.Equal(expected, BootCampKeyboardDriverBridge.GetExpectedDriverForDevicePath(path));
        }

        [Theory]
        [InlineData(0x70, true)]  // F1 Brightness Down
        [InlineData(0x71, true)]  // F2 Brightness Up
        [InlineData(0x72, false)] // F3 Mission Control (user-mode only)
        [InlineData(0x73, false)] // F4 Spotlight (user-mode only)
        [InlineData(0x74, false)] // F5 Dictation (user-mode only)
        [InlineData(0x75, false)] // F6
        [InlineData(0x76, true)]  // F7 Prev Track
        [InlineData(0x77, true)]  // F8 Play/Pause
        [InlineData(0x78, true)]  // F9 Next Track
        [InlineData(0x79, true)]  // F10 Mute
        [InlineData(0x7A, true)]  // F11 Volume Down
        [InlineData(0x7B, true)]  // F12 Volume Up
        public void IsKernelDriverManagedKey_DelegatesF1F2AndF7ThroughF12Only(int vk, bool expected)
        {
            Assert.Equal(expected, BootCampKeyboardDriverBridge.IsKernelDriverManagedKey(vk));
        }

        [Theory]
        [InlineData(0x6F, false)] // Below F1
        [InlineData(0x70, false)] // F1 (unhandled in user mode -> pass through)
        [InlineData(0x71, false)] // F2 (unhandled in user mode -> pass through)
        [InlineData(0x72, true)]  // F3 Mission Control
        [InlineData(0x73, true)]  // F4 Spotlight
        [InlineData(0x74, true)]  // F5 Dictation
        [InlineData(0x75, false)] // F6 (unhandled in user mode -> pass through)
        [InlineData(0x76, true)]  // F7 Prev Track
        [InlineData(0x77, true)]  // F8 Play/Pause
        [InlineData(0x78, true)]  // F9 Next Track
        [InlineData(0x79, true)]  // F10 Mute
        [InlineData(0x7A, true)]  // F11 Volume Down
        [InlineData(0x7B, true)]  // F12 Volume Up
        [InlineData(0x7C, false)] // Above F12
        public void IsUserModeHandledMediaKey_HandlesF3ThroughF5AndF7ThroughF12Only(int vk, bool expected)
        {
            Assert.Equal(expected, BootCampKeyboardDriverBridge.IsUserModeHandledMediaKey(vk));
        }

        [Fact]
        public void EvaluateCoexistencePolicy_HandlesNoneAndMultiKeyboardScenarios()
        {
            const string a1644Path = @"\\?\HID#VID_05AC&PID_0267&MI_01#7&1a2b";
            const string a1843BtPath = @"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&0001004c_PID&026C#8&11";
            const string newerTouchIdPath = @"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&000105ac_PID&029C#8&11";
            const string newerUsbCPath = @"\\?\HID#VID_05AC&PID_0320&MI_01#7&1a2b";
            const string legacyIsoBtPath = @"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&000205ac_PID&0256#8&11";
            const string legacyAnsiBtPath = @"\\?\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&000205ac_PID&0255#8&11";
            const string legacyIsoUsbPath = @"\\?\HID#VID_05AC&PID_0250&MI_00#7&1a2b";
            const string legacyAnsiUsbPath = @"\\?\HID#VID_05AC&PID_024F&MI_00#7&1a2b";

            // 1. No active Boot Camp kernel driver -> user mode governs everything
            BootCampCoexistencePolicy none = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(a1644Path, BootCampDriverStatus.None);
            Assert.False(none.KernelHandlesMediaKeys);
            Assert.False(none.KernelHandlesIsoSwap);

            // 2. KeyMagic2 active
            var km2Active = new BootCampDriverStatus(keyMagic2Active: true, keyMagicActive: false, internalUsbActive: false, osxFnBehavior: true, hidBrightnessSynced: true);

            // 2a. KeyMagic2 covers 0267 & 026C: handles F1/F2/F7-F12 AND ISO swap in kernel
            BootCampCoexistencePolicy p0267 = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(a1644Path, km2Active);
            Assert.True(p0267.KernelHandlesMediaKeys);
            Assert.True(p0267.KernelHandlesIsoSwap);

            BootCampCoexistencePolicy p026C = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(a1843BtPath, km2Active);
            Assert.True(p026C.KernelHandlesMediaKeys);
            Assert.True(p026C.KernelHandlesIsoSwap);

            // 2b. Newer Touch ID (029C) / USB-C (0320) connected alongside KeyMagic2 keeps full user-mode control
            BootCampCoexistencePolicy p029C = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(newerTouchIdPath, km2Active);
            Assert.False(p029C.KernelHandlesMediaKeys);
            Assert.False(p029C.KernelHandlesIsoSwap);

            BootCampCoexistencePolicy p0320 = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(newerUsbCPath, km2Active);
            Assert.False(p0320.KernelHandlesMediaKeys);
            Assert.False(p0320.KernelHandlesIsoSwap);

            // 2c. Empty/null initial path before first RawInput key event
            BootCampCoexistencePolicy pEmpty = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(null, km2Active);
            Assert.True(pEmpty.KernelHandlesMediaKeys);
            Assert.True(pEmpty.KernelHandlesIsoSwap);

            // 3. KeyMagic active -> media keys delegated; ISO swap delegated only on ISO PIDs
            var km1Active = new BootCampDriverStatus(keyMagic2Active: false, keyMagicActive: true, internalUsbActive: false, osxFnBehavior: true, hidBrightnessSynced: true);

            BootCampCoexistencePolicy pLegacyIsoBt = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(legacyIsoBtPath, km1Active);
            Assert.True(pLegacyIsoBt.KernelHandlesMediaKeys);
            Assert.True(pLegacyIsoBt.KernelHandlesIsoSwap);

            BootCampCoexistencePolicy pLegacyIsoUsb = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(legacyIsoUsbPath, km1Active);
            Assert.True(pLegacyIsoUsb.KernelHandlesMediaKeys);
            Assert.True(pLegacyIsoUsb.KernelHandlesIsoSwap);

            BootCampCoexistencePolicy pLegacyAnsiBt = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(legacyAnsiBtPath, km1Active);
            Assert.True(pLegacyAnsiBt.KernelHandlesMediaKeys);
            Assert.False(pLegacyAnsiBt.KernelHandlesIsoSwap);

            BootCampCoexistencePolicy pLegacyAnsiUsb = BootCampKeyboardDriverBridge.EvaluateCoexistencePolicy(legacyAnsiUsbPath, km1Active);
            Assert.True(pLegacyAnsiUsb.KernelHandlesMediaKeys);
            Assert.False(pLegacyAnsiUsb.KernelHandlesIsoSwap);
        }

        [Theory]
        [InlineData(true, Architecture.X64, true)]
        [InlineData(true, Architecture.Arm64, false)]
        [InlineData(false, Architecture.X64, false)]
        [InlineData(false, Architecture.Arm64, false)]
        public void IsBootCampKernelInstallSupported_GatesStrictlyOnWindowsX64(bool isWindows, Architecture arch, bool expected)
        {
            Assert.Equal(expected, BootCampKeyboardDriverBridge.IsBootCampKernelInstallSupported(isWindows, arch));
        }

        [Fact]
        public void ProbeAndSync_SafelyReturnNoneOnNonWindowsWithoutThrowing()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                BootCampDriverStatus probed = BootCampKeyboardDriverBridge.ProbeActiveDrivers();
                Assert.False(probed.IsAnyActive);
                Assert.Equal(BootCampKeyboardDriverKind.None, probed.ActiveDriver);

                BootCampDriverStatus synced = BootCampKeyboardDriverBridge.SyncWithSettings(mediaKeysDefault: true, enableHidBrightness: true);
                Assert.False(synced.IsAnyActive);
                Assert.False(synced.HidBrightnessSynced);
            }
        }

        [Fact]
        public void VerifiedIoctlConstantsAndSymbolicLinksMatchBootCampDrivers()
        {
            Assert.Equal(0xB4032018u, BootCampKeyboardDriverBridge.IoctlGetOsxFnBehavior);
            Assert.Equal(0xB403201Cu, BootCampKeyboardDriverBridge.IoctlSetOsxFnBehavior);
            Assert.Equal(0xB4032048u, BootCampKeyboardDriverBridge.IoctlSetHidBrightness);
            Assert.Equal(@"\\.\AppleKeyMagic2Keyboard", BootCampKeyboardDriverBridge.KeyMagic2DevicePath);
            Assert.Equal(@"\\.\AppleKeyboard", BootCampKeyboardDriverBridge.KeyMagicDevicePath);
            Assert.Equal(@"\\.\AppleKeyboardInternalUSB", BootCampKeyboardDriverBridge.InternalUsbDevicePath);
        }

        [Fact]
        public void L10n_IncludesBootCampFnDriverStringsInAllThreeLanguages()
        {
            try
            {
                foreach (string lang in new[] { "ca", "es", "en" })
                {
                    L10n.OverrideLanguage = lang;
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverTitle));
                    Assert.Contains("KeyMagic2", L10n.ShortcutsFnDriverBadgeActive("KeyMagic2"));
                    Assert.Contains("KeyMagic2", L10n.ShortcutsFnDriverActive("KeyMagic2"));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverBadgeInstalled));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverBadgeUserMode));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverArm64Notice));
                    Assert.Contains("1", L10n.ShortcutsFnDriverSuccess(1));
                    Assert.Contains("1", L10n.ShortcutsFnDriverSuccessReboot(1));
                    Assert.Contains("Brigadier", L10n.ShortcutsFnDriverUserMode);
                    Assert.Contains("Brigadier", L10n.ShortcutsFnDriverNotFound);
                    Assert.False(string.IsNullOrWhiteSpace(L10n.DialogCancel));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.LayoutDriversUninstall));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.LayoutDriversUninstallConfirmTitle));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.LayoutDriversUninstallConfirmBody));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.LayoutDriversUninstalling));
                    Assert.Contains("17", L10n.LayoutDriversUninstallSuccess(17));
                    Assert.Contains("17", L10n.LayoutDriversUninstallSuccessReboot(17));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.LayoutDriversUninstallError));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverUninstall));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverUninstallConfirmTitle));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverUninstallConfirmBody));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverUninstalling));
                    Assert.Contains("2", L10n.ShortcutsFnDriverUninstallSuccess(2));
                    Assert.Contains("2", L10n.ShortcutsFnDriverUninstallSuccessReboot(2));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverUninstallNotFound));
                    Assert.False(string.IsNullOrWhiteSpace(L10n.ShortcutsFnDriverUninstallError));
                }
            }
            finally
            {
                L10n.OverrideLanguage = null;
            }
        }

        [Theory]
        [InlineData("a000040a", "0000040a")]
        [InlineData("A0020409", "00020409")]
        [InlineData("00000409", "00000409")]
        [InlineData("", "00000409")]
        [InlineData(null, "00000409")]
        public void GetStandardFallbackKlid_MapsAppleKlidsToStandardEquivalents(string? preferredKlid, string expectedFallback)
        {
            Assert.Equal(expectedFallback, BootCampKeyboardDriverBridge.GetStandardFallbackKlid(preferredKlid));
        }

        [Fact]
        public void ComputeRemainingPreloadKlids_RemovesAppleEntriesDeduplicatesAndPreservesOrder()
        {
            IReadOnlyList<string> mixed = BootCampKeyboardDriverBridge.ComputeRemainingPreloadKlids(
                new[] { "a000040a", "0000040a", "A0000409", "00020409", "0000040A", "", "  " },
                "a000040a");
            Assert.Equal(new[] { "0000040a", "00020409" }, mixed);

            IReadOnlyList<string> appleOnly = BootCampKeyboardDriverBridge.ComputeRemainingPreloadKlids(
                new[] { "a000040a", "a0000409" },
                "a000040a");
            Assert.Equal(new[] { "0000040a" }, appleOnly);

            IReadOnlyList<string> emptyList = BootCampKeyboardDriverBridge.ComputeRemainingPreloadKlids(null, null);
            Assert.Equal(new[] { "00000409" }, emptyList);
        }

        [Theory]
        [InlineData("keymagic2.inf_amd64_f1b2c3d4e5a67890", true)]
        [InlineData("KeyMagic64.inf_amd64_1234567890abcdef", true)]
        [InlineData("keymagic2.inf", false)]
        [InlineData("applemtp.inf_amd64_1234567890abcdef", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsAppleBootCampKernelDriverStorePackage_MatchesOnlyAppleKeyboardPackages(string? folderName, bool expected)
        {
            Assert.Equal(expected, BootCampKeyboardDriverBridge.IsAppleBootCampKernelDriverStorePackage(folderName));
        }

        [Fact]
        public void IsAppleBootCampKernelInfContent_MatchesOnlyValidAppleKeyMagicInfs()
        {
            const string km2Inf = "[Version]\r\nProvider=\"Apple Inc.\"\r\nCatalogFile.NTamd64=Keymagic2.cat\r\n[Disk]\r\nKeymagic2.sys=1\r\n";
            const string km64Inf = "[Version]\r\nProvider=\"Apple Inc.\"\r\nCatalogFile = Keymagic64.cat ; comment\r\n[Disk]\r\nKeymagic.sys=1\r\n";
            const string nonAppleInf = "[Version]\r\nProvider=\"Other Vendor\"\r\nCatalogFile.NTamd64=Keymagic2.cat\r\nKeymagic2.sys=1\r\n";
            const string unrelatedAppleInf = "[Version]\r\nProvider=\"Apple Inc.\"\r\nCatalogFile.NTamd64=AppleMTP.cat\r\nAppleMTP.sys=1\r\n";

            Assert.True(BootCampKeyboardDriverBridge.IsAppleBootCampKernelInfContent(km2Inf));
            Assert.True(BootCampKeyboardDriverBridge.IsAppleBootCampKernelInfContent(km64Inf));
            Assert.False(BootCampKeyboardDriverBridge.IsAppleBootCampKernelInfContent(nonAppleInf));
            Assert.False(BootCampKeyboardDriverBridge.IsAppleBootCampKernelInfContent(unrelatedAppleInf));
            Assert.False(BootCampKeyboardDriverBridge.IsAppleBootCampKernelInfContent(""));
            Assert.False(BootCampKeyboardDriverBridge.IsAppleBootCampKernelInfContent(null));
        }
    }
}
