using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BIRL.Models;

public partial class Author
{
    [Display(Name ="Id")]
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

    [ConcurrencyCheck]
    public DateTime Moddate { get; set; }

    [Display(Name = "AKA")]
    public string Aka { get; set; }

    public string Role { get; set; }

    [NotMapped]
    public string AuthorAndRole
    {
        get
        {
            return string.IsNullOrEmpty(Role) ? Authorname : $"{Authorname} ({Role})";
        }
    }

    public virtual ICollection<Booksauthorslink> Booksauthorslinks { get; set; }
}
