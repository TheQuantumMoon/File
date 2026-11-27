namespace HWT.Api.DTO_s {
    public record MetadataDTO {
        public string ProjectCode { get; set; } = null!; 
        public string Title { get; set; } = null!; 
        public string TypeAnalysis { get; set; } = null!; 
        public string? SharepointUrl { get; set; }
        public bool IsHistoric { get; set; }
        public int VersionNumber { get; set; }
        public string Status { get; set; } = null!; 
        public string TemplateType { get; set; } = null!; 
        public string SourceFileName { get; set; } = null!;
        public string UploadedBy { get; set; } = null!;
    }
}
