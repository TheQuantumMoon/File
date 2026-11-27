using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models
{
    public class LocatieModel
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? WaterloopNaam { get; set; }
        public string? Watertype { get; set; }
        public double? GpsLat { get; set; }
        public double? GpsLon { get; set; }
    }
}

