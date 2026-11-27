using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Models;
using HWT.EntityFramework;
using HWT.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace HWT.Storage.Repositories;

public class LocatieRepository : ILocatieRepository
{
    private readonly ProjectdbContext _context;

    public LocatieRepository(ProjectdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LocatieModel>> AlleOphalen(CancellationToken cancellationToken)
    {
        var locaties = await _context.Locaties
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return locaties.Select(NaarModel);
    }

    public async Task<LocatieModel?> OpIdOphalen(int id, CancellationToken cancellationToken)
    {
        var locatie = await _context.Locaties
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return locatie is null ? null : NaarModel(locatie);
    }

    public async Task<LocatieModel> Aanmaken(LocatieModel locatie, CancellationToken cancellationToken)
    {
        var entiteit = NaarEntity(locatie);
        _context.Locaties.Add(entiteit);
        await _context.SaveChangesAsync(cancellationToken);

        return NaarModel(entiteit);
    }

    public async Task<bool> Bijwerken(LocatieModel locatie, CancellationToken cancellationToken)
    {
        var entiteit = await _context.Locaties
            .FirstOrDefaultAsync(x => x.Id == locatie.Id, cancellationToken);

        if (entiteit is null)
        {
            return false;
        }

        entiteit.Code = locatie.Code;
        entiteit.WaterloopNaam = locatie.WaterloopNaam;
        entiteit.Watertype = locatie.Watertype;
        entiteit.GpsLat = locatie.GpsLat;
        entiteit.GpsLon = locatie.GpsLon;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Verwijderen(int id, CancellationToken cancellationToken)
    {
        var entiteit = await _context.Locaties
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entiteit is null)
        {
            return false;
        }

        _context.Locaties.Remove(entiteit);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static LocatieModel NaarModel(Locatie entiteit)
    {
        return new LocatieModel
        {
            Id = entiteit.Id,
            Code = entiteit.Code,
            WaterloopNaam = entiteit.WaterloopNaam,
            Watertype = entiteit.Watertype,
            GpsLat = entiteit.GpsLat,
            GpsLon = entiteit.GpsLon
        };
    }

    private static Locatie NaarEntity(LocatieModel locatie)
    {
        return new Locatie
        {
            Code = locatie.Code,
            WaterloopNaam = locatie.WaterloopNaam,
            Watertype = locatie.Watertype,
            GpsLat = locatie.GpsLat,
            GpsLon = locatie.GpsLon
        };
    }
}