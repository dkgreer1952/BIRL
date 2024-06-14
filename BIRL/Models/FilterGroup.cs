using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class FilterGroup
{
    public int Groupid { get; set; }

    public int SortOrder { get; set; }

    public string GroupName { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    public virtual ICollection<Filter> Filters { get; set; } = new List<Filter>();
}
