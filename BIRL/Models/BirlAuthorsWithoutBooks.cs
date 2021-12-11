using System;

namespace BIRL.Models
{
    public partial class BirlAuthorsWithoutBooks
    {
        public int Authorid { get; set; }
        public string Author { get; set; }
        public DateTime Moddate { get; set; }
        public string Ownerid { get; set; }
    }
}
