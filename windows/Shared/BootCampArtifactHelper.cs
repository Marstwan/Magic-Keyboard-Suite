#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace MagicKeyboardSuite.Shared
{
    /// <summary>
    /// Utilidades compartidas (compatibles con .NET Framework 4.8 y .NET 8) para validar binarios PE x64,
    /// extraer gabinetes CAB incrustados en archivos MSI (OLE2/CFBF con soporte para streams fragmentados)
    /// y decodificar los códigos de salida de desinstalación sin depender de archivos en %TEMP%.
    /// </summary>
    public static class BootCampArtifactHelper
    {
        public const ushort ImageFileMachineAmd64 = 0x8664;

        private const uint EndOfChain = 0xFFFFFFFEu;
        private const uint MaxRegularSector = 0xFFFFFFFAu;
        private const uint DirectoryEntryStream = 2u;

        private static readonly byte[] CfbfSignature = { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 };
        private static readonly byte[] CabSignature = { (byte)'M', (byte)'S', (byte)'C', (byte)'F', 0, 0, 0, 0 };

        public static bool IsX64PeFile(string filePath, long minBytes = 2048L, long maxBytes = 16L * 1024L * 1024L)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return false;

            try
            {
                var info = new FileInfo(filePath);
                if (!info.Exists || info.Length < minBytes || info.Length > maxBytes)
                {
                    return false;
                }

                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var reader = new BinaryReader(fs))
                {
                    if (reader.ReadUInt16() != 0x5A4D) return false;

                    fs.Position = 0x3C;
                    uint peOffset = reader.ReadUInt32();
                    if (peOffset < 0x40 || peOffset > info.Length - 24) return false;

                    fs.Position = peOffset;
                    uint peSig = reader.ReadUInt32();
                    ushort machine = reader.ReadUInt16();
                    return peSig == 0x00004550u && machine == ImageFileMachineAmd64;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool TryDecodeUninstallExitCode(int? exitCode, out bool rebootRequired, out int removedCount)
        {
            rebootRequired = false;
            removedCount = 0;
            if (!exitCode.HasValue) return false;

            int code = exitCode.Value;
            if (code >= 101 && code <= 199)
            {
                rebootRequired = false;
                removedCount = code - 100;
                return true;
            }
            if (code >= 201 && code <= 299)
            {
                rebootRequired = true;
                removedCount = code - 200;
                return true;
            }
            return false;
        }

        public static List<string> ExtractEmbeddedCabsFromMsi(string msiPath, string outputDir, int maxCabBytes = 256 * 1024 * 1024)
        {
            var extracted = new List<string>();
            if (string.IsNullOrWhiteSpace(msiPath) || string.IsNullOrWhiteSpace(outputDir) || maxCabBytes <= 64)
            {
                return extracted;
            }

            try
            {
                Directory.CreateDirectory(outputDir);
                using (var msiStream = new FileStream(msiPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (msiStream.Length < 64) return extracted;

                    if (TryExtractCabsFromCfbf(msiStream, outputDir, maxCabBytes, extracted) && extracted.Count > 0)
                    {
                        return extracted;
                    }

                    ExtractCabsLinearFallback(msiStream, outputDir, maxCabBytes, extracted);
                }
            }
            catch
            {
            }

            return extracted;
        }

        private static bool TryExtractCabsFromCfbf(FileStream stream, string outputDir, int maxCabBytes, List<string> extracted)
        {
            if (stream.Length < 512) return false;

            byte[] header = new byte[512];
            stream.Position = 0;
            if (!ReadExact(stream, header, 0, header.Length)) return false;

            if (!MatchesAt(header, 0, CfbfSignature)) return false;

            ushort majorVersion = BitConverter.ToUInt16(header, 0x1A);
            ushort sectorShift = BitConverter.ToUInt16(header, 0x1E);
            if ((majorVersion != 3 && majorVersion != 4) || (sectorShift != 9 && sectorShift != 12))
            {
                return false;
            }

            int sectorSize = 1 << sectorShift;
            if (stream.Length < sectorSize) return false;

            uint numFatSectors = BitConverter.ToUInt32(header, 0x2C);
            uint firstDirSector = BitConverter.ToUInt32(header, 0x30);
            uint miniStreamCutoff = BitConverter.ToUInt32(header, 0x38);
            uint firstDifatSector = BitConverter.ToUInt32(header, 0x44);
            uint numDifatSectors = BitConverter.ToUInt32(header, 0x48);

            if (numFatSectors == 0 || firstDirSector > MaxRegularSector) return false;

            long totalSectors = (stream.Length - sectorSize) / sectorSize;
            if (totalSectors <= 0) return false;

            int entriesPerFat = sectorSize / 4;
            long maxUsefulFatSectors = (totalSectors + entriesPerFat - 1) / entriesPerFat;
            long fatLimit = Math.Min((long)numFatSectors, maxUsefulFatSectors);

            var fatSectors = new List<uint>();
            for (int i = 0; i < 109 && fatSectors.Count < fatLimit; i++)
            {
                uint sect = BitConverter.ToUInt32(header, 0x4C + (i * 4));
                if (sect <= MaxRegularSector && sect < (ulong)totalSectors)
                {
                    fatSectors.Add(sect);
                }
            }

            if (numDifatSectors > 0 && firstDifatSector <= MaxRegularSector && fatSectors.Count < fatLimit)
            {
                uint currentDifat = firstDifatSector;
                var visitedDifat = new HashSet<uint>();
                int entriesPerDifat = (sectorSize / 4) - 1;
                byte[] difatBuf = new byte[sectorSize];

                for (uint d = 0; d < numDifatSectors && currentDifat <= MaxRegularSector && fatSectors.Count < fatLimit; d++)
                {
                    if (!visitedDifat.Add(currentDifat) || currentDifat >= (ulong)totalSectors) break;
                    long offset = (long)(currentDifat + 1UL) * sectorSize;
                    stream.Position = offset;
                    if (!ReadExact(stream, difatBuf, 0, sectorSize)) break;

                    for (int i = 0; i < entriesPerDifat && fatSectors.Count < fatLimit; i++)
                    {
                        uint sect = BitConverter.ToUInt32(difatBuf, i * 4);
                        if (sect <= MaxRegularSector && sect < (ulong)totalSectors)
                        {
                            fatSectors.Add(sect);
                        }
                    }

                    currentDifat = BitConverter.ToUInt32(difatBuf, entriesPerDifat * 4);
                }
            }

            if (fatSectors.Count == 0) return false;

            var fat = new List<uint>(fatSectors.Count * entriesPerFat);
            byte[] fatBuf = new byte[sectorSize];
            for (int i = 0; i < fatSectors.Count; i++)
            {
                long offset = (long)(fatSectors[i] + 1UL) * sectorSize;
                if (offset + sectorSize > stream.Length) break;
                stream.Position = offset;
                if (!ReadExact(stream, fatBuf, 0, sectorSize)) break;
                for (int j = 0; j < entriesPerFat; j++)
                {
                    fat.Add(BitConverter.ToUInt32(fatBuf, j * 4));
                }
            }

            if (fat.Count == 0) return false;

            var visitedDir = new HashSet<uint>();
            uint dirSector = firstDirSector;
            byte[] dirBuf = new byte[sectorSize];
            int entriesPerDir = sectorSize / 128;
            byte[] prefix = new byte[12];
            int cabIndex = 0;
            int maxDirSteps = Math.Min(fat.Count + 1, 65536);

            for (int step = 0; step < maxDirSteps && dirSector != EndOfChain && dirSector <= MaxRegularSector; step++)
            {
                if (!visitedDir.Add(dirSector) || dirSector >= (ulong)totalSectors) break;
                long dirOffset = (long)(dirSector + 1UL) * sectorSize;
                if (dirOffset + sectorSize > stream.Length) break;

                stream.Position = dirOffset;
                if (!ReadExact(stream, dirBuf, 0, sectorSize)) break;

                for (int e = 0; e < entriesPerDir; e++)
                {
                    int entryOffset = e * 128;
                    byte objType = dirBuf[entryOffset + 66];
                    if (objType != DirectoryEntryStream) continue;

                    uint startSector = BitConverter.ToUInt32(dirBuf, entryOffset + 116);
                    ulong streamSize = majorVersion == 3
                        ? BitConverter.ToUInt32(dirBuf, entryOffset + 120)
                        : BitConverter.ToUInt64(dirBuf, entryOffset + 120);

                    if (startSector > MaxRegularSector || streamSize < 64 || streamSize < miniStreamCutoff || streamSize > (ulong)maxCabBytes)
                    {
                        continue;
                    }

                    int prefixRead = ReadChainBytes(stream, fat, sectorSize, totalSectors, startSector, prefix, 0, prefix.Length);
                    if (prefixRead < 12 || !MatchesAt(prefix, 0, CabSignature))
                    {
                        continue;
                    }

                    uint cabSize = BitConverter.ToUInt32(prefix, 8);
                    if (cabSize <= 64 || cabSize > (uint)maxCabBytes || cabSize > streamSize)
                    {
                        continue;
                    }

                    string cabPath = Path.Combine(outputDir, $"BootCampEmbedded_{cabIndex}.cab");
                    if (WriteChainToFile(stream, fat, sectorSize, totalSectors, startSector, cabSize, cabPath))
                    {
                        extracted.Add(cabPath);
                        cabIndex++;
                    }
                    else
                    {
                        try { if (File.Exists(cabPath)) File.Delete(cabPath); } catch { }
                    }
                }

                if (dirSector >= (ulong)fat.Count) break;
                dirSector = fat[(int)dirSector];
            }

            return true;
        }

        private static int ReadChainBytes(
            FileStream stream,
            List<uint> fat,
            int sectorSize,
            long totalSectors,
            uint startSector,
            byte[] dest,
            int destOffset,
            int count)
        {
            var visited = new HashSet<uint>();
            uint current = startSector;
            int totalRead = 0;

            while (totalRead < count && current != EndOfChain && current <= MaxRegularSector)
            {
                if (!visited.Add(current) || current >= (ulong)totalSectors) break;
                long offset = (long)(current + 1UL) * sectorSize;
                if (offset + sectorSize > stream.Length) break;

                stream.Position = offset;
                int toRead = Math.Min(sectorSize, count - totalRead);
                int read = stream.Read(dest, destOffset + totalRead, toRead);
                if (read <= 0) break;
                totalRead += read;

                if (current >= (ulong)fat.Count) break;
                current = fat[(int)current];
            }

            return totalRead;
        }

        private static bool WriteChainToFile(
            FileStream stream,
            List<uint> fat,
            int sectorSize,
            long totalSectors,
            uint startSector,
            uint bytesToCopy,
            string destPath)
        {
            var visited = new HashSet<uint>();
            uint current = startSector;
            uint remaining = bytesToCopy;
            byte[] buffer = new byte[sectorSize];

            using (var outStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                while (remaining > 0 && current != EndOfChain && current <= MaxRegularSector)
                {
                    if (!visited.Add(current) || current >= (ulong)totalSectors) return false;
                    long offset = (long)(current + 1UL) * sectorSize;
                    if (offset + sectorSize > stream.Length) return false;

                    stream.Position = offset;
                    int toRead = (int)Math.Min((uint)sectorSize, remaining);
                    if (!ReadExact(stream, buffer, 0, toRead)) return false;

                    outStream.Write(buffer, 0, toRead);
                    remaining -= (uint)toRead;

                    if (remaining > 0)
                    {
                        if (current >= (ulong)fat.Count) return false;
                        current = fat[(int)current];
                    }
                }
            }

            return remaining == 0;
        }

        private static void ExtractCabsLinearFallback(FileStream stream, string outputDir, int maxCabBytes, List<string> extracted)
        {
            const int chunkSize = 65536;
            long fileLen = stream.Length;
            long scanFrom = 0;
            int cabIndex = 0;
            byte[] buffer = new byte[chunkSize + CabSignature.Length];
            byte[] lenBytes = new byte[4];

            while (scanFrom + 12 <= fileLen)
            {
                long cabOffset = FindNextSignatureOffset(stream, scanFrom, CabSignature, buffer, chunkSize);
                if (cabOffset < 0 || cabOffset + 12 > fileLen) break;

                stream.Position = cabOffset + 8;
                if (!ReadExact(stream, lenBytes, 0, 4)) break;

                uint cabSize = BitConverter.ToUInt32(lenBytes, 0);
                if (cabSize > 64 && cabSize <= (uint)maxCabBytes && cabOffset + cabSize <= fileLen)
                {
                    string cabPath = Path.Combine(outputDir, $"BootCampEmbedded_{cabIndex}.cab");
                    bool ok = CopyRangeToFile(stream, cabOffset, cabSize, cabPath);
                    if (ok)
                    {
                        extracted.Add(cabPath);
                        cabIndex++;
                        scanFrom = cabOffset + cabSize;
                        continue;
                    }
                    try { if (File.Exists(cabPath)) File.Delete(cabPath); } catch { }
                }

                scanFrom = cabOffset + 1;
            }
        }

        private static long FindNextSignatureOffset(Stream stream, long startOffset, byte[] pattern, byte[] buffer, int chunkSize)
        {
            long basePos = startOffset;
            int carry = 0;
            stream.Position = startOffset;

            while (true)
            {
                int bytesRead = stream.Read(buffer, carry, chunkSize);
                if (bytesRead <= 0) break;

                int total = carry + bytesRead;
                int limit = total - pattern.Length;
                for (int i = 0; i <= limit; i++)
                {
                    if (MatchesAt(buffer, i, pattern))
                    {
                        return basePos - carry + i;
                    }
                }

                if (total >= pattern.Length - 1)
                {
                    carry = pattern.Length - 1;
                    Buffer.BlockCopy(buffer, total - carry, buffer, 0, carry);
                }
                else
                {
                    carry = total;
                }
                basePos += bytesRead;
            }

            return -1;
        }

        private static bool CopyRangeToFile(FileStream stream, long offset, uint length, string destPath)
        {
            stream.Position = offset;
            byte[] copyBuf = new byte[65536];
            uint remaining = length;

            using (var cabOut = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                while (remaining > 0)
                {
                    int toRead = (int)Math.Min((uint)copyBuf.Length, remaining);
                    int read = stream.Read(copyBuf, 0, toRead);
                    if (read <= 0) return false;
                    cabOut.Write(copyBuf, 0, read);
                    remaining -= (uint)read;
                }
            }

            return true;
        }

        private static bool ReadExact(Stream stream, byte[] buffer, int offset, int count)
        {
            int total = 0;
            while (total < count)
            {
                int read = stream.Read(buffer, offset + total, count - total);
                if (read <= 0) return false;
                total += read;
            }
            return true;
        }

        private static bool MatchesAt(byte[] buffer, int offset, byte[] pattern)
        {
            if (offset < 0 || offset + pattern.Length > buffer.Length) return false;
            for (int i = 0; i < pattern.Length; i++)
            {
                if (buffer[offset + i] != pattern[i]) return false;
            }
            return true;
        }
    }
}
