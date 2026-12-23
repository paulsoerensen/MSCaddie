
using System.ComponentModel.DataAnnotations.Schema;

namespace MSCaddie.Repository.Dtos;

public class RankItemBirdiesDto
{
    public int Rank { get; set; }

    public int VgcNo { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public decimal Birdies { get; set; }

    public int Cnt { get; set; }

}
