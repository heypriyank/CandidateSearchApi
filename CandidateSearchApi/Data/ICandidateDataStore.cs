using CandidateSearchApi.Models;

namespace CandidateSearchApi.Data;

public interface ICandidateDataStore
{
    IReadOnlyDictionary<string, List<Candidate>> CandidatesByName { get; }
}
