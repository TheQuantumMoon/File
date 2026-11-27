using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;

namespace HWT.Services.Services;

public abstract class CrudServiceBase<TModel> : ICrudService<TModel>
{
    private readonly ICrudRepository<TModel> _repository;
    private readonly string _missingModelMessage;

    protected CrudServiceBase(ICrudRepository<TModel> repository, string missingModelMessage)
    {
        _repository = repository;
        _missingModelMessage = missingModelMessage;
    }

    protected abstract string? ValiderenSpecifiek(TModel model);
    protected abstract void SetId(TModel model, int id);
    protected virtual void VoorbereidenBijAanmaken(TModel model) { }

    protected static string? ValideerGetal(double? waarde, string veldNaam)
    {
        if (waarde is double d && (double.IsNaN(d) || double.IsInfinity(d)))
        {
            return $"Het veld '{veldNaam}' is geen geldig getal.";
        }

        return null;
    }

    public Task<IEnumerable<TModel>> AlleOphalen(CancellationToken cancellationToken = default)
        => _repository.AlleOphalen(cancellationToken);

    public Task<TModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default)
        => _repository.OpIdOphalen(id, cancellationToken);

    public async Task<(bool IsGeldig, string? Foutmelding, TModel? Aangemaakt)> Aanmaken(
        TModel model,
        CancellationToken cancellationToken = default)
    {
        if (model is null)
        {
            return (false, _missingModelMessage, default);
        }

        var foutmelding = ValiderenSpecifiek(model);
        if (foutmelding is not null)
        {
            return (false, foutmelding, default);
        }

        VoorbereidenBijAanmaken(model);
        var aangemaakt = await _repository.Aanmaken(model, cancellationToken);
        return (true, null, aangemaakt);
    }

    public async Task<(bool Gevonden, bool IsGeldig, string? Foutmelding)> Bijwerken(
        int id,
        TModel model,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return (false, false, "Ongeldig id.");
        }

        if (model is null)
        {
            return (true, false, _missingModelMessage);
        }

        var foutmelding = ValiderenSpecifiek(model);
        if (foutmelding is not null)
        {
            return (true, false, foutmelding);
        }

        SetId(model, id);
        var bijgewerkt = await _repository.Bijwerken(model, cancellationToken);
        return bijgewerkt ? (true, true, null) : (false, true, null);
    }

    public Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default)
        => _repository.Verwijderen(id, cancellationToken);
}
