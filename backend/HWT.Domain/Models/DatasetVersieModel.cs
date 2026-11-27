using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models
{
    public class DatasetVersieModel
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int GeuploadDoorId { get; set; }
        public int VersieNummer { get; set; }
        public string Status { get; set; } = string.Empty;
        public string TemplateType { get; set; } = string.Empty;
        public string BronBestandNaam { get; set; } = string.Empty;
        public string BestandPadOfUrl { get; set; } = string.Empty;
        public DateTime GeuploadOp { get; set; }
    }
}

