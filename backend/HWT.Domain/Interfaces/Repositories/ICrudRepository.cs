namespace HWT.Domain.Interfaces.Repositories;

public interface ICrudRepository<TModel>
{
    Task<IEnumerable<TModel>> AlleOphalen(CancellationToken cancellationToken = default);
    Task<TModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default);
    Task<TModel> Aanmaken(TModel model, CancellationToken cancellationToken = default);
    Task<bool> Bijwerken(TModel model, CancellationToken cancellationToken = default);
    Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default);
}