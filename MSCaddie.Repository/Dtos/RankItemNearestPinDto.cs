
namespace MSCaddie.Repository.Dtos;

public class RankItemNearestPinDto
{
    public int Rank { get; set; }

    public int VgcNo { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public string PinName { get; set; }

    public string CourseName { get; set; }

    public int DistanceInCm { get; set; }

    public DateTime MatchDate { get; set; }
}
