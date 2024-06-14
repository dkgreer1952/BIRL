using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Author
{
    public Author()
    {
        Booksauthorslinks = new HashSet<Booksauthorslink>();
    }

    public int Authorid { get; set; }
    [Required]
    [MaxLength(255)]
    [Display(Name = "Name")]

    public string Authorname { get; set; }

    [MaxLength(25)]
    public string Born { get; set; }

    [MaxLength(25)]
    public string Died { get; set; }

    public string Description { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }
    public virtual ICollection<Booksauthorslink> Booksauthorslinks { get; set; }

}
