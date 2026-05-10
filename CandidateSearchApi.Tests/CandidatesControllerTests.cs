using CandidateSearchApi.Controllers;
using CandidateSearchApi.Models;
using CandidateSearchApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace CandidateSearchApi.Tests;

public class CandidatesControllerTests
{
    private readonly Mock<ICandidateSearchService> _searchServiceMock;
    private readonly CandidatesController _controller;

    public CandidatesControllerTests()
    {
        _searchServiceMock = new Mock<ICandidateSearchService>();
        var loggerMock = new Mock<ILogger<CandidatesController>>();
        _controller = new CandidatesController(_searchServiceMock.Object, loggerMock.Object);
    }

    [Fact]
    public void Search_ValidFullName_ReturnsOkWithResults()
    {
        var candidates = new List<Candidate>
        {
            new() { Id = Guid.NewGuid(), FullName = "John Doe", Email = "john@example.com", Phone = "555-0001" }
        };
        _searchServiceMock.Setup(s => s.SearchByFullName("John Doe")).Returns(candidates);

        var result = _controller.Search("John Doe") as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        var response = result.Value as ApiResponse<IReadOnlyList<Candidate>>;
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Single(response.Data!);
    }

    [Fact]
    public void Search_NoMatchFound_ReturnsOkWithEmptyList()
    {
        _searchServiceMock.Setup(s => s.SearchByFullName("Nobody")).Returns(Array.Empty<Candidate>());

        var result = _controller.Search("Nobody") as OkObjectResult;

        Assert.NotNull(result);
        var response = result.Value as ApiResponse<IReadOnlyList<Candidate>>;
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Empty(response.Data!);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Search_MissingOrEmptyFullName_ReturnsBadRequest(string? fullName)
    {
        var result = _controller.Search(fullName) as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public void Search_FullNameExceedsMaxLength_ReturnsBadRequest()
    {
        var longName = new string('A', 201);

        var result = _controller.Search(longName) as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public void Search_FullNameAtMaxLength_ReturnsOk()
    {
        var name = new string('A', 200);
        _searchServiceMock.Setup(s => s.SearchByFullName(name)).Returns(Array.Empty<Candidate>());

        var result = _controller.Search(name) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
    }
}
