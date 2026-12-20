using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MagicKeyboardSuite.Shared;
using Xunit;

namespace MagicKeyboardSuite.Tests
{
    public class BootCampArtifactHelperTests : IDisposable
    {
        private readonly string _tempDir;

        public BootCampArtifactHelperTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "MKS_ArtifactTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            try { Directory.Delete(_tempDir, recursive: true); } catch { }
        }

        [Theory]
        [InlineData((ushort)0x8664, true)]  // AMD64 / x64
        [InlineData((ushort)0x014C, false)] // i386 / x86
        [InlineData((ushort)0xAA64, false)] // ARM64
        public void IsX64PeFile_ValidatesMachineType(ushort machine, bool expected)
        {
            string path = Path.Combine(_tempDir, $"sample_{machine:X4}.dll");
            byte[] pe = BuildMinimalPe(machine, 4096);
            File.WriteAllBytes(path, pe);

            Assert.Equal(expected, BootCampArtifactHelper.IsX64PeFile(path));
        }

        [Fact]
        public void IsX64PeFile_RejectsNonMzAndUndersizedFiles()
        {
            string badSigPath = Path.Combine(_tempDir, "notpe.dll");
            File.WriteAllBytes(badSigPath, new byte[4096]);
            Assert.False(BootCampArtifactHelper.IsX64PeFile(badSigPath));

            string tinyPath = Path.Combine(_tempDir, "tiny.dll");
            File.WriteAllBytes(tinyPath, BuildMinimalPe(0x8664, 512));
            Assert.False(BootCampArtifactHelper.IsX64PeFile(tinyPath));
        }

        [Fact]
        public void ExtractEmbeddedCabsFromMsi_ExtractsFragmentedAndMultipleCfbfStreams()
        {
            byte[] cab1 = BuildSyntheticCab(4200, salt: 11);
            byte[] cab2 = BuildSyntheticCab(4300, salt: 73);
            string msiPath = Path.Combine(_tempDir, "fragmented.msi");
            string outDir = Path.Combine(_tempDir, "out_cfbf");

            File.WriteAllBytes(msiPath, BuildSyntheticCfbf(cab1, cab2));

            List<string> extracted = BootCampArtifactHelper.ExtractEmbeddedCabsFromMsi(msiPath, outDir);
            Assert.Equal(2, extracted.Count);
            Assert.Equal(cab1, File.ReadAllBytes(extracted[0]));
            Assert.Equal(cab2, File.ReadAllBytes(extracted[1]));
        }

        [Fact]
        public void ExtractEmbeddedCabsFromMsi_LinearFallbackExtractsMultipleCabs()
        {
            byte[] cab1 = BuildSyntheticCab(256, salt: 5);
            byte[] cab2 = BuildSyntheticCab(320, salt: 99);
            string binPath = Path.Combine(_tempDir, "linear.bin");
            string outDir = Path.Combine(_tempDir, "out_linear");

            using (var ms = new MemoryStream())
            {
                ms.Write(new byte[100], 0, 100);
                ms.Write(cab1, 0, cab1.Length);
                ms.Write(new byte[50], 0, 50);
                ms.Write(cab2, 0, cab2.Length);
                ms.Write(new byte[40], 0, 40);
                File.WriteAllBytes(binPath, ms.ToArray());
            }

            List<string> extracted = BootCampArtifactHelper.ExtractEmbeddedCabsFromMsi(binPath, outDir);
            Assert.Equal(2, extracted.Count);
            Assert.Equal(cab1, File.ReadAllBytes(extracted[0]));
            Assert.Equal(cab2, File.ReadAllBytes(extracted[1]));
        }

        [Theory]
        [InlineData(101, true, false, 1)]
        [InlineData(117, true, false, 17)]
        [InlineData(201, true, true, 1)]
        [InlineData(217, true, true, 17)]
        [InlineData(2, false, false, 0)]
        [InlineData(0, false, false, 0)]
        [InlineData(1, false, false, 0)]
        [InlineData(100, false, false, 0)]
        [InlineData(200, false, false, 0)]
        [InlineData(null, false, false, 0)]
        public void TryDecodeUninstallExitCode_DecodesRangesCorrectly(
            int? exitCode,
            bool expectedOk,
            bool expectedReboot,
            int expectedRemoved)
        {
            bool ok = BootCampArtifactHelper.TryDecodeUninstallExitCode(exitCode, out bool reboot, out int removed);
            Assert.Equal(expectedOk, ok);
            Assert.Equal(expectedReboot, reboot);
            Assert.Equal(expectedRemoved, removed);
        }

        private static byte[] BuildMinimalPe(ushort machine, int totalSize)
        {
            byte[] buf = new byte[totalSize];
            buf[0] = (byte)'M';
            buf[1] = (byte)'Z';
            const int peOffset = 0x80;
            BitConverter.GetBytes((uint)peOffset).CopyTo(buf, 0x3C);
            buf[peOffset] = (byte)'P';
            buf[peOffset + 1] = (byte)'E';
            BitConverter.GetBytes(machine).CopyTo(buf, peOffset + 4);
            return buf;
        }

        private static byte[] BuildSyntheticCab(int size, int salt)
        {
            byte[] buf = new byte[size];
            buf[0] = (byte)'M';
            buf[1] = (byte)'S';
            buf[2] = (byte)'C';
            buf[3] = (byte)'F';
            BitConverter.GetBytes((uint)size).CopyTo(buf, 8);
            for (int i = 12; i < size; i++)
            {
                buf[i] = (byte)((i * 37 + salt) & 0xFF);
            }
            return buf;
        }

        private static byte[] BuildSyntheticCfbf(byte[] cab1, byte[] cab2)
        {
            const int sectorSize = 512;
            const int totalDataSectors = 20;
            byte[] file = new byte[(1 + totalDataSectors) * sectorSize];

            // CFBF v3 header (512 bytes)
            byte[] sig = { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 };
            Buffer.BlockCopy(sig, 0, file, 0, sig.Length);
            BitConverter.GetBytes((ushort)0x003E).CopyTo(file, 0x18); // minor version
            BitConverter.GetBytes((ushort)0x0003).CopyTo(file, 0x1A); // major version 3
            BitConverter.GetBytes((ushort)0xFFFE).CopyTo(file, 0x1C); // little-endian
            BitConverter.GetBytes((ushort)9).CopyTo(file, 0x1E);      // 512-byte sectors
            BitConverter.GetBytes((ushort)6).CopyTo(file, 0x20);      // 64-byte mini sectors
            BitConverter.GetBytes(1u).CopyTo(file, 0x2C);             // num FAT sectors
            BitConverter.GetBytes(1u).CopyTo(file, 0x30);             // first directory sector
            BitConverter.GetBytes(4096u).CopyTo(file, 0x38);          // mini stream cutoff
            BitConverter.GetBytes(0xFFFFFFFEu).CopyTo(file, 0x3C);    // first mini FAT sector
            BitConverter.GetBytes(0u).CopyTo(file, 0x40);             // num mini FAT sectors
            BitConverter.GetBytes(0xFFFFFFFEu).CopyTo(file, 0x44);    // first DIFAT sector
            BitConverter.GetBytes(0u).CopyTo(file, 0x48);             // num DIFAT sectors
            BitConverter.GetBytes(0u).CopyTo(file, 0x4C);             // DIFAT[0] -> sector 0
            for (int i = 1; i < 109; i++)
            {
                BitConverter.GetBytes(0xFFFFFFFFu).CopyTo(file, 0x4C + (i * 4));
            }

            // FAT in sector 0
            uint[] fat = new uint[sectorSize / 4];
            for (int i = 0; i < fat.Length; i++) fat[i] = 0xFFFFFFFFu;
            fat[0] = 0xFFFFFFFDu; // FATSECT
            fat[1] = 0xFFFFFFFEu; // directory ENDOFCHAIN

            // Non-contiguous interleaved sector chains for cab1 and cab2
            uint[] cab1Chain = { 2, 5, 3, 7, 4, 9, 6, 11, 8 };
            uint[] cab2Chain = { 10, 12, 13, 14, 15, 16, 17, 18, 19 };

            WriteStreamToSectors(file, fat, sectorSize, cab1Chain, cab1);
            WriteStreamToSectors(file, fat, sectorSize, cab2Chain, cab2);

            for (int i = 0; i < fat.Length; i++)
            {
                BitConverter.GetBytes(fat[i]).CopyTo(file, sectorSize + (i * 4));
            }

            // Directory entries in sector 1 (offset 2 * 512)
            int dirBase = 2 * sectorSize;
            WriteDirEntry(file, dirBase + 0, "Root Entry", objType: 5, startSector: 0xFFFFFFFEu, size: 0);
            WriteDirEntry(file, dirBase + 128, "CabOne", objType: 2, startSector: cab1Chain[0], size: (uint)cab1.Length);
            WriteDirEntry(file, dirBase + 256, "CabTwo", objType: 2, startSector: cab2Chain[0], size: (uint)cab2.Length);

            return file;
        }

        private static void WriteStreamToSectors(byte[] file, uint[] fat, int sectorSize, uint[] chain, byte[] data)
        {
            for (int i = 0; i < chain.Length; i++)
            {
                uint sect = chain[i];
                int destOffset = (int)(sect + 1) * sectorSize;
                int srcOffset = i * sectorSize;
                int len = Math.Min(sectorSize, Math.Max(0, data.Length - srcOffset));
                if (len > 0)
                {
                    Buffer.BlockCopy(data, srcOffset, file, destOffset, len);
                }
                fat[sect] = (i == chain.Length - 1) ? 0xFFFFFFFEu : chain[i + 1];
            }
        }

        private static void WriteDirEntry(byte[] file, int offset, string name, byte objType, uint startSector, uint size)
        {
            byte[] nameBytes = Encoding.Unicode.GetBytes(name + "\0");
            Buffer.BlockCopy(nameBytes, 0, file, offset, nameBytes.Length);
            BitConverter.GetBytes((ushort)nameBytes.Length).CopyTo(file, offset + 64);
            file[offset + 66] = objType;
            BitConverter.GetBytes(startSector).CopyTo(file, offset + 116);
            BitConverter.GetBytes(size).CopyTo(file, offset + 120);
        }
    }
}
