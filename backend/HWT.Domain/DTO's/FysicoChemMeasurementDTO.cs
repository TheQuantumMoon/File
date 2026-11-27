namespace HWT.Api.DTO_s {
    public record FysicoChemMeasurementDTO {
        public string LocationCode { get; set; } = null!; 
        public DateTime DateTime { get; set; }
        public string FilterStatus { get; set; } = null!; 
        public string MeasureInstance { get; set; } = null!; 
        public string ParameterCode { get; set; } = null!; 
        public float? Value { get; set; }
        public string? RawTextValue { get; set; }
    }
}
