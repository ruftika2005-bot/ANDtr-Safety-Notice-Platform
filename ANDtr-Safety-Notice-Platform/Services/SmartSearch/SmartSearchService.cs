using ANDtr_Safety_Notice_Platform.Models.SmartSearch;

namespace ANDtr_Safety_Notice_Platform.Services.SmartSearch;

public sealed class SmartSearchService
{
    public List<string> GetSuggestions(string? term, SmartSearchData data)
    {
        if (string.IsNullOrWhiteSpace(term)) return new();
        var candidates = data.Notices.SelectMany(n => new[] { n.Title, n.Manufacturer, n.EquipmentType, n.Summary })
            .Concat(data.Synonyms.SelectMany(s => new[] { s.Term }.Concat(s.SimilarTerms)))
            .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase);
        return candidates.Select(x => new { Value=x, Score=Score(term.Trim(), x) })
            .Where(x => x.Score > 0).OrderByDescending(x => x.Score).Take(7)
            .Select(x => x.Value).ToList();
    }

    public List<SmartSearchResult> Search(string term, bool includeSimilar, SmartSearchData data)
    {
        var terms = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { term.Trim() };
        if (includeSimilar)
        {
            foreach (var syn in data.Synonyms)
            {
                var all = new[] { syn.Term }.Concat(syn.SimilarTerms);
                if (all.Any(x => x.Contains(term, StringComparison.OrdinalIgnoreCase) || term.Contains(x, StringComparison.OrdinalIgnoreCase) || Distance(term.ToLowerInvariant(), x.ToLowerInvariant()) <= 2))
                {
                    terms.Add(syn.Term);
                    foreach (var similar in syn.SimilarTerms) terms.Add(similar);
                }
            }
        }

        var results = new List<SmartSearchResult>();
        foreach (var notice in data.Notices)
        {
            var fields = new[] { notice.Title, notice.Manufacturer, notice.EquipmentType, notice.Summary, notice.Description };
            var matched = terms.FirstOrDefault(t => fields.Any(f => f.Contains(t, StringComparison.OrdinalIgnoreCase)));
            if (matched != null)
            {
                results.Add(new() { Notice=notice, MatchReason=matched.Equals(term, StringComparison.OrdinalIgnoreCase) ? $"Matched search term: {term}" : $"Matched similar term: {matched}" });
                continue;
            }

            var words = fields.SelectMany(f => f.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            var distance = words.Select(w => Distance(term.ToLowerInvariant(), w.ToLowerInvariant())).DefaultIfEmpty(int.MaxValue).Min();
            if (distance <= Math.Max(1, term.Length / 4))
                results.Add(new() { Notice=notice, MatchReason="Possible spelling match (typo-tolerant search)" });
        }
        return results.OrderBy(r => r.Notice.Severity == "Critical" ? 0 : r.Notice.Severity == "High" ? 1 : 2)
            .ThenByDescending(r => r.Notice.DatePublished).ToList();
    }

    public string? GetDidYouMean(string? term, SmartSearchData data)
    {
        if (string.IsNullOrWhiteSpace(term)) return null;
        var candidates = data.Synonyms.SelectMany(s => new[] { s.Term }.Concat(s.SimilarTerms))
            .Concat(data.Notices.SelectMany(n => new[] { n.Title, n.EquipmentType })).Distinct(StringComparer.OrdinalIgnoreCase);
        var best = candidates.Select(x => new { Value=x, Distance=Distance(term.Trim().ToLowerInvariant(), x.ToLowerInvariant()) })
            .OrderBy(x => x.Distance).FirstOrDefault();
        return best != null && best.Distance > 0 && best.Distance <= Math.Max(1, term.Trim().Length / 3) ? best.Value : null;
    }

    private static int Score(string query, string candidate)
    {
        if (candidate.StartsWith(query, StringComparison.OrdinalIgnoreCase)) return 100 - candidate.Length;
        if (candidate.Contains(query, StringComparison.OrdinalIgnoreCase)) return 70 - candidate.Length;
        var d = Distance(query.ToLowerInvariant(), candidate.ToLowerInvariant());
        return d <= Math.Max(1, query.Length / 3) ? 40 - d : 0;
    }

    private static int Distance(string a, string b)
    {
        var row = Enumerable.Range(0, b.Length + 1).ToArray();
        for (var i=1; i<=a.Length; i++)
        {
            var diagonal = row[0]; row[0] = i;
            for (var j=1; j<=b.Length; j++)
            {
                var old = row[j];
                row[j] = Math.Min(Math.Min(row[j] + 1, row[j-1] + 1), diagonal + (a[i-1] == b[j-1] ? 0 : 1));
                diagonal = old;
            }
        }
        return row[b.Length];
    }
}
