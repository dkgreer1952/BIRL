using System;
using System.Collections.Generic;

namespace BIRL.Models
{
    public partial class Authors
    {
        public Authors()
        {
            Booksauthorslink = new HashSet<Booksauthorslink>();
        }

        public int Authorid { get; set; }
        public string Author { get; set; }
        public string Born { get; set; }
        public string Died { get; set; }
        public string Description { get; set; }
        public string Ownerid { get; set; }
        public DateTime Moddate { get; set; }

        public virtual ICollection<Booksauthorslink> Booksauthorslink { get; set; }
    }
}
