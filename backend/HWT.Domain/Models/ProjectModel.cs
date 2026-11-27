using System;
using System.Collections.Generic;
using System.Text;

namespace HWT.Domain.Models
{
    public class ProjectModel
    {
        public int Id { get; set; }
        public int AangemaaktDoorId { get; set; }
        public string ProjectCode { get; set; } = string.Empty;
        public string Titel { get; set; } = string.Empty;
        public string TypeAnalyse { get; set; } = string.Empty;
        public string? BeschrijvingMetadata { get; set; }
        public string? SharepointUrl { get; set; }
        public string? CkanPackageId { get; set; }
        public bool IsHistorisch { get; set; }
    }
}
