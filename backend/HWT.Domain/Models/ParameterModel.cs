using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models
{
    public class ParameterModel
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Naam { get; set; } = string.Empty;
        public string StandaardEenheid { get; set; } = string.Empty;
        public string Categorie { get; set; } = string.Empty;
        public bool IsActief { get; set; } = true;
    }
}
