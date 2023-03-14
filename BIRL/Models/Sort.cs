
namespace BIRL.Models;

public partial class Sort
{
    public string Sortcol { get; set; }

    public string AscOrder { get; set; }

    public string DescOrder { get; set; }

    public int? Colorder { get; set; }

    public string Ownerid { get; set; }

    public DateTime? Createdate { get; set; }

    public DateTime? Moddate { get; set; }
}
