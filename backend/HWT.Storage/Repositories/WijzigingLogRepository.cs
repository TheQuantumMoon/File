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
    public class WijzigingLogRepository : IWijzigingLogRepository
    {
        private readonly ProjectdbContext _context;

        public WijzigingLogRepository(ProjectdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WijzigingLogModel>> AlleOphalen(CancellationToken cancellationToken = default)
        {
            var logs = await _context.WijzigingLogs
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return logs.Select(NaarModel);
        }

        public async Task<WijzigingLogModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default)
        {
            var log = await _context.WijzigingLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return log is null ? null : NaarModel(log);
        }

        public async Task<WijzigingLogModel> Aanmaken(WijzigingLogModel wijzigingLog, CancellationToken cancellationToken = default)
        {
            var entiteit = NaarEntity(wijzigingLog);
            _context.WijzigingLogs.Add(entiteit);
            await _context.SaveChangesAsync(cancellationToken);

            return NaarModel(entiteit);
        }

        public async Task<bool> Bijwerken(WijzigingLogModel wijzigingLog, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.WijzigingLogs
                .FirstOrDefaultAsync(x => x.Id == wijzigingLog.Id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            entiteit.MetingId = wijzigingLog.MetingId;
            entiteit.GewijzigdDoorId = wijzigingLog.GewijzigdDoorId;
            entiteit.OudeWaarde = wijzigingLog.OudeWaarde;
            entiteit.NieuweWaarde = wijzigingLog.NieuweWaarde;
            entiteit.Reden = wijzigingLog.Reden;
            if (wijzigingLog.GewijzigdOp != default)
            {
                entiteit.GewijzigdOp = wijzigingLog.GewijzigdOp;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.WijzigingLogs
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            _context.WijzigingLogs.Remove(entiteit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static WijzigingLogModel NaarModel(WijzigingLog entiteit)
        {
            return new WijzigingLogModel
            {
                Id = entiteit.Id,
                MetingId = entiteit.MetingId,
                GewijzigdDoorId = entiteit.GewijzigdDoorId,
                OudeWaarde = entiteit.OudeWaarde,
                NieuweWaarde = entiteit.NieuweWaarde,
                Reden = entiteit.Reden,
                GewijzigdOp = entiteit.GewijzigdOp
            };
        }

        private static WijzigingLog NaarEntity(WijzigingLogModel model)
        {
            return new WijzigingLog
            {
                MetingId = model.MetingId,
                GewijzigdDoorId = model.GewijzigdDoorId,
                OudeWaarde = model.OudeWaarde,
                NieuweWaarde = model.NieuweWaarde,
                Reden = model.Reden,
                GewijzigdOp = model.GewijzigdOp == default ? DateTime.UtcNow : model.GewijzigdOp
            };
        }
    }
}
