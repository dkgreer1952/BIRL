namespace BIRL.Models;

public partial class Filter
{
    public int Filterid { get; set; }

    public int Groupid { get; set; }

    public int Orderid { get; set; }

    public string Description { get; set; } = null!;

    public string Query { get; set; } = null!;

    public string Ownerid { get; set; } = null!;

    public DateTime? Createdate { get; set; }

    public DateTime? Moddate { get; set; }

    public virtual FilterGroup FilterGroup { get; set; } = null!;
}
