using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Bookslistslink
{
    public int Bookid { get; set; }

    public int Listid { get; set; }

    public int? Rank { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    public virtual Book Book { get; set; }

    public virtual List List { get; set; }
}
