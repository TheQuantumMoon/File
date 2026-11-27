using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class Meting
{
    public int Id { get; set; }

    public int StaalnameId { get; set; }

    public int ParameterId { get; set; }

    public double? Waarde { get; set; }

    public string? EenheidInBestand { get; set; }

    public string? RuweTekstWaarde { get; set; }

    public bool IsAchterafGecorrigeerd { get; set; }

    public virtual Parameter Parameter { get; set; } = null!;

    public virtual Staalname Staalname { get; set; } = null!;

    public virtual ICollection<WijzigingLog> WijzigingLogs { get; set; } = new List<WijzigingLog>();
}
