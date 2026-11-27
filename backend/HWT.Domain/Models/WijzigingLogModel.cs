using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models
{
    public class WijzigingLogModel
    {
        public int Id { get; set; }
        public int MetingId { get; set; }
        public int GewijzigdDoorId { get; set; }
        public double? OudeWaarde { get; set; }
        public double? NieuweWaarde { get; set; }
        public string? Reden { get; set; }
        public DateTime GewijzigdOp { get; set; }
    }
}
