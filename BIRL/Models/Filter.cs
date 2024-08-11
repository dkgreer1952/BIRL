using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Filter
{
    public int Filterid { get; set; }

    public int Groupid { get; set; }

    [Display(Name = "Order")]
    [Range(1, int.MaxValue)]
    public int SortOrder { get; set; }

    [Required]
    [MaxLength(50)]
    public string Description { get; set; }

    [Required]
    [MaxLength(2048)]
    public string Query { get; set; }

    public string Ownerid { get; set; }

    public DateTime Createdate { get; set; }

    public DateTime Moddate { get; set; }

    public virtual FilterGroup FilterGroup { get; set; }
}
