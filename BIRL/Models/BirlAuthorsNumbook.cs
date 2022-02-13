namespace BIRL.Models;

public partial class BirlAuthorsNumbook
{
    public int Authorid { get; set; }
    public string Authorname { get; set; }
    public decimal? Numbooks { get; set; }
    public decimal? Have { get; set; }
    public decimal? Read { get; set; }
    public string Ownerid { get; set; }
}
