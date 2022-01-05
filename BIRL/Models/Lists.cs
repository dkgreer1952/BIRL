using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Lists
{
    public Lists()
    {
        Bookslistslink = new HashSet<Bookslistslink>();
    }

    [Required]
    public string Name { get; set; }
    public string Description { get; set; }

    [Display(Name ="URL")]
    public string Listurl { get; set; }
    public string Ownerid { get; set; }
    public DateTime Moddate { get; set; }

    public virtual ICollection<Bookslistslink> Bookslistslink { get; set; }
}
