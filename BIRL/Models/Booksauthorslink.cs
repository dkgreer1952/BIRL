using System;

namespace BIRL.Models
{
    public partial class Booksauthorslink
    {
        public int Bookid { get; set; }
        public int Authorid { get; set; }
        public string Ownerid { get; set; }
        public DateTime Moddate { get; set; }

        public virtual Authors Authors { get; set; }
        public virtual Books Books { get; set; }
    }
}
