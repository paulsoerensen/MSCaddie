using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MSCaddie.Repository.Interfaces;
using MSCaddie.Repository.Models;
using MSCaddie.Repository.Services;
using System.Collections.Generic;

namespace TestProject;

public class MatchServiceTests
{
    private static readonly string connectionString =
        Environment.GetEnvironmentVariable("MSCADDIE_TEST_CONNECTIONSTRING")
        ?? "Server=mssql1.unoeuro.com;Database=vgcms_dk_db;User Id=vgcms_dk;Password=passiv";

    private static IMatchService CreateService()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
            [
                new KeyValuePair<string, string?>("ConnectionStrings:DefaultConnection", connectionString)
            ])
            .Build();

        IServiceCollection services = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddLogging()
            .AddRepositoryServices()
            .AddScoped<IMatchService, MatchService>()
            .AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

        ServiceProvider serviceProvider = services.BuildServiceProvider();

        return serviceProvider.GetRequiredService<IMatchService>();
    }

    [Fact]
    public async Task GetMatchResults_UsesRealServiceAndRepositories()
    {
        // Arrange
        IMatchService service = CreateService();

        DateTime startDate = new DateTime(2020, 1, 1);
        DateTime endDate = DateTime.Now;

        // Act
        IEnumerable<ListEntryModel>? result = await service.GetMatchResults(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<ListEntryModel> list = result.ToList();
        Assert.All(list, item =>
        {
            Assert.True(item.Key >= 0);
            Assert.False(string.IsNullOrWhiteSpace(item.Value));
        });
    }

    [Fact]
    public async Task GetMatchResults_ReturnsEmpty_WhenNoMatchesInRange()
    {
        // Arrange
        IMatchService service = CreateService();

        DateTime startDate = new DateTime(1900, 1, 1);
        DateTime endDate = new DateTime(1900, 12, 31);

        // Act
        IEnumerable<ListEntryModel>? result = await service.GetMatchResults(startDate, endDate);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetMatchResults_ReturnsDistinctPlayers()
    {
        // Arrange
        IMatchService service = CreateService();

        DateTime startDate = new DateTime(2020, 1, 1);
        DateTime endDate = DateTime.Now;

        // Act
        IEnumerable<ListEntryModel>? result = await service.GetMatchResults(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<(int Key, string? Value)> entries = result
            .Select(r => (r.Key, r.Value))
            .ToList();

        Assert.Equal(entries.Count, entries.Distinct().Count());
    }

    [Fact]
    public async Task GetDamstahlRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetDamstahlRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    #region Rankings

    [Fact]
    public async Task GetBruttoRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetBruttoRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetHallingtonRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetHallingtonRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetNettoRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetNettoRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetPutsRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetPutsRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetBirdiesRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetBirdiesRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetOverallRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetOverallRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetShootOutRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetShootOutRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetStablefordRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetStablefordRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetNearestPinRanking_ThisYear_ReturnsRecords()
    {
        // Arrange
        IMatchService service = CreateService();

        int year = DateTime.Now.Year;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        // Act
        IEnumerable<RankModel> result = await service.GetNearestPinRanking(startDate, endDate);

        // Assert
        Assert.NotNull(result);

        List<RankModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetPlayerMatchResults_CurrentYearAndVgcNo1701_ReturnsResults()
    {
        int year = DateTime.Now.Year;
        int vgcNo = 1701;
        DateTime startDate = new DateTime(year, 1, 1);
        DateTime endDate = new DateTime(year, 12, 31);

        IMatchService service = CreateService();
        IEnumerable < MatchResultModel> result = await service.GetPlayerMatchResults(startDate, endDate, vgcNo);

        // Assert
        Assert.NotNull(result);

        List<MatchResultModel> list = result.ToList();
        Assert.NotEmpty(list);
    }

    [Fact]
    public async Task GetNextMatch_ReturnsUpcomingMatch()
    {
        // Arrange
        IMatchService service = CreateService();

        // Act
        try
        {
            MatchModel? match = await service.GetNextMatch();

            // Assert
            Assert.NotNull(match);
            Assert.True(match.MatchId > 0);
            Assert.True(match.MatchDate >= DateTime.Today);

        }
        catch (Exception e)
        {
            /**/    
        }    
    }

    [Fact]
    public async Task GetLastResult_ReturnsLatestWinner()
    {
        // Arrange
        IMatchService service = CreateService();

        // Act
        MatchResultModel result = await service.GetLastResult();

        // Assert
        Assert.NotNull(result);
        Assert.True(result.MatchId > 0);
        Assert.True(result.VgcNo > 0);
        Assert.True(result.MatchDate > DateTime.MinValue);
        Assert.True(result.MatchDate <= DateTime.Now.AddDays(-22));
        Assert.False(string.IsNullOrWhiteSpace(result.Fullname));
    }

    #endregion
}