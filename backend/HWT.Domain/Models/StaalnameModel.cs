using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models
{
    public class StaalnameModel
    {
        public int Id { get; set; }
        public int LocatieId { get; set; }
        public int DatasetVersieId { get; set; }
        public DateTime DatumTijdstip { get; set; }
        public string FilterStatus { get; set; } = string.Empty;
        public string MeetInstantie { get; set; } = string.Empty;
        public double? FinaleMmifScore { get; set; }
        public string? Opmerkingen { get; set; }
    }
}
