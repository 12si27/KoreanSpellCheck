using System.Text.Json;

namespace SubtitleEdit.Plugins.KoreanSpellCheck;

internal enum DictionaryAction { Exclude, Replace }
internal sealed record DictionaryEntry(DictionaryAction Action, string Target, string Replacement = "",
    IssueKind Kind = IssueKind.Spelling, string Reason = "");

internal static class CorrectionDictionary
{
    internal static string SettingsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Subtitle Edit", "KoreanSpellCheck", "dictionary.json");

    internal static List<DictionaryEntry> Defaults() =>
    [
        new(DictionaryAction.Replace, "몇일", "며칠", IssueKind.Spelling, "‘며칠’이 올바른 표기입니다."),
        new(DictionaryAction.Replace, "되요", "돼요", IssueKind.Spelling, "‘되어요’가 줄어든 ‘돼요’가 올바른 표기입니다."),
        new(DictionaryAction.Replace, "됬어", "됐어", IssueKind.Spelling, "‘되었어’가 줄어든 ‘됐어’가 올바른 표기입니다."),
    ];

    internal static List<DictionaryEntry> Load()
    {
        if (!File.Exists(SettingsPath)) return Defaults();
        // A damaged file must not silently restore defaults or overwrite user data.
        return JsonSerializer.Deserialize<List<DictionaryEntry>>(File.ReadAllText(SettingsPath))
            ?? throw new InvalidDataException("Invalid correction dictionary.");
    }

    internal static void Save(IReadOnlyList<DictionaryEntry> entries)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        var temp = SettingsPath + ".tmp";
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, SettingsPath, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    internal static List<Candidate> Apply(string text, IReadOnlyList<Morpheme> tokens,
        IEnumerable<Candidate> existing, IReadOnlyList<DictionaryEntry> entries)
    {
        var excluded = entries.Where(e => e.Action == DictionaryAction.Exclude && !string.IsNullOrEmpty(e.Target))
            .SelectMany(e => Matches(text, e.Target).Select(start => new TextRange(start, e.Target.Length))).ToList();
        bool Blocked(TextRange r) => excluded.Any(x => r.Length == 0
            ? r.Start >= x.Start && r.Start <= x.End : r.Start < x.End && x.Start < r.End);
        var added = new List<Candidate>();
        foreach (var entry in entries.Where(e => e.Action == DictionaryAction.Replace &&
                     !string.IsNullOrEmpty(e.Target) && !string.IsNullOrEmpty(e.Replacement)))
        {
            foreach (var start in Matches(text, entry.Target))
            {
                var range = new TextRange(start, entry.Target.Length);
                // Start at an expression boundary; allow an analyzed particle or ending after it.
                if (start > 0 && char.IsLetterOrDigit(text[start - 1])) continue;
                if (range.End < text.Length && char.IsLetterOrDigit(text[range.End]) &&
                    !tokens.Any(t => t.Start == range.End && (t.Tag.StartsWith('J') || t.Tag.StartsWith('E') || t.Tag == "VCP"))) continue;
                if (Blocked(range) || added.Any(c => c.Range.ConflictsWith(range))) continue;
                added.Add(new Candidate("dictionary.replace", entry.Kind, range, entry.Replacement,
                    SuggestionReason.Dictionary, null, entry.Reason));
            }
        }
        return added.Concat(existing.Where(c => !Blocked(c.Range) && !added.Any(a => a.Range.ConflictsWith(c.Range)))).ToList();
    }

    private static IEnumerable<int> Matches(string text, string target)
    {
        for (var index = 0; index <= text.Length - target.Length;)
        {
            var found = text.IndexOf(target, index, StringComparison.Ordinal);
            if (found < 0) yield break;
            yield return found;
            index = found + 1;
        }
    }
}
