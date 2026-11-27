using HWT.Api.Contracts;
using HWT.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

public abstract class CrudControllerBase<TModel, TCreateRequest, TUpdateRequest, TResponse> : ControllerBase
{
    private readonly ICrudService<TModel> _service;

    protected CrudControllerBase(ICrudService<TModel> service)
    {
        _service = service;
    }

    protected abstract TModel NaarModel(TCreateRequest aanvraag);
    protected abstract TModel NaarModel(TUpdateRequest aanvraag, int id);
    protected abstract TResponse NaarResponse(TModel model);

    protected virtual int GetResponseId(TResponse response)
        => response is IHasId hasId ? hasId.Id : 0;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TResponse>>> AlleOphalen(CancellationToken cancellationToken)
    {
        var items = await _service.AlleOphalen(cancellationToken);
        return Ok(items.Select(NaarResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TResponse>> OpIdOphalen(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Ongeldig id.");
        }

        var item = await _service.OpIdOphalen(id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(NaarResponse(item));
    }

    [HttpPost]
    public async Task<ActionResult<TResponse>> Aanmaken(
        [FromBody] TCreateRequest aanvraag,
        CancellationToken cancellationToken)
    {
        if (aanvraag is null)
        {
            return BadRequest("Geen gegevens meegegeven.");
        }

        var (isGeldig, foutmelding, aangemaakt) = await _service.Aanmaken(NaarModel(aanvraag), cancellationToken);
        if (!isGeldig || aangemaakt is null)
        {
            return BadRequest(foutmelding ?? "Ongeldige invoer.");
        }

        var antwoord = NaarResponse(aangemaakt);
        return CreatedAtAction(nameof(OpIdOphalen), new { id = GetResponseId(antwoord) }, antwoord);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Bijwerken(
        int id,
        [FromBody] TUpdateRequest aanvraag,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Ongeldig id.");
        }

        if (aanvraag is null)
        {
            return BadRequest("Geen gegevens meegegeven.");
        }

        var (gevonden, isGeldig, foutmelding) = await _service.Bijwerken(id, NaarModel(aanvraag, id), cancellationToken);
        if (!isGeldig)
        {
            return BadRequest(foutmelding ?? "Ongeldige invoer.");
        }

        if (!gevonden)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Verwijderen(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Ongeldig id.");
        }

        var verwijderd = await _service.Verwijderen(id, cancellationToken);
        if (!verwijderd)
        {
            return NotFound();
        }

        return NoContent();
    }
}