using CandidateSearchApi.Models;
using CandidateSearchApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CandidateSearchApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateSearchService _searchService;
    private readonly ILogger<CandidatesController> _logger;

    private const int MaxFullNameLength = 200;

    public CandidatesController(ICandidateSearchService searchService, ILogger<CandidatesController> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    /// <summary>
    /// Searches candidates by exact full name match.
    /// </summary>
    /// <param name="fullName">The candidate's full name to search for.</param>
    /// <returns>A list of matching candidates.</returns>
    [HttpGet]
    public IActionResult Search([FromQuery] string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return BadRequest(ApiResponse<object>.Fail("The 'fullName' query parameter is required."));
        }

        if (fullName.Length > MaxFullNameLength)
        {
            return BadRequest(ApiResponse<object>.Fail($"The 'fullName' parameter must not exceed {MaxFullNameLength} characters."));
        }

        _logger.LogInformation("Searching candidates with fullName: {FullName}", fullName);

        var results = _searchService.SearchByFullName(fullName);

        return Ok(ApiResponse<IReadOnlyList<Candidate>>.Ok(results));
    }
}
