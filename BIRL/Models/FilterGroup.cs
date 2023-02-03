using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class FilterGroup
{
    public int Groupid { get; set; }

    public int Orderid { get; set; }

    public string GroupName { get; set; } = null!;

    public string Ownerid { get; set; } = null!;

    public virtual ICollection<Filter> Filters { get; } = new List<Filter>();
}
