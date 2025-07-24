// ***********************************************************************
// <copyright file="Startup.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite
{
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Text.Json.Serialization;
    using System.Threading;

    using AspNetCoreRateLimit;
    using Azure.Core;
    using Azure.Identity;
    using Azure.Messaging.ServiceBus;

    using Microsoft.ApplicationInsights.Extensibility;

    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.HttpOverrides;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.AspNetCore.Rewrite;
    using Microsoft.AspNetCore.StaticFiles;

    using Microsoft.Azure.Devices.Common;
    using Microsoft.Azure.Search;
    using Microsoft.Azure.Storage;

    using Microsoft.EntityFrameworkCore;

    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Configuration.OptionsConfiguration;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Auth.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Configurations;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Mapping;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.DAL.StorageTable;
    using Microsoft.Learning.Mlx.DAL.Triggers.GroupAction;
    using Microsoft.Learning.Mlx.DAL.Triggers.UserLogin;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.FrontEnd.AsyncStartupTasks;
    using Microsoft.Learning.Mlx.FrontEnd.Data;
    using Microsoft.Learning.Mlx.FrontEnd.Extensions;
    using Microsoft.Learning.Mlx.FrontEnd.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Middlewares;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Courses.V1;
    using Microsoft.Learning.Mlx.FrontEnd.Models.LearningPaths.V1;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.FrontEnd.Security;
    using Microsoft.Learning.Mlx.FrontEnd.Swagger;
    using Microsoft.Learning.Mlx.Internationalization;
    using Microsoft.Learning.Mlx.MCTEventFramework.Implementation;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.MCTMediaServices.Interfaces;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.BackgroundJobs;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.MigrationOperations;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Microsoft.Learning.Mlx.SAL.Offline;
    using Microsoft.Learning.Mlx.StAL;

    using Microsoft.Net.Http.Headers;

    using Microsoft.OpenApi.Models;

    using Newtonsoft.Json.Serialization;

    using PDFHelper;
    
    using Polly;

    using Polly.Extensions.Http;
    using Polly.Retry;
    using Quartz;

    using Serilog;
    using Serilog.Formatting.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;
    using Constants = Microsoft.Learning.Mlx.Commons.Constants;
    using SameSiteMode = Microsoft.AspNetCore.Http.SameSiteMode;

    /// <summary>
    /// Class Startup
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="Startup"/> class.
    /// </remarks>
    /// <param name="configuration">Configuration instance</param>
    public class Startup(IConfiguration configuration)
    {
        private readonly IConfiguration Configuration = configuration;

        /// <summary>
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <param name="environment">Environment information</param>
        public void ConfigureServices(IServiceCollection services, IWebHostEnvironment environment)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Don't move this as some of the DI logic depends on configuration classes to be initialized correctly.
            ConfigHelper.Init(Configuration);
            ConfigureStartupErrorPage();
            SecretsHelper.PopulateSecrets(Configuration);

            if (ConfigHelper.HubDevice)
            {
                Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(Configuration)
                    .WriteTo.File(new JsonFormatter(), string.Concat(Constants.OfflineLogFilesLocation, Constants.OfflineLogFilenameFormat), rollingInterval: RollingInterval.Day, fileSizeLimitBytes: ConfigHelper.OfflineLogFileSizeLimitInMB * 1048576, retainedFileCountLimit: ConfigHelper.OfflineLogRetainFileCount, shared: true, rollOnFileSizeLimit: true)
                    .Enrich.FromLogContext()
                    .Enrich.WithThreadId()
                    .CreateLogger();
            }

            ArgumentNullException.ThrowIfNullOrWhiteSpace(this.Configuration.GetConnectionString("MlxContainer"));
            if (!ConfigHelper.HubDevice)
            {
                ArgumentNullException.ThrowIfNullOrWhiteSpace(this.Configuration.GetValue<string>("APPLICATIONINSIGHTS_CONNECTION_STRING"));
            }

            // Add application insights DI logger and telemetry client
            services.AddApplicationInsightsTelemetry(options =>
            {
                options.ConnectionString = this.Configuration.GetValue<string>("APPLICATIONINSIGHTS_CONNECTION_STRING");
            });

            services.AddSingleton<SQLHelper>();
            services.AddSingleton<PhoneLoginHelper>();
            services.AddSingleton<HTTPRequestHelper>();
            services.AddSingleton<ConfigHelper>();

            services.AddHsts(options =>
            {
                options.Preload = true;
                options.IncludeSubDomains = true;
                options.MaxAge = TimeSpan.FromDays(365);
            });

            services.AddControllersWithViews()
                .AddJsonOptions(jsonOptions =>
                {
                    jsonOptions.JsonSerializerOptions.PropertyNamingPolicy = null;
                    jsonOptions.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            services.AddApiVersioning();

            if (ConfigHelper.EnableSwagger)
            {
                services.AddVersionedApiExplorer(options =>
                {
                    // This format groups the API versions in the format v1, v2 etc.
                    options.GroupNameFormat = "'v'V";
                    options.SubstituteApiVersionInUrl = true;
                });

                services.AddSwaggerGen(options =>
                {
                    options.SwaggerDoc(string.Format(SwaggerConstants.DocName, "1"), new OpenApiInfo()
                    {
                        Title = string.Format(SwaggerConstants.DocTitle, "1"),
                        Description = string.Format(SwaggerConstants.DocDescription, "1"),
                        Version = "v1"
                    });

                    options.SwaggerDoc(string.Format(SwaggerConstants.DocName, "2"), new OpenApiInfo()
                    {
                        Title = string.Format(SwaggerConstants.DocTitle, "2"),
                        Description = string.Format(SwaggerConstants.DocDescription, "2"),
                        Version = "v2"
                    });

                    options.SwaggerDoc(string.Format(SwaggerConstants.DocName, "3"), new OpenApiInfo()
                    {
                        Title = string.Format(SwaggerConstants.DocTitle, "3"),
                        Description = string.Format(SwaggerConstants.DocDescription, "3"),
                        Version = "v3"
                    });

                    options.SwaggerDoc(string.Format(SwaggerConstants.DocName, "4"), new OpenApiInfo()
                    {
                        Title = string.Format(SwaggerConstants.DocTitle, "4"),
                        Description = string.Format(SwaggerConstants.DocDescription, "4"),
                        Version = "v4"
                    });

                    options.IncludeXmlComments(string.Format(SwaggerConstants.CommentsFilePath, AppDomain.CurrentDomain.BaseDirectory));

                    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Name = Microsoft.Learning.Mlx.Commons.Constants.AuthorizationHeader,
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        Description = SwaggerConstants.SwaggerAuthorizationHeaderDescription,
                        Scheme = "Bearer"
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
                            Array.Empty<string>()
                        }
                    });
                });
            }

            // HTTP Context
            services.AddHttpContextAccessor();

            AddMappers(services);

            // App configurations from env variables
            services.Configure<AbrConfiguration>(
                this.Configuration.GetSection("abrConfiguration"));

            // SAL services for dependency injection
            services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
            
            if (ConfigHelper.CertificateProvider == 1)
            {
                services.AddSingleton<IPDFHelper, IronPDFHelper>();
            } 
            else
            {
                services.AddSingleton<HTMLParser>();
                services.AddSingleton<IPDFHelper, QuestPDFHelper>();
            }
            
            services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
            services.AddSingleton<AuthorizationManager>();
            services.AddSingleton<UserContactMigrationCsvMapper>();
            services.AddSingleton<IOrganizationAdminServiceInternal, OrganizationAdminServiceInternal>();
            services.AddSingleton<ICertificateServiceInternal, CertificateServiceInternal>();
            services.AddSingleton<ICourseServiceInternal, CourseServiceInternal>();
            services.AddSingleton<ExternalCourseDataAccessorDigitalContent, ExternalCourseDataAccessorDigitalContent>();
            services.AddSingleton<ExternalCourseDataAccessorMSLearn, ExternalCourseDataAccessorMSLearn>();
            services.AddSingleton<ILessonServiceInternal, LessonServiceInternal>();
            services.AddSingleton<IManifestProxyServiceInternal, ManifestProxyServiceInternal>();
            services.AddSingleton<ISearchServiceInternal, SearchServiceInternal>();
            services.AddSingleton<IOTPServiceInternal, OTPServiceInternal>();
            services.AddSingleton<IQuizServiceInternal, QuizServiceInternal>();
            services.AddSingleton<IEditCourseServiceInternal, EditCourseServiceInternal>();
            services.AddSingleton<MsDigitalContentImportService, MsDigitalContentImportService>();
            services.AddSingleton<MsLearnContentImportService, MsLearnContentImportService>();
            services.AddSingleton<ICategoryServiceInternal, CategoryServiceInternal>();
            services.AddSingleton<IExternalContentService, ExternalContentService>();
            services.AddSingleton<IUserServiceInternal, UserServiceInternal>();
            services.AddSingleton<IProfileServiceInternal, ProfileServiceInternal>();
            services.AddSingleton<IProfileService, ProfileService>();
            services.AddSingleton<INotificationServiceInternal, NotificationServiceInternal>();
            services.AddSingleton<IOrganizationServiceInternal, OrganizationServiceInternal>();
            services.AddSingleton<IGroupServiceInternal, GroupServiceInternal>();
            services.AddSingleton<IReportsServiceInternal, ReportsServiceInternal>();
            services.AddSingleton<IAnalyticsServiceInternal, AnalyticsServiceInternal>();
            services.AddSingleton<IAdminServiceInternal, AdminServiceInternal>();
            services.AddSingleton<IExportServiceInternal, ExportServiceInternal>();
            services.AddSingleton<ILearningPathAdminServiceInternal, LearningPathAdminServiceInternal>();
            services.AddSingleton<ILearningPathLearnerServiceInternal, LearningPathLearnerServiceInternal>();
            services.AddSingleton<IDeploymentServiceInternal, DeploymentServiceInternal>();
            services.AddSingleton<IUserEnrollmentsService, UserEnrollmentsService>();
            services.AddSingleton<IUserProgressService, UserProgressService>();
            services.AddSingleton<ITelemetryInitializer, AppInsightsTelemetryInitializer>();
            services.AddSingleton<IForumsProvider, ForumsProvider>();
            services.AddSingleton<IAntiforgeryPolicy, SkipAntiforgeryPolicy>();
            services.AddSingleton<IFilterProvider, CSRFAuthorizeFilter>();
            services.AddSingleton<IEventProcessor, ServiceBusEventProcessor>();
            services.AddSingleton<IEventProcessorClient, ServiceBusEventProcessorClient>();
            services.AddSingleton(x =>
            {
                return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
            });
            services.AddSingleton<CloudStorage>();

            services.AddSingleton<TokenCredential>(x =>
            {
                TokenCredential tokenCredential;
                var clientId = this.Configuration.GetValue<string>("AZURE_CLIENT_ID");
                if (environment.IsProduction())
                {
                    tokenCredential = string.IsNullOrWhiteSpace(clientId) ? new ManagedIdentityCredential() : new ManagedIdentityCredential(clientId: clientId);
                }
                else
                {
                    tokenCredential = new DefaultAzureCredential(); // CodeQL [SM05137] This is non-production testing code which doesn't get invoked in production.
                }

                return tokenCredential;
            });

            // register service bus client
            services.AddSingleton(serviceProvider =>
            {
                var tokenCredential = serviceProvider.GetRequiredService<TokenCredential>();
                return new ServiceBusClient(ConfigHelper.ServiceBusNamespaceFQDN, tokenCredential);
            });

            services.AddSingleton(serviceProvider =>
            {
                var serviceBusNamespace = ConfigHelper.HubDevice
                                          ? Constants.FFMpegEncodingDummyServiceBusNamespace
                                          : ConfigHelper.FFMpegEncodingServiceBusNamespace;

                ArgumentNullException.ThrowIfNullOrWhiteSpace(serviceBusNamespace, "Service bus namespace for FFMpeg encoding pipeline is not configured.");

                var serviceBusFqdn = $"{serviceBusNamespace}.servicebus.windows.net";
                var tokenCredential = serviceProvider.GetRequiredService<TokenCredential>();

                return new ServiceBusClient(serviceBusFqdn, tokenCredential, new ServiceBusClientOptions()
                {
                    TransportType = ServiceBusTransportType.AmqpWebSockets
                });
            });

            services.AddSingleton<CloudStorageHelper>();
            services.AddSingleton(x =>
            {
                FileExtensionContentTypeProvider contentTypeProvider = new FileExtensionContentTypeProvider();
                contentTypeProvider.Mappings.Add(Constants.EpubContentTypeMapping);
                return contentTypeProvider;
            });

            services.AddSingleton<IEdgeDeviceServiceInternal, EdgeDeviceServiceInternal>();
            services.AddSingleton<IContentSyncServiceInternal, ContentSyncServiceInternal>();
            services.AddSingleton<ICBlobSAS, BlobSASCache>();
            services.AddSingleton<IGlobalConfigServiceInternal, GlobalConfigServiceInternal>();

            // Commenting this out as this is not getting used currently.
            // services.AddSingleton<ContentKnowledgeBase>();
            services.AddSingleton<ExternalContentStorageTableContext>();
            services.AddSingleton<ExternalContentMsLearnAPIContext>();
            services.AddSingleton<CommonImageHelper>();
            services.AddSingleton<CourseDataProvider>();
            services.AddSingleton<ContentExchangeHelper>();
            services.AddSingleton<DeploymentMigrationHelper>();
            services.AddSingleton<DeploymentVersionManager>();
            services.AddSingleton<NotificationHelper>();
            services.AddSingleton<OrganizationHelper>();
            services.AddSingleton<StandardisedTokenHelper>();
            services.AddSingleton<UserDataImportHelper>();

            services.AddSingleton<IEncodingService, FFMpegEncodingService>();
            services.AddSingleton<BackgroundJobsHelper>();
            services.AddSingleton<FileHelper>();
            services.AddSingleton<DeviceDataSyncProcessor>();
            services.AddSingleton<CommonTaskHelper>();
            services.AddSingleton<ScormHelper>();
            services.AddSingleton<Microsoft.Learning.Mlx.DAL.Helpers.CommonHelper>();
            services.AddSingleton<MaskingHelper>();
            services.AddSingleton<EditCourseHelper>();
            services.AddSingleton<ResourceValidator>();

            services.AddSingleton<BlobStore>();
            services.AddSingleton<BlobOperation>();
            services.AddSingleton<TeamsHelper>();
            services.AddSingleton<SecureAccessHelper>();
            services.AddSingleton<VideoCertificateHelper>();
            services.AddSingleton<VideoCertificateRetrievalHelper>();
            services.AddSingleton<VideoIndexerAPIsHelper>();
            services.AddSingleton<CognitiveSearchHelper>();
            services.AddSingleton<OpenAiAPIsHelper>();

            services.AddSingleton<QueueServiceProvider>();
            services.AddSingleton<StorageTableServiceProvider>();
            services.AddSingleton<NotificationProcessorFactory>();
            services.AddSingleton<IUserLoginService, UserLoginTriggerMicrosoftTeams>();
            services.AddSingleton<GroupActionTriggerServiceProvider>();
            services.AddSingleton<Microsoft.Learning.Mlx.SAL.API.APIAccessFactory>();

            // registering filters with singleton scope.
            services.AddSingleton<CultureSelectionAttribute>();
            services.AddSingleton<AutoValidateAntiforgeryTokenAttribute>();

            // Async operations
            services.AddSingleton<AsyncOperationOrchestrator>();
            services.AddSingleton<CourseUpdateAsyncProcessor>();
            services.AddSingleton<CourseDeletionAsyncProcessor>();
            services.AddSingleton<GroupCourseUserAdditionAsyncProcessor>();
            services.AddSingleton<SmartGroupUserUpdationAsyncProcessor>();
            services.AddSingleton<UserAdditionAsyncProcessor>();
            services.AddSingleton<UserDeletionAsyncProcessor>();
            services.AddSingleton<LearningPathCourseAssignmentAsyncProcessor>();
            services.AddSingleton<GroupLearningPathUpdationAsyncProcessor>();
            services.AddSingleton<GroupCourseRemovalAsyncProcessor>();
            services.AddSingleton<GroupUserRemovalAsyncProcessor>();
            services.AddSingleton<LearningPathCourseRemovalAsyncProcessor>();
            services.AddSingleton<CourseCertificateGenerationAsyncProcessor>();
            services.AddSingleton<LearningPathCertificateGenerationAsyncProcessor>();
            services.AddSingleton<OrgSettingSyncAsyncProcess>();

            services.AddSingleton<CertificateResetAsyncProcessor>();
            services.AddSingleton<CourseNotificationGenerationAsyncProcessor>();
            services.AddSingleton<LearningPathCourseUserAdditionAsyncProcessor>();
            services.AddSingleton<RestrictedCourseGroupCopyAsyncProcessor>();
            services.AddSingleton<CourseCompletionUpdateAsyncProcessor>();

            services.AddSingleton<LearnerSmartGroupMembershipUpdateAsyncProcessor>();
            services.AddSingleton<LearningPathCompletionUpdateAsyncProcessor>();
            services.AddSingleton<IOTHubConnectionHelper>();
            services.AddSingleton<OfflineContentSyncJsonHelper>();
            services.AddSingleton<SmartGroupOperationHelper>();
            services.AddSingleton<UserContentProgressDeletionAsyncProcessor>();
            services.AddSingleton<UpsertUsersAsyncProcessor>();
            services.AddSingleton<UserContactMigrationAsyncProcessor>();
            services.AddSingleton<AssignCourseToUsersAsyncProcessor>();
            services.AddSingleton<AddUsersToAGroupAsyncProcessor>();
            services.AddSingleton<UpdateCategoryOrganizationAsyncProcessor>();
            services.AddSingleton<SummaryGenerationAsyncProcessor>();
            services.AddSingleton<IndexDocFilesAsyncProcessor>();
            services.AddSingleton<IndexMediaFileAsyncProcessor>();

            // data migration
            services.AddSingleton<MigrationOperationsOrchestrator>();

            // Rate Limiting APIs
            AddRateLimiting(services);

            // TODO: Find a better way to do this. This is happening because offline related startup operations are being called in StartupBackgroundService.
            // Can try moving Offline related startup operations to a separate background service which is only called in case of Offline.
            services.AddSingleton<EdgeDeviceIdentityHelper>();
            services.AddSingleton<IotEdgeDeviceConnectionHelper>();
            services.AddSingleton<OfflineDeviceDetails>();
            services.AddSingleton<EdgeDeviceStartupOperations>();
            services.AddSingleton<IManageUserService, ManageUserService>();

            if ((ConfigHelper.IsContentSummarizationEnabled || ConfigHelper.OpenAIChatBotEnabled) && !ConfigHelper.CognitiveSearchServiceName.IsNullOrWhiteSpace() && !Secrets.GetCognitiveSearchAdminApiKey().IsNullOrWhiteSpace())
            {
                services.AddSingleton(x =>
                {
                    return new SearchServiceClient(ConfigHelper.CognitiveSearchServiceName, new SearchCredentials(Secrets.GetCognitiveSearchAdminApiKey()));
                });
            }
            else
            {
                services.AddSingleton(x =>
                {
                    return new SearchServiceClient(Constants.DummySearchServiceName, new SearchCredentials(Constants.DummySearchServiceApiKey));
                });
            }

            // Add Offline specific dependencies.
            services.AddSingleton<IOfflineEdgeDeviceInfoServiceInternal, OfflineEdgeDeviceInfoServiceInternal>();
            services.AddSingleton<IOfflinePendingCourseInfoServiceInternal, OfflinePendingCourseInfoServiceInternal>();

            if (ConfigHelper.HubDevice)
            {
                services.AddSingleton<EdgeDeviceContentSyncHelper>();
                services.AddSingleton<EdgeDeviceContentSyncJob>();
                services.AddSingleton<EdgeDeviceDataSyncJob>();
                services.AddSingleton<EdgeDeviceComputeJob>();
                services.AddSingleton<OfflineLogController>();
                services.AddSingleton<IOfflineLogServiceInternal, OfflineLogServiceInternal>();
            }

            // Http Client configuration for HLS manifest proxy service.
            services.AddHttpClient(Constants.HLSProxyHttpClient, client =>
            {
                client.Timeout = TimeSpan.FromSeconds(Constants.HLSProxyRequestTimeout);
            })
                .AddPolicyHandler(GetRetryPolicy())
                .SetHandlerLifetime(TimeSpan.FromMinutes(Constants.PooledConnectionTimeout))
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    return new SocketsHttpHandler
                    {
                        MaxConnectionsPerServer = Constants.HLSProxyMaxConnections,
                        PooledConnectionIdleTimeout = TimeSpan.FromMinutes(Constants.PooledConnectionTimeout)
                    };
                });

            // Http Client configuration for summarization service.
            services.AddHttpClient(Constants.SummaryGenerationHttpClient)
                .AddPolicyHandler(GetRetryPolicy());

            // Http Client configuration for otp service.
            services.AddHttpClient(Constants.PhoneAuthHttpClient)
                .AddPolicyHandler(GetRetryPolicy());

            // Http Client configuration for certificate service.
            services.AddHttpClient(Constants.CertificateHttpClient)
                .AddPolicyHandler(GetRetryPolicy());

            // Add app insights telemetry configurations
            services.AddHostedService<CustomTelemetryClientInitializer>();

            if (ConfigHelper.HubDevice)
            {
                services.AddDbContext<OfflineIdentityContext>(options =>
                   options.UseSqlServer(Configuration.GetConnectionString("IdentityConnectionString")));

                services.AddIdentityCore<OfflineApplicationUser>(options =>
                {
                    options.Password.RequireDigit = false;
                    options.Password.RequiredLength = 4;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                }).AddRoles<IdentityRole>()
                  .AddEntityFrameworkStores<OfflineIdentityContext>()
                  .AddSignInManager()
                  .AddDefaultTokenProviders()
                  .AddUserValidator<DeviceIdentityValidator<OfflineApplicationUser>>();

                services.AddAuthentication(o =>
                {
                    o.DefaultScheme = IdentityConstants.ApplicationScheme;
                    o.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                })
                .AddIdentityCookies(o => { });

                services.ConfigureApplicationCookie(options =>
                {
                    options.Cookie.Name = "Identity.Application";
                    options.LoginPath = "/Account/Login";
                    options.SlidingExpiration = true;
                    options.ExpireTimeSpan = TimeSpan.FromDays(30);
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = (ConfigHelper.AllowSiteEmbedding || ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams)) ? SameSiteMode.None : SameSiteMode.Lax;
                    options.Cookie.HttpOnly = true;
                });

                services.AddHostedService<HubDeviceInitializer>();

                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true; // lgtm [cs/do-not-disable-cert-validation] This is used for offline deployment.
            }
            else
            {
                // parse authentication identity provider type
                AuthenticationIdentity authenticationIdentity = (AuthenticationIdentity)ConfigHelper.IdpSelection;
                switch (authenticationIdentity)
                {
                    case AuthenticationIdentity.Email:
                        services.ConfigureAzureADB2CAuthentication(Configuration);
                        break;

                    case AuthenticationIdentity.AzureAD:
                        services.ConfigureEntraIDAuthentication(Configuration);
                        break;

                    default:
                        throw new InvalidOperationException($"The authentication identity type ${authenticationIdentity} is invalid");
                }

                if (ConfigHelper.ServiceAuthEnabled)
                {
                    services.AddAuthentication()
                            .AddJwtBearer(IdpConstants.ServiceTokenAuthenticationScheme, configureOptions: null);
                    services.ConfigureOptions<ConfigureServiceJwtBearerOptions>();
                }
            }

            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.Unspecified;
                options.OnAppendCookie = cookieContext => CheckSameSite(cookieContext.Context, cookieContext.CookieOptions);
                options.OnDeleteCookie = cookieContext => CheckSameSite(cookieContext.Context, cookieContext.CookieOptions);
            });

            services.AddAntiforgery(options =>
            {
                options.SuppressXFrameOptionsHeader = ConfigHelper.SuppressXFrameOptionsHeader;
                options.HeaderName = Constants.RequestVerificationTokenHeader;
                options.Cookie.Expiration = TimeSpan.FromDays(3650);
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                if (ConfigHelper.AllowSiteEmbedding || ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams))
                {
                    options.Cookie.SameSite = SameSiteMode.None;
                }
            });

            services.AddMvc(options =>
            {
                options.Filters.AddService<CultureSelectionAttribute>();
                options.Filters.AddService<AutoValidateAntiforgeryTokenAttribute>();

                // [ToDo] Use singleton. ProducesAttribute is not working as expected when added as a singleton service and using AddService
                options.Filters.Add(new ProducesAttribute(Constants.ApplicationJson));
            }).AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new DefaultContractResolver();
            });

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardLimit = 10;
                options.ForwardedHeaders = ForwardedHeaders.All;
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });

            // SearchServiceFactory.GetContentKnowledgeBase().CreateOrUpdateIndexAsync();

            // Adding DI enabled Quartz scheduler.
            services.AddQuartz(q =>
            {
                q.SchedulerName = Constants.BackgroundJobsSchedulerName;
                q.UseMicrosoftDependencyInjectionJobFactory();
            });

            // Using Quartz integration with ASP.NET Core Hosted Services for running background tasks.
            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

            // background service never awaits the code inside ExecuteAsync()
            // since the requirement of a background service is that it should run independently
            // and can run forever.
            services.AddHostedService<StartupBackgroundService>();

            // Setting up environment variable stating the application runtime context
            Environment.SetEnvironmentVariable(Constants.ApplicationRuntimeContext, Constants.AppServiceApplicationEnvironment);
        }

        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app">Application builder.</param>
        /// <param name="env">Web hosting environment</param>
        /// <param name="logger">Logger.</param>
        /// <param name="loggerFactory">ILoggerFactory injected in ctor.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger, ILoggerFactory loggerFactory)
        {
            LoggerHelper.LoggerFactory = loggerFactory;

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseForwardedHeaders();
            }
            else
            {
                app.UseExceptionHandler("/CustomError");
                app.UseForwardedHeaders();
                app.UseHsts();
            }

            // Rate limiting
            app.UseClientRateLimiting();

            app.UseHttpsRedirection();

            if (ConfigHelper.HubDevice)
            {
                // This is an alternative to defining rewrite rules when IIS is not present.
                using StreamReader rewriteRulesReader = File.OpenText(Path.Combine("Content", "OfflineRewriteRules.xml"));
                app.UseRewriter(new RewriteOptions().AddIISUrlRewrite(rewriteRulesReader));
            }

            app.UseAuthentication();

            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {
                    // Disabling the access of the appsettings.json on the browser
                    if (ctx.Context.Request.Path.Value.EndsWith(Constants.ConfigurationFilename, StringComparison.OrdinalIgnoreCase))
                    {
                        ctx.Context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                        ctx.Context.Response.ContentLength = 0;
                        ctx.Context.Response.Body = Stream.Null;
                    }

                    // Adding cache control headers for all static assets
                    ctx.Context.Response.Headers[HeaderNames.CacheControl] = string.Format(
                        Constants.DefaultCacheControlTemplate,
                        Constants.DefaultCacheControlDuration);

                    // disable cache control headers for service worker so that AFD doesn't aggressively cache
                    if (ctx.File.Name.EndsWith("service-worker.js.gz", StringComparison.OrdinalIgnoreCase))
                    {
                        ctx.Context.Response.Headers[HeaderNames.CacheControl] = CacheControlHeaderValue.NoStoreString;
                    }

                    // disable cache control headers for online.txt file used for polling for network connectivity check
                    if (ctx.File.Name.EndsWith("online.txt", StringComparison.OrdinalIgnoreCase))
                    {
                        ctx.Context.Response.Headers[HeaderNames.CacheControl] = string.Join(
                            ',',
                            CacheControlHeaderValue.NoStoreString,
                            string.Format(Constants.DefaultCacheControlTemplate, 0));
                    }

                    if (ctx.File.Name.EndsWith(".js.gz", StringComparison.OrdinalIgnoreCase))
                    {
                        // Handling pre-compressed static assets
                        ctx.Context.Response.Headers[HeaderNames.ContentType] = "application/javascript";
                        ctx.Context.Response.Headers[HeaderNames.ContentEncoding] = "gzip";
                    }
                },
            });

            // exception middleware needs to be the first middleware registered in the request pipeline
            // so that all other calls can throw exceptions and the middleware can catch
            app.UseExceptionMiddleware();

            app.UseRouting();

            app.UseCookiePolicy();

            app.UseMlxAuthorization();

            app.UseAuthorization();            

            // middleware to add headers to the response body of requests
            app.UseAddHeaders();

            if (ConfigHelper.EnableSwagger)
            {
                app.UseSwaggerAccessHandler();

                // Changing swagger json generation from OpenAPI 3.0 to swagger 2.0 to conform with Dataplane API checks by API stewardship board.
                app.UseSwagger(p => p.SerializeAsV2 = true);

#pragma warning disable SM04686 // Suppressing CodeQL warning: Swagger support is intentional for customer requirements; safe to ignore.
                app.UseSwaggerUI(s => // CodeQL [SM04686] This is intentional for customer requirements; safe to ignore.
                {
                    s.SwaggerEndpoint("/swagger/v1/swagger.json", "V1");
                    s.SwaggerEndpoint("/swagger/v2/swagger.json", "V2");
                    s.SwaggerEndpoint("/swagger/v3/swagger.json", "V3");
                    s.SwaggerEndpoint("/swagger/v4/swagger.json", "V4");
                    s.EnableValidator();
                });
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Default}/{id?}");
            });

            if (ConfigHelper.DistributedCacheEnabled)
            {
                logger.LogInformation("Distributed caching enabled with {cpuThreads} and {ioThreads}", ConfigHelper.MinNumThreads, ConfigHelper.MinNumIOThreads);

                // Get the current settings.
                ThreadPool.GetMinThreads(out int minWorker, out int minIOC);

                // Change the minimum number of worker threads and I/O threads
                if (!ThreadPool.SetMinThreads(ConfigHelper.MinNumThreads, ConfigHelper.MinNumIOThreads))
                {
                    var minNumberOfThreads = new Exception("Minimum number of threads was not changed");
                    logger.LogError(minNumberOfThreads, LoggerHelper.PrepareLogMessage(minNumberOfThreads, null, ScenarioTags.MinNumberOfThreads));
                }
            }
            else
            {
                logger.LogInformation("Distributed Cache Disabled");
            }
        }

        /// <summary>
        /// Configures retry policy that is used for HttpClient.
        /// </summary>
        /// <returns>Retry policy to be used for http client.</returns>
        private static AsyncRetryPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }

        /// <summary>
        /// Checks if the user-agent supports Same-site "none" value.
        /// </summary>
        /// <param name="httpContext"> HttpContext for request.</param>
        /// <param name="options">Cookie options.</param>
        private static void CheckSameSite(HttpContext httpContext, CookieOptions options)
        {
            if (options.SameSite == SameSiteMode.None)
            {
                var userAgent = httpContext.Request.Headers.UserAgent.ToString();
                if (SameSiteSupport.DisallowsSameSiteNone(userAgent))
                {
                    options.SameSite = SameSiteMode.Unspecified;
                }
            }
        }

        /// <summary>
        /// Segregate error pages for first time deployment and normal startup respectively.
        /// </summary>
        private static void ConfigureStartupErrorPage()
        {
            string startupFile = ConfigHelper.IsDeploymentStartup ? @"Content\StartupPages\DeploymentProgress.html" : @"Content\StartupPages\Error.html";
            if (File.Exists(startupFile))
            {
                File.Copy(startupFile, @"Content\StartupPages\Current.html", true);
            }
        }

        private static void AddMappers(IServiceCollection services)
        {
            services.AddSingleton<IdentityValidator>();

            services.AddSingleton<UpsertUserCsvMapper>();
            services.AddSingleton<UpsertUserJsonMapper>();
            services.AddSingleton<UpsertUserMapper>();

            services.AddSingleton<AssignCourseToUserCsvMapper>();
            services.AddSingleton<AssignCourseToUserJsonMapper>();
            services.AddSingleton<AssignCourseToUserMapper>();

            services.AddSingleton<AssignLearningPathToUserMapper>();
        }

        private void AddRateLimiting(IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddSingleton<IClientPolicyStore, MemoryCacheClientPolicyStore>();
            services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();

            services.Configure<ClientRateLimitOptions>(options =>
            {
                options.QuotaExceededResponse = new QuotaExceededResponse()
                {
                    Content = string.Concat("{{ \"message\": \"", Constants.ThresholdExceededMessage, "\", \"details\": \"", Constants.ThresholdExceededDetails, "\" }}"),
                    StatusCode = (int)HttpStatusCode.TooManyRequests,
                    ContentType = Constants.ApplicationJson
                };
            });

            services.Configure<ClientRateLimitOptions>(Configuration.GetSection("ClientRateLimiting"));

            services.AddSingleton<IRateLimitConfiguration, ClientRateLimitConfiguration>();
        }
    }
}
