using System;
using System.Collections.Generic;

namespace HWT.EntityFramework.Entities;

public partial class Parameter
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Naam { get; set; } = null!;

    public string StandaardEenheid { get; set; } = null!;

    public string Categorie { get; set; } = null!;

    public bool IsActief { get; set; }

    public virtual ICollection<Meting> Metings { get; set; } = new List<Meting>();
}
