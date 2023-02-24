using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class FilterGroup
{
    public int Groupid { get; set; }

    [Display(Name = "Order")]
    public int SortOrder { get; set; }

    [Required]
    [MaxLength(50)]
    [Display(Name = "Group Name")]
    public string GroupName { get; set; }

    public string Ownerid { get; set; }

    public DateTime? Createdate { get; set; }

    public DateTime? Moddate { get; set; }

    public virtual ICollection<Filter> Filters { get; } = new List<Filter>();
}
