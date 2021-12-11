namespace BIRL.Models
{
    public partial class BirlBooksListsReport
    {
        public int Bookid { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Firstpublished { get; set; }
        public decimal? Numlists { get; set; }
        public string Have { get; set; }
        public string Read { get; set; }
        public string Ownerid { get; set; }
    }
}
