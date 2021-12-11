namespace BIRL.Models
{
    public partial class BirlAuthorsNumbooks
    {
        public int Authorid { get; set; }
        public string Author { get; set; }
        public decimal? Numbooks { get; set; }
        public decimal? Have { get; set; }
        public decimal? Read { get; set; }
        public string Ownerid { get; set; }
    }
}
