using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Models;
using HWT.EntityFramework;
using HWT.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace HWT.Storage.Repositories
{
    public class DatasetVersieRepository : IDatasetVersieRepository
    {
        private readonly ProjectdbContext _context;

        public DatasetVersieRepository(ProjectdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DatasetVersieModel>> AlleOphalen(CancellationToken cancellationToken)
        {
            var versies = await _context.DatasetVersies
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return versies.Select(NaarModel);
        }

        public async Task<DatasetVersieModel?> OpIdOphalen(int id, CancellationToken cancellationToken)
        {
            var versie = await _context.DatasetVersies
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return versie is null ? null : NaarModel(versie);
        }

        public async Task<DatasetVersieModel> Aanmaken(DatasetVersieModel datasetVersie, CancellationToken cancellationToken)
        {
            var entiteit = NaarEntity(datasetVersie);
            _context.DatasetVersies.Add(entiteit);
            await _context.SaveChangesAsync(cancellationToken);

            return NaarModel(entiteit);
        }

        public async Task<bool> Bijwerken(DatasetVersieModel datasetVersie, CancellationToken cancellationToken)
        {
            var entiteit = await _context.DatasetVersies
                .FirstOrDefaultAsync(x => x.Id == datasetVersie.Id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            entiteit.ProjectId = datasetVersie.ProjectId;
            entiteit.GeuploadDoorId = datasetVersie.GeuploadDoorId;
            entiteit.VersieNummer = datasetVersie.VersieNummer;
            entiteit.Status = datasetVersie.Status;
            entiteit.TemplateType = datasetVersie.TemplateType;
            entiteit.BronBestandNaam = datasetVersie.BronBestandNaam;
            entiteit.BestandPadOfUrl = datasetVersie.BestandPadOfUrl;
            entiteit.GeuploadOp = datasetVersie.GeuploadOp;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken)
        {
            var entiteit = await _context.DatasetVersies
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            _context.DatasetVersies.Remove(entiteit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static DatasetVersieModel NaarModel(DatasetVersie entiteit)
        {
            return new DatasetVersieModel
            {
                Id = entiteit.Id,
                ProjectId = entiteit.ProjectId,
                GeuploadDoorId = entiteit.GeuploadDoorId,
                VersieNummer = entiteit.VersieNummer,
                Status = entiteit.Status,
                TemplateType = entiteit.TemplateType,
                BronBestandNaam = entiteit.BronBestandNaam,
                BestandPadOfUrl = entiteit.BestandPadOfUrl,
                GeuploadOp = entiteit.GeuploadOp
            };
        }

        private static DatasetVersie NaarEntity(DatasetVersieModel model)
        {
            return new DatasetVersie
            {
                ProjectId = model.ProjectId,
                GeuploadDoorId = model.GeuploadDoorId,
                VersieNummer = model.VersieNummer,
                Status = model.Status,
                TemplateType = model.TemplateType,
                BronBestandNaam = model.BronBestandNaam,
                BestandPadOfUrl = model.BestandPadOfUrl,
                GeuploadOp = model.GeuploadOp
            };
        }
    }
}

