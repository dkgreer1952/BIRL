using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Booksgenrelink
{
    public int Bookid { get; set; }

    public int Genreid { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public virtual Book Book { get; set; }

    public virtual Genre Genre { get; set; }
}
