namespace WikiTest.Utils;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class TextNormalizer
{
    private static readonly Regex WordRegex = new Regex("[A-Za-z0-9']+", RegexOptions.Compiled);

    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        // Lowercase, remove diacritics, collapse whitespace
        var lower = input.ToLowerInvariant();
        var decomp = lower.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in decomp)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (uc != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        }
        var stripped = sb.ToString().Normalize(NormalizationForm.FormC);
        stripped = Regex.Replace(stripped, @"[^a-z0-9'\s]+", " ");
        stripped = Regex.Replace(stripped, @"\s+", " ").Trim();
        return stripped;
    }

    public static HashSet<string> UniqueWords(string normalized)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match m in WordRegex.Matches(normalized))
        {
            var w = m.Value.Trim('\'');
            if (!string.IsNullOrEmpty(w)) set.Add(w);
        }
        return set;
    }
}

