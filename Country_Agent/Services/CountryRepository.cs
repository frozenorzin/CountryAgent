using System.Text;
using System.Text.RegularExpressions;
using Country_Agent.Models;

namespace Country_Agent.Services;

public sealed class CsvCountryRepository(IHostEnvironment env) : ICountryRepository
{
    private readonly string _csvPath = Path.Combine(env.ContentRootPath, "Data", "countries.csv");

    public async Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken ct)
    {
        if (!File.Exists(_csvPath))
            throw new FileNotFoundException("Country data file was not found.", _csvPath);

        var lines = await File.ReadAllLinesAsync(_csvPath, ct);
        if (lines.Length == 0)
            throw new InvalidDataException("Country data file is empty.");

        var countries = new List<Country>();
        for (var index = 1; index < lines.Length; index++)
        {
            if (string.IsNullOrWhiteSpace(lines[index]))
                continue;

            var fields = SplitCsvLine(lines[index]);
            if (fields.Count != 6 || !int.TryParse(fields[0], out var serialNumber)
                || string.IsNullOrWhiteSpace(fields[1]) || string.IsNullOrWhiteSpace(fields[2]))
            {
                throw new InvalidDataException($"Country data row {index + 1} is malformed.");
            }

            countries.Add(new Country
            {
                SerialNumber = serialNumber,
                CountryId = fields[1].Trim().ToUpperInvariant(),
                CountryName = fields[2].Trim(),
                DescriptionShort = fields[3].Trim(),
                GeneralTemperature = fields[4].Trim(),
                GeneralClimate = fields[5].Trim()
            });
        }

        return countries;
    }

    public async Task<IReadOnlyList<Country>> SearchAsync(string? search, int maxResults, CancellationToken ct)
    {
        var countries = await GetAllAsync(ct);
        if (string.IsNullOrWhiteSpace(search))
            return countries.Take(maxResults).ToList();

        return countries
            .Where(country => GetSearchableText(country).Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
            .Take(maxResults)
            .ToList();
    }

    public async Task<IReadOnlyList<Country>> RecommendAsync(string prompt, int maxResults, CancellationToken ct)
    {
        var terms = Regex.Matches(prompt.ToLowerInvariant(), @"[\p{L}\p{N}]+")
            .Select(match => match.Value)
            .Where(term => term.Length > 2 && !StopWords.Contains(term))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var countries = await GetAllAsync(ct);

        return countries
            .Select(country =>
            {
                var searchableText = GetSearchableText(country).ToLowerInvariant();
                var score = terms.Sum(term => ExpandTerm(term).Any(searchableText.Contains) ? 1 : 0);
                return (Country: country, Score: score);
            })
            .Where(item => item.Score > 0)
            .OrderByDescending(item => item.Score)
            .ThenBy(item => item.Country.SerialNumber)
            .Take(maxResults)
            .Select(item => item.Country)
            .ToList();
    }

    private static readonly HashSet<string> StopWords = new(StringComparer.Ordinal)
    {
        "and", "are", "for", "from", "find", "give", "have", "into", "looking", "please", "that", "the", "there", "this", "with", "you", "your", "country", "countries"
    };

    private static IEnumerable<string> ExpandTerm(string term) => term switch
    {
        "warm" or "hot" or "sunny" => [term, "tropical", "subtropical", "25c", "24c"],
        "cold" or "cool" => [term, "subarctic", "subpolar", "iceland", "0c"],
        "cheap" or "budget" or "affordable" or "inexpensive" => [term, "affordable", "low costs", "lower daily costs"],
        "safe" or "safety" => [term, "safety"],
        "remote" or "digital" or "work" => [term, "remote work"],
        _ => [term]
    };

    private static string GetSearchableText(Country country) =>
        $"{country.CountryId} {country.CountryName} {country.DescriptionShort} {country.GeneralTemperature} {country.GeneralClimate}";

    private static List<string> SplitCsvLine(string line)
    {
        var fields = new List<string>();
        var value = new StringBuilder();
        var inQuotes = false;

        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];
            if (character == '"')
            {
                if (inQuotes && index + 1 < line.Length && line[index + 1] == '"')
                {
                    value.Append('"');
                    index++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (character == ',' && !inQuotes)
            {
                fields.Add(value.ToString());
                value.Clear();
            }
            else
            {
                value.Append(character);
            }
        }

        if (inQuotes)
            throw new InvalidDataException("Country data contains an unterminated quoted field.");

        fields.Add(value.ToString());
        return fields;
    }
}