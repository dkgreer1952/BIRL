using System;

namespace BIRL.Models
{
    public partial class Booksgenrelink
    {
        public int Bookid { get; set; }
        public string Genreid { get; set; }
        public string Ownerid { get; set; }
        public DateTime? Moddate { get; set; }

        public virtual Books Books { get; set; }
        public virtual Genres Genres { get; set; }
    }
}
