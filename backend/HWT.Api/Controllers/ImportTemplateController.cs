using HWT.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers {
    [ApiController]
    [Route("import-template")]
    public class ImportTemplateController : ControllerBase {

        [HttpGet]
        [Produces("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        public IActionResult GetTemplatePhysicochemical() {
            var result = ImportTemplate.GetImportTemplate();
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string filename = "import-template.xlsx";

            return File(result, contentType, filename);
        }
    }
}
