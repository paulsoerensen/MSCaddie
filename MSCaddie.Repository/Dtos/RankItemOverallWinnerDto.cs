
namespace MSCaddie.Repository.Dtos;

public class RankItemOverallWinnerDto
{
    public DateTime MatchDate { get; set; }

    public int VgcNo { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public int Score { get; set; }

    public string CourseName { get; set; }

    public string ClubName { get; set; }
}