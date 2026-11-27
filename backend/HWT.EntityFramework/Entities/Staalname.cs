using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class Staalname
{
    public int Id { get; set; }

    public int LocatieId { get; set; }

    public int DatasetVersieId { get; set; }

    public DateTime DatumTijdstip { get; set; }

    public string FilterStatus { get; set; } = null!;

    public string MeetInstantie { get; set; } = null!;

    public double? FinaleMmifScore { get; set; }

    public string? Opmerkingen { get; set; }

    public virtual DatasetVersie DatasetVersie { get; set; } = null!;

    public virtual Locatie Locatie { get; set; } = null!;

    public virtual ICollection<Meting> Metings { get; set; } = new List<Meting>();
}
