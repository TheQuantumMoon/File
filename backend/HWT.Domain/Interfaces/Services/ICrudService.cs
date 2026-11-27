namespace HWT.Domain.Interfaces.Services;

public interface ICrudService<TModel>
{
    Task<IEnumerable<TModel>> AlleOphalen(CancellationToken cancellationToken = default);
    Task<TModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default);
    Task<(bool IsGeldig, string? Foutmelding, TModel? Aangemaakt)> Aanmaken(
        TModel model,
        CancellationToken cancellationToken = default);
    Task<(bool Gevonden, bool IsGeldig, string? Foutmelding)> Bijwerken(
        int id,
        TModel model,
        CancellationToken cancellationToken = default);
    Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default);
}