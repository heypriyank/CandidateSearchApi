using CandidateSearchApi.Models;

namespace CandidateSearchApi.Services;

public interface ICandidateSearchService
{
    IReadOnlyList<Candidate> SearchByFullName(string fullName);
}
