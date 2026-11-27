using ClosedXML.Excel;

namespace HWT.Api.Infrastructure {
    public static class ImportTemplate {
        public static string Worksheet1Name { get; } = "1_Project_Metadata";
        public static (string Name, string Example)[] Worksheet1Data { get; } = {
            ("Project code", "P_1"),
            ("Title", "Monitoring Oppervlaktewater Roeselare"),
            ("Type analysis", "Oppervlaktewater_P"),
            ("Sharepoint url", "*SharePoint Link*"),
            ("Is historic", "false"),
            ("Version number", "1"),
            ("Status", "WERKVERSIE/FINAAL"),
            ("Template type", "Fysico_Chemie"),
            ("Source file name", "P_1_2026_Resultaten.xlsx"),
            ("Uploaded by", "Dorien") };
        public static string Worksheet2Name { get; } = "2_Locaties";
        public static (string Name, string Example)[] Worksheet2Data { get; } = {
            ("Code", "OOST1"),
            ("Water body name", "Oostbeeldebeek"),
            ("Water type", "Bk"),
            ("Gps lat", "50,8503"),
            ("Gps lon", "3,2401"),
            ("Comment", "Vast meetpunt") };
        public static string Worksheet3Name { get; } = "3_Metingen_Fysico_Chemie";
        public static (string Name, string Example)[] Worksheet3Data { get; } = {
            ("Location code", "OOST1"),
            ("Date & time", "14/09/2026  12:45:00"),
            ("Filter status", "Niet_Gefilterd"),
            ("Measure instance", "HOGENT"),
            ("Parameter code", "NO3_N"),
            ("Value", "1,66"),
            ("Raw text value", "1,66")};
        public static string Worksheet4Name { get; } = "4_Biologie_MMIF";
        public static (string Name, string Example)[] Worksheet4Data { get; } = {
            ("Location code", "OOST1"),
            ("Date & time", "14/09/2026  12:45:00"),
            ("Sampling method", "Passief"),
            ("Taxon code", "TAX_CHIRONOMIDAE"),
            ("Taxon name", "Larve van vedermug"),
            ("Organism count", "154"),
            ("Final mmif score", "0,65"),
            ("Comment", "Duplo telling")};

        static public byte[] GetImportTemplate() {
            // Tabel aanmaken
            using var workbook = new XLWorkbook();

            // Kleuren & Opmaak
            var headerColor = XLColor.FromHtml("#2F5496");
            var subHeaderColor = XLColor.FromHtml("#D9E1F2");

            // #############################################################
            // TABBLAD 1: Project & Versie Metadata
            // #############################################################
            var wsMeta = workbook.Worksheets.Add(Worksheet1Name);

            // Opmaak van de header van de tabel
            wsMeta.Cell("A1").Value = "Project & Versie Metadata";
            wsMeta.Range("A1:B1").Merge();
            wsMeta.Range("A1:B1").Style.Font.SetBold().Font.SetFontSize(13)
                .Fill.SetBackgroundColor(headerColor).Font.SetFontColor(XLColor.White);

            // Tabel uitbreiden met waarden en benamingen
            for (int i = 0; i < Worksheet1Data.Length; i++) {
                wsMeta.Cell(i + 2, 1).Value = Worksheet1Data[i].Name;
                wsMeta.Cell(i + 2, 1).Style.Font.SetBold().Fill.SetBackgroundColor(subHeaderColor);
                wsMeta.Cell(i + 2, 2).Value = Worksheet1Data[i].Example;
            }

            wsMeta.Columns().AdjustToContents();

            // #############################################################
            // TABBLAD 2: Locaties
            // #############################################################
            var wsLoc = workbook.Worksheets.Add(Worksheet2Name);

            for (int i = 0; i < Worksheet2Data.Length; i++) {
                wsLoc.Cell(1, i + 1).Value = Worksheet2Data[i].Name;
                wsLoc.Cell(1, i + 1).Style.Font.SetBold().Fill
                    .SetBackgroundColor(headerColor).Font.SetFontColor(XLColor.White);
                wsLoc.Cell(2, i + 1).Value = Worksheet2Data[i].Example;
            }

            wsLoc.Columns().AdjustToContents();

            // #############################################################
            // TABBLAD 3: Metingen Fysico-Chemie
            // #############################################################
            var wsFC = workbook.Worksheets.Add(Worksheet3Name);

            for (int i = 0; i < Worksheet3Data.Length; i++) {
                wsFC.Cell(1, i + 1).Value = Worksheet3Data[i].Name;
                wsFC.Cell(1, i + 1).Style.Font.SetBold().Fill
                    .SetBackgroundColor(headerColor).Font.SetFontColor(XLColor.White);
                wsFC.Cell(2, i + 1).Value = Worksheet3Data[i].Example;
            }

            wsFC.Columns().AdjustToContents();

            // #############################################################
            // TABBLAD 4: Biologie MMIF
            // #############################################################
            var wsBio = workbook.Worksheets.Add(Worksheet4Name);

            for (int i = 0; i < Worksheet4Data.Length; i++) {
                wsBio.Cell(1, i + 1).Value = Worksheet4Data[i].Name;
                wsBio.Cell(1, i + 1).Style.Font.SetBold().Fill
                    .SetBackgroundColor(headerColor).Font.SetFontColor(XLColor.White);
                wsBio.Cell(2, i + 1).Value = Worksheet4Data[i].Example;
            }

            wsBio.Columns().AdjustToContents();

            // Tabel omzetten in Excel-bestand
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var byteArray = stream.ToArray();

            // Geeft het bestand weer
            return byteArray;
        }
    }
}
