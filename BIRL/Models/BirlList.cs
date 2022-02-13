namespace BIRL.Models;

public partial class BirlList
{
    public int Listid { get; set; }
    public string Listname { get; set; }
    public string Description { get; set; }
    public string Listurl { get; set; }
    public string Ownerid { get; set; }
    public decimal? Numbooks { get; set; }
}
