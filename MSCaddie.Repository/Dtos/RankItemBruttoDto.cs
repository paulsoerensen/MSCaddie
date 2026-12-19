
using System.ComponentModel.DataAnnotations.Schema;

namespace MSCaddie.Repository.Dtos;

public class RankItemBruttoDto
{
    public int Rank { get; set; }

    public int VgcNo { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public decimal Brutto { get; set; }

    public int Count { get; set; } = 0;
}
