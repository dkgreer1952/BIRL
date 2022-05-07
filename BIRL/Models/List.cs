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
    [MaxLength(10)]
    [RegularExpression(@"^[a-zA-Z][0-9a-zA-Z]+$", ErrorMessage = "List name must begin with a letter, followed by alphanumeric characters")]
    [Display(Name ="Name")]
    public string Listname { get; set; }
    [MaxLength(255)]
    public string Description { get; set; }

    [Display(Name = "URL")]
    [MaxLength(255)]
    public string Listurl { get; set; }
    public string Ownerid { get; set; }
    public DateTime? Createdate { get; set; }
    public DateTime? Moddate { get; set; }

    public virtual ICollection<Bookslistslink> Bookslistslinks { get; set; }
}
