using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class BirlBooksbylistandrank
{
    public int Listid { get; set; }

    public int Numbooks { get; set; }

    public int? Rank { get; set; }

    public string Ownerid { get; set; }

    public string Listname { get; set; }

    public string Description { get; set; }

    public string YearRanks { get; set; }

    public int? Qty { get; set; }
}
