using System;
using System.Collections.Generic;

namespace BIRL.Models
{
    public partial class Lists
    {
        public Lists()
        {
            Bookslistslink = new HashSet<Bookslistslink>();
        }

        public string Name { get; set; }
        public string Description { get; set; }
        public string Listurl { get; set; }
        public string Ownerid { get; set; }
        public DateTime Moddate { get; set; }

        public virtual ICollection<Bookslistslink> Bookslistslink { get; set; }
    }
}
