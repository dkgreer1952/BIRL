using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class List
{
    public int Listid { get; set; }

    public string Listname { get; set; }

    public string Description { get; set; }

    public string Listurl { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    public string Status { get; set; }

    public int? Importance { get; set; }

    public string Comments { get; set; }

    public virtual ICollection<Bookslistslink> Bookslistslinks { get; set; } = [];
    public virtual ICollection<ListsQty> ListsQtys { get; set; } = new List<ListsQty>();
}
