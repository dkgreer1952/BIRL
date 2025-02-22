using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class BirlTitlesandauthor
{
    public int Bookid { get; set; }

    public string Title { get; set; }

    public string Genre { get; set; }

    public string Authorname { get; set; }

    public string Edition { get; set; }

    public string Hardcover { get; set; }

    public string Paperback { get; set; }

    public string Kindle { get; set; }

    public string Nook { get; set; }

    public DateTime? Acquired { get; set; }

    public DateTime? Read { get; set; }

    public string Firstpublished { get; set; }

    public string Published { get; set; }

    public string Isbn { get; set; }

    public string Comments { get; set; }

    public string Description { get; set; }

    public string ThumbnailUrl { get; set; }

    public string PreviewUrl { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    public string Ownerid { get; set; }

    public int? Numlists { get; set; }

    public int? Age { get; set; }
}
