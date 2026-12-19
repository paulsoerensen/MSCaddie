
namespace MSCaddie.Repository.Dtos;

public class RankItemDamstahlDto
{
    public int Rank { get; set; }

    public int VgcNo { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public int DamstahlMin { get; set; }      

    public int DamstahlTotal { get; set; }

    public int HcpGroup { get; set; }
}
	//select Rank() over(order by Pts desc, p.HcpIndex) as [Rank]
	//	,AvgPts.VgcNo, Firstname, Lastname, 
	//	ms.Hcpgroup(@groupA, p.HcpIndex) as HcpGroup, p.HcpIndex,
	//	Pts as DamstahlTotal, IsNull(DSMin, 0) as DamstahlMin