using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Genre
{
    public Genre()
    {
        Booksgenrelinks = new HashSet<Booksgenrelink>();
    }

    public int Genreid { get; set; }

    [Required]
    [MaxLength(35)]
    [RegularExpression(@"^[a-zA-Z]['\-/&\s\d\w]+$", ErrorMessage = "Genre name must begin with a letter, followed by alphanumeric characters or ', -, /, &, or space")]
    [Display(Name = "Name")]
    public string Genrename { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    public virtual ICollection<Booksgenrelink> Booksgenrelinks { get; set; } = new List<Booksgenrelink>();
}
