using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class DatasetVersie
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public int GeuploadDoorId { get; set; }

    public int VersieNummer { get; set; }

    public string Status { get; set; } = null!;

    public string TemplateType { get; set; } = null!;

    public string BronBestandNaam { get; set; } = null!;

    public string BestandPadOfUrl { get; set; } = null!;

    public DateTime GeuploadOp { get; set; }

    public virtual Gebruiker GeuploadDoor { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<Staalname> Staalnames { get; set; } = new List<Staalname>();
}
