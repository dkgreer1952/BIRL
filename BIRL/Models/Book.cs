using BIRL_Lib;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Book
{
    public Book()
    {
        Booksauthorslinks = new HashSet<Booksauthorslink>();
        Booksgenrelinks = new HashSet<Booksgenrelink>();
        Bookslistslinks = new HashSet<Bookslistslink>();
    }

    public int Bookid { get; set; }

    [Required]
    [MaxLength(255)]

    public string Title { get; set; }

    [MaxLength(20)]

    public string Edition { get; set; }

    [MaxLength(20)]
    [Display(Name = "First Published")]
   public string Firstpublished { get; set; }

    [MaxLength(20)]
    public string Published { get; set; }

    public string Hardcover { get; set; }

    public string Paperback { get; set; }

    public string Kindle { get; set; }

    public string Nook { get; set; }

    public DateTime? Acquired { get; set; }

    public DateTime? Read { get; set; }

    [MaxLength(30)]
    [Display(Name = "ISBN")]
    [ISBNValidator]
    public string Isbn { get; set; }

    [MaxLength(1000)]
    public string Comments { get; set; }

    public string Description { get; set; }

    public string ThumbnailUrl { get; set; }

    public string PreviewUrl { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    public virtual ICollection<Booksauthorslink> Booksauthorslinks { get; set; } = new List<Booksauthorslink>();

    public virtual ICollection<Booksgenrelink> Booksgenrelinks { get; set; } = new List<Booksgenrelink>();

    public virtual ICollection<Bookslistslink> Bookslistslinks { get; set; } = new List<Bookslistslink>();
}
