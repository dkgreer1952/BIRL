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
    [MaxLength(25)]
    [Display(Name ="Name")]
    public string Genrename { get; set; }
    public string Ownerid { get; set; }
    public DateTime? Createdate { get; set; }
    public DateTime? Moddate { get; set; }

    public virtual ICollection<Booksgenrelink> Booksgenrelinks { get; set; }
}
