using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace HDRCalibrate.Dwm
{
    internal enum DwmShaderProfile
    {
        Level10_0,
        Level9_3,
        Level9_1
    }

    internal enum DwmShaderKind
    {
        Alpha,
        Opaque
    }

    internal sealed class DwmTargetShader
    {
        public string ChecksumHex { get; set; }
        public string FunctionName { get; set; }
        public DwmShaderProfile Profile { get; set; }
        public DwmShaderKind Kind { get; set; }
        public bool IsPatchTarget { get; set; }
        public int SlotSize { get; set; }
        public string[] OrderedChunks { get; set; }
    }

    internal sealed class ValidatedDwmShader
    {
        public DwmTargetShader Specification { get; set; }
        public DxbcBlob Blob { get; set; }
        public DxbcBlob Parent { get; set; }
        /// <summary>LIBF position of the export in its parent library.</summary>
        public int FunctionIndex { get; set; }
        /// <summary>
        /// False for an export Windows recompiled: it was recognized by name,
        /// profile, ABI and the four anchored sRGB constants, not by its checksum.
        /// </summary>
        public bool IsKnownChecksum { get; set; }
    }

    internal sealed class DwmShaderManifestValidation
    {
        public IReadOnlyList<DxbcBlob> AllBlobs { get; set; }
        public IReadOnlyList<ValidatedDwmShader> Shaders { get; set; }
        public IReadOnlyList<DxbcBlob> Parents { get; set; }
    }

    /// <summary>One exactly pinned dwmcore.dll: version string as Windows reports it for System32, and whole-file SHA-256.</summary>
    public sealed class VerifiedDwmCoreBuild
    {
        public VerifiedDwmCoreBuild(string version, string sha256)
        {
            Version = version;
            Sha256 = sha256;
        }

        public string Version { get; }
        public string Sha256 { get; }

        public override string ToString() => Version + " / SHA-256 " + Sha256;
    }

    public static class DwmCoreInspector
    {
        /// <summary>
        /// Builds this release was checked against. They are informational only:
        /// compatibility follows the SDR shader manifest below (six export
        /// checksums, slot sizes, chunk order, one library per profile with a
        /// valid container and matching reflection), so a Windows update that
        /// leaves the exports unchanged needs no new HDR Calibrate version. Every build still needs the
        /// supervised 5-second test before Apply, and approvals stay bound to the
        /// exact tested file.
        /// </summary>
        public static readonly IReadOnlyList<VerifiedDwmCoreBuild> VerifiedBuilds = new[]
        {
            new VerifiedDwmCoreBuild("10.0.26100.9278 (WinBuild.160101.0800)",
                "40579ECFA394395677FEC84014C32BA5495F334B6D96C5653FD5CAA129DC1222"),
            // Binary 10.0.26100.9711 (KB5127690); Windows reports the resource
            // version 9949 for System32. All 458 DXBC blobs equal 9278's.
            new VerifiedDwmCoreBuild("10.0.26100.9949 (WinBuild.160101.0800)",
                "32FAD20F0EFE38789E20130881E5F003AD4D8283926546BA22F4FE72E510E932"),
            // Binary 10.0.26100.9974 (KB5132688); System32 still reports 9949.
            // The six exports are byte-identical; their libraries grew to 139/139/107.
            new VerifiedDwmCoreBuild("10.0.26100.9949 (WinBuild.160101.0800)",
                "A3C7441A4B53A302F836A3B9B04EFA343E320E2D0CFFCE730601F89689FB7B48")
        };

        /// <summary>Version and hash must belong to the same checked build.</summary>
        public static bool IsVerifiedBuild(string version, string sha256)
        {
            return VerifiedBuilds.Any(build =>
                string.Equals(build.Version, version, StringComparison.Ordinal)
                && string.Equals(build.Sha256, sha256, StringComparison.OrdinalIgnoreCase));
        }

        private static readonly string[] NativeChunks = { "RDEF", "LFS0", "SHDR", "STAT" };
        private static readonly string[] DownlevelChunks = { "Aon9", "SHDR", "STAT", "RDEF", "LFS0" };

        internal static readonly DwmTargetShader[] AllSdrShaders =
        {
            NewShader("4CDE30EDFF9BEE225DA9465FDF59CD84", D3DCompiler.AlphaFunctionName,
                DwmShaderProfile.Level10_0, DwmShaderKind.Alpha, true,
                1024, NativeChunks),
            NewShader("7042A5DE5C816B2D89D14AD3CCD76569", D3DCompiler.OpaqueFunctionName,
                DwmShaderProfile.Level10_0, DwmShaderKind.Opaque, true,
                896, NativeChunks),
            NewShader("96E6D1589255ECCD1DD7D4DBEC54D285", D3DCompiler.AlphaFunctionName,
                DwmShaderProfile.Level9_3, DwmShaderKind.Alpha, true,
                1412, DownlevelChunks),
            NewShader("2126B037C1A2FBDDE355B6E6DD9CAF3C", D3DCompiler.OpaqueFunctionName,
                DwmShaderProfile.Level9_3, DwmShaderKind.Opaque, true,
                1220, DownlevelChunks),
            NewShader("2C8926FFE229F05D967C72668DC3ADDB", D3DCompiler.AlphaFunctionName,
                DwmShaderProfile.Level9_1, DwmShaderKind.Alpha, true,
                1424, DownlevelChunks),
            NewShader("F693BFBBAF24B3D9366354BE8898A7F5", D3DCompiler.OpaqueFunctionName,
                DwmShaderProfile.Level9_1, DwmShaderKind.Opaque, true,
                1220, DownlevelChunks)
        };

        internal static readonly DwmTargetShader[] Targets =
            AllSdrShaders.Where(shader => shader.IsPatchTarget).ToArray();

        public static string GetSystemDwmCorePath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "dwmcore.dll");
        }

        public static DwmCompatibilityInfo InspectSystem()
        {
            return InspectFile(GetSystemDwmCorePath());
        }

        public static DwmCompatibilityInfo InspectFile(string path)
        {
            var result = new DwmCompatibilityInfo { DwmCorePath = path };
            try
            {
                var fullPath = Path.GetFullPath(path);
                if (!File.Exists(fullPath))
                    throw new FileNotFoundException("dwmcore.dll wurde nicht gefunden.", fullPath);

                result.DwmCorePath = fullPath;
                result.DwmCoreVersion = FileVersionInfo.GetVersionInfo(fullPath).FileVersion;
                var image = File.ReadAllBytes(fullPath);
                result.DwmCoreSha256 = ComputeSha256(image);
                result.IsVerifiedBuild = IsVerifiedBuild(result.DwmCoreVersion, result.DwmCoreSha256);

                DwmShaderManifestValidation validation;
                try
                {
                    validation = ValidateShaderManifest(image);
                }
                catch (InvalidDataException ex)
                {
                    throw new NotSupportedException(
                        "In dieser dwmcore.dll (" + result.DwmCoreVersion + ") wurden die SDR-Shader nicht sicher erkannt: " +
                        ex.Message + " Dieses Windows-Update braucht eine neue HDR-Calibrate-Version.", ex);
                }
                result.TargetShaderCount = Targets.Length;
                result.ValidatedSdrShaderCount = validation.Shaders.Count;
                result.ValidatedParentLibraryCount = validation.Parents.Count;
                result.RecognizedShaderCount = validation.Shaders.Count(shader => !shader.IsKnownChecksum);
                result.IsCompatible = validation.Shaders.Count == AllSdrShaders.Length && validation.Parents.Count == 3;
                result.Reason = !result.IsCompatible
                    ? "Das erwartete DWM-SDR-Shadermanifest ist unvollständig."
                    : result.RecognizedShaderCount > 0
                        ? "Alle sechs DWM-SDR→scRGB-Exporte (FL9.1, FL9.3 und FL10) wurden gefunden. " +
                          result.RecognizedShaderCount + " davon hat Windows neu kompiliert; sie wurden automatisch an Name, Profil, " +
                          "Schnittstelle und den vier sRGB-Konstanten erkannt, sind aber nicht vorab geprüft. " +
                          "Vor dem Anwenden unbedingt 5 Sekunden testen und das Bild prüfen."
                        : "Alle sechs DWM-SDR→scRGB-Exporte (FL9.1, FL9.3 und FL10) in drei Profilbibliotheken wurden per Hash, Struktur und D3D-Reflection als Patchziele validiert." +
                            (result.IsVerifiedBuild
                                ? string.Empty
                                : " Neuer Windows-Build: Die SDR-Shader sind byte-identisch mit dem geprüften Manifest; der überwachte 5-Sekunden-Test vor dem Anwenden ist hier besonders wichtig.");
            }
            catch (Exception ex)
            {
                result.IsCompatible = false;
                result.Reason = ex.Message;
            }
            return result;
        }

        internal static DwmShaderManifestValidation ValidateShaderManifest(byte[] image)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));
            var blobs = DxbcContainer.FindAll(image);
            // Every function blob named like an SDR->scRGB export is a candidate.
            // Exactly one per profile and kind must exist; a known checksum marks it
            // as checked, otherwise it is a recompiled export that must pass the
            // structural, ABI and (in the rewriter) anchored-constant checks.
            var candidateFunctions = blobs
                .Where(blob => !blob.Chunks.Any(chunk => string.Equals(chunk.FourCc, "LIBF", StringComparison.Ordinal))
                    && blob.GetChunk("LFS0") != null
                    && (DxbcContainer.ContainsAscii(image, blob, D3DCompiler.AlphaFunctionName)
                        || DxbcContainer.ContainsAscii(image, blob, D3DCompiler.OpaqueFunctionName)))
                .ToList();
            if (candidateFunctions.Count != AllSdrShaders.Length)
                throw new InvalidDataException(
                    "dwmcore.dll enthält " + candidateFunctions.Count +
                    " statt exakt sechs SDR→scRGB-Funktionsvarianten.");

            var reflections = new Dictionary<int, D3DLibraryInfo>();
            var validated = new List<ValidatedDwmShader>(AllSdrShaders.Length);
            foreach (var match in candidateFunctions)
            {
                if (!DxbcContainer.VerifyChecksum(image, match))
                    throw new InvalidDataException("Die DXBC-Prüfsumme eines SDR-Exports ist ungültig.");
                var kind = DxbcContainer.ContainsAscii(image, match, D3DCompiler.OpaqueFunctionName)
                    ? DwmShaderKind.Opaque : DwmShaderKind.Alpha;
                var functionName = kind == DwmShaderKind.Opaque ? D3DCompiler.OpaqueFunctionName : D3DCompiler.AlphaFunctionName;

                // The library around the export is identified structurally, not by
                // its checksum: Windows updates add or change unrelated functions in
                // it (9974 grew all three by six). Its container and reflection are
                // still verified.
                var parent = FindParentLibrary(blobs, match);
                if (parent == null)
                    throw new InvalidDataException("Der exakte LIBF-Elterncontainer eines SDR-Manifesteintrags fehlt.");
                if (!DxbcContainer.VerifyChecksum(image, parent))
                    throw new InvalidDataException("Die Prüfsumme einer DWM-Shaderbibliothek ist ungültig.");

                var libfChunks = parent.Chunks
                    .Where(chunk => string.Equals(chunk.FourCc, "LIBF", StringComparison.Ordinal)).ToList();
                var functionIndex = libfChunks.FindIndex(chunk =>
                    chunk.DataOffset == match.Offset && chunk.DataSize == match.Size);
                if (functionIndex < 0 || libfChunks.Count(chunk =>
                        chunk.DataOffset == match.Offset && chunk.DataSize == match.Size) != 1)
                    throw new InvalidDataException("Ein DWM-SDR-Export ist nicht genau einmal in seiner Bibliothek verzeichnet.");

                if (!reflections.TryGetValue(parent.Offset, out var library))
                    reflections[parent.Offset] = library = D3DLibraryReflection.Reflect(DxbcContainer.Slice(image, parent));
                if (functionIndex >= library.Functions.Count
                    || !string.Equals(library.Functions[functionIndex].Name, functionName, StringComparison.Ordinal))
                    throw new InvalidDataException("D3D-Reflection meldet an der Position eines SDR-Exports eine andere Funktion.");
                var level = library.Functions[functionIndex].MinFeatureLevel;
                var profile = level == 0xA000u ? DwmShaderProfile.Level10_0
                    : level == 0x9300u ? DwmShaderProfile.Level9_3
                    : level == 0x9100u ? DwmShaderProfile.Level9_1
                    : throw new InvalidDataException("Ein SDR-Export hat ein unbekanntes Feature-Level.");
                var specification = AllSdrShaders.Single(item => item.Profile == profile && item.Kind == kind);
                if (validated.Any(item => item.Specification == specification))
                    throw new InvalidDataException("Ein SDR-Export kommt für dasselbe Profil mehrfach vor.");

                var knownChecksum = string.Equals(DxbcContainer.GetStoredChecksumHex(image, match),
                    specification.ChecksumHex, StringComparison.OrdinalIgnoreCase);
                if (knownChecksum && match.Size != specification.SlotSize)
                    throw new InvalidDataException("Ein SDR-Manifesteintrag besitzt nicht die freigegebene LIBF-Slotgröße.");
                // A recompile may reorder bytes, but not add or drop chunks.
                if (!match.Chunks.Select(chunk => chunk.FourCc).OrderBy(name => name, StringComparer.Ordinal)
                        .SequenceEqual(specification.OrderedChunks.OrderBy(name => name, StringComparer.Ordinal)))
                    throw new InvalidDataException("Ein SDR-Export besitzt nicht die erwarteten DXBC-Chunks.");

                validated.Add(new ValidatedDwmShader
                {
                    Specification = specification,
                    Blob = match,
                    Parent = parent,
                    FunctionIndex = functionIndex,
                    IsKnownChecksum = knownChecksum
                });
            }
            validated = validated.OrderBy(item => Array.IndexOf(AllSdrShaders, item.Specification)).ToList();

            var parents = validated.Select(item => item.Parent)
                .GroupBy(parent => parent.Offset).Select(group => group.First()).ToList();
            if (parents.Count != 3)
                throw new InvalidDataException("Die sechs SDR-Exporte liegen nicht in exakt drei Profilbibliotheken.");

            foreach (var parent in parents)
            {
                var entries = validated.Where(item => item.Parent.Offset == parent.Offset).ToList();
                if (entries.Count != 2 || entries.Select(item => item.Specification.Kind).Distinct().Count() != 2
                    || entries.Select(item => item.Specification.Profile).Distinct().Count() != 1)
                    throw new InvalidDataException("Eine DWM-Profilbibliothek enthält nicht exakt das erwartete Exportpaar.");
                ValidateParentReflection(image, parent, entries);
            }

            return new DwmShaderManifestValidation
            {
                AllBlobs = blobs,
                Shaders = validated,
                Parents = parents
            };
        }

        internal static void ValidateParentReflection(
            byte[] image,
            DxbcBlob parent,
            IEnumerable<ValidatedDwmShader> exports)
        {
            var entries = exports.ToList();
            var library = D3DLibraryReflection.Reflect(DxbcContainer.Slice(image, parent));
            // D3D must see exactly the functions the container lists, so the LIBF
            // position of each export is also its reflected function.
            var libfCount = parent.Chunks.Count(chunk => string.Equals(chunk.FourCc, "LIBF", StringComparison.Ordinal));
            if (library.Functions.Count != libfCount || library.Flags != 0)
                throw new InvalidDataException("D3D-Reflection meldet unerwartete Bibliotheksmetadaten.");
            foreach (var entry in entries)
            {
                if (entry.FunctionIndex < 0 || entry.FunctionIndex >= library.Functions.Count)
                    throw new InvalidDataException("Ein SDR-Funktionsindex liegt außerhalb der reflektierten Bibliothek.");
                ValidateFunctionReflection(library.Functions[entry.FunctionIndex], entry.Specification);
                if (library.Functions.Count(function => string.Equals(function.Name, entry.Specification.FunctionName,
                        StringComparison.Ordinal)) != 1)
                    throw new InvalidDataException("Ein DWM-SDR-Export ist in seiner Bibliothek nicht eindeutig benannt.");
            }
        }

        internal static DxbcBlob FindParentLibrary(IReadOnlyList<DxbcBlob> blobs, DxbcBlob child)
        {
            return blobs
                .Where(candidate => candidate.Offset < child.Offset && candidate.EndOffset >= child.EndOffset)
                .OrderBy(candidate => candidate.Size)
                .FirstOrDefault(candidate => candidate.Chunks.Any(chunk =>
                    string.Equals(chunk.FourCc, "LIBF", StringComparison.Ordinal)
                    && chunk.DataOffset == child.Offset && chunk.DataSize == child.Size));
        }

        internal static IReadOnlyList<DxbcBlob> FindDirectAncestors(
            IReadOnlyList<DxbcBlob> blobs,
            IEnumerable<DxbcBlob> children)
        {
            var frontier = new Queue<DxbcBlob>(children);
            var result = new Dictionary<int, DxbcBlob>();
            while (frontier.Count > 0)
            {
                var child = frontier.Dequeue();
                foreach (var parent in blobs.Where(candidate => candidate.Offset < child.Offset
                    && candidate.Chunks.Any(chunk => chunk.DataOffset == child.Offset && chunk.DataSize == child.Size)))
                {
                    if (result.ContainsKey(parent.Offset)) continue;
                    result[parent.Offset] = parent;
                    frontier.Enqueue(parent);
                }
            }
            return result.Values.OrderBy(blob => blob.Size).ToList();
        }

        private static void ValidateFunctionReflection(D3DFunctionInfo function, DwmTargetShader specification)
        {
            var expectedFeatureLevel = specification.Profile == DwmShaderProfile.Level10_0
                ? 0xA000u : specification.Profile == DwmShaderProfile.Level9_3 ? 0x9300u : 0x9100u;
            var expected10Level9 = specification.Profile != DwmShaderProfile.Level10_0;
            if (!string.Equals(function.Name, specification.FunctionName, StringComparison.Ordinal)
                || function.Version != 0xFFF00040u
                || function.Flags != 0x8100u
                || function.MinFeatureLevel != expectedFeatureLevel
                || function.RequiredFeatureFlags != 0
                || !function.HasReturn
                || function.Has10Level9VertexShader
                || function.Has10Level9PixelShader != expected10Level9
                || function.Parameters == null
                || function.Parameters.Count != 1)
                throw new InvalidDataException("Die reflektierte Profil- oder Funktions-ABI eines DWM-SDR-Exports weicht ab.");

            ValidateParameter(function.Parameters[0], 1, true);
            ValidateParameter(function.ReturnParameter, 2, false);
        }

        private static void ValidateParameter(D3DParameterInfo parameter, int flags, bool input)
        {
            if (parameter == null || parameter.Type != 3 || parameter.Class != 1
                || parameter.Rows != 1 || parameter.Columns != 4
                || parameter.Flags != flags || parameter.InterpolationMode != 0
                || (input && (parameter.FirstInRegister != 0 || parameter.FirstInComponent != 0))
                || (!input && (parameter.FirstOutRegister != 0 || parameter.FirstOutComponent != 0)))
                throw new InvalidDataException("Ein DWM-SDR-Export besitzt nicht exakt die erwartete float4-Parameter-ABI.");
        }

        private static DwmTargetShader NewShader(
            string checksum,
            string functionName,
            DwmShaderProfile profile,
            DwmShaderKind kind,
            bool isPatchTarget,
            int slotSize,
            string[] orderedChunks)
        {
            return new DwmTargetShader
            {
                ChecksumHex = checksum,
                FunctionName = functionName,
                Profile = profile,
                Kind = kind,
                IsPatchTarget = isPatchTarget,
                SlotSize = slotSize,
                OrderedChunks = orderedChunks
            };
        }

        private static string ComputeSha256(byte[] image)
        {
            using (var sha = SHA256.Create())
                return DxbcContainer.ToHex(sha.ComputeHash(image));
        }
    }
}
