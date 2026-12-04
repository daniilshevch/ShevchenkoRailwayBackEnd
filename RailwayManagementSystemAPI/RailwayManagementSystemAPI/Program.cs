using Microsoft.AspNetCore.Authentication;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.CodeBaseServices;

class Server
{
    //GEN1
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        IServiceCollection services = builder.Services;
        IConfiguration configuration = builder.Configuration;


        //Authentication and Authorization
        AuthenticationBuilder authentication_builder = ProgramConfigurationService.AuthenticationAndAuthorizationConfigurationManager
            .ConfigureGeneralAuthenticationProperties(services);
        ProgramConfigurationService.AuthenticationAndAuthorizationConfigurationManager
            .ConfigureJwtAuthenticationAndAuthorization(authentication_builder, configuration);
        ProgramConfigurationService.AuthenticationAndAuthorizationConfigurationManager
            .ConfigureGoogleAuthentication(authentication_builder, configuration);
        
        services.AddHttpContextAccessor();
        services.AddControllers();
        //Database
        ProgramConfigurationService.DatabaseConnectionConfiguration.ConfigureDbContext(services, configuration);
        //ModelRepositories
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureModelRepositories(services);
        //ExecutiveServices
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureTicketManagementExecutiveServices(services);
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureTrainRouteSearchExecutiveServices(services);
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureTrainAssignmentExecutiveServices(services);
        //CoreServices
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureCoreServices(services);
        //ApiServices
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureModelRepositoryServices(services);
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureClientServices(services);
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureAdminServices(services);
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureSystemServices(services);
        ProgramConfigurationService.LogicalServiceConfigurationManager.ConfigureSystemTranslators(services);
        //Swagger
        ProgramConfigurationService.SwaggerDocumentationConfigurationManager.ConfigureSwagger(services);
        //Cors
        ProgramConfigurationService.WebConnectionConfiguration.ConfigureCorsPolicy(services);
        //Reverse proxy (nginx in Docker)
        ProgramConfigurationService.WebConnectionConfiguration.ConfigureReverseProxy(services);



        WebApplication app = builder.Build();
        //Reverse proxy headers (must run before other middleware; enabled via ReverseProxy:Enabled, e.g. in Docker)
        ProgramConfigurationService.WebConnectionConfiguration.UseReverseProxyIfEnabled(app);
        //Database migrations (enabled via Database:ApplyMigrationsOnStartup, e.g. in Docker)
        ProgramConfigurationService.DatabaseConnectionConfiguration.ApplyMigrationsIfEnabled(app);
        //Cors
        ProgramConfigurationService.WebConnectionConfiguration.UseCorsPolicy(app);
        //Authentication and Authorization
        ProgramConfigurationService.AuthenticationAndAuthorizationConfigurationManager.UseJwtAuthenticationAndAuthorization(app);
        //Swagger
        ProgramConfigurationService.SwaggerDocumentationConfigurationManager.UseSwagger(app);


        //HTTPS redirect is not needed behind nginx in Docker (the site runs over HTTP there)
        if (!app.Configuration.GetValue<bool>("ReverseProxy:Enabled"))
        {
            app.UseHttpsRedirection();
        }
        app.MapControllers();
        app.Run();
    }
}
