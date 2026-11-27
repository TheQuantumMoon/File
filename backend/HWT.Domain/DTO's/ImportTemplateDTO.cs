namespace HWT.Api.DTO_s {
    public record ImportTemplateDTO {
        public MetadataDTO MetaData { get; set; } = new();
        public List<LocationDTO> Locations { get; set; } = [];
        public List<FysicoChemMeasurementDTO> FysicoChemMeasurements { get; set; } = [];
        public List<BioMeasurementDTO> BioMeasurements { get; set; } = [];
    }
}
