namespace BIRL.Models
{
    public partial class BirlBooksByAuthor
    {
        public int Authorid { get; set; }
        public string Authorname { get; set; }
        public decimal? Numbooks { get; set; }
        public decimal? Numacquired { get; set; }
        public decimal? Numread { get; set; }
        public string Ownerid { get; set; }
    }
}
