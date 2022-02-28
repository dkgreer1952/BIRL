namespace BIRL.Models;

public partial class Filter
{
    public int Filterid { get; set; }
    public string Description { get; set; }
    public string Query { get; set; }
    public string Ownerid { get; set; }
    public DateTime? Createdate { get; set; }
    public DateTime? Moddate { get; set; }
}
