namespace HWT.Api.DTO_s {
    public record BioMeasurementDTO {
        public string LocationCode { get; set; } = null!; 
        public DateTime DateTime { get; set; }
        public string SamplingMethod { get; set; } = null!; 
        public string TaxonCode { get; set; } = null!; 
        public string TaxonName { get; set; } = null!; 
        public int OrganismCount { get; set; } 
        public float? FinalMmifScore { get; set; } 
        public string? Comment { get; set; }
    }
}
