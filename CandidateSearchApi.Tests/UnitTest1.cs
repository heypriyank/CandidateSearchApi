using CandidateSearchApi.Data;
using CandidateSearchApi.Models;
using CandidateSearchApi.Services;
using Moq;

namespace CandidateSearchApi.Tests;

public class CandidateSearchServiceTests
{
    private readonly Mock<ICandidateDataStore> _dataStoreMock;
    private readonly CandidateSearchService _service;

    private static readonly List<Candidate> JohnDoeCandidates = new()
    {
        new Candidate { Id = Guid.NewGuid(), FullName = "John Doe", Email = "john1@example.com", Phone = "555-0001" },
        new Candidate { Id = Guid.NewGuid(), FullName = "John Doe", Email = "john2@example.com", Phone = "555-0002" },
    };

    public CandidateSearchServiceTests()
    {
        _dataStoreMock = new Mock<ICandidateDataStore>();

        var data = new Dictionary<string, List<Candidate>>
        {
            ["john doe"] = JohnDoeCandidates,
            ["jane smith"] = new()
            {
                new Candidate { Id = Guid.NewGuid(), FullName = "Jane Smith", Email = "jane@example.com", Phone = "555-0003" }
            }
        };

        _dataStoreMock.Setup(d => d.CandidatesByName).Returns(data);
        _service = new CandidateSearchService(_dataStoreMock.Object);
    }

    [Fact]
    public void SearchByFullName_ExactMatch_ReturnsMatchingCandidates()
    {
        var results = _service.SearchByFullName("John Doe");

        Assert.Equal(2, results.Count);
        Assert.All(results, c => Assert.Equal("John Doe", c.FullName));
    }

    [Fact]
    public void SearchByFullName_CaseInsensitive_ReturnsMatch()
    {
        var results = _service.SearchByFullName("JOHN DOE");

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void SearchByFullName_MixedCase_ReturnsMatch()
    {
        var results = _service.SearchByFullName("jOhN dOe");

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void SearchByFullName_LeadingTrailingWhitespace_TrimsAndMatches()
    {
        var results = _service.SearchByFullName("  John Doe  ");

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void SearchByFullName_NoMatch_ReturnsEmptyList()
    {
        var results = _service.SearchByFullName("Nonexistent Person");

        Assert.Empty(results);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SearchByFullName_NullOrWhitespace_ReturnsEmptyList(string? input)
    {
        var results = _service.SearchByFullName(input!);

        Assert.Empty(results);
    }

    [Fact]
    public void SearchByFullName_DifferentCandidate_ReturnsSingleResult()
    {
        var results = _service.SearchByFullName("Jane Smith");

        Assert.Single(results);
        Assert.Equal("Jane Smith", results[0].FullName);
    }
}