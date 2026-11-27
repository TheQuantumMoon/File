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
    public class GebruikerRepository : IGebruikerRepository
    {
        private readonly ProjectdbContext _context;

        public GebruikerRepository(ProjectdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GebruikerModel>> AlleOphalen(CancellationToken cancellationToken)
        {
            var gebruikers = await _context.Gebruikers
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return gebruikers.Select(NaarModel);
        }

        public async Task<GebruikerModel?> OpIdOphalen(int id, CancellationToken cancellationToken)
        {
            var gebruiker = await _context.Gebruikers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return gebruiker is null ? null : NaarModel(gebruiker);
        }

        public async Task<GebruikerModel> Aanmaken(GebruikerModel gebruiker, CancellationToken cancellationToken)
        {
            var entiteit = NaarEntity(gebruiker);
            _context.Gebruikers.Add(entiteit);
            await _context.SaveChangesAsync(cancellationToken);

            return NaarModel(entiteit);
        }

        public async Task<bool> Bijwerken(GebruikerModel gebruiker, CancellationToken cancellationToken)
        {
            var entiteit = await _context.Gebruikers
                .FirstOrDefaultAsync(x => x.Id == gebruiker.Id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            entiteit.HogentId = gebruiker.HogentId;
            entiteit.IdentityserverId = gebruiker.IdentityserverId;
            entiteit.Naam = gebruiker.Naam;
            entiteit.Email = gebruiker.Email;
            entiteit.Rol = gebruiker.Rol;
            entiteit.AangemaaktOp = gebruiker.AangemaaktOp;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken)
        {
            var entiteit = await _context.Gebruikers
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            _context.Gebruikers.Remove(entiteit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static GebruikerModel NaarModel(Gebruiker entiteit)
        {
            return new GebruikerModel
            {
                Id = entiteit.Id,
                HogentId = entiteit.HogentId,
                IdentityserverId = entiteit.IdentityserverId,
                Naam = entiteit.Naam,
                Email = entiteit.Email,
                Rol = entiteit.Rol,
                AangemaaktOp = entiteit.AangemaaktOp
            };
        }

        private static Gebruiker NaarEntity(GebruikerModel model)
        {
            return new Gebruiker
            {
                HogentId = model.HogentId,
                IdentityserverId = model.IdentityserverId,
                Naam = model.Naam,
                Email = model.Email,
                Rol = model.Rol,
                AangemaaktOp = model.AangemaaktOp
            };
        }
    }
}
