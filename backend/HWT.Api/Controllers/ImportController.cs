using HWT.Api.DTO_s;
using HWT.Api.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("import")]
public class ImportController : ControllerBase {

    private static readonly string[] _allowedExtensions = [".xlsx", ".csv"];

    [HttpGet]
    public IActionResult Test() {
        return Ok("Het werkt");
    }

    [HttpPost]
    // Niet [frombody] omdat het gaat om een binair bestand
    public IActionResult ImportFile(IFormFile file) {
        // Is er een bestand meegestuurd?
        if (file == null || file.Length == 0)
            return BadRequest(new { Message = "Geen bestand geüpload." });

        // Klopt de extensie?
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension))
            return BadRequest(new { Message = "Alleen .xlsx en .csv bestanden zijn toegestaan." });

        // Open de stream en laat je parser er een ImportTemplateDTO van maken
        ImportTemplateDTO result;
        try {
            result = FileParser.ExcelToDTO(file);
        }
        catch (Exception ex) {
            return StatusCode(500, new {
                Message = "Fout bij het verwerken van het bestand.",
                Detail = ex.Message
            });
        }


        try {
            // Opslaan van bestand
        }
        catch (Exception ex) {
            return StatusCode(500, new {
                Message = "Fout bij het opslaan van het bestand.",
                Detail = ex.Message
            });
        }

        return Ok(result);
    }
}
