using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class WijzigingLog
{
    public int Id { get; set; }

    public int MetingId { get; set; }

    public int GewijzigdDoorId { get; set; }

    public double? OudeWaarde { get; set; }

    public double? NieuweWaarde { get; set; }

    public string? Reden { get; set; }

    public DateTime GewijzigdOp { get; set; }

    public virtual Gebruiker GewijzigdDoor { get; set; } = null!;

    public virtual Meting Meting { get; set; } = null!;
}
