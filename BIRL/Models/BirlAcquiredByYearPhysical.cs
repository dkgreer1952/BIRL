using System;
using System.Collections.Generic;

namespace BIRL.Models
{
    public partial class BirlAcquiredByYearPhysical
    {
        public decimal? Year { get; set; }
        public string Ownerid { get; set; }
        public decimal? Numbooks { get; set; }
    }
}
