using AutoMapper;
using Core.Helpers;
using Core.Interfaces.Repositories;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;
using Presentation.Helpers;
using System.Reflection;

public static class ScopeExtensions
{
    private static readonly Assembly CoreAssembly = Assembly.Load("Core");
    private static readonly Assembly DataAccessAssembly = Assembly.Load("DataAccessLayer");
    private static readonly Assembly PresentationAssembly = Assembly.Load("Presentation");

    public static IServiceCollection AddScopeInjection(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGeneralRepository<>), typeof(GeneralRepository<>));

        services.AddServices();
        RegisterRepositories(services, DataAccessAssembly);
        RegisterMappingProfile(services);

        services.AddScoped<RoleManager<IdentityRole>>();
        services.AddScoped<UserManager<IdentityUser>>();
       

        services.AddSingleton<PricingHelpers>();

        return services;
    }
    private static void RegisterMappingProfile(IServiceCollection services)
    {
        var requestTypes = CoreAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Request"))
            .ToList();

        var presenterTypes = PresentationAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Presenter"))
            .ToList();

        var mapperConfiguration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();

            foreach (var requestType in requestTypes)
            {
                var correspondingPresenter = presenterTypes
                    .FirstOrDefault(p =>
                        ExtractRootName(p.Name, "Presenter") == ExtractRootName(requestType.Name, "Request"));

                if (correspondingPresenter != null)
                {
                    cfg.CreateMap(correspondingPresenter, requestType);
                    cfg.CreateMap(requestType, correspondingPresenter); // Optional reverse mapping
                    Console.WriteLine($"Mapping created: {correspondingPresenter.Name} -> {requestType.Name}");
                }
            }
        });
        services.AddSingleton(mapperConfiguration.CreateMapper());
    }

    private static void RegisterRepositories(IServiceCollection services, Assembly assembly)
    {
        var types = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericType)
            .Where(t => t.GetInterfaces().Any(i => i.Assembly.GetName().Name == "Core"))
            .ToList();

        foreach (var type in types)
        {
            var interfaces = type.GetInterfaces()
                .Where(i => i.Assembly.GetName().Name == "Core");

            foreach (var @interface in interfaces)
            {
                if (!services.Any(s => s.ServiceType == @interface))
                {
                    services.AddScoped(@interface, type);
                }
            }
        }
    }

    private static void RegisterServices(IServiceCollection services, Assembly assembly)
    {
        var types = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericType)
            .Where(t => t.GetInterfaces().Any(i => i.Name == $"I{t.Name}"))
            .ToList();

        foreach (var type in types)
        {
            var interfaces = type.GetInterfaces();

            foreach (var @interface in interfaces)
            {
                if (!services.Any(s => s.ServiceType == @interface))
                {
                    services.AddScoped(@interface, type);
                }
            }
        }
    }

    private static string ExtractRootName(string typeName, string suffix)
    {
        return typeName.EndsWith(suffix)
            ? typeName.Substring(0, typeName.Length - suffix.Length)
            : typeName;
    }
}
