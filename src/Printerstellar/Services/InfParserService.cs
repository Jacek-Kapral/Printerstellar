using System.Text.RegularExpressions;

namespace Printerstellar.Services;

public class InfParserService
{
    private static readonly Regex QuotedStringRegex = new Regex("\"([^\"]+)\"", RegexOptions.Compiled);

    /// <summary>
    /// Parses an INF file and returns the list of printer model names.
    /// </summary>
    public IReadOnlyList<string> GetPrinterModels(string infPath)
    {
        if (string.IsNullOrWhiteSpace(infPath) || !File.Exists(infPath))
            return Array.Empty<string>();

        var lines = File.ReadAllLines(infPath);
        var models = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 1. Znajdź sekcję [Manufacturer]
        var manufacturerLineIndex = FindSection(lines, "Manufacturer");
        if (manufacturerLineIndex < 0)
            return Array.Empty<string>();

        // 2. Zbierz nazwy sekcji modeli (np. "TestModels")
        var modelSectionNames = new List<string>();
        for (var i = manufacturerLineIndex + 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.StartsWith("[")) break;
            if (string.IsNullOrEmpty(line) || line.StartsWith(";")) continue;

            var eq = line.IndexOf('=');
            if (eq < 0) continue;

            var rhs = line.Substring(eq + 1).Trim();
            var firstToken = rhs.Split(',')[0].Trim();
            if (!string.IsNullOrEmpty(firstToken))
                modelSectionNames.Add(firstToken);
        }

        // 3. Dla każdej sekcji modeli — znajdź wszystkie warianty ([TestModels],
        //    [TestModels.NTamd64], [TestModels.NTx86], itd.) i wyciągnij nazwy z cudzysłowów
        foreach (var sectionName in modelSectionNames)
        {
            foreach (var sectionLine in FindSectionsByPrefix(lines, sectionName))
            {
                for (var i = sectionLine + 1; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();
                    if (line.StartsWith("[")) break;
                    if (string.IsNullOrEmpty(line) || line.StartsWith(";")) continue;

                    var match = QuotedStringRegex.Match(line);
                    if (match.Success)
                    {
                        var modelName = match.Groups[1].Value.Trim();
                        if (seen.Add(modelName))
                            models.Add(modelName);
                    }
                }
            }
        }

        return models;
    }

    private static int FindSection(string[] lines, string sectionName)
    {
        var header = $"[{sectionName}]";
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Equals(header, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }

    private static IEnumerable<int> FindSectionsByPrefix(string[] lines, string sectionPrefix)
    {
        var prefixWithDot = $"[{sectionPrefix}.";
        var exactHeader = $"[{sectionPrefix}]";
        for (var i = 0; i < lines.Length; i++)
        {
            var trimmed = lines[i].Trim();
            if (trimmed.Equals(exactHeader, StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith(prefixWithDot, StringComparison.OrdinalIgnoreCase))
            {
                yield return i;
            }
        }
    }
}