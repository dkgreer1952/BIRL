using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Booksauthorslink
{
    public int Bookid { get; set; }

    public int Authorid { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public virtual Author Author { get; set; }

    public virtual Book Book { get; set; }
}
