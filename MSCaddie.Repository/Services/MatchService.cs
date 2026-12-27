using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MSCaddie.Repository.Data;
using MSCaddie.Repository.Dtos;
using MSCaddie.Repository.Interfaces;
using MSCaddie.Repository.Models;
using System.Globalization;

namespace MSCaddie.Repository.Services;
public class MatchService : IMatchService
{
    IMatchRepository _matchRepository;
    IAdminRepository _adminmRepository;
    ILogger<MatchService> _logger;
    IMapper mapper;

    public MatchService(IMatchRepository matchRepository,
        IAdminRepository adminRepo,
        ILogger<MatchService> logger)
    {
        _matchRepository = matchRepository;
        _adminmRepository = adminRepo;
        _logger = logger;
        mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<MatchDto, MatchModel>().ReverseMap();
            cfg.CreateMap<MatchResultDto, MatchResultModel>().ReverseMap();
            cfg.CreateMap<ListEntryDto, ListEntryModel>()
                .ForMember(dest => dest.Key, opt =>
                    opt.MapFrom(src => src.KeyId))
                .ForMember(dest => dest.Value, opt =>
                    opt.MapFrom(src => src.KeyValue));
            cfg.CreateMap<ListEntryModel, ListEntryDto>()
                .ForMember(dest => dest.KeyId, opt =>
                    opt.MapFrom(src => src.Key))
                .ForMember(dest => dest.KeyValue, opt =>
                    opt.MapFrom(src => src.Value));
            cfg.CreateMap<PlayerDto, ListEntryModel>()
                .ForMember(dest => dest.Key, opt =>
                    opt.MapFrom(src => src.VgcNo))
                .ForMember(dest => dest.Value, opt =>
                    opt.MapFrom(src => src.Fullname));
            cfg.CreateMap<DateTimeItem, ListEntryModel>()
                .ForMember(dest => dest.Key, opt =>
                    opt.MapFrom(src => src.Key))
                .ForMember(dest => dest.DateTimeValue, opt =>
                    opt.MapFrom(src => src.Value));
            cfg.CreateMap<NearestPinResultDto, NearestPinResultModel>().ReverseMap();

            #region Rank
            cfg.CreateMap<RankItemDamstahlDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.Rank,
                                        opts => opts.MapFrom(src => src.Rank))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.DamstahlTotal))
                            .ForMember(dest => dest.HcpGroup,
                                        opts => opts.MapFrom(src => src.HcpGroup == 1 ? "A" : "B"))
                            .ForMember(dest => dest.MinValue,
                                        opts => opts.MapFrom(src => src.DamstahlMin));

            cfg.CreateMap<RankItemBruttoDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Brutto))
                            .ForMember(dest => dest.Rounds,
                                        opts => opts.MapFrom(src => src.Cnt));

            cfg.CreateMap<RankItemHallingtonDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Score))
                            .ForMember(dest => dest.Rounds,
                                        opts => opts.MapFrom(src => src.Cnt));

            cfg.CreateMap<RankItemNettoDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Netto))
                            .ForMember(dest => dest.Rounds,
                                        opts => opts.MapFrom(src => src.Cnt));

            cfg.CreateMap<RankItemPutsDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Puts))
                            .ForMember(dest => dest.Rounds,
                                        opts => opts.MapFrom(src => src.Cnt));

            cfg.CreateMap<RankItemBirdiesDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Birdies))
                            .ForMember(dest => dest.Rounds,
                                        opts => opts.MapFrom(src => src.Cnt));

            cfg.CreateMap<RankItemStablefordDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.MinValue,
                                        opts => opts.MapFrom(src => src.Average))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Total))
                            .ForMember(dest => dest.Rounds,
                                        opts => opts.MapFrom(src => src.Cnt));

            cfg.CreateMap<RankItemShootOutDto, RankModel>()
                            .ForMember(dest => dest.MatchDate,
                                        opts => opts.MapFrom(s => DateTime.Now))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                             .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Points))
                           .ForMember(dest => dest.Rounds,
                                        opts => opts.MapFrom(src => src.Cnt));

            cfg.CreateMap<RankItemNearestPinDto, RankModel>()
                            .ForMember(dest => dest.CourseText,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0:d MMM}, {1}",
                                               src.MatchDate, src.CourseName)))
                            .ForMember(dest => dest.ExtraText,
                                        opts => opts.MapFrom(src => src.PinName))
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.MinValue,
                                        opts => opts.MapFrom(src => src.DistanceInCm));

            cfg.CreateMap<RankItemOverallWinnerDto, RankModel>()
                            .ForMember(dest => dest.Name,
                                        opts => opts.MapFrom(src =>
                                            string.Format("{0} {1}",
                                               src.Firstname, src.Lastname)))
                            .ForMember(dest => dest.CourseText,
                                        opts => opts.MapFrom(src =>
                                            string.Format(CultureInfo.InstalledUICulture, "{0}, {1}", src.ClubName.Trim(), src.CourseName)))
                            .ForMember(dest => dest.Score,
                                        opts => opts.MapFrom(src => src.Points));

            #endregion

        }, NullLoggerFactory.Instance)
        .CreateMapper();
    }

    private SettingsDto? _settings;

    public SettingsDto Settings
    {
        get
        {
            return _settings ??= _adminmRepository.GetSettings();
        }
    }

    public int NoOfRoundsRankings { get { return Settings.NoOfRoundsRankings ?? 2; } }

    public async Task<NearestPinResultModel?> GetNearestPinResult(int nearestPinId)
    {
        NearestPinResultDto? dto = await _matchRepository.GetNearestPinResult(nearestPinId);
        return dto == null ? null : mapper.Map<NearestPinResultModel>(dto);
    }

    public async Task<IEnumerable<NearestPinResultModel>?> GetNearestPinResults(int matchId)
    {
        IEnumerable<NearestPinResultDto> dtos = await _matchRepository.GetNearestPinResults(matchId);
        return mapper.Map<IEnumerable<NearestPinResultModel>>(dtos);
    }

    public async Task<NearestPinResultModel> UpdateNearestPinResult(NearestPinResultModel model)
    {
        NearestPinResultDto dto = mapper.Map<NearestPinResultDto>(model);
        dto = await _matchRepository.UpdateNearestPinResult(dto);
        return mapper.Map<NearestPinResultModel>(dto);
    }
    public async Task<bool> DeleteNearestPinResult(int id)
    {
        var i = await _matchRepository.DeleteNearestPinResult(id);
        return i > 0;
    }
    public async Task<IEnumerable<MatchModel>?> GetMatches()
    {
        IEnumerable<MatchDto> dtos = await _matchRepository.GetSeasonMatchList(Settings.Season);
        return mapper.Map<IEnumerable<MatchModel>>(dtos);
    }
    public async Task<IEnumerable<MatchModel>?> GetMatches(DateTime start, DateTime end)
    {
        IEnumerable<MatchDto> dtos = await _matchRepository.GetMatchList(start, end);
        return mapper.Map<IEnumerable<MatchModel>>(dtos);
    }

    public async Task<MatchModel?> GetMatch(int id)
    {
        MatchDto? dto = await _matchRepository.GetMatch(id);
        return mapper.Map<MatchModel>(dto);
    }

    public async Task<MatchModel?> GetNextMatch()
    {
        MatchDto? dto = await _matchRepository.GetNextMatch();
        return mapper.Map<MatchModel>(dto);
    }

    public async Task<IEnumerable<MatchResultModel>?> GetMatchResults(int matchId)
    {
        _logger.LogInformation($"Called GetMatchResults for match {matchId}");
        IEnumerable<MatchResultDto> dtos = await _matchRepository.GetMatchResults(matchId);
        return mapper.Map<IEnumerable<MatchResultModel>>(dtos);
    }
    public async Task<IEnumerable<ListEntryModel>?> GetMatchResults(DateTime start, DateTime end)
    {
        _logger.LogInformation($"Called GetMatchResults - {start} - {end}");
        IEnumerable<PlayerDto> dtos = await _matchRepository.GetMatchResults(start, end);
        return mapper.Map<IEnumerable<ListEntryModel>>(dtos);
    }

    public async Task<IEnumerable<MatchResultModel>> GetPlayerMatchResults(DateTime start, DateTime end, int vgcNo)
    {
        _logger.LogInformation($"Called GetPlayerMatchResults - {start}-{end} - {vgcNo}");
        IEnumerable<MatchResultDto> dtos = await _matchRepository.GetPlayerMatchResults(start, end, vgcNo);
        return mapper.Map<IEnumerable<MatchResultModel>>(dtos);
    }
    public async Task<MatchResultModel> GetLastResult()
    {
        _logger.LogInformation($"Called GetLastResult");
        MatchResultDto? dto = await _matchRepository.GetLastResult();
        return mapper.Map<MatchResultModel>(dto);
    }

    public async Task<IEnumerable<ListEntryModel>?> GetMatchResultDates(DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("Called GetMatchResultDates");
        IEnumerable<DateTimeItem> dtos = await _matchRepository.GetMatchResultDates(startDate, endDate);
        return mapper.Map<IEnumerable<ListEntryModel>>(dtos);
    }

    public async Task<IEnumerable<MatchResultModel>?> MatchResultForRegistration(int matchId)
    {
        _logger.LogInformation($"Called MatchResultForRegistration({matchId})");
        IEnumerable<MatchResultDto> dtos = await _matchRepository.GetMatchResultForRegistration(matchId);
        return mapper.Map<IEnumerable<MatchResultModel>>(dtos);
        //return await _client.GetFromJsonAsync<IEnumerable<MatchResultDto>>($"{BaseAddress}/{matchId}/resultregistration");
    }

    public async Task<bool> MatchSettlement(int matchId)
    {
        _logger.LogInformation("Called MatchSettlement");
        var i = await _matchRepository.MatchResultSettlement(matchId);
        return i > 0;
        //var response = await _client.PostAsJsonAsync<int>($"{BaseAddress}/{matchId}/settlement", matchId);
        //return response.IsSuccessStatusCode;

    }

    public async Task<MatchModel> UpsertMatch(MatchModel model)
    {
        MatchDto dto = mapper.Map<MatchDto>(model);
        dto = await _matchRepository.MatchUpsert(dto);
        return mapper.Map<MatchModel>(dto);
    }

    public async Task<bool> UpsertResultMatch(MatchResultModel model)
    {
        MatchResultDto dto = mapper.Map<MatchResultDto>(model);
        await _matchRepository.MatchResultUpsert(dto);
        return true; // res.IsSuccessStatusCode;
    }
    public async Task<bool> DeleteResultMatch(int matchResultId)
    {
        var i = await _matchRepository.MatchResultDelete(matchResultId);
        return i > 0;
    }
    public async Task<string>MatchRegistration(int matchId, string regFile)
    {
        return "";
        //return await _matchRepository.MatchResultUpsert(matchId, regFile);
        //var res = await _client.PostAsJsonAsync<string>($"{BaseAddress}/{matchId}/registration", regFile);
        //return res.ToString();
    }

    public async Task<IEnumerable<ListEntryModel>?> GetMatchforms()
    {
        IEnumerable<ListEntryDto> dtos = await _matchRepository.GetMatchforms();
        return mapper.Map<IEnumerable<ListEntryModel>>(dtos);
        //return await _client.GetFromJsonAsync<IEnumerable<ListItem>>($"api/matchform");
    }

    public async Task<IEnumerable<MatchResultModel>?> GetMatchBirdies(int matchId)
    {
        var dtos =  await _matchRepository.GetMatchBirdies(matchId);
        return mapper.Map<IEnumerable<MatchResultModel>>(dtos);
        //return await _client.GetFromJsonAsync<IEnumerable<MatchBirdieResultDto>>($"api/match/{matchId}/birdies");
    }

    #region Rankings    
    public async Task<IEnumerable<RankModel>> GetDamstahlRanking(DateTime start, DateTime end)
    {   
        var dtos = await _matchRepository.GetDamstahlRanking(start, end);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetBruttoRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetBruttoRanking(start, end, NoOfRoundsRankings);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetHallingtonRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetHallingtonRanking(start, end, NoOfRoundsRankings);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetNettoRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetNettoRanking(start, end, NoOfRoundsRankings);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetPutsRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetPutsRanking(start, end, NoOfRoundsRankings);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }   

    public async Task<IEnumerable<RankModel>> GetBirdiesRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetBirdiesRanking(start, end, NoOfRoundsRankings);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetOverallRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetOverallRanking(start, end);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetShootOutRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetShootOutRanking(start, end);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetStablefordRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetStablefordRanking(start, end);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    public async Task<IEnumerable<RankModel>> GetNearestPinRanking(DateTime start, DateTime end)
    {
        var dtos = await _matchRepository.GetNearestPinRanking(start, end);
        return mapper.Map<IEnumerable<RankModel>>(dtos);
    }

    #endregion

}

