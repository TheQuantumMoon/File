using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class Gebruiker
{
    public int Id { get; set; }

    public string? HogentId { get; set; }

    public string? IdentityserverId { get; set; }

    public string Naam { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public DateTime AangemaaktOp { get; set; }

    public virtual ICollection<DatasetVersie> DatasetVersies { get; set; } = new List<DatasetVersie>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<WijzigingLog> WijzigingLogs { get; set; } = new List<WijzigingLog>();
}
