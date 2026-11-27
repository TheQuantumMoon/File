using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Services.Services;
using HWT.Storage.Repositories;

namespace HWT.Api.Configuratie;

public static class ServiceRegistrations
{
    public static IServiceCollection DienstenRegistreren(this IServiceCollection services)
    {
        services.AddScoped<IDatasetVersieRepository, DatasetVersieRepository>();
        services.AddScoped<IDatasetVersieService, DatasetVersieService>();
        services.AddScoped<IGebruikerRepository, GebruikerRepository>();
        services.AddScoped<IGebruikerService, GebruikerService>();
        services.AddScoped<ILocatieRepository, LocatieRepository>();
        services.AddScoped<ILocatieService, LocatieService>();
        services.AddScoped<IMetingRepository, MetingRepository>();
        services.AddScoped<IMetingService, MetingService>();
        services.AddScoped<IParameterRepository, ParameterRepository>();
        services.AddScoped<IParameterService, ParameterService>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IStaalnameRepository, StaalnameRepository>();
        services.AddScoped<IStaalnameService, StaalnameService>();
        services.AddScoped<IWijzigingLogRepository, WijzigingLogRepository>();
        services.AddScoped<IWijzigingLogService, WijzigingLogService>();


        return services;
    }
}