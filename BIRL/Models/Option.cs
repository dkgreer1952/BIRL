using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Option
{
    public string Configcategory { get; set; }

    public string ConfigKey { get; set; }

    public string ConfigValue { get; set; }

    public string Ownerid { get; set; }

    public DateTime? Createdate { get; set; }

    public DateTime? Moddate { get; set; }
}
