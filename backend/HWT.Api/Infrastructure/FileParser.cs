using ClosedXML.Excel;
using HWT.Api.DTO_s;
using System.Data;


namespace HWT.Api.Infrastructure {
    public static class FileParser {
        public static ImportTemplateDTO ExcelToDTO(IFormFile file) {
            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream) ??
                throw new FileNotFoundException();

            int amountOfWorrksheets = workbook.Worksheets.Count;
            if (amountOfWorrksheets == 0)
                throw new Exception(message: "Table is empty");
            if (amountOfWorrksheets != 4)
                throw new Exception(message: "Table is not following template formatting");

            var result = new ImportTemplateDTO();

            // #############################################################
            // TABBLAD 1: Project & Versie Metadata
            // #############################################################

            if (!workbook.TryGetWorksheet(ImportTemplate.Worksheet1Name, out IXLWorksheet sheet1))
                throw new Exception(message: "Sheet 1 is not following template formatting");

            // Moet validate op
            var metaData = new MetadataDTO() {
                ProjectCode = sheet1.Cell(2, 2).Value.ToString(),
                Title = sheet1.Cell(3, 2).Value.ToString(),
                TypeAnalysis = sheet1.Cell(4, 2).Value.ToString(),
                SharepointUrl = sheet1.Cell(5, 2).Value.ToString(),
                IsHistoric = Boolean.Parse(sheet1.Cell(6, 2).Value.ToString()),
                VersionNumber = Int32.Parse(sheet1.Cell(7, 2).Value.ToString()),
                Status = sheet1.Cell(8, 2).Value.ToString(),
                TemplateType = sheet1.Cell(9, 2).Value.ToString(),
                SourceFileName = sheet1.Cell(10, 2).Value.ToString(),
                UploadedBy = sheet1.Cell(11, 2).Value.ToString()
            };

            //Console.WriteLine(metaData);

            result.MetaData = metaData;

            // #############################################################
            // TABBLAD 2: Locaties
            // #############################################################

            if (!workbook.TryGetWorksheet(ImportTemplate.Worksheet2Name, out IXLWorksheet sheet2))
                throw new Exception(message: "Sheet 2 is not following template formatting");

            List<LocationDTO> locations = [];
            int amountOfDataRows = sheet2.RowsUsed().Count() - 1;

            for (int i = 0; i < amountOfDataRows; i++) {
                int row = i + 2;
                var location = new LocationDTO() {
                    // Moet validate op
                    Code = sheet2.Cell(row, 1).Value.ToString(),
                    WaterBodyName = sheet2.Cell(row, 2).Value.ToString(),
                    WaterType = sheet2.Cell(row, 3).Value.ToString(),
                    GpsLat = float.Parse(sheet2.Cell(row, 4).Value.ToString()),
                    GpsLon = float.Parse(sheet2.Cell(row, 5).Value.ToString()),
                    Comment = sheet2.Cell(row, 6).Value.ToString()
                };
                //Console.WriteLine(locationData);
                locations.Add(location);
            }
            result.Locations = locations;

            // #############################################################
            // TABBLAD 3: Metingen Fysico-Chemie
            // #############################################################

            if (!workbook.TryGetWorksheet(ImportTemplate.Worksheet3Name, out IXLWorksheet sheet3))
                throw new Exception(message: "Sheet 3 is not following template formatting");

            List<FysicoChemMeasurementDTO> fysChemMeasurements = [];
            amountOfDataRows = sheet3.RowsUsed().Count() - 1;

            for (int i = 0; i < amountOfDataRows; i++) {
                int row = i + 2;
                // Moet validate op
                var fysChemMeasurement = new FysicoChemMeasurementDTO() {
                    LocationCode = sheet3.Cell(row, 1).Value.ToString(),
                    DateTime = DateTime.Parse(sheet3.Cell(row, 2).Value.ToString()),
                    FilterStatus = sheet3.Cell(row, 3).Value.ToString(),
                    MeasureInstance = sheet3.Cell(row, 4).Value.ToString(),
                    ParameterCode = sheet3.Cell(row, 5).Value.ToString(),
                    Value = float.Parse(sheet3.Cell(row, 6).Value.ToString()),
                    RawTextValue = sheet3.Cell(row, 7).Value.ToString()
                };
                //Console.WriteLine(fysChemData);
                fysChemMeasurements.Add(fysChemMeasurement);
            }
            result.FysicoChemMeasurements = fysChemMeasurements;

            // #############################################################
            // TABBLAD 4: Biologie MMIF
            // #############################################################

            if (!workbook.TryGetWorksheet(ImportTemplate.Worksheet4Name, out IXLWorksheet sheet4))
                throw new Exception(message: "Sheet 4 is not following template formatting");

            List<BioMeasurementDTO> bioMeasurements = [];
            amountOfDataRows = sheet4.RowsUsed().Count() - 1;

            for (int i = 0; i < amountOfDataRows; i++) {
                // Moet validate op
                int row = i + 2;
                var bioMeasurement = new BioMeasurementDTO() {
                    LocationCode = sheet4.Cell(row, 1).Value.ToString(),
                    DateTime = DateTime.Parse(sheet4.Cell(row, 2).Value.ToString()),
                    SamplingMethod = sheet4.Cell(row, 3).Value.ToString(),
                    TaxonCode = sheet4.Cell(row, 4).Value.ToString(),
                    TaxonName = sheet4.Cell(row, 5).Value.ToString(),
                    OrganismCount = Int32.Parse(sheet4.Cell(row, 6).Value.ToString()),
                    FinalMmifScore = float.Parse(sheet4.Cell(row, 7).Value.ToString()),
                    Comment = sheet4.Cell(row, 8).Value.ToString()
                };
                //Console.WriteLine(bioMmifData);
                bioMeasurements.Add(bioMeasurement);
            }

            result.BioMeasurements = bioMeasurements;

            return result;
        }

        // .csv naar DataTable
        public static DataTable CsvToDTO(Stream stream) {

            throw new NotImplementedException();
        }

    }
}
