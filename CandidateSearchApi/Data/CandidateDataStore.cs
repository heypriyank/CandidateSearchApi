using CandidateSearchApi.Models;

namespace CandidateSearchApi.Data;

/// <summary>
/// In-memory candidate data store seeded with sample data.
/// In production, this would be replaced with a database-backed implementation
/// using an indexed column on FullName for O(1) lookups.
/// </summary>
public class CandidateDataStore : ICandidateDataStore
{
    public IReadOnlyDictionary<string, List<Candidate>> CandidatesByName { get; }

    public CandidateDataStore()
    {
        var candidates = GenerateSeedData();
        var dict = new Dictionary<string, List<Candidate>>(StringComparer.OrdinalIgnoreCase);

        foreach (var candidate in candidates)
        {
            var key = candidate.FullName.Trim().ToLowerInvariant();
            if (!dict.TryGetValue(key, out var list))
            {
                list = new List<Candidate>();
                dict[key] = list;
            }
            list.Add(candidate);
        }

        CandidatesByName = dict;
    }

    private static List<Candidate> GenerateSeedData()
    {
        return new List<Candidate>
        {
            new() { Id = Guid.NewGuid(), FullName = "John Doe", Email = "john.doe@example.com", Phone = "555-0101" },
            new() { Id = Guid.NewGuid(), FullName = "John Doe", Email = "johndoe2@example.com", Phone = "555-0102" },
            new() { Id = Guid.NewGuid(), FullName = "Jane Smith", Email = "jane.smith@example.com", Phone = "555-0201" },
            new() { Id = Guid.NewGuid(), FullName = "Alice Johnson", Email = "alice.j@example.com", Phone = "555-0301" },
            new() { Id = Guid.NewGuid(), FullName = "Bob Williams", Email = "bob.w@example.com", Phone = "555-0401" },
            new() { Id = Guid.NewGuid(), FullName = "Charlie Brown", Email = "charlie.b@example.com", Phone = "555-0501" },
            new() { Id = Guid.NewGuid(), FullName = "Diana Prince", Email = "diana.p@example.com", Phone = "555-0601" },
            new() { Id = Guid.NewGuid(), FullName = "Eve Martinez", Email = "eve.m@example.com", Phone = "555-0701" },
            new() { Id = Guid.NewGuid(), FullName = "Frank Garcia", Email = "frank.g@example.com", Phone = "555-0801" },
            new() { Id = Guid.NewGuid(), FullName = "Grace Lee", Email = "grace.l@example.com", Phone = "555-0901" },
            new() { Id = Guid.NewGuid(), FullName = "Hank Patel", Email = "hank.p@example.com", Phone = "555-1001" },
        };
    }
}
