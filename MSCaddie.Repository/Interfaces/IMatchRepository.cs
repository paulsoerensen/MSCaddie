using Microsoft.Data.SqlClient;
using MSCaddie.Repository.Dtos;
using System.Data;

namespace MSCaddie.Repository.Interfaces;

public interface IMatchRepository
{

    #region Competition
    Task<IEnumerable<ListEntryDto>?> GetCompetitions();
    Task<IEnumerable<CompetitionResultDto>> GetCompetitionResults(int matchId);
    Task<int> UpsertCompetitionResult(CompetitionResultDto dto);
    Task<int> DeleteCompetitionResult(int resultId);
    #endregion

    #region NearestPin
    Task<NearestPinResultDto?> GetNearestPinResult(int id);
    Task<IEnumerable<NearestPinResultDto>?> GetNearestPinResults(int matchId);
    Task<NearestPinResultDto> UpdateNearestPinResult(NearestPinResultDto dto);
    Task<int> DeleteNearestPinResult(int id);
    #endregion

    #region Match
    Task<MatchDto?> GetMatch(int matchId);
    Task<MatchDto?> GetNextMatch();

    Task<IEnumerable<MatchDto>> GetMatchList();
    Task<IEnumerable<MatchDto>> GetMatchList(DateTime start, DateTime end);
    Task<IEnumerable<MatchDto>> GetSeasonMatchList(int season);
    Task<MatchDto> MatchUpsert(MatchDto dto);

    Task<IEnumerable<MatchResultDto>> GetMatchResults(int matchId);
    Task<IEnumerable<PlayerDto>> GetMatchResults(DateTime start, DateTime end);
    Task<IEnumerable<MatchResultDto>> GetPlayerMatchResults(DateTime start, DateTime end, int vgcNo);
    Task<MatchResultDto?> GetLastResult();

    Task<IEnumerable<DateTimeItem>> GetMatchResultDates(DateTime startDate, DateTime endDate);
    Task<IEnumerable<MatchResultDto>?> GetMatchResultForRegistration(int matchId);
    Task<MatchResultDto> MatchResultUpsert(MatchResultDto dto);
    Task<int> MatchRegistrationUpsert(MatchRegistrationDto dto);
    Task<int> MatchResultDelete(int id);
    Task<IEnumerable<MatchResultDto>?> GetMatchBirdies(int matchId);
    Task<int> MatchResultSettlement(int matchId);
    Task<IEnumerable<ListEntryDto>> GetMatchforms();

    #endregion

    #region Rankings    
    Task<IEnumerable<RankItemDamstahlDto>> GetDamstahlRanking(DateTime start, DateTime end);

    Task<IEnumerable<RankItemBruttoDto>> GetBruttoRanking(DateTime start, DateTime end, int cnt);

    Task<IEnumerable<RankItemHallingtonDto>> GetHallingtonRanking(DateTime start, DateTime end, int cnt);

    Task<IEnumerable<RankItemNettoDto>> GetNettoRanking(DateTime start, DateTime end, int cnt);

    Task<IEnumerable<RankItemPutsDto>> GetPutsRanking(DateTime start, DateTime end, int cnt);

    Task<IEnumerable<RankItemBirdiesDto>> GetBirdiesRanking(DateTime start, DateTime end, int cnt);
    Task<IEnumerable<RankItemOverallWinnerDto>> GetOverallRanking(DateTime start, DateTime end);

    Task<IEnumerable<RankItemShootOutDto>> GetShootOutRanking(DateTime start, DateTime end);

    Task<IEnumerable<RankItemStablefordDto>> GetStablefordRanking(DateTime start, DateTime end);

    Task<IEnumerable<RankItemNearestPinDto>> GetNearestPinRanking(DateTime start, DateTime end);
    
    #endregion


}
