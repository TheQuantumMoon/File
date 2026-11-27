using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class Locatie
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? WaterloopNaam { get; set; }

    public string? Watertype { get; set; }

    public double? GpsLat { get; set; }

    public double? GpsLon { get; set; }

    public virtual ICollection<Staalname> Staalnames { get; set; } = new List<Staalname>();
}
