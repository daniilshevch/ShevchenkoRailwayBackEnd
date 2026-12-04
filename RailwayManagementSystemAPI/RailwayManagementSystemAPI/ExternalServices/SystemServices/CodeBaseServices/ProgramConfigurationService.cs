using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RailwayCore.Context;
using RailwayCore.InternalServices.CoreServices.Implementations;
using RailwayCore.InternalServices.CoreServices.Interfaces;
using RailwayCore.InternalServices.ExecutiveServices.TicketManagementServices.Implementations;
using RailwayCore.InternalServices.ExecutiveServices.TicketManagementServices.Interfaces;
using RailwayCore.InternalServices.ExecutiveServices.TrainAssignmentServices.Implementations;
using RailwayCore.InternalServices.ExecutiveServices.TrainAssignmentServices.Interfaces;
using RailwayCore.InternalServices.ExecutiveServices.TrainRouteSearchServices.Implementations;
using RailwayCore.InternalServices.ExecutiveServices.TrainRouteSearchServices.Interfaces;
using RailwayCore.InternalServices.ModelRepositories.Implementations;
using RailwayCore.InternalServices.ModelRepositories.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.AdminServices.ModelRepositoryServices.Implementations;
using RailwayManagementSystemAPI.ExternalServices.AdminServices.ModelRepositoryServices.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.AdminServices.TrainAssignmentServices.Implementations;
using RailwayManagementSystemAPI.ExternalServices.AdminServices.TrainAssignmentServices.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.ClientServices.Implementations;
using RailwayManagementSystemAPI.ExternalServices.ClientServices.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.EmailServices.Implementations;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.EmailServices.Interfaces;
using System.Text;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.SystemAuthenticationServices;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.TicketFormationServices.Implementations;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.TicketFormationServices.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.TranslationServices.Translators.Implementations;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.TranslationServices.Translators.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.AdminServices.CarriageAssistantServices.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.AdminServices.CarriageAssistantServices.Implementations;

namespace RailwayManagementSystemAPI.ExternalServices.SystemServices.CodeBaseServices
{
    public class LogicalServiceConfigurationManager
    {
        public void ConfigureModelRepositories(IServiceCollection services)
        {
            services.AddScoped<IRailwayBranchRepository, RailwayBranchRepository>();
            services.AddScoped<IStationRepository, StationRepository>();
            services.AddScoped<ITrainRouteRepository, TrainRouteRepository>();
            services.AddScoped<ITrainRouteOnDateRepository, TrainRouteOnDateRepository>();
            services.AddScoped<ITrainRouteOnDateOnStationRepository, TrainRouteOnDateOnStationRepository>();
            services.AddScoped<IPassengerCarriageRepository, PassengerCarriageRepository>();
            services.AddScoped<IPassengerCarriageOnTrainRouteOnDateRepository, PassengerCarriageOnTrainRouteOnDateRepository>();
            services.AddScoped<IImageRepository, ImageRepository>();
            services.AddScoped<ITicketBookingRepository, TicketBookingRepository>();    
            
            //services.AddScoped<RailwayBranchRepository>();
            //services.AddScoped<StationRepository>();
            //services.AddScoped<TrainRouteRepository>();
            //services.AddScoped<TrainRouteOnDateRepository>();
            //services.AddScoped<TrainRouteOnDateOnStationRepository>();
            //services.AddScoped<PassengerCarriageRepository>();
            //services.AddScoped<PassengerCarriageOnTrainRouteOnDateRepository>();
            //services.AddScoped<ImageRepository>();
            //services.AddScoped<TicketBookingRepository>();
        }
        public void ConfigureTicketManagementExecutiveServices(IServiceCollection services)
        {
            services.AddScoped<ITicketAvailabilityCheckService, TicketAvailabilityCheckService>();
            services.AddScoped<ITicketAllocationService, TicketAllocationService>();
            services.AddScoped<ITicketBookingTimerService, TicketBookingTimerService>();
            services.AddScoped<ITicketSystemManipulationService, TicketSystemManipulationService>();
            services.AddScoped<ITicketUserManipulationService, TicketUserManipulationService>();

            //services.AddScoped<TicketAvailabilityCheckService>();
            //services.AddScoped<TicketAllocationService>();
            //services.AddScoped<TicketBookingTimerService>();
            //services.AddScoped<TicketSystemManipulationService>();
            //services.AddScoped<TicketUserManipulationService>();
        }
        public void ConfigureTrainRouteSearchExecutiveServices(IServiceCollection services)
        {
            services.AddScoped<ITrainTripsSearchService, TrainTripsSearchService>();
            services.AddScoped<ITrainScheduleSearchService, TrainScheduleSearchService>();
            services.AddScoped<ITrainSquadSearchService, TrainSquadSearchService>();

            //services.AddScoped<TrainTripsSearchService>();
            //services.AddScoped<TrainScheduleSearchService>();
            //services.AddScoped<TrainSquadSearchService>();
        }
        public void ConfigureTrainAssignmentExecutiveServices(IServiceCollection services)
        {
            services.AddScoped<ITrainSquadCopyService, TrainSquadCopyService>();
            services.AddScoped<ITrainScheduleCopyService, TrainScheduleCopyService>();

            //services.AddScoped<TrainSquadCopyService>();
            //services.AddScoped<TrainScheduleCopyService>();
        }
        public void ConfigureCoreServices(IServiceCollection services)
        {
            services.AddScoped<IFullTrainAssignementService, FullTrainAssignementService>();
            services.AddScoped<IFullTrainRouteSearchService, FullTrainRouteSearchService>();
            services.AddScoped<IFullTicketManagementService, FullTicketManagementService>();

            //services.AddScoped<FullTrainAssignementService>();
            //services.AddScoped<FullTrainRouteSearchService>();
            //services.AddScoped<FullTicketManagementService>();
        }
        public void ConfigureModelRepositoryServices(IServiceCollection services)
        {
            services.AddScoped<ICarriageAssignmentRepositoryService, CarriageAssignmentRepositoryService>();
            services.AddScoped<ITrainStopRepositoryService, TrainStopRepositoryService>();
            services.AddScoped<ITrainRouteRepositoryService, TrainRouteRepositoryService>();
            services.AddScoped<ITrainRaceRepositoryService, TrainRaceRepositoryService>();
            services.AddScoped<IPassengerCarriageRepositoryService, PassengerCarriageRepositoryService>();
            services.AddScoped<IStationRepositoryService, StationRepositoryService>();
            services.AddScoped<ITicketBookingRepositoryService, TicketBookingRepositoryService>();
            services.AddScoped<IUserRepository, UserRepository>();

            //services.AddScoped<CarriageAssignmentRepositoryService>();
            //services.AddScoped<TrainStopRepositoryService>();
            //services.AddScoped<TrainRouteRepositoryService>();
            //services.AddScoped<TrainRaceRepositoryService>();
            //services.AddScoped<PassengerCarriageRepositoryService>();
            //services.AddScoped<StationRepositoryService>();
            //services.AddScoped<TicketBookingRepositoryService>();
        }
        public void ConfigureClientServices(IServiceCollection services)
        {
            services.AddScoped<ITrainRouteWithBookingsSearchService, TrainRouteWithBookingsSearchService>();
            services.AddScoped<ICompleteTicketBookingProcessingService, CompleteTicketBookingProcessingService>();
            services.AddScoped<IUserAccountAuthenticationService, UserAccountAuthenticationService>();
            services.AddScoped<IUserGoogleAccountAuthenticationService, UserGoogleAccountAuthenticationService>();
            services.AddScoped<IUserProfileManagementService, UserProfileManagementService>();
            services.AddScoped<IUserTicketManagementService, UserTicketManagementService>();

            //services.AddScoped<TrainRouteWithBookingsSearchService>();
            //services.AddScoped<CompleteTicketBookingProcessingService>();
            //services.AddScoped<UserAccountAuthenticationService>();
            //services.AddScoped<UserProfileManagementService>();
            //services.AddScoped<UserTicketManagementService>();
        }
        public void ConfigureAdminServices(IServiceCollection services)
        {
            services.AddScoped<IApiTrainAssignmentService, ApiTrainAssignmentService>();
            services.AddScoped<ICarriageAssistantTicketAggregationService, CarriageAssistantTicketAggregationService>();
        }
        public void ConfigureSystemTranslators(IServiceCollection services)
        {
            services.AddSingleton<IStationTranslator, StationTranslator>();
            services.AddSingleton<ICarriageTypeTranslator, CarriageTypeTranslator>();
            services.AddSingleton<ITrainRoutesTranslator, TrainRoutesTranslator>();
            services.AddSingleton<ITicketStatusTranslator, TicketStatusTranslator>();
        }
        public void ConfigureSystemServices(IServiceCollection services)
        {
            services.AddScoped<SystemAuthenticationService>();
            services.AddHostedService<ExpiredTicketBookingsRemovingService>();
            services.AddHostedService<TicketBookingArchivatorService>();
            services.AddSingleton<IQRCodeGeneratorService, QRCodeGeneratorService>();
            services.AddScoped<IEmailTicketSender, GmailSmtpTicketSender>();
            services.AddScoped<IPdfTicketGeneratorService, PdfTicketGeneratorService>();
            services.AddScoped<ITicketProfileBuilder, TicketProfileBuilder>();
        }
    }
    public class SwaggerDocumentationConfigurationManager
    {
        public void ConfigureSwagger(IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.EnableAnnotations();
                //options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Shevchenko Railway Management System", Version = "v1" });
                options.SwaggerDoc("Admin Controllers", new OpenApiInfo
                {
                    Title = "Admin Controllers",
                    Version = "v1"
                });
                options.SwaggerDoc("Client Controllers", new OpenApiInfo
                {
                    Title = "Client Controllers",
                    Version = "v1"
                });
                options.SwaggerDoc("System Controllers", new OpenApiInfo
                {
                    Title = "System Controllers",
                    Version = "v1"
                });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter jwt-token"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
                string xml_file = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                string xml_path = Path.Combine(AppContext.BaseDirectory, xml_file);
                options.IncludeXmlComments(xml_path);
            });
        }
        public void UseSwagger(WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger(options =>
                {
                    // За nginx (PathBase = /api) запити з "Try it out" мають іти на /api/...
                    options.PreSerializeFilters.Add((document, request) =>
                    {
                        if (request.PathBase.HasValue)
                        {
                            document.Servers = new List<OpenApiServer> { new OpenApiServer { Url = request.PathBase.Value } };
                        }
                    });
                });
                app.UseSwaggerUI(options =>
                {
                    // Відносні шляхи (від /swagger/index.html), щоб працювало і локально, і під /api
                    options.SwaggerEndpoint("Admin Controllers/swagger.json", "Admin Controllers");
                    options.SwaggerEndpoint("Client Controllers/swagger.json", "Client Controllers");
                    options.SwaggerEndpoint("System Controllers/swagger.json", "System Controllers");
                });
            }
        }
    }
    public class AuthenticationAndAuthorizationConfigurationManager
    {
        public AuthenticationBuilder ConfigureGeneralAuthenticationProperties(IServiceCollection services)
        {
            AuthenticationBuilder authentication_builder = services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            });
            services.AddAuthorization();
            return authentication_builder;
        }
        public void ConfigureJwtAuthenticationAndAuthorization(AuthenticationBuilder authentication_builder, IConfiguration configuration)
        {
            authentication_builder
                .AddJwtBearer((options) => options.TokenValidationParameters = new TokenValidationParameters
                {
                   ValidateAudience = true,
                   ValidateIssuer = true,
                   ValidateLifetime = true,
                   ValidateIssuerSigningKey = true,
                   ValidAudience = configuration["JwtAuthentication:Audience"],
                   ValidIssuer = configuration["JwtAuthentication:Issuer"],
                   IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtAuthentication:SecretKey"]!))
                });
        }
        public void ConfigureGoogleAuthentication(AuthenticationBuilder authentication_builder, IConfiguration configuration)
        {
           authentication_builder.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme).AddGoogle((options) =>
            {
                string? client_id = configuration["Authentication:Google:ClientId"];
                if (client_id is null)
                {
                    throw new ArgumentNullException(nameof(client_id));
                }
                string? client_secret = configuration["Authentication:Google:ClientSecret"];
                if (client_secret is null)
                {
                    throw new ArgumentNullException(nameof(client_secret));
                }
                options.ClientId = client_id;
                options.ClientSecret = client_secret;
                options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.ClaimActions.MapJsonKey("urn:google:picture", "picture", "url");
                // За замовчуванням correlation-cookie має SameSite=None, а браузери приймають такі cookie лише по HTTPS.
                // Lax працює і по HTTP (Docker на localhost): Google повертає користувача звичайним переходом (GET),
                // при якому Lax-cookie надсилаються.
                options.CorrelationCookie.SameSite = SameSiteMode.Lax;
                // За замовчуванням cookie завжди Secure; SameAsRequest — Secure лише коли запит прийшов по HTTPS
                options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                // Помилка повернення з Google (напр. "Correlation failed" після кнопки "Назад" — одноразова cookie вже використана):
                // замість 500 повертаємо користувача на сторінку, з якої він почав вхід, щоб він міг увійти ще раз
                options.Events.OnRemoteFailure = context =>
                {
                    string? return_url = GetGoogleLoginReturnUrl(context.Properties?.RedirectUri);
                    if (return_url is not null)
                    {
                        context.Response.Redirect(return_url);
                    }
                    else
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    }
                    context.HandleResponse();
                    return Task.CompletedTask;
                };
            });
        }
        // RedirectUri з захищеного state (його неможливо підробити) — адреса колбеку з параметром returnUrl сторінки фронтенду
        private static string? GetGoogleLoginReturnUrl(string? callback_redirect_uri)
        {
            if (string.IsNullOrEmpty(callback_redirect_uri))
            {
                return null;
            }
            int query_start = callback_redirect_uri.IndexOf('?');
            if (query_start < 0)
            {
                return null;
            }
            string? return_url = Microsoft.AspNetCore.WebUtilities.QueryHelpers
                .ParseQuery(callback_redirect_uri[query_start..])["returnUrl"].FirstOrDefault();
            return string.IsNullOrEmpty(return_url) ? null : return_url;
        }
        public void UseJwtAuthenticationAndAuthorization(WebApplication app)
        {
            app.UseAuthentication();
            app.UseAuthorization();
        }
    }
    public class DatabaseConnectionConfiguration
    {
        // Рядок підключення: ConnectionStrings:RailwayDatabase (локально — appsettings.Development.json,
        // у Docker — змінна середовища ConnectionStrings__RailwayDatabase)
        public void ConfigureDbContext(IServiceCollection services, IConfiguration configuration)
        {
            string connection_string = configuration.GetConnectionString(AppDbContext.ConnectionStringName)
                ?? throw new InvalidOperationException($"Connection string '{AppDbContext.ConnectionStringName}' is not configured. " +
                $"Set ConnectionStrings:{AppDbContext.ConnectionStringName} in appsettings.Development.json or the {AppDbContext.ConnectionStringEnvironmentVariable} environment variable.");
            services.AddDbContext<AppDbContext>(options => AppDbContext.ConfigureMySql(options, connection_string));
            services.AddScoped<ITransactionManager, TransactionManager>();
        }
        public void ApplyMigrationsIfEnabled(WebApplication app)
        {
            if (!app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
            {
                return;
            }
            using IServiceScope scope = app.Services.CreateScope();
            AppDbContext context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.Migrate();
        }
    }
    public class WebConnectionConfiguration
    {
        public void ConfigureCorsPolicy(IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend",
                    policy =>
                    {
                        policy
                            .AllowAnyOrigin()
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });
        }
        public void UseCorsPolicy(WebApplication app)
        {
            app.UseCors("AllowFrontend");
        }
        public void ConfigureReverseProxy(IServiceCollection services)
        {
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
                    | ForwardedHeaders.XForwardedHost | ForwardedHeaders.XForwardedPrefix;
                // Проксі (nginx) знаходиться у внутрішній мережі Docker, його IP заздалегідь невідомий
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });
        }
        // Вмикається через ReverseProxy:Enabled (у Docker, де бекенд стоїть за nginx під префіксом /api).
        // Тоді схема, хост і PathBase (/api) беруться із заголовків X-Forwarded-*, і бекенд будує правильні
        // зовнішні адреси (redirect_uri для Google, Url.Action, Swagger).
        public void UseReverseProxyIfEnabled(WebApplication app)
        {
            if (!app.Configuration.GetValue<bool>("ReverseProxy:Enabled"))
            {
                return;
            }
            app.UseForwardedHeaders();
        }
    }
    public class ProgramConfigurationService
    {
        public static LogicalServiceConfigurationManager LogicalServiceConfigurationManager = new LogicalServiceConfigurationManager();
        
        public static SwaggerDocumentationConfigurationManager SwaggerDocumentationConfigurationManager = 
            new SwaggerDocumentationConfigurationManager();
        
        public static AuthenticationAndAuthorizationConfigurationManager AuthenticationAndAuthorizationConfigurationManager = 
            new AuthenticationAndAuthorizationConfigurationManager();

        public static DatabaseConnectionConfiguration DatabaseConnectionConfiguration = new DatabaseConnectionConfiguration();

        public static WebConnectionConfiguration WebConnectionConfiguration = new WebConnectionConfiguration();
    }
}
