using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class Project
{
    public int Id { get; set; }

    public int AangemaaktDoorId { get; set; }

    public string ProjectCode { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string TypeAnalyse { get; set; } = null!;

    public string? BeschrijvingMetadata { get; set; }

    public string? SharepointUrl { get; set; }

    public string? CkanPackageId { get; set; }

    public bool IsHistorisch { get; set; }

    public virtual Gebruiker AangemaaktDoor { get; set; } = null!;

    public virtual ICollection<DatasetVersie> DatasetVersies { get; set; } = new List<DatasetVersie>();
}
