using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class ListsQty
{
    public int Listid { get; set; }

    public int Rank { get; set; }

    public int? Qty { get; set; }

    public string Ownerid { get; set; }

    public virtual List List { get; set; }
}
