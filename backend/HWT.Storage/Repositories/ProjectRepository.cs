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

    public class ProjectRepository : IProjectRepository
    {
        private readonly ProjectdbContext _context;

        public ProjectRepository(ProjectdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectModel>> AlleOphalen(CancellationToken cancellationToken = default)
        {
            var projecten = await _context.Projects
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return projecten.Select(NaarModel);
        }

        public async Task<ProjectModel?> OpIdOphalen(int id, CancellationToken cancellationToken = default)
        {
            var project = await _context.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return project is null ? null : NaarModel(project);
        }

        public async Task<ProjectModel> Aanmaken(ProjectModel project, CancellationToken cancellationToken = default)
        {
            var entiteit = NaarEntity(project);
            _context.Projects.Add(entiteit);
            await _context.SaveChangesAsync(cancellationToken);

            return NaarModel(entiteit);
        }

        public async Task<bool> Bijwerken(ProjectModel project, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Projects
                .FirstOrDefaultAsync(x => x.Id == project.Id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            entiteit.AangemaaktDoorId = project.AangemaaktDoorId;
            entiteit.ProjectCode = project.ProjectCode;
            entiteit.Titel = project.Titel;
            entiteit.TypeAnalyse = project.TypeAnalyse;
            entiteit.BeschrijvingMetadata = project.BeschrijvingMetadata;
            entiteit.SharepointUrl = project.SharepointUrl;
            entiteit.CkanPackageId = project.CkanPackageId;
            entiteit.IsHistorisch = project.IsHistorisch;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken = default)
        {
            var entiteit = await _context.Projects
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entiteit is null)
            {
                return false;
            }

            _context.Projects.Remove(entiteit);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static ProjectModel NaarModel(Project entiteit)
        {
            return new ProjectModel
            {
                Id = entiteit.Id,
                AangemaaktDoorId = entiteit.AangemaaktDoorId,
                ProjectCode = entiteit.ProjectCode,
                Titel = entiteit.Titel,
                TypeAnalyse = entiteit.TypeAnalyse,
                BeschrijvingMetadata = entiteit.BeschrijvingMetadata,
                SharepointUrl = entiteit.SharepointUrl,
                CkanPackageId = entiteit.CkanPackageId,
                IsHistorisch = entiteit.IsHistorisch
            };
        }

        private static Project NaarEntity(ProjectModel model)
        {
            return new Project
            {
                AangemaaktDoorId = model.AangemaaktDoorId,
                ProjectCode = model.ProjectCode,
                Titel = model.Titel,
                TypeAnalyse = model.TypeAnalyse,
                BeschrijvingMetadata = model.BeschrijvingMetadata,
                SharepointUrl = model.SharepointUrl,
                CkanPackageId = model.CkanPackageId,
                IsHistorisch = model.IsHistorisch
            };
        }
    }
}
