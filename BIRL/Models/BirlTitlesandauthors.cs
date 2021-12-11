using System;

namespace BIRL.Models
{
    public partial class BirlTitlesandauthors
    {
        public int Bookid { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Author { get; set; }
        public string Have { get; set; }
        public DateTime? Read { get; set; }
        public string Edition { get; set; }
        public string Hardcover { get; set; }
        public string Paperback { get; set; }
        public string Kindle { get; set; }
        public string Nook { get; set; }
        public DateTime? Acquired { get; set; }
        public string Firstpublished { get; set; }
        public string Published { get; set; }
        public string Isbn { get; set; }
        public string Comments { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public string PreviewUrl { get; set; }
        public DateTime Moddate { get; set; }
        public string Ownerid { get; set; }
        public decimal? Numlists { get; set; }
        public decimal? Age { get; set; }
    }
}
