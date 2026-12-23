using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSCaddie.Repository.Models;

public class RankModel
{
    public RankModel() {; }
    public int Rank { get; set; }
    public int VgcNo { get; set; }
    public DateTime MatchDate { get; set; }
    public string MatchDateString
    {
        get { return MatchDate.ToString("dddd d MMM", new CultureInfo("DA")); }
    }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Name { get; set; }
    public string Fullname
    {
        get
        {
            if (string.IsNullOrEmpty(Firstname))
                return this?.Lastname;
            if (string.IsNullOrEmpty(Lastname))
                return this?.Firstname;

            return string.Format(CultureInfo.InstalledUICulture, $"{Firstname?.Trim()} {Lastname?.Trim()}");
        }
    }
    public string ExtraText { get; set; }
    public string CourseText { get; set; }
    public decimal Score { get; set; }
    public int Rounds { get; set; }
    public char HcpGroup { get; set; } = 'A';
    public int MinValue { get; set; }
}
