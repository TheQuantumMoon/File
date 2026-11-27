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

    public class ParameterRepository : IParameterRepository
    {
        private readonly ProjectdbContext _context;

        public ParameterRepository(ProjectdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ParameterModel>> AlleOphalen(CancellationToken cancellationToken = default)
        {
            var parameters = await _context.Parameters
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return parameters.Select(NaarModel);
        }

        public async Task<ParameterModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default)
        {
            var parameter = await _context.Parameters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return parameter is null ? null : NaarModel(parameter);
        }

        public async Task<ParameterModel> Aanmaken(ParameterModel parameter, CancellationToken cancellationToken = default)
        {
            var entiteit = NaarEntity(parameter);
            _context.Parameters.Add(entiteit);
            await _context.SaveChangesAsync(cancellationToken);

            return NaarModel(entiteit);
        }

        public async Task<bool> Bijwerken(ParameterModel parameter, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Parameters
                .FirstOrDefaultAsync(x => x.Id == parameter.Id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            entiteit.Code = parameter.Code;
            entiteit.Naam = parameter.Naam;
            entiteit.StandaardEenheid = parameter.StandaardEenheid;
            entiteit.Categorie = parameter.Categorie;
            entiteit.IsActief = parameter.IsActief;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Parameters
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            _context.Parameters.Remove(entiteit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static ParameterModel NaarModel(Parameter entiteit)
        {
            return new ParameterModel
            {
                Id = entiteit.Id,
                Code = entiteit.Code,
                Naam = entiteit.Naam,
                StandaardEenheid = entiteit.StandaardEenheid,
                Categorie = entiteit.Categorie,
                IsActief = entiteit.IsActief
            };
        }

        private static Parameter NaarEntity(ParameterModel model)
        {
            return new Parameter
            {
                Code = model.Code,
                Naam = model.Naam,
                StandaardEenheid = model.StandaardEenheid,
                Categorie = model.Categorie,
                IsActief = model.IsActief
            };
        }
    }
}
