using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Server_Console.Database_Tool
{
    public enum SafetyAreaFormat
    {
        Empty,
        ModelA,
        ModelB,
        ModelC,
        Mixed,
        Unknown
    }

    public class SafetyAreaDiagnostic
    {
        public string File { get; set; } = "";
        public int RecordIndex { get; set; } = -1;
        public string Severity { get; set; } = "";
        public string Code { get; set; } = "";
        public string Message { get; set; } = "";
    }

    public class SafetyAreaRecord
    {
        public int Index { get; set; }
        public SafetyAreaFormat Format { get; set; }
        public JObject Data { get; set; } = new JObject();
    }

    public class SafetyAreaFile
    {
        public string FileName { get; set; } = "";
        public string FullPath { get; set; } = "";
        public SafetyAreaFormat Format { get; set; }

        public List<SafetyAreaRecord> Records { get; set; }
            = new List<SafetyAreaRecord>();
    }

    public class SafetyAreaLoadResult
    {
        public Dictionary<string, SafetyAreaFile> Files { get; set; }
            = new Dictionary<string, SafetyAreaFile>(
                StringComparer.OrdinalIgnoreCase);

        public List<SafetyAreaDiagnostic> Diagnostics { get; set; }
            = new List<SafetyAreaDiagnostic>();

        public int TotalFiles => Files.Count;

        public int TotalRecords =>
            Files.Values.Sum(f => f.Records.Count);

        public int ErrorCount =>
            Diagnostics.Count(d => d.Severity == "ERROR");
    }

    public static class SafetyAreaLoader
    {
        public static SafetyAreaLoadResult LoadAll(
            string directoryPath)
        {
            var result = new SafetyAreaLoadResult();

            if (!Directory.Exists(directoryPath))
            {
                AddDiagnostic(
                    result,
                    directoryPath,
                    -1,
                    "ERROR",
                    "DIRECTORY_NOT_FOUND",
                    "SafetyArea directory does not exist.");

                return result;
            }

            var files = Directory.GetFiles(
                directoryPath,
                "*.json",
                SearchOption.TopDirectoryOnly);

            foreach (var file in files.OrderBy(f => f))
            {
                LoadFile(file, result);
            }

            return result;
        }

        private static void LoadFile(
            string filePath,
            SafetyAreaLoadResult result)
        {
            string fileName = Path.GetFileName(filePath);

            try
            {
                string content = File.ReadAllText(filePath);

                JToken token = JToken.Parse(content);

                if (token is not JArray array)
                {
                    AddDiagnostic(
                        result,
                        fileName,
                        -1,
                        "ERROR",
                        "INVALID_ROOT",
                        "Expected JSON array.");

                    return;
                }

                var loadedFile = new SafetyAreaFile
                {
                    FileName = fileName,
                    FullPath = filePath
                };

                if (array.Count == 0)
                {
                    loadedFile.Format = SafetyAreaFormat.Empty;
                    result.Files[fileName] = loadedFile;
                    return;
                }

                var formats = new HashSet<SafetyAreaFormat>();

                for (int index = 0; index < array.Count; index++)
                {
                    if (array[index] is not JObject record)
                    {
                        AddDiagnostic(
                            result,
                            fileName,
                            index,
                            "ERROR",
                            "INVALID_RECORD",
                            "Record is not a JSON object.");

                        continue;
                    }

                    SafetyAreaFormat format =
                        DetectFormat(record);

                    formats.Add(format);

                    loadedFile.Records.Add(
                        new SafetyAreaRecord
                        {
                            Index = index,
                            Format = format,
                            Data = (JObject)record.DeepClone()
                        });

                    if (format == SafetyAreaFormat.Unknown ||
                        format == SafetyAreaFormat.Mixed)
                    {
                        AddDiagnostic(
                            result,
                            fileName,
                            index,
                            "WARNING",
                            "UNRECOGNIZED_FORMAT",
                            $"Detected format: {format}");
                    }
                }

                loadedFile.Format =
                    formats.Count == 1
                        ? formats.First()
                        : formats.Count > 1
                            ? SafetyAreaFormat.Mixed
                            : SafetyAreaFormat.Unknown;

                result.Files[fileName] = loadedFile;
            }
            catch (JsonException ex)
            {
                AddDiagnostic(
                    result,
                    fileName,
                    -1,
                    "ERROR",
                    "JSON_PARSE_ERROR",
                    ex.Message);
            }
            catch (IOException ex)
            {
                AddDiagnostic(
                    result,
                    fileName,
                    -1,
                    "ERROR",
                    "FILE_READ_ERROR",
                    ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                AddDiagnostic(
                    result,
                    fileName,
                    -1,
                    "ERROR",
                    "ACCESS_DENIED",
                    ex.Message);
            }
        }

        public static SafetyAreaFormat DetectFormat(
            JObject record)
        {
            bool modelA =
                record.ContainsKey("SafetyArea") ||
                record.ContainsKey("SafetyAreas") ||
                record.ContainsKey("StageID");

            bool modelB =
                record.ContainsKey("Class") ||
                record.ContainsKey("Properties") ||
                record.ContainsKey("Rows") ||
                record.ContainsKey("Type");

            bool modelC =
                record.ContainsKey("Location") ||
                record.ContainsKey("WarpCoordinate") ||
                record.ContainsKey("ActiveRadius") ||
                record.ContainsKey("UniqueID");

            int matches =
                (modelA ? 1 : 0) +
                (modelB ? 1 : 0) +
                (modelC ? 1 : 0);

            if (matches > 1)
                return SafetyAreaFormat.Mixed;

            if (modelA)
                return SafetyAreaFormat.ModelA;

            if (modelB)
                return SafetyAreaFormat.ModelB;

            if (modelC)
                return SafetyAreaFormat.ModelC;

            return SafetyAreaFormat.Unknown;
        }

        public static bool TryReadCoordinate(
            JToken? token,
            out (double X, double Y, double Z) coordinate)
        {
            coordinate = default;

            if (token is JObject obj)
            {
                return TryGetNumber(obj["X"], out double x) &&
                       TryGetNumber(obj["Y"], out double y) &&
                       TryGetNumber(obj["Z"], out double z) &&
                       Assign(x, y, z, out coordinate);
            }

            if (token?.Type == JTokenType.String)
            {
                string text = token.Value<string>() ?? "";

                var match = System.Text.RegularExpressions.Regex.Match(
                    text,
                    @"^\s*\(\s*X\s*=\s*([^,]+),\s*Y\s*=\s*([^,]+),\s*Z\s*=\s*([^)]+)\)\s*$");

                if (!match.Success)
                    return false;

                return TryParseNumber(match.Groups[1].Value, out double x) &&
                       TryParseNumber(match.Groups[2].Value, out double y) &&
                       TryParseNumber(match.Groups[3].Value, out double z) &&
                       Assign(x, y, z, out coordinate);
            }

            return false;
        }

        private static bool TryGetNumber(
            JToken? token,
            out double value)
        {
            value = 0;

            if (token == null ||
                (token.Type != JTokenType.Integer &&
                 token.Type != JTokenType.Float))
                return false;

            return TryParseNumber(
                token.ToString(),
                out value);
        }

        private static bool TryParseNumber(
            string text,
            out double value)
        {
            return double.TryParse(
                       text.Trim(),
                       NumberStyles.Float,
                       CultureInfo.InvariantCulture,
                       out value)
                   && !double.IsNaN(value)
                   && !double.IsInfinity(value);
        }

        private static bool Assign(
            double x,
            double y,
            double z,
            out (double X, double Y, double Z) coordinate)
        {
            coordinate = (x, y, z);
            return true;
        }

        private static void AddDiagnostic(
            SafetyAreaLoadResult result,
            string file,
            int index,
            string severity,
            string code,
            string message)
        {
            result.Diagnostics.Add(
                new SafetyAreaDiagnostic
                {
                    File = file,
                    RecordIndex = index,
                    Severity = severity,
                    Code = code,
                    Message = message
                });
        }
    }
}
