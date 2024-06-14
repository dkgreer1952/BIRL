using System;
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
    [RegularExpression(@"^[a-zA-Z]['\-/&\s\d\w]+$", ErrorMessage = "List name must begin with a letter, followed by followed by alphanumeric characters or ', -, /, &, or space")]
    [Display(Name = "Name")]
    public string Listname { get; set; }

    [MaxLength(255)]
    public string Description { get; set; }

    [Display(Name = "URL")]
    [MaxLength(255)]
    public string Listurl { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    [Display(Name = "Completed")]
    [MaxLength(25)]
    public string Status { get; set; }

    public virtual ICollection<Bookslistslink> Bookslistslinks { get; set; } = new List<Bookslistslink>();
}
