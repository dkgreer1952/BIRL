using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class List
{
    public List()
    {
        Bookslistslinks = new HashSet<Bookslistslink>();
    }

    public int Listid { get; set; }

    [Required]
    public string Listname { get; set; }
    public string Description { get; set; }

    [Display(Name = "URL")]
    public string Listurl { get; set; }
    public string Ownerid { get; set; }
    public DateTime Createdate { get; set; }
    public DateTime Moddate { get; set; }

    public virtual ICollection<Bookslistslink> Bookslistslinks { get; set; }
}
