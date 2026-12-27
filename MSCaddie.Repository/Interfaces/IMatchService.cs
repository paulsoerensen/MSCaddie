using MSCaddie.Repository.Dtos;
using MSCaddie.Repository.Models;

namespace MSCaddie.Repository.Interfaces
{
    public interface IMatchService
    {
        Task<MatchModel?> GetMatch(int matchId);
        Task<MatchModel?> GetNextMatch();
        Task<IEnumerable<MatchModel>?> GetMatches();
        Task<IEnumerable<MatchModel>?> GetMatches(DateTime start, DateTime end);
        Task<MatchModel> UpsertMatch(MatchModel match);
        Task<IEnumerable<MatchResultModel>?> GetMatchResults(int matchId);
        Task<IEnumerable<ListEntryModel>?> GetMatchResults(DateTime start, DateTime end);
        Task<IEnumerable<ListEntryModel>?> GetMatchResultDates(DateTime startDate, DateTime endDate);
        Task<IEnumerable<MatchResultModel>> GetPlayerMatchResults(DateTime start, DateTime end, int vgcNo);
        Task<MatchResultModel> GetLastResult();
        Task<IEnumerable<MatchResultModel>?> GetMatchBirdies(int matchId);
        Task<IEnumerable<MatchResultModel>?> MatchResultForRegistration(int matchId);
        Task<bool> UpsertResultMatch(MatchResultModel dto);
        Task<bool> MatchSettlement(int matchId);
        Task<bool> DeleteResultMatch(int matchResultId);
        Task<string> MatchRegistration(int matchResultId, string regFile);
        Task<IEnumerable<ListEntryModel>?> GetMatchforms();
        Task<NearestPinResultModel?> GetNearestPinResult(int nearestPinId);
        Task<IEnumerable<NearestPinResultModel>?> GetNearestPinResults(int matchId);
        Task<NearestPinResultModel> UpdateNearestPinResult(NearestPinResultModel model);
        Task<bool> DeleteNearestPinResult(int id);

        #region Rankings    
        Task<IEnumerable<RankModel>> GetDamstahlRanking(DateTime start, DateTime end);
        Task<IEnumerable<RankModel>> GetBruttoRanking(DateTime start, DateTime end);

        Task<IEnumerable<RankModel>> GetHallingtonRanking(DateTime start, DateTime end);

        Task<IEnumerable<RankModel>> GetNettoRanking(DateTime start, DateTime end);

        Task<IEnumerable<RankModel>> GetPutsRanking(DateTime start, DateTime end);

        Task<IEnumerable<RankModel>> GetBirdiesRanking(DateTime start, DateTime end);
        Task<IEnumerable<RankModel>> GetOverallRanking(DateTime start, DateTime end);

        Task<IEnumerable<RankModel>> GetShootOutRanking(DateTime start, DateTime end);

        Task<IEnumerable<RankModel>> GetStablefordRanking(DateTime start, DateTime end);

        Task<IEnumerable<RankModel>> GetNearestPinRanking(DateTime start, DateTime end);
        #endregion
    }
}