namespace BIRL.Models;

public partial class BirlAuthorsWithoutBook
{
    public int Authorid { get; set; }
    public string Authorname { get; set; }
    public DateTime? Moddate { get; set; }
    public string Ownerid { get; set; }
}
