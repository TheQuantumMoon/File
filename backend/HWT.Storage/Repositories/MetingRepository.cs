using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Models;
using HWT.EntityFramework;
using HWT.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace HWT.Storage.Repositories
{
    public class MetingRepository : IMetingRepository
    {
        private readonly ProjectdbContext _context;

        public MetingRepository(ProjectdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MetingModel>> AlleOphalen(CancellationToken cancellationToken = default)
        {
            var metingen = await _context.Metings
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return metingen.Select(NaarModel);
        }

        public async Task<MetingModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default)
        {
            var meting = await _context.Metings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return meting is null ? null : NaarModel(meting);
        }

        public async Task<MetingModel> Aanmaken(MetingModel meting, CancellationToken cancellationToken = default)
        {
            var entiteit = NaarEntity(meting);
            _context.Metings.Add(entiteit);
            await _context.SaveChangesAsync(cancellationToken);

            return NaarModel(entiteit);
        }

        public async Task<bool> Bijwerken(MetingModel meting, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Metings
                .FirstOrDefaultAsync(x => x.Id == meting.Id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            entiteit.StaalnameId = meting.StaalnameId;
            entiteit.ParameterId = meting.ParameterId;
            entiteit.Waarde = meting.Waarde;
            entiteit.EenheidInBestand = meting.EenheidInBestand;
            entiteit.RuweTekstWaarde = meting.RuweTekstWaarde;
            entiteit.IsAchterafGecorrigeerd = meting.IsAchterafGecorrigeerd;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Metings
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            _context.Metings.Remove(entiteit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static MetingModel NaarModel(Meting entiteit)
        {
            return new MetingModel
            {
                Id = entiteit.Id,
                StaalnameId = entiteit.StaalnameId,
                ParameterId = entiteit.ParameterId,
                Waarde = entiteit.Waarde,
                EenheidInBestand = entiteit.EenheidInBestand,
                RuweTekstWaarde = entiteit.RuweTekstWaarde,
                IsAchterafGecorrigeerd = entiteit.IsAchterafGecorrigeerd
            };
        }

        private static Meting NaarEntity(MetingModel model)
        {
            return new Meting
            {
                StaalnameId = model.StaalnameId,
                ParameterId = model.ParameterId,
                Waarde = model.Waarde,
                EenheidInBestand = model.EenheidInBestand,
                RuweTekstWaarde = model.RuweTekstWaarde,
                IsAchterafGecorrigeerd = model.IsAchterafGecorrigeerd
            };
        }
    }
}

