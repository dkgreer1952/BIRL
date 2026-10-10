using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class List
{
    [Display(Name = "Id")]
    public int Listid { get; set; }

    [Required]
    [MaxLength(10)]
    [RegularExpression(@"^[a-zA-Z]['\-/&\s\d\w]+$", ErrorMessage = "List name must begin with a letter, followed by alphanumeric characters or ', -, /, &, or space")]
    [Display(Name = "Name")] 
    public string Listname { get; set; }

    [MaxLength(255)]
    public string Description { get; set; }

    [MaxLength(255)]
    [Display(Name = "Url")]
    public string Listurl { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    [ConcurrencyCheck]
    public DateTime Moddate { get; set; }

    [MaxLength(25), Display(Name = "Completed")]
    public string Status { get; set; }

    public int? Importance { get; set; }

    [MaxLength(2048)]
    public string Comments { get; set; }

    public string YearRanks { get; set; }

    public virtual ICollection<Bookslistslink> Bookslistslinks { get; set; }
    public virtual ICollection<ListsQty> ListsQtys { get; set; }
}
