namespace HWT.Api.DTO_s {
    public record LocationDTO {
        public string Code { get; set; } = null!; 
        public string WaterBodyName { get; set; } = null!; 
        public string WaterType { get; set; } = null!; 
        public float? GpsLat { get; set; }
        public float? GpsLon { get; set; }
        public string? Comment { get; set; }
    }
}
