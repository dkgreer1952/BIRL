using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Genres
{
    public Genres()
    {
        Booksgenrelink = new HashSet<Booksgenrelink>();
    }

    [Required]
    public string Genre { get; set; }
    public string Ownerid { get; set; }
    public DateTime Moddate { get; set; }

    public virtual ICollection<Booksgenrelink> Booksgenrelink { get; set; }
}
