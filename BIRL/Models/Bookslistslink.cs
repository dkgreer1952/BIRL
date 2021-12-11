using System;

namespace BIRL.Models
{
    public partial class Bookslistslink
    {
        public int Bookid { get; set; }
        public string Listid { get; set; }
        public int? Rank { get; set; }
        public string Ownerid { get; set; }
        public DateTime Moddate { get; set; }

        public virtual Books Books { get; set; }
        public virtual Lists Lists { get; set; }
    }
}
