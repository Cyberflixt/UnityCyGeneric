using System;
using System.Globalization;
using System.Text;

public static class SearchScorer
{
    public static double ScoreByQuery(string itemName, string query)
    {
        if (string.IsNullOrWhiteSpace(itemName) || string.IsNullOrWhiteSpace(query))
            return 0.0;

        string normName = Normalize(itemName);
        string normQuery = Normalize(query);

        if (string.IsNullOrEmpty(normName) || string.IsNullOrEmpty(normQuery))
            return 0.0;

        // 1. Exact match
        if (normName == normQuery)
            return 1.0;

        // 2. Prefix match (strong signal for autocomplete / item lookup)
        double prefixScore = normName.StartsWith(normQuery, StringComparison.Ordinal)
            ? 0.85 + 0.10 * ((double)normQuery.Length / normName.Length)
            : 0.0;

        // 3. Substring match
        double substringScore = normName.Contains(normQuery, StringComparison.Ordinal)
            ? 0.70 + 0.10 * ((double)normQuery.Length / normName.Length)
            : 0.0;

        // 4. Token (word-level) match — handles out-of-order words & partial terms
        string[] nameTokens = normName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string[] queryTokens = normQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        double tokenScore = ComputeTokenScore(nameTokens, queryTokens);

        // 5. Character similarity (typo tolerance via Levenshtein distance)
        int distance = LevenshteinDistance(normName, normQuery);
        int maxLen = Math.Max(normName.Length, normQuery.Length);
        double editSimilarity = maxLen > 0 ? 1.0 - ((double)distance / maxLen) : 0.0;
        double typoScore = editSimilarity * 0.65;

        // Blend the strongest signals so multi-word and typo matches both score fairly
        double bestPhraseOrEdit = Math.Max(Math.Max(prefixScore, substringScore), typoScore);
        double combined = Math.Max(bestPhraseOrEdit, tokenScore * 0.85 + editSimilarity * 0.15);

        return Math.Clamp(Math.Round(combined, 4), 0.0, 0.9999);
    }

    private static double ComputeTokenScore(string[] nameTokens, string[] queryTokens)
    {
        if (queryTokens.Length == 0 || nameTokens.Length == 0)
            return 0.0;

        double matchedWeight = 0.0;

        foreach (string qToken in queryTokens)
        {
            double bestForToken = 0.0;

            foreach (string nToken in nameTokens)
            {
                if (nToken == qToken)
                {
                    bestForToken = Math.Max(bestForToken, 1.0);
                }
                else if (nToken.StartsWith(qToken, StringComparison.Ordinal))
                {
                    bestForToken = Math.Max(bestForToken, 0.85 * ((double)qToken.Length / nToken.Length) + 0.15);
                }
                else if (nToken.Contains(qToken, StringComparison.Ordinal))
                {
                    bestForToken = Math.Max(bestForToken, 0.70 * ((double)qToken.Length / nToken.Length));
                }
                else if (qToken.Length >= 3)
                {
                    int dist = LevenshteinDistance(nToken, qToken);
                    int len = Math.Max(nToken.Length, qToken.Length);
                    double sim = 1.0 - ((double)dist / len);
                    if (sim >= 0.6)
                        bestForToken = Math.Max(bestForToken, sim * 0.75);
                }
            }

            matchedWeight += bestForToken;
        }

        double coverage = matchedWeight / queryTokens.Length;
        double lengthPenalty = (double)Math.Min(queryTokens.Length, nameTokens.Length) / nameTokens.Length;

        // Slight bonus when extra words in itemName don't drown out a short exact query
        return coverage * (0.80 + 0.20 * lengthPenalty);
    }

    private static string Normalize(string input)
    {
        string lower = input.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(lower.Length);
        bool prevSpace = true;

        foreach (char c in lower)
        {
            UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category == UnicodeCategory.NonSpacingMark)
                continue; // Strip accents (e.g., é -> e)

            if (char.IsLetterOrDigit(c))
            {
                sb.Append(c);
                prevSpace = false;
            }
            else if (!prevSpace)
            {
                sb.Append(' ');
                prevSpace = true;
            }
        }

        return sb.ToString().Trim();
    }

    private static int LevenshteinDistance(string a, string b)
    {
        if (a == b) return 0;
        if (a.Length == 0) return b.Length;
        if (b.Length == 0) return a.Length;

        int[] prev = new int[b.Length + 1];
        int[] curr = new int[b.Length + 1];

        for (int j = 0; j <= b.Length; j++)
            prev[j] = j;

        for (int i = 1; i <= a.Length; i++)
        {
            curr[0] = i;
            for (int j = 1; j <= b.Length; j++)
            {
                int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                curr[j] = Math.Min(
                    Math.Min(curr[j - 1] + 1, prev[j] + 1),
                    prev[j - 1] + cost);
            }

            (prev, curr) = (curr, prev);
        }

        return prev[b.Length];
    }
}