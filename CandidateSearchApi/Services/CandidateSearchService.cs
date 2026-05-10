using CandidateSearchApi.Data;
using CandidateSearchApi.Models;

namespace CandidateSearchApi.Services;

/// <summary>
/// Performs candidate lookups using a hash-based dictionary for O(1) exact-match searches.
/// In production with 1 billion candidates, this would be backed by an indexed database column;
/// the dictionary simulates that constant-time lookup behavior.
/// </summary>
public class CandidateSearchService : ICandidateSearchService
{
    private readonly ICandidateDataStore _dataStore;

    public CandidateSearchService(ICandidateDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public IReadOnlyList<Candidate> SearchByFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return Array.Empty<Candidate>();

        var normalizedName = fullName.Trim().ToLowerInvariant();

        if (_dataStore.CandidatesByName.TryGetValue(normalizedName, out var candidates))
            return candidates;

        return Array.Empty<Candidate>();
    }
}
