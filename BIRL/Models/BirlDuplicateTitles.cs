using System;

namespace BIRL.Models
{
    public partial class BirlDuplicateTitles
    {
        public int Bookid { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Edition { get; set; }
        public string Firstpublished { get; set; }
        public DateTime? Acquired { get; set; }
        public string Isbn { get; set; }
        public string Ownerid { get; set; }
    }
}
