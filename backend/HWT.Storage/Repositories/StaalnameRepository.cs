using System;
using System.Collections.Generic;
using System.Text;
using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Models;
using HWT.EntityFramework;
using HWT.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace HWT.Storage.Repositories
{
    public class StaalnameRepository : IStaalnameRepository
    {
        private readonly ProjectdbContext _context;

        public StaalnameRepository(ProjectdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StaalnameModel>> AlleOphalen(CancellationToken cancellationToken = default)
        {
            var staalnames = await _context.Staalnames
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return staalnames.Select(NaarModel);
        }

        public async Task<StaalnameModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default)
        {
            var staalname = await _context.Staalnames
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return staalname is null ? null : NaarModel(staalname);
        }

        public async Task<StaalnameModel> Aanmaken(StaalnameModel staalname, CancellationToken cancellationToken = default)
        {
            var entiteit = NaarEntity(staalname);
            _context.Staalnames.Add(entiteit);
            await _context.SaveChangesAsync(cancellationToken);

            return NaarModel(entiteit);
        }

        public async Task<bool> Bijwerken(StaalnameModel staalname, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Staalnames
                .FirstOrDefaultAsync(x => x.Id == staalname.Id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            entiteit.LocatieId = staalname.LocatieId;
            entiteit.DatasetVersieId = staalname.DatasetVersieId;
            entiteit.DatumTijdstip = staalname.DatumTijdstip;
            entiteit.FilterStatus = staalname.FilterStatus;
            entiteit.MeetInstantie = staalname.MeetInstantie;
            entiteit.FinaleMmifScore = staalname.FinaleMmifScore;
            entiteit.Opmerkingen = staalname.Opmerkingen;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Staalnames
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            _context.Staalnames.Remove(entiteit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static StaalnameModel NaarModel(Staalname entiteit)
        {
            return new StaalnameModel
            {
                Id = entiteit.Id,
                LocatieId = entiteit.LocatieId,
                DatasetVersieId = entiteit.DatasetVersieId,
                DatumTijdstip = entiteit.DatumTijdstip,
                FilterStatus = entiteit.FilterStatus,
                MeetInstantie = entiteit.MeetInstantie,
                FinaleMmifScore = entiteit.FinaleMmifScore,
                Opmerkingen = entiteit.Opmerkingen
            };
        }

        private static Staalname NaarEntity(StaalnameModel model)
        {
            return new Staalname
            {
                LocatieId = model.LocatieId,
                DatasetVersieId = model.DatasetVersieId,
                DatumTijdstip = model.DatumTijdstip,
                FilterStatus = model.FilterStatus,
                MeetInstantie = model.MeetInstantie,
                FinaleMmifScore = model.FinaleMmifScore,
                Opmerkingen = model.Opmerkingen
            };
        }
    }
}
