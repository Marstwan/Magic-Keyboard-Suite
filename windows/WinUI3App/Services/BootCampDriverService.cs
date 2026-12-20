using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MagicKeyboardSuite.Shared;
using Microsoft.Win32;

namespace MagicKeyboardSuite.WinUI3.Services
{
    public enum BootCampImportStatus
    {
        Success = 0,
        NotFound = 1,
        InvalidSignature = 2,
        InstallFailed = 3
    }

    public sealed record BootCampImportResult(BootCampImportStatus Status, int InstalledCount);

    public enum BootCampKernelInstallStatus
    {
        Success = 0,
        NotFound = 1,
        InvalidSignature = 2,
        UnsupportedArchitecture = 3,
        InstallFailed = 4
    }

    public sealed record BootCampKernelInstallResult(
        BootCampKernelInstallStatus Status,
        int InstalledPackagesCount,
        bool RebootRequired = false);

    public sealed record BootCampKernelDriverSummary(
        bool IsSupportedArchitecture,
        bool IsInstalledInWindows,
        BootCampDriverStatus ActiveStatus);

    public enum BootCampUninstallStatus
    {
        Success = 0,
        NotInstalled = 1,
        Failed = 2
    }

    public sealed record BootCampUninstallResult(
        BootCampUninstallStatus Status,
        int RemovedCount,
        bool RebootRequired = false);

    public sealed class BootCampDriverService
    {
        private const long MaxArchiveEntryBytes = 512L * 1024L * 1024L;
        private const long MaxKernelPackageEntryBytes = 16L * 1024L * 1024L;
        private const int ElevatedLayoutInstallTimeoutMs = 5 * 60 * 1000;
        private const int ElevatedKernelInstallTimeoutMs = 10 * 60 * 1000;
        private const int MaxEmbeddedCabBytes = 256 * 1024 * 1024;
        private const long MaxLayoutDllBytes = 16L * 1024L * 1024L;
        private const long MinLayoutDllBytes = 2048L;
        private const long MinKernelInfBytes = 64L;
        private const long MaxKernelInfBytes = 1024L * 1024L;
        private const long MinKernelCatalogBytes = 512L;
        private const long MaxKernelCatalogBytes = 2L * 1024L * 1024L;
        private const long MinKernelSysBytes = 4096L;
        private const long MaxKernelSysBytes = 8L * 1024L * 1024L;

        private sealed record KernelDriverPackageSpec(
            string PackageKey,
            string InfName,
            string CatName,
            string SysName);

        private sealed record StagedKernelFile(
            string FileName,
            string StagedPath,
            string ExpectedSha256);

        private sealed record VerifiedKernelPackage(
            KernelDriverPackageSpec Spec,
            string InfFileName,
            string CatFileName,
            IReadOnlyList<StagedKernelFile> Files);

        private static readonly KernelDriverPackageSpec[] KernelDriverPackages =
        {
            new KernelDriverPackageSpec("AppleKeyboardMagic2", "Keymagic2.inf", "Keymagic2.cat", "Keymagic2.sys"),
            new KernelDriverPackageSpec("AppleKeyboard", "Keymagic64.inf", "Keymagic64.cat", "Keymagic.sys")
        };

        private static readonly HashSet<string> KnownKernelPackageDllNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "BelgiumA.dll", "BritishA.dll", "CanadaA.dll", "ChinaSA.dll", "ChinaTA.dll",
            "CzechA.dll", "DanishA.dll", "DutchA.dll", "FinnishA.dll", "FrenchA.dll",
            "GermanA.dll", "HungaryA.dll", "IntlEngA.dll", "ItalianA.dll", "NorwayA.dll",
            "PolishA.dll", "PortuguA.dll", "RussianA.dll", "SpanishA.dll", "SwedishA.dll",
            "SwissA.dll", "TurkeyA.dll", "TurkeyQA.dll", "USA.dll"
        };

        private static readonly HashSet<string> KnownDllNames = new(
            AppleLayoutDefinition.All.Select(d => d.DllName),
            StringComparer.OrdinalIgnoreCase);

        private static readonly Guid WinTrustActionGenericVerifyV2 = new("{00AAC56B-CD44-11d0-8CC2-00C04FC295EE}");

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WINTRUST_FILE_INFO
        {
            public uint cbStruct;
            public IntPtr pcwszFilePath;
            public IntPtr hFile;
            public IntPtr pgKnownSubject;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WINTRUST_DATA
        {
            public uint cbStruct;
            public IntPtr pPolicyCallbackData;
            public IntPtr pSIPClientData;
            public uint dwUIChoice;
            public uint fdwRevocationChecks;
            public uint dwUnionChoice;
            public IntPtr pFile;
            public uint dwStateAction;
            public IntPtr hWVTStateData;
            public IntPtr pwszURLReference;
            public uint dwProvFlags;
            public uint dwUIContext;
            public IntPtr pSignatureSettings;
        }

        [DllImport("wintrust.dll", ExactSpelling = true, PreserveSig = true, CharSet = CharSet.Unicode)]
        private static extern int WinVerifyTrust(IntPtr hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid pgActionID, ref WINTRUST_DATA pWVTData);

        public bool AreDriversInstalled()
        {
            try
            {
                string sys32 = Environment.GetFolderPath(Environment.SpecialFolder.System);
                foreach (AppleLayoutDefinition drv in AppleLayoutDefinition.All)
                {
                    if (!File.Exists(Path.Combine(sys32, drv.DllName)))
                    {
                        continue;
                    }
                    using RegistryKey? key = Registry.LocalMachine.OpenSubKey(
                        @"SYSTEM\CurrentControlSet\Control\Keyboard Layouts\" + drv.Klid,
                        writable: false);
                    if (key != null)
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }

            return false;
        }

        public bool HasAnyLayoutDriversInstalled()
        {
            try
            {
                foreach (AppleLayoutDefinition drv in AppleLayoutDefinition.All)
                {
                    using RegistryKey? key = Registry.LocalMachine.OpenSubKey(
                        @"SYSTEM\CurrentControlSet\Control\Keyboard Layouts\" + drv.Klid,
                        writable: false);
                    if (key != null)
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }

            return false;
        }

        public BootCampKernelDriverSummary GetKernelDriverStatus()
        {
            bool supported = BootCampKeyboardDriverBridge.IsBootCampKernelInstallSupportedOnCurrentOs();
            BootCampDriverStatus active = BootCampKeyboardDriverBridge.ProbeActiveDrivers();
            bool installed = active.IsAnyActive || AreKernelDriverServicesRegistered();
            return new BootCampKernelDriverSummary(supported, installed, active);
        }

        private static bool IsServiceKeyPresentAndActive(string serviceName)
        {
            using RegistryKey? key = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Services\" + serviceName,
                writable: false);
            if (key == null)
            {
                return false;
            }

            object? deleteFlag = key.GetValue("DeleteFlag");
            if (deleteFlag != null)
            {
                try
                {
                    if (Convert.ToInt32(deleteFlag, System.Globalization.CultureInfo.InvariantCulture) != 0)
                    {
                        return false;
                    }
                }
                catch
                {
                }
            }

            return true;
        }

        private static bool AreKernelDriverServicesRegistered()
        {
            try
            {
                if (IsServiceKeyPresentAndActive("KeyMagic2") || IsServiceKeyPresentAndActive("KeyMagic"))
                {
                    return true;
                }
            }
            catch
            {
            }

            try
            {
                string fileRepo = Path.Combine(Environment.SystemDirectory, "DriverStore", "FileRepository");
                if (Directory.Exists(fileRepo) &&
                    Directory.EnumerateDirectories(fileRepo)
                        .Any(d => BootCampKeyboardDriverBridge.IsAppleBootCampKernelDriverStorePackage(Path.GetFileName(d))))
                {
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }

        public Task<BootCampImportResult> ImportFromFolderAsync(string rootFolder)
        {
            return Task.Run(() =>
            {
                string runId = Guid.NewGuid().ToString("N");
                string tempDir = Path.Combine(Path.GetTempPath(), "MKS_BootCamp_" + runId);
                Directory.CreateDirectory(tempDir);
                try
                {
                    var foundDlls = SearchAndExtractDriversFromDirectory(rootFolder, tempDir, out bool anyRejectedArch);
                    if (foundDlls.Count == 0)
                    {
                        return new BootCampImportResult(
                            anyRejectedArch ? BootCampImportStatus.InvalidSignature : BootCampImportStatus.NotFound,
                            0);
                    }
                    return InstallDriversElevated(foundDlls, tempDir);
                }
                finally
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            });
        }

        public Task<BootCampImportResult> ImportFromMsiFileAsync(string msiFilePath)
        {
            return Task.Run(() =>
            {
                string runId = Guid.NewGuid().ToString("N");
                string tempDir = Path.Combine(Path.GetTempPath(), "MKS_BootCamp_" + runId);
                string cabOutDir = Path.Combine(tempDir, "msi_extracted");
                Directory.CreateDirectory(cabOutDir);
                try
                {
                    if (!File.Exists(msiFilePath))
                    {
                        return new BootCampImportResult(BootCampImportStatus.NotFound, 0);
                    }

                    ExtractEmbeddedCabFromMsiStreaming(msiFilePath, cabOutDir);

                    var foundDlls = SearchAndExtractDriversFromDirectory(cabOutDir, tempDir, out bool anyRejectedArch);
                    if (foundDlls.Count == 0)
                    {
                        return new BootCampImportResult(
                            anyRejectedArch ? BootCampImportStatus.InvalidSignature : BootCampImportStatus.NotFound,
                            0);
                    }
                    return InstallDriversElevated(foundDlls, tempDir);
                }
                finally
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            });
        }

        public Task<BootCampImportResult> ImportFromZipAsync(string zipFilePath)
        {
            return Task.Run(() =>
            {
                string runId = Guid.NewGuid().ToString("N");
                string tempDir = Path.Combine(Path.GetTempPath(), "MKS_BootCamp_" + runId);
                string zipExtractDir = Path.Combine(tempDir, "from_zip");
                Directory.CreateDirectory(zipExtractDir);
                try
                {
                    using (var archive = ZipFile.OpenRead(zipFilePath))
                    {
                        var entriesByFolder = new Dictionary<string, List<ZipArchiveEntry>>(StringComparer.OrdinalIgnoreCase);
                        foreach (var entry in archive.Entries)
                        {
                            if (string.IsNullOrEmpty(entry.Name)) continue;
                            if (entry.Length <= 0 || entry.Length > MaxArchiveEntryBytes) continue;

                            string safeFileName = Path.GetFileName(entry.Name);
                            if (!KnownDllNames.Contains(safeFileName) &&
                                !string.Equals(safeFileName, "BootCamp.msi", StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            string normalizedFullName = entry.FullName.Replace('\\', '/');
                            int lastSlash = normalizedFullName.LastIndexOf('/');
                            string folderKey = lastSlash >= 0 ? normalizedFullName.Substring(0, lastSlash) : "";
                            if (!entriesByFolder.TryGetValue(folderKey, out var list))
                            {
                                list = new List<ZipArchiveEntry>();
                                entriesByFolder[folderKey] = list;
                            }
                            list.Add(entry);
                        }

                        var orderedFolders = entriesByFolder
                            .OrderByDescending(kv => LooksLikeX64Folder(kv.Key))
                            .ToList();

                        for (int folderIndex = 0; folderIndex < orderedFolders.Count; folderIndex++)
                        {
                            var kv = orderedFolders[folderIndex];
                            string archBucket = LooksLikeX64Folder(kv.Key) ? "x64" : "pkg";
                            string bucketDir = Path.Combine(
                                zipExtractDir,
                                archBucket,
                                folderIndex.ToString(System.Globalization.CultureInfo.InvariantCulture));
                            Directory.CreateDirectory(bucketDir);
                            string fullBucketDir = Path.GetFullPath(bucketDir) + Path.DirectorySeparatorChar;

                            foreach (var entry in kv.Value)
                            {
                                string safeFileName = Path.GetFileName(entry.Name);
                                string destPath = Path.GetFullPath(Path.Combine(bucketDir, safeFileName));
                                if (!destPath.StartsWith(fullBucketDir, StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }
                                entry.ExtractToFile(destPath, overwrite: true);
                            }
                        }
                    }

                    var foundDlls = SearchAndExtractDriversFromDirectory(zipExtractDir, tempDir, out bool anyRejectedArch);
                    if (foundDlls.Count == 0)
                    {
                        return new BootCampImportResult(
                            anyRejectedArch ? BootCampImportStatus.InvalidSignature : BootCampImportStatus.NotFound,
                            0);
                    }
                    return InstallDriversElevated(foundDlls, tempDir);
                }
                finally
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            });
        }

        private static void SelectBestX64Dlls(
            IEnumerable<string> files,
            Dictionary<string, string> foundDlls,
            ref bool anyRejectedArch,
            List<string>? msiPaths)
        {
            var candidatesByName = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                if (KnownDllNames.Contains(name))
                {
                    if (!foundDlls.ContainsKey(name))
                    {
                        if (!candidatesByName.TryGetValue(name, out var list))
                        {
                            list = new List<string>();
                            candidatesByName[name] = list;
                        }
                        list.Add(file);
                    }
                }
                else if (msiPaths != null && string.Equals(name, "BootCamp.msi", StringComparison.OrdinalIgnoreCase))
                {
                    msiPaths.Add(file);
                }
            }

            foreach (var kv in candidatesByName)
            {
                var ordered = kv.Value
                    .OrderByDescending(p => LooksLikeX64Folder(Path.GetDirectoryName(p) ?? ""))
                    .ToList();

                bool selected = false;
                foreach (string candidate in ordered)
                {
                    if (BootCampArtifactHelper.IsX64PeFile(candidate, MinLayoutDllBytes, MaxLayoutDllBytes))
                    {
                        foundDlls[kv.Key] = candidate;
                        selected = true;
                        break;
                    }
                }

                if (!selected)
                {
                    anyRejectedArch = true;
                }
            }
        }

        private Dictionary<string, string> SearchAndExtractDriversFromDirectory(string searchRoot, string tempDir, out bool anyRejectedArch)
        {
            anyRejectedArch = false;
            var foundDlls = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var msiPaths = new List<string>();

            SelectBestX64Dlls(EnumerateFilesSafe(searchRoot), foundDlls, ref anyRejectedArch, msiPaths);

            if (foundDlls.Count < AppleLayoutDefinition.All.Count && msiPaths.Count > 0)
            {
                var orderedMsis = msiPaths
                    .Where(File.Exists)
                    .OrderByDescending(p => LooksLikeX64Folder(Path.GetDirectoryName(p) ?? ""))
                    .ToList();

                string cabOutDir = Path.Combine(tempDir, "cab_extracted");
                Directory.CreateDirectory(cabOutDir);

                for (int i = 0; i < orderedMsis.Count && foundDlls.Count < AppleLayoutDefinition.All.Count; i++)
                {
                    string msiOutDir = Path.Combine(cabOutDir, i.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    ExtractEmbeddedCabFromMsiStreaming(orderedMsis[i], msiOutDir);
                    SelectBestX64Dlls(EnumerateFilesSafe(msiOutDir), foundDlls, ref anyRejectedArch, msiPaths: null);
                }
            }

            return foundDlls;
        }

        /// <summary>
        /// Extrae todos los gabinetes MSCF incrustados en BootCamp.msi (soportando streams OLE2/CFBF fragmentados)
        /// y descomprime las librerías *A.dll con expand.exe.
        /// </summary>
        private static void ExtractEmbeddedCabFromMsiStreaming(string msiPath, string outputDir)
        {
            try
            {
                List<string> cabPaths = BootCampArtifactHelper.ExtractEmbeddedCabsFromMsi(msiPath, outputDir, MaxEmbeddedCabBytes);
                if (cabPaths.Count == 0) return;

                string expandExe = Path.Combine(Environment.SystemDirectory, "expand.exe");
                if (!File.Exists(expandExe)) return;

                for (int i = 0; i < cabPaths.Count; i++)
                {
                    string cabPath = cabPaths[i];
                    string cabSubDir = Path.Combine(outputDir, $"cab_{i}");
                    Directory.CreateDirectory(cabSubDir);
                    var psi = new ProcessStartInfo
                    {
                        FileName = expandExe,
                        Arguments = $"\"{cabPath}\" -F:*A.dll \"{cabSubDir}\"",
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    using var proc = Process.Start(psi);
                    if (proc != null && !proc.WaitForExit(60000))
                    {
                        try { proc.Kill(); } catch { }
                    }
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Verifica que el archivo sea un PE x64 firmado válidamente con Authenticode por Apple Inc. o Microsoft Corporation.
        /// </summary>
        private static bool VerifyTrustedLayoutDll(string filePath, out string sha256Hex)
        {
            sha256Hex = "";
            try
            {
                if (!BootCampArtifactHelper.IsX64PeFile(filePath, MinLayoutDllBytes, MaxLayoutDllBytes))
                {
                    return false;
                }

                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using var sha = SHA256.Create();
                    sha256Hex = Convert.ToHexString(sha.ComputeHash(fs));
                }

                if (!VerifyWinTrustSignature(filePath))
                {
                    return false;
                }

                using X509Certificate rawCert = X509Certificate.CreateFromSignedFile(filePath);
                using var cert2 = new X509Certificate2(rawCert);
                string subject = cert2.Subject ?? "";
                bool trustedVendor =
                    subject.IndexOf("Apple Inc.", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    subject.IndexOf("Microsoft Corporation", StringComparison.OrdinalIgnoreCase) >= 0;

                return trustedVendor;
            }
            catch
            {
                return false;
            }
        }

        private static bool VerifyWinTrustSignature(string filePath)
        {
            IntPtr pathPtr = Marshal.StringToCoTaskMemUni(filePath);
            IntPtr fileInfoPtr = IntPtr.Zero;
            try
            {
                var fileInfo = new WINTRUST_FILE_INFO
                {
                    cbStruct = (uint)Marshal.SizeOf<WINTRUST_FILE_INFO>(),
                    pcwszFilePath = pathPtr,
                    hFile = IntPtr.Zero,
                    pgKnownSubject = IntPtr.Zero
                };

                fileInfoPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf<WINTRUST_FILE_INFO>());
                Marshal.StructureToPtr(fileInfo, fileInfoPtr, false);

                var data = new WINTRUST_DATA
                {
                    cbStruct = (uint)Marshal.SizeOf<WINTRUST_DATA>(),
                    dwUIChoice = 2,          // WTD_UI_NONE
                    fdwRevocationChecks = 0, // WTD_REVOKE_NONE (funciona sin conexión a Internet)
                    dwUnionChoice = 1,       // WTD_CHOICE_FILE
                    pFile = fileInfoPtr,
                    dwStateAction = 0,       // WTD_STATEACTION_IGNORE
                    dwProvFlags = 0x00000010 // WTD_CACHE_ONLY_URL_RETRIEVAL
                };

                Guid action = WinTrustActionGenericVerifyV2;
                int hr = WinVerifyTrust(IntPtr.Zero, action, ref data);
                return hr == 0;
            }
            finally
            {
                if (fileInfoPtr != IntPtr.Zero) Marshal.FreeCoTaskMem(fileInfoPtr);
                if (pathPtr != IntPtr.Zero) Marshal.FreeCoTaskMem(pathPtr);
            }
        }

        private static BootCampImportResult InstallDriversElevated(Dictionary<string, string> dllFiles, string tempDir)
        {
            string stageDir = Path.Combine(tempDir, "stage_dlls");
            Directory.CreateDirectory(stageDir);

            var verifiedDrivers = new List<(AppleLayoutDefinition Driver, string StagedPath, string ExpectedSha256)>();
            foreach (var drv in AppleLayoutDefinition.All)
            {
                if (dllFiles.TryGetValue(drv.DllName, out string? srcPath) && File.Exists(srcPath))
                {
                    string stagedPath = Path.Combine(stageDir, drv.DllName);
                    File.Copy(srcPath, stagedPath, overwrite: true);

                    if (!VerifyTrustedLayoutDll(stagedPath, out string sha256))
                    {
                        return new BootCampImportResult(BootCampImportStatus.InvalidSignature, 0);
                    }
                    verifiedDrivers.Add((drv, stagedPath, sha256));
                }
            }

            if (verifiedDrivers.Count == 0)
            {
                return new BootCampImportResult(BootCampImportStatus.NotFound, 0);
            }

            // El script elevado copia primero las DLL a %SystemRoot%\Temp (protegido contra procesos no elevados),
            // vuelve a verificar tanto el SHA-256 exacto como la firma Authenticode antes de instalarlas en System32,
            // eliminando cualquier ventana de carrera TOCTOU en %TEMP% mientras el aviso UAC está en pantalla.
            var sb = new StringBuilder();
            sb.AppendLine("param([Parameter(Mandatory = $true)][string]$SecureRoot)");
            sb.AppendLine("$ErrorActionPreference = 'Stop'");
            sb.AppendLine("$sys32 = Join-Path $env:SystemRoot 'System32'");
            sb.AppendLine("$secDir = Join-Path $SecureRoot 'stage'");
            sb.AppendLine("New-Item -ItemType Directory -Path $secDir -Force | Out-Null");
            sb.AppendLine("try {");

            foreach (var (drv, stagedPath, expectedSha256) in verifiedDrivers)
            {
                string srcEsc = stagedPath.Replace("'", "''");
                string textEsc = drv.Name.Replace("'", "''");
                sb.AppendLine($"    $secDll = Join-Path $secDir '{drv.DllName}'");
                sb.AppendLine($"    Copy-Item -LiteralPath '{srcEsc}' -Destination $secDll -Force");
                sb.AppendLine($"    if ((Get-FileHash -LiteralPath $secDll -Algorithm SHA256).Hash -ne '{expectedSha256}') {{ throw 'Hash mismatch for {drv.DllName}' }}");
                sb.AppendLine("    $sig = Get-AuthenticodeSignature -LiteralPath $secDll");
                sb.AppendLine("    if ($sig.Status -ne 'Valid') { throw 'Invalid Authenticode signature' }");
                sb.AppendLine($"    $dstDll = Join-Path $sys32 '{drv.DllName}'");
                sb.AppendLine("    $needCopy = $true");
                sb.AppendLine("    if (Test-Path -LiteralPath $dstDll) {");
                sb.AppendLine("        try {");
                sb.AppendLine($"            if ((Get-FileHash -LiteralPath $dstDll -Algorithm SHA256).Hash -eq '{expectedSha256}') {{ $needCopy = $false }}");
                sb.AppendLine("        } catch { }");
                sb.AppendLine("    }");
                sb.AppendLine("    if ($needCopy) { Copy-Item -LiteralPath $secDll -Destination $dstDll -Force }");
                sb.AppendLine($"    $regPath = 'HKLM:\\SYSTEM\\CurrentControlSet\\Control\\Keyboard Layouts\\{drv.Klid}'");
                sb.AppendLine("    if (-not (Test-Path $regPath)) { New-Item -Path $regPath -Force | Out-Null }");
                sb.AppendLine($"    Set-ItemProperty -Path $regPath -Name 'Layout Text' -Value '{textEsc}' -Type String");
                sb.AppendLine($"    Set-ItemProperty -Path $regPath -Name 'Layout File' -Value '{drv.DllName}' -Type String");
                sb.AppendLine($"    Set-ItemProperty -Path $regPath -Name 'Layout Id' -Value '{drv.LayoutId}' -Type String");
                sb.AppendLine($"    Set-ItemProperty -Path $regPath -Name 'Layout Component ID' -Value '{drv.ComponentId}' -Type String");
            }

            sb.AppendLine("} finally {");
            sb.AppendLine("    Remove-Item -LiteralPath $secDir -Recurse -Force -ErrorAction SilentlyContinue");
            sb.AppendLine("}");
            sb.AppendLine("exit 0");

            string scriptPath = Path.Combine(tempDir, "install_bootcamp_layouts.ps1");
            byte[] scriptBytes = EncodePowerShellScript(sb.ToString());
            File.WriteAllBytes(scriptPath, scriptBytes);
            string expectedScriptHash = Convert.ToHexString(SHA256.HashData(scriptBytes));

            int? exitCode = RunElevatedScript(scriptPath, expectedScriptHash, ElevatedLayoutInstallTimeoutMs);
            if (exitCode == 0)
            {
                return new BootCampImportResult(BootCampImportStatus.Success, verifiedDrivers.Count);
            }
            return new BootCampImportResult(BootCampImportStatus.InstallFailed, 0);
        }

        /// <summary>
        /// Codifica un script .ps1 como UTF-8 con BOM. Windows PowerShell 5.1 interpreta los .ps1 sin BOM
        /// con la página de códigos ANSI del sistema, lo que corrompe rutas de %TEMP% con caracteres no ASCII
        /// (p. ej. «C:\Users\Núria») y textos como «Español / Català (Apple)» escritos en el registro.
        /// El hash SHA-256 esperado debe calcularse sobre estos mismos bytes (BOM incluido).
        /// </summary>
        private static byte[] EncodePowerShellScript(string script)
        {
            var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            byte[] preamble = encoding.GetPreamble();
            byte[] body = encoding.GetBytes(script);
            byte[] result = new byte[preamble.Length + body.Length];
            Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
            Buffer.BlockCopy(body, 0, result, preamble.Length, body.Length);
            return result;
        }

        /// <summary>
        /// Construye el arranque elevado. El directorio seguro se crea DENTRO del proceso elevado con un nombre
        /// aleatorio que no se conoce durante el aviso UAC y con una DACL protegida (solo SYSTEM y Administradores),
        /// de modo que un proceso no elevado no puede crear de antemano ni modificar el script o los paquetes
        /// entre la verificación del hash y su ejecución (C:\Windows\Temp permite crear archivos a usuarios estándar).
        /// </summary>
        private static string BuildSecureElevatedBootstrap(string scriptPath, string expectedScriptHash)
        {
            string escapedScriptPath = scriptPath.Replace("'", "''");
            return
                "$ErrorActionPreference='Stop';" +
                "$mksRoot=Join-Path $env:SystemRoot ('Temp\\MKS_'+[guid]::NewGuid().ToString('N'));" +
                "if(Test-Path -LiteralPath $mksRoot){exit 4};" +
                "$mksAcl=New-Object System.Security.AccessControl.DirectorySecurity;" +
                "$mksAcl.SetSecurityDescriptorSddlForm('D:P(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)');" +
                "[void][System.IO.Directory]::CreateDirectory($mksRoot,$mksAcl);" +
                "try{" +
                "$secPs1=Join-Path $mksRoot 'install.ps1';" +
                $"Copy-Item -LiteralPath '{escapedScriptPath}' -Destination $secPs1;" +
                $"if((Get-FileHash -LiteralPath $secPs1 -Algorithm SHA256).Hash -ne '{expectedScriptHash}'){{exit 3}};" +
                "& $secPs1 -SecureRoot $mksRoot;" +
                "exit $LASTEXITCODE" +
                "}finally{Remove-Item -LiteralPath $mksRoot -Recurse -Force -ErrorAction SilentlyContinue}";
        }

        /// <summary>
        /// Lanza el script verificado con elevación UAC. Devuelve el código de salida, o null si el usuario
        /// cancela el aviso UAC, el proceso no arranca o se supera el tiempo de espera (sin leer ExitCode,
        /// que lanzaría InvalidOperationException si el proceso sigue vivo).
        /// </summary>
        private static int? RunElevatedScript(string scriptPath, string expectedScriptHash, int timeoutMs)
        {
            string bootstrapCmd = BuildSecureElevatedBootstrap(scriptPath, expectedScriptHash);
            string encodedBootstrap = Convert.ToBase64String(Encoding.Unicode.GetBytes(bootstrapCmd));

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -EncodedCommand {encodedBootstrap}",
                Verb = "runas",
                UseShellExecute = true
            };

            try
            {
                using var proc = Process.Start(psi);
                if (proc == null) return null;
                if (!proc.WaitForExit(timeoutMs)) return null;
                return proc.ExitCode;
            }
            catch
            {
                // Win32Exception 1223 = el usuario canceló el aviso UAC.
                return null;
            }
        }

        public Task<BootCampKernelInstallResult> ImportKernelDriversFromFolderAsync(string rootFolder)
        {
            return Task.Run(() =>
            {
                if (!BootCampKeyboardDriverBridge.IsBootCampKernelInstallSupportedOnCurrentOs())
                {
                    return new BootCampKernelInstallResult(BootCampKernelInstallStatus.UnsupportedArchitecture, 0);
                }

                string runId = Guid.NewGuid().ToString("N");
                string tempDir = Path.Combine(Path.GetTempPath(), "MKS_BootCamp_KDrv_" + runId);
                Directory.CreateDirectory(tempDir);
                try
                {
                    return StageVerifyAndInstallKernelDrivers(rootFolder, tempDir);
                }
                finally
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            });
        }

        public Task<BootCampKernelInstallResult> ImportKernelDriversFromZipAsync(string zipFilePath)
        {
            return Task.Run(() =>
            {
                if (!BootCampKeyboardDriverBridge.IsBootCampKernelInstallSupportedOnCurrentOs())
                {
                    return new BootCampKernelInstallResult(BootCampKernelInstallStatus.UnsupportedArchitecture, 0);
                }

                string runId = Guid.NewGuid().ToString("N");
                string tempDir = Path.Combine(Path.GetTempPath(), "MKS_BootCamp_KDrv_" + runId);
                string zipExtractDir = Path.Combine(tempDir, "from_zip");
                Directory.CreateDirectory(zipExtractDir);
                try
                {
                    try
                    {
                        using var archive = ZipFile.OpenRead(zipFilePath);
                        var entriesByFolder = new Dictionary<string, Dictionary<string, ZipArchiveEntry>>(StringComparer.OrdinalIgnoreCase);
                        foreach (var entry in archive.Entries)
                        {
                            if (string.IsNullOrEmpty(entry.Name)) continue;
                            if (entry.Length <= 0 || entry.Length > MaxArchiveEntryBytes) continue;

                            string normalizedFullName = entry.FullName.Replace('\\', '/');
                            int lastSlash = normalizedFullName.LastIndexOf('/');
                            string folderKey = lastSlash >= 0 ? normalizedFullName.Substring(0, lastSlash) : "";
                            string fileName = Path.GetFileName(entry.Name);

                            if (!entriesByFolder.TryGetValue(folderKey, out var folderEntries))
                            {
                                folderEntries = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
                                entriesByFolder[folderKey] = folderEntries;
                            }
                            if (!folderEntries.ContainsKey(fileName))
                            {
                                folderEntries[fileName] = entry;
                            }
                        }

                        foreach (KernelDriverPackageSpec spec in KernelDriverPackages)
                        {
                            // Una misma .zip puede contener el paquete en carpetas x86 y x64 con nombres idénticos
                            // (p. ej. Keymagic2.*): se extraen todos los candidatos (x64 primero) y la verificación
                            // posterior se queda con el primero que sea realmente x64 y esté firmado.
                            var candidateFolders = entriesByFolder
                                .Where(kv =>
                                    kv.Value.ContainsKey(spec.InfName) &&
                                    kv.Value.ContainsKey(spec.CatName) &&
                                    kv.Value.ContainsKey(spec.SysName))
                                .OrderByDescending(kv => LooksLikeX64Folder(kv.Key))
                                .Select(kv => kv.Value)
                                .ToList();

                            for (int candidateIndex = 0; candidateIndex < candidateFolders.Count; candidateIndex++)
                            {
                            Dictionary<string, ZipArchiveEntry> matchingFolder = candidateFolders[candidateIndex];
                            string pkgDir = Path.Combine(zipExtractDir, spec.PackageKey, candidateIndex.ToString(System.Globalization.CultureInfo.InvariantCulture));
                            Directory.CreateDirectory(pkgDir);
                            string fullPkgDir = Path.GetFullPath(pkgDir) + Path.DirectorySeparatorChar;

                            foreach (var kv in matchingFolder)
                            {
                                if (kv.Value.Length > MaxKernelPackageEntryBytes) continue;

                                string safeName = Path.GetFileName(kv.Key);
                                bool isCore =
                                    string.Equals(safeName, spec.InfName, StringComparison.OrdinalIgnoreCase) ||
                                    string.Equals(safeName, spec.CatName, StringComparison.OrdinalIgnoreCase) ||
                                    string.Equals(safeName, spec.SysName, StringComparison.OrdinalIgnoreCase);
                                if (!isCore && !KnownKernelPackageDllNames.Contains(safeName))
                                {
                                    continue;
                                }

                                string destPath = Path.GetFullPath(Path.Combine(pkgDir, safeName));
                                if (!destPath.StartsWith(fullPkgDir, StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }
                                kv.Value.ExtractToFile(destPath, overwrite: true);
                            }
                            }
                        }
                    }
                    catch
                    {
                        return new BootCampKernelInstallResult(BootCampKernelInstallStatus.NotFound, 0);
                    }

                    return StageVerifyAndInstallKernelDrivers(zipExtractDir, tempDir);
                }
                finally
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            });
        }

        private static BootCampKernelInstallResult StageVerifyAndInstallKernelDrivers(string searchRoot, string tempDir)
        {
            var filesByDir = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            foreach (string file in EnumerateFilesSafe(searchRoot))
            {
                string? dir = Path.GetDirectoryName(file);
                if (string.IsNullOrEmpty(dir)) continue;

                if (!filesByDir.TryGetValue(dir, out var dirMap))
                {
                    dirMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    filesByDir[dir] = dirMap;
                }
                string name = Path.GetFileName(file);
                if (!dirMap.ContainsKey(name))
                {
                    dirMap[name] = file;
                }
            }

            string stageRoot = Path.Combine(tempDir, "stage_kdrv");
            Directory.CreateDirectory(stageRoot);

            var verifiedPackages = new List<VerifiedKernelPackage>();
            bool anyCandidateRejected = false;
            foreach (KernelDriverPackageSpec spec in KernelDriverPackages)
            {
                var candidates = filesByDir
                    .Where(kv =>
                        kv.Value.ContainsKey(spec.InfName) &&
                        kv.Value.ContainsKey(spec.CatName) &&
                        kv.Value.ContainsKey(spec.SysName))
                    .OrderByDescending(kv => LooksLikeX64Folder(kv.Key))
                    .Select(kv => kv.Value)
                    .ToList();

                for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)
                {
                    string pkgStageDir = Path.Combine(stageRoot, spec.PackageKey, candidateIndex.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    VerifiedKernelPackage? verified = TryStageKernelPackage(spec, candidates[candidateIndex], pkgStageDir);
                    if (verified != null)
                    {
                        verifiedPackages.Add(verified);
                        break;
                    }
                    anyCandidateRejected = true;
                }
            }

            if (verifiedPackages.Count == 0)
            {
                return new BootCampKernelInstallResult(
                    anyCandidateRejected ? BootCampKernelInstallStatus.InvalidSignature : BootCampKernelInstallStatus.NotFound,
                    0);
            }

            return InstallKernelDriversElevated(verifiedPackages, tempDir);
        }

        /// <summary>
        /// Copia y verifica un paquete candidato (INF esperado, catálogo WHQL/Apple, .sys x64 y DLL de disposición
        /// firmadas). Devuelve null si cualquier comprobación falla o si hay un error de E/S, para que se pruebe
        /// el siguiente candidato en lugar de abortar toda la instalación.
        /// </summary>
        private static VerifiedKernelPackage? TryStageKernelPackage(
            KernelDriverPackageSpec spec,
            Dictionary<string, string> matchingDir,
            string pkgStageDir)
        {
            try
            {
                Directory.CreateDirectory(pkgStageDir);

                string stagedInf = Path.Combine(pkgStageDir, spec.InfName);
                string stagedCat = Path.Combine(pkgStageDir, spec.CatName);
                string stagedSys = Path.Combine(pkgStageDir, spec.SysName);

                File.Copy(matchingDir[spec.InfName], stagedInf, overwrite: true);
                File.Copy(matchingDir[spec.CatName], stagedCat, overwrite: true);
                File.Copy(matchingDir[spec.SysName], stagedSys, overwrite: true);

                if (!VerifyExpectedInf(stagedInf, spec.CatName, spec.SysName) ||
                    !VerifyTrustedWhqlCatalog(stagedCat) ||
                    !VerifyX64PeBinary(stagedSys))
                {
                    return null;
                }

                var stagedFiles = new List<StagedKernelFile>
                {
                    new StagedKernelFile(spec.InfName, stagedInf, ComputeSha256Hex(stagedInf)),
                    new StagedKernelFile(spec.CatName, stagedCat, ComputeSha256Hex(stagedCat)),
                    new StagedKernelFile(spec.SysName, stagedSys, ComputeSha256Hex(stagedSys))
                };

                foreach (string dllName in KnownKernelPackageDllNames)
                {
                    if (matchingDir.TryGetValue(dllName, out string? srcDll) && File.Exists(srcDll))
                    {
                        string stagedDll = Path.Combine(pkgStageDir, dllName);
                        File.Copy(srcDll, stagedDll, overwrite: true);
                        if (!VerifyTrustedLayoutDll(stagedDll, out string dllSha256))
                        {
                            return null;
                        }
                        stagedFiles.Add(new StagedKernelFile(dllName, stagedDll, dllSha256));
                    }
                }

                return new VerifiedKernelPackage(spec, spec.InfName, spec.CatName, stagedFiles);
            }
            catch
            {
                return null;
            }
        }

        private static bool LooksLikeX64Folder(string folderPath)
        {
            return Regex.IsMatch(folderPath ?? "", @"(^|[\\/_\-\s])(x64|amd64|win64|64)([\\/_\-\s]|$)", RegexOptions.IgnoreCase);
        }

        private static bool VerifyExpectedInf(string infPath, string expectedCatName, string expectedSysName)
        {
            try
            {
                var info = new FileInfo(infPath);
                if (!info.Exists || info.Length < MinKernelInfBytes || info.Length > MaxKernelInfBytes)
                {
                    return false;
                }

                byte[] bytes = File.ReadAllBytes(infPath);
                string infText;
                if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                {
                    infText = Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
                }
                else if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                {
                    infText = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                }
                else
                {
                    int sampleLen = Math.Min(bytes.Length, 200);
                    int oddPairs = 0;
                    int nulAtOdd = 0;
                    for (int i = 1; i < sampleLen; i += 2)
                    {
                        oddPairs++;
                        if (bytes[i] == 0) nulAtOdd++;
                    }
                    infText = (oddPairs > 4 && nulAtOdd * 4 >= oddPairs)
                        ? Encoding.Unicode.GetString(bytes)
                        : Encoding.UTF8.GetString(bytes);
                }

                bool hasCatalog = Regex.IsMatch(
                    infText,
                    $@"^\s*CatalogFile(?:\.NTamd64)?\s*=\s*{Regex.Escape(expectedCatName)}\s*(?:;[^\r\n]*)?\r?$",
                    RegexOptions.IgnoreCase | RegexOptions.Multiline);
                bool hasSys = infText.IndexOf(expectedSysName, StringComparison.OrdinalIgnoreCase) >= 0;
                bool hasApple = infText.IndexOf("Apple Inc.", StringComparison.OrdinalIgnoreCase) >= 0;
                return hasCatalog && hasSys && hasApple;
            }
            catch
            {
                return false;
            }
        }

        private static bool VerifyTrustedWhqlCatalog(string catPath)
        {
            try
            {
                var info = new FileInfo(catPath);
                if (!info.Exists || info.Length < MinKernelCatalogBytes || info.Length > MaxKernelCatalogBytes)
                {
                    return false;
                }

                if (!VerifyWinTrustSignature(catPath))
                {
                    return false;
                }

                using X509Certificate rawCert = X509Certificate.CreateFromSignedFile(catPath);
                using var cert2 = new X509Certificate2(rawCert);
                string subject = cert2.Subject ?? "";
                bool isWhql =
                    subject.IndexOf("Microsoft Windows Hardware Compatibility Publisher", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    subject.IndexOf("Microsoft Corporation", StringComparison.OrdinalIgnoreCase) >= 0;
                bool isApple = subject.IndexOf("Apple Inc.", StringComparison.OrdinalIgnoreCase) >= 0;
                return isWhql || isApple;
            }
            catch
            {
                return false;
            }
        }

        private static bool VerifyX64PeBinary(string sysPath)
        {
            return BootCampArtifactHelper.IsX64PeFile(sysPath, MinKernelSysBytes, MaxKernelSysBytes);
        }

        private static string ComputeSha256Hex(string filePath)
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var sha = SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(fs));
        }

        private static void PersistKernelLog(string targetFileName)
        {
            try
            {
                string sourceLogPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                    "Logs",
                    "MagicKeyboardSuite",
                    targetFileName);
                if (!File.Exists(sourceLogPath)) return;
                string appDataDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "MagicKeyboardSuite");
                Directory.CreateDirectory(appDataDir);
                File.Copy(sourceLogPath, Path.Combine(appDataDir, targetFileName), overwrite: true);
            }
            catch
            {
            }
        }

        public Task<BootCampUninstallResult> UninstallLayoutDriversAsync()
        {
            return Task.Run(() =>
            {
                string sys32 = Environment.GetFolderPath(Environment.SpecialFolder.System);
                bool hasAnyFile = false;
                try
                {
                    hasAnyFile = AppleLayoutDefinition.All.Any(d => File.Exists(Path.Combine(sys32, d.DllName)));
                }
                catch
                {
                }

                if (!HasAnyLayoutDriversInstalled() && !hasAnyFile)
                {
                    return new BootCampUninstallResult(BootCampUninstallStatus.NotInstalled, 0);
                }

                string runId = Guid.NewGuid().ToString("N");
                string tempDir = Path.Combine(Path.GetTempPath(), "MKS_BootCamp_LayoutUninst_" + runId);
                Directory.CreateDirectory(tempDir);
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("param([Parameter(Mandatory = $true)][string]$SecureRoot)");
                    sb.AppendLine("$ErrorActionPreference = 'Stop'");
                    sb.AppendLine("$sys32 = Join-Path $env:SystemRoot 'System32'");
                    sb.AppendLine("Add-Type -TypeDefinition @\"");
                    sb.AppendLine("using System;");
                    sb.AppendLine("using System.Runtime.InteropServices;");
                    sb.AppendLine("public static class MksNativeFs {");
                    sb.AppendLine("    [DllImport(\"kernel32.dll\", CharSet = CharSet.Unicode, SetLastError = true)]");
                    sb.AppendLine("    public static extern bool MoveFileEx(string lpExistingFileName, IntPtr lpNewFileName, int dwFlags);");
                    sb.AppendLine("}");
                    sb.AppendLine("\"@");
                    sb.AppendLine("$rebootRequired = $false");
                    sb.AppendLine("$removed = 0");
                    sb.AppendLine("$layouts = @(");
                    for (int i = 0; i < AppleLayoutDefinition.All.Count; i++)
                    {
                        AppleLayoutDefinition drv = AppleLayoutDefinition.All[i];
                        string comma = i < AppleLayoutDefinition.All.Count - 1 ? "," : "";
                        sb.AppendLine($"    @{{ Klid = '{drv.Klid}'; Dll = '{drv.DllName}' }}{comma}");
                    }
                    sb.AppendLine(")");
                    sb.AppendLine("foreach ($item in $layouts) {");
                    sb.AppendLine("    $entryRemoved = $false");
                    sb.AppendLine("    $regPath = 'HKLM:\\SYSTEM\\CurrentControlSet\\Control\\Keyboard Layouts\\' + $item.Klid");
                    sb.AppendLine("    if (Test-Path -LiteralPath $regPath) {");
                    sb.AppendLine("        $props = Get-ItemProperty -LiteralPath $regPath -ErrorAction SilentlyContinue");
                    sb.AppendLine("        if ($props -and ($props.'Layout File' -ieq $item.Dll)) {");
                    sb.AppendLine("            Remove-Item -LiteralPath $regPath -Recurse -Force");
                    sb.AppendLine("            $entryRemoved = $true");
                    sb.AppendLine("        }");
                    sb.AppendLine("    }");
                    sb.AppendLine("    $dllPath = Join-Path $sys32 $item.Dll");
                    sb.AppendLine("    if (Test-Path -LiteralPath $dllPath) {");
                    sb.AppendLine("        try {");
                    sb.AppendLine("            Remove-Item -LiteralPath $dllPath -Force -ErrorAction Stop");
                    sb.AppendLine("            $entryRemoved = $true");
                    sb.AppendLine("        } catch {");
                    sb.AppendLine("            if ([MksNativeFs]::MoveFileEx($dllPath, [IntPtr]::Zero, 4)) {");
                    sb.AppendLine("                $rebootRequired = $true");
                    sb.AppendLine("                $entryRemoved = $true");
                    sb.AppendLine("            } else {");
                    sb.AppendLine("                throw");
                    sb.AppendLine("            }");
                    sb.AppendLine("        }");
                    sb.AppendLine("    }");
                    sb.AppendLine("    if ($entryRemoved) { $removed++ }");
                    sb.AppendLine("}");
                    sb.AppendLine("if ($removed -gt 0) {");
                    sb.AppendLine("    $capped = [Math]::Min($removed, 99)");
                    sb.AppendLine("    if ($rebootRequired) { exit (200 + $capped) }");
                    sb.AppendLine("    exit (100 + $capped)");
                    sb.AppendLine("}");
                    sb.AppendLine("exit 2");

                    string scriptPath = Path.Combine(tempDir, "uninstall_bootcamp_layouts.ps1");
                    byte[] scriptBytes = EncodePowerShellScript(sb.ToString());
                    File.WriteAllBytes(scriptPath, scriptBytes);
                    string expectedScriptHash = Convert.ToHexString(SHA256.HashData(scriptBytes));

                    int? exitCode = RunElevatedScript(scriptPath, expectedScriptHash, ElevatedLayoutInstallTimeoutMs);
                    if (BootCampArtifactHelper.TryDecodeUninstallExitCode(exitCode, out bool rebootRequired, out int removedCount))
                    {
                        return new BootCampUninstallResult(
                            BootCampUninstallStatus.Success,
                            removedCount,
                            RebootRequired: rebootRequired);
                    }
                    if (exitCode == 2)
                    {
                        return new BootCampUninstallResult(BootCampUninstallStatus.NotInstalled, 0);
                    }
                    return new BootCampUninstallResult(BootCampUninstallStatus.Failed, 0);
                }
                catch
                {
                    return new BootCampUninstallResult(BootCampUninstallStatus.Failed, 0);
                }
                finally
                {
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            });
        }

        public Task<BootCampUninstallResult> UninstallKernelDriversAsync()
        {
            return Task.Run(() =>
            {
                if (!GetKernelDriverStatus().IsInstalledInWindows)
                {
                    return new BootCampUninstallResult(BootCampUninstallStatus.NotInstalled, 0);
                }

                string runId = Guid.NewGuid().ToString("N");
                string tempDir = Path.Combine(Path.GetTempPath(), "MKS_BootCamp_KDrvUninst_" + runId);
                Directory.CreateDirectory(tempDir);
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("param([Parameter(Mandatory = $true)][string]$SecureRoot)");
                    sb.AppendLine("$ErrorActionPreference = 'Stop'");
                    sb.AppendLine("Add-Type -AssemblyName System.ServiceProcess");
                    sb.AppendLine("$pnputil = Join-Path $env:SystemRoot 'System32\\pnputil.exe'");
                    sb.AppendLine("$scExe = Join-Path $env:SystemRoot 'System32\\sc.exe'");
                    sb.AppendLine("$infDir = Join-Path $env:SystemRoot 'INF'");
                    sb.AppendLine("$logFile = Join-Path $SecureRoot 'pnputil.log'");
                    sb.AppendLine("$oemSet = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)");
                    sb.AppendLine("$rebootRequired = $false");
                    sb.AppendLine("$removedCount = 0");
                    sb.AppendLine("$deletedOemCount = 0");
                    sb.AppendLine("try {");
                    sb.AppendLine("    $dbKeys = Get-ChildItem -LiteralPath 'HKLM:\\SYSTEM\\DriverDatabase\\DriverInfFiles' -ErrorAction SilentlyContinue");
                    sb.AppendLine("    foreach ($k in $dbKeys) {");
                    sb.AppendLine("        if ($null -eq $k) { continue }");
                    sb.AppendLine("        if ($k.PSChildName -notmatch '^oem\\d+\\.inf$') { continue }");
                    sb.AppendLine("        $rawVals = @($k.GetValue('')) + @($k.GetValue('Active'))");
                    sb.AppendLine("        foreach ($rv in $rawVals) {");
                    sb.AppendLine("            if ($null -ne $rv -and ([string]$rv) -match '^(keymagic2|keymagic64)\\.inf_') {");
                    sb.AppendLine("                [void]$oemSet.Add($k.PSChildName)");
                    sb.AppendLine("                break");
                    sb.AppendLine("            }");
                    sb.AppendLine("        }");
                    sb.AppendLine("    }");
                    sb.AppendLine("    $oemFiles = Get-ChildItem -LiteralPath $infDir -Filter 'oem*.inf' -File -ErrorAction SilentlyContinue");
                    sb.AppendLine("    foreach ($f in $oemFiles) {");
                    sb.AppendLine("        if ($null -eq $f) { continue }");
                    sb.AppendLine("        if ($f.Name -notmatch '^oem\\d+\\.inf$') { continue }");
                    sb.AppendLine("        if ($oemSet.Contains($f.Name)) { continue }");
                    sb.AppendLine("        try {");
                    sb.AppendLine("            $bytes = [System.IO.File]::ReadAllBytes($f.FullName)");
                    sb.AppendLine("            if ($bytes.Length -lt 64 -or $bytes.Length -gt 1048576) { continue }");
                    sb.AppendLine("            if ($bytes.Length -ge 2 -and $bytes[0] -eq 0xFF -and $bytes[1] -eq 0xFE) {");
                    sb.AppendLine("                $txt = [System.Text.Encoding]::Unicode.GetString($bytes, 2, $bytes.Length - 2)");
                    sb.AppendLine("            } elseif ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) {");
                    sb.AppendLine("                $txt = [System.Text.Encoding]::UTF8.GetString($bytes, 3, $bytes.Length - 3)");
                    sb.AppendLine("            } else {");
                    sb.AppendLine("                $sampleLen = [Math]::Min($bytes.Length, 200)");
                    sb.AppendLine("                $odd = 0; $nuls = 0");
                    sb.AppendLine("                for ($i = 1; $i -lt $sampleLen; $i += 2) { $odd++; if ($bytes[$i] -eq 0) { $nuls++ } }");
                    sb.AppendLine("                if ($odd -gt 4 -and ($nuls * 4) -ge $odd) {");
                    sb.AppendLine("                    $txt = [System.Text.Encoding]::Unicode.GetString($bytes)");
                    sb.AppendLine("                } else {");
                    sb.AppendLine("                    $txt = [System.Text.Encoding]::UTF8.GetString($bytes)");
                    sb.AppendLine("                }");
                    sb.AppendLine("            }");
                    sb.AppendLine("            if ($txt.IndexOf('Apple Inc.', [System.StringComparison]::OrdinalIgnoreCase) -ge 0) {");
                    sb.AppendLine("                $isKm2 = ($txt -imatch '(?m)^\\s*CatalogFile(?:\\.NTamd64)?\\s*=\\s*Keymagic2\\.cat\\s*(?:;[^\\r\\n]*)?\\r?$') -and ($txt.IndexOf('Keymagic2.sys', [System.StringComparison]::OrdinalIgnoreCase) -ge 0)");
                    sb.AppendLine("                $isKm1 = ($txt -imatch '(?m)^\\s*CatalogFile(?:\\.NTamd64)?\\s*=\\s*Keymagic64\\.cat\\s*(?:;[^\\r\\n]*)?\\r?$') -and ($txt.IndexOf('Keymagic.sys', [System.StringComparison]::OrdinalIgnoreCase) -ge 0)");
                    sb.AppendLine("                if ($isKm2 -or $isKm1) { [void]$oemSet.Add($f.Name) }");
                    sb.AppendLine("            }");
                    sb.AppendLine("        } catch { }");
                    sb.AppendLine("    }");
                    sb.AppendLine("    foreach ($oemInf in ($oemSet | Sort-Object)) {");
                    sb.AppendLine("        if ($oemInf -notmatch '^oem\\d+\\.inf$') { continue }");
                    sb.AppendLine("        $prevEap = $ErrorActionPreference");
                    sb.AppendLine("        $ErrorActionPreference = 'Continue'");
                    sb.AppendLine("        try {");
                    sb.AppendLine("            $pnpOut = (& $pnputil /delete-driver $oemInf /uninstall /force 2>&1 | Out-String)");
                    sb.AppendLine("            $pnpExit = $LASTEXITCODE");
                    sb.AppendLine("        } finally {");
                    sb.AppendLine("            $ErrorActionPreference = $prevEap");
                    sb.AppendLine("        }");
                    sb.AppendLine("        Add-Content -LiteralPath $logFile -Value \"[$oemInf] exit=$pnpExit`n$pnpOut\" -Encoding UTF8 -ErrorAction SilentlyContinue");
                    sb.AppendLine("        if ($pnpExit -eq 3010) {");
                    sb.AppendLine("            $rebootRequired = $true");
                    sb.AppendLine("            $deletedOemCount++");
                    sb.AppendLine("            $removedCount++");
                    sb.AppendLine("        } elseif ($pnpExit -eq 0 -or $pnpExit -eq 259) {");
                    sb.AppendLine("            $deletedOemCount++");
                    sb.AppendLine("            $removedCount++");
                    sb.AppendLine("        } else {");
                    sb.AppendLine("            throw \"pnputil /delete-driver $oemInf failed with exit code $pnpExit\"");
                    sb.AppendLine("        }");
                    sb.AppendLine("    }");
                    sb.AppendLine("    if ($deletedOemCount -gt 0) {");
                    sb.AppendLine("        $prevEap = $ErrorActionPreference");
                    sb.AppendLine("        $ErrorActionPreference = 'Continue'");
                    sb.AppendLine("        try {");
                    sb.AppendLine("            $scanOut = (& $pnputil /scan-devices 2>&1 | Out-String)");
                    sb.AppendLine("            $scanExit = $LASTEXITCODE");
                    sb.AppendLine("        } finally {");
                    sb.AppendLine("            $ErrorActionPreference = $prevEap");
                    sb.AppendLine("        }");
                    sb.AppendLine("        Add-Content -LiteralPath $logFile -Value \"[scan-devices] exit=$scanExit`n$scanOut\" -Encoding UTF8 -ErrorAction SilentlyContinue");
                    sb.AppendLine("    }");
                    sb.AppendLine("    $fileRepo = Join-Path $env:SystemRoot 'System32\\DriverStore\\FileRepository'");
                    sb.AppendLine("    $serviceMap = @(");
                    sb.AppendLine("        @{ Service = 'KeyMagic2'; RepoPrefix = 'keymagic2.inf_' },");
                    sb.AppendLine("        @{ Service = 'KeyMagic'; RepoPrefix = 'keymagic64.inf_' }");
                    sb.AppendLine("    )");
                    sb.AppendLine("    $devices = @([System.ServiceProcess.ServiceController]::GetDevices())");
                    sb.AppendLine("    foreach ($entry in $serviceMap) {");
                    sb.AppendLine("        $svcName = $entry.Service");
                    sb.AppendLine("        $repoPrefix = $entry.RepoPrefix");
                    sb.AppendLine("        $hasRepoPkg = $false");
                    sb.AppendLine("        if (Test-Path -LiteralPath $fileRepo) {");
                    sb.AppendLine("            $hasRepoPkg = @(Get-ChildItem -LiteralPath $fileRepo -Directory -Filter ($repoPrefix + '*') -ErrorAction SilentlyContinue).Count -gt 0");
                    sb.AppendLine("        }");
                    sb.AppendLine("        if ($hasRepoPkg) { continue }");
                    sb.AppendLine("        $svc = $devices | Where-Object { $_.ServiceName -ieq $svcName } | Select-Object -First 1");
                    sb.AppendLine("        if ($null -ne $svc) {");
                    sb.AppendLine("            $prevEap = $ErrorActionPreference");
                    sb.AppendLine("            $ErrorActionPreference = 'Continue'");
                    sb.AppendLine("            try {");
                    sb.AppendLine("                $scOut = (& $scExe delete $svcName 2>&1 | Out-String)");
                    sb.AppendLine("                $scExit = $LASTEXITCODE");
                    sb.AppendLine("            } finally {");
                    sb.AppendLine("                $ErrorActionPreference = $prevEap");
                    sb.AppendLine("            }");
                    sb.AppendLine("            Add-Content -LiteralPath $logFile -Value \"[sc delete $svcName] exit=$scExit`n$scOut\" -Encoding UTF8 -ErrorAction SilentlyContinue");
                    sb.AppendLine("            if ($scExit -eq 0 -or $scExit -eq 1072) {");
                    sb.AppendLine("                if ($scExit -eq 1072 -or $svc.Status -ne [System.ServiceProcess.ServiceControllerStatus]::Stopped) {");
                    sb.AppendLine("                    $rebootRequired = $true");
                    sb.AppendLine("                }");
                    sb.AppendLine("                if ($deletedOemCount -eq 0) { $removedCount++ }");
                    sb.AppendLine("            }");
                    sb.AppendLine("        }");
                    sb.AppendLine("    }");
                    sb.AppendLine("} catch {");
                    sb.AppendLine("    Add-Content -LiteralPath $logFile -Value (\"[ERROR] \" + $_.Exception.Message) -Encoding UTF8 -ErrorAction SilentlyContinue");
                    sb.AppendLine("    throw");
                    sb.AppendLine("} finally {");
                    sb.AppendLine("    try {");
                    sb.AppendLine("        $mksLogDir = Join-Path $env:SystemRoot 'Logs\\MagicKeyboardSuite'");
                    sb.AppendLine("        if (-not (Test-Path -LiteralPath $mksLogDir)) { New-Item -ItemType Directory -Path $mksLogDir -Force | Out-Null }");
                    sb.AppendLine("        if (Test-Path -LiteralPath $logFile) { Copy-Item -LiteralPath $logFile -Destination (Join-Path $mksLogDir 'bootcamp-driver-uninstall.log') -Force -ErrorAction SilentlyContinue }");
                    sb.AppendLine("    } catch { }");
                    sb.AppendLine("}");
                    sb.AppendLine("if ($removedCount -gt 0) {");
                    sb.AppendLine("    $capped = [Math]::Min($removedCount, 99)");
                    sb.AppendLine("    if ($rebootRequired) { exit (200 + $capped) }");
                    sb.AppendLine("    exit (100 + $capped)");
                    sb.AppendLine("}");
                    sb.AppendLine("exit 2");

                    string scriptPath = Path.Combine(tempDir, "uninstall_bootcamp_kernel.ps1");
                    byte[] scriptBytes = EncodePowerShellScript(sb.ToString());
                    File.WriteAllBytes(scriptPath, scriptBytes);
                    string expectedScriptHash = Convert.ToHexString(SHA256.HashData(scriptBytes));

                    int? exitCode = RunElevatedScript(scriptPath, expectedScriptHash, ElevatedKernelInstallTimeoutMs);
                    if (BootCampArtifactHelper.TryDecodeUninstallExitCode(exitCode, out bool rebootRequired, out int removedCount))
                    {
                        return new BootCampUninstallResult(
                            BootCampUninstallStatus.Success,
                            removedCount,
                            RebootRequired: rebootRequired);
                    }
                    if (exitCode == 2)
                    {
                        return new BootCampUninstallResult(BootCampUninstallStatus.NotInstalled, 0);
                    }
                    return new BootCampUninstallResult(BootCampUninstallStatus.Failed, 0);
                }
                catch
                {
                    return new BootCampUninstallResult(BootCampUninstallStatus.Failed, 0);
                }
                finally
                {
                    PersistKernelLog("bootcamp-driver-uninstall.log");
                    try { Directory.Delete(tempDir, true); } catch { }
                }
            });
        }

        private static BootCampKernelInstallResult InstallKernelDriversElevated(
            IReadOnlyList<VerifiedKernelPackage> packages,
            string tempDir)
        {
            var sb = new StringBuilder();
            sb.AppendLine("param([Parameter(Mandatory = $true)][string]$SecureRoot)");
            sb.AppendLine("$ErrorActionPreference = 'Stop'");
            sb.AppendLine("$secDir = Join-Path $SecureRoot 'kdrv'");
            sb.AppendLine("$pnputil = Join-Path $env:SystemRoot 'System32\\pnputil.exe'");
            sb.AppendLine("$logFile = Join-Path $SecureRoot 'pnputil.log'");
            sb.AppendLine("New-Item -ItemType Directory -Path $secDir -Force | Out-Null");
            sb.AppendLine("$rebootRequired = $false");
            sb.AppendLine("try {");

            foreach (VerifiedKernelPackage pkg in packages)
            {
                sb.AppendLine($"    $pkgDir = Join-Path $secDir '{pkg.Spec.PackageKey}'");
                sb.AppendLine("    New-Item -ItemType Directory -Path $pkgDir -Force | Out-Null");

                foreach (StagedKernelFile file in pkg.Files)
                {
                    string srcEsc = file.StagedPath.Replace("'", "''");
                    string fileEsc = file.FileName.Replace("'", "''");
                    sb.AppendLine($"    $secFile = Join-Path $pkgDir '{fileEsc}'");
                    sb.AppendLine($"    Copy-Item -LiteralPath '{srcEsc}' -Destination $secFile -Force");
                    sb.AppendLine($"    if ((Get-FileHash -LiteralPath $secFile -Algorithm SHA256).Hash -ne '{file.ExpectedSha256}') {{ throw 'Hash mismatch for {fileEsc}' }}");
                }

                string catEsc = pkg.CatFileName.Replace("'", "''");
                string infEsc = pkg.InfFileName.Replace("'", "''");
                sb.AppendLine($"    $secCat = Join-Path $pkgDir '{catEsc}'");
                sb.AppendLine("    $sig = Get-AuthenticodeSignature -LiteralPath $secCat");
                sb.AppendLine("    if ($sig.Status -ne 'Valid') { throw 'Invalid catalog signature' }");
                sb.AppendLine("    $subj = $sig.SignerCertificate.Subject");
                sb.AppendLine("    if ($subj -notlike '*Microsoft Windows Hardware Compatibility Publisher*' -and $subj -notlike '*Apple Inc.*') { throw 'Untrusted catalog publisher' }");
                sb.AppendLine($"    $secInf = Join-Path $pkgDir '{infEsc}'");
                sb.AppendLine("    $prevEap = $ErrorActionPreference");
                sb.AppendLine("    $ErrorActionPreference = 'Continue'");
                sb.AppendLine("    try {");
                sb.AppendLine("        $pnpOut = (& $pnputil /add-driver $secInf /install 2>&1 | Out-String)");
                sb.AppendLine("        $pnpExit = $LASTEXITCODE");
                sb.AppendLine("    } finally {");
                sb.AppendLine("        $ErrorActionPreference = $prevEap");
                sb.AppendLine("    }");
                sb.AppendLine($"    Add-Content -LiteralPath $logFile -Value \"[{pkg.Spec.PackageKey}] exit=$pnpExit`n$pnpOut\" -Encoding UTF8 -ErrorAction SilentlyContinue");
                sb.AppendLine("    if ($pnpExit -eq 3010) {");
                sb.AppendLine("        $rebootRequired = $true");
                sb.AppendLine("    } elseif ($pnpExit -ne 0 -and $pnpExit -ne 259) {");
                sb.AppendLine("        throw \"pnputil failed with exit code $pnpExit\"");
                sb.AppendLine("    }");
            }

            sb.AppendLine("} catch {");
            sb.AppendLine("    Add-Content -LiteralPath $logFile -Value (\"[ERROR] \" + $_.Exception.Message) -Encoding UTF8 -ErrorAction SilentlyContinue");
            sb.AppendLine("    throw");
            sb.AppendLine("} finally {");
            sb.AppendLine("    try {");
            sb.AppendLine("        $mksLogDir = Join-Path $env:SystemRoot 'Logs\\MagicKeyboardSuite'");
            sb.AppendLine("        if (-not (Test-Path -LiteralPath $mksLogDir)) { New-Item -ItemType Directory -Path $mksLogDir -Force | Out-Null }");
            sb.AppendLine("        if (Test-Path -LiteralPath $logFile) { Copy-Item -LiteralPath $logFile -Destination (Join-Path $mksLogDir 'bootcamp-driver-install.log') -Force -ErrorAction SilentlyContinue }");
            sb.AppendLine("    } catch { }");
            sb.AppendLine("    Remove-Item -LiteralPath $secDir -Recurse -Force -ErrorAction SilentlyContinue");
            sb.AppendLine("}");
            sb.AppendLine("if ($rebootRequired) { exit 3010 }");
            sb.AppendLine("exit 0");

            string scriptPath = Path.Combine(tempDir, "install_bootcamp_kernel.ps1");
            byte[] scriptBytes = EncodePowerShellScript(sb.ToString());
            File.WriteAllBytes(scriptPath, scriptBytes);
            string expectedScriptHash = Convert.ToHexString(SHA256.HashData(scriptBytes));

            try
            {
                // pnputil /install puede tardar bastante (enumeración PnP, punto de restauración): margen amplio.
                int? exitCode = RunElevatedScript(scriptPath, expectedScriptHash, ElevatedKernelInstallTimeoutMs);
                if (exitCode == 0)
                {
                    return new BootCampKernelInstallResult(BootCampKernelInstallStatus.Success, packages.Count, RebootRequired: false);
                }
                if (exitCode == 3010)
                {
                    return new BootCampKernelInstallResult(BootCampKernelInstallStatus.Success, packages.Count, RebootRequired: true);
                }
                return new BootCampKernelInstallResult(BootCampKernelInstallStatus.InstallFailed, 0);
            }
            finally
            {
                PersistKernelLog("bootcamp-driver-install.log");
            }
        }

        private static IEnumerable<string> EnumerateFilesSafe(string root)
        {
            var stack = new Stack<string>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                string current = stack.Pop();
                string[] files = Array.Empty<string>();
                try { files = Directory.GetFiles(current); } catch { }
                foreach (string f in files) yield return f;

                string[] dirs = Array.Empty<string>();
                try { dirs = Directory.GetDirectories(current); } catch { }
                foreach (string d in dirs) stack.Push(d);
            }
        }
    }
}
