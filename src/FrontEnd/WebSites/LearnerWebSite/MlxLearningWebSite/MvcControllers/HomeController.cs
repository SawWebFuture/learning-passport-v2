// ***********************************************************************
// <copyright file="HomeController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Mime;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Commons.Constants;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class HomeController.
    /// </summary>
    /// <seealso cref="Controller" />
    /// A controller which provides the view and other actions
    /// corresponding the the home page.
    public class HomeController : Controller
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<HomeController> logger;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICourseServiceInternal courseService;

        /// <summary>
        /// Configuration
        /// </summary>
        private readonly IConfiguration configuration;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of ContentExchangeHelper.
        /// </summary>
        private readonly ContentExchangeHelper contentExchangeHelper;

        /// <summary>
        /// Private instance of the injected CloudStorageHelper
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Private instance of the FileExtensionContentTypeProvider
        /// </summary>
        private readonly FileExtensionContentTypeProvider contentTypeProvider;

        /// <summary>
        /// The event processor client
        /// </summary>
        private readonly IEventProcessorClient eventProcessorClient;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Instance of LandingPageHelper
        /// </summary>
        private readonly LandingPageHelper landingPageHelper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="courseService">The course service.</param>
        /// <param name="configuration">Instance of app configuration.</param>
        /// <param name="dataAccessFactory"> Instance of IDataAccessFactory.</param>
        /// <param name="contentExchangeHelper">Instance of ContentExchangeHelper.</param>
        /// <param name="cloudStorageHelper">Instance of cloudStorageHelper.</param>
        /// <param name="contentTypeProvider">The injected FileExtensionContentTypeProvider instance.</param>
        /// <param name="eventProcessorClient">The event processor client.</param>
        /// <param name="secureAccessHelper">Instance of SecureAccessHelper.</param>
        /// <param name="configHelper">The Config helper.</param>
        /// <param name="landingPageHelper">The landing page helper.</param>
        public HomeController(ILogger<HomeController> logger, ICourseServiceInternal courseService, IConfiguration configuration, IDataAccessFactory dataAccessFactory, ContentExchangeHelper contentExchangeHelper, CloudStorageHelper cloudStorageHelper, FileExtensionContentTypeProvider contentTypeProvider, IEventProcessorClient eventProcessorClient, SecureAccessHelper secureAccessHelper, ConfigHelper configHelper, LandingPageHelper landingPageHelper = null)
        {
            this.logger = logger;
            this.configuration = configuration;
            this.courseService = courseService;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.contentExchangeHelper = contentExchangeHelper;
            this.contentTypeProvider = contentTypeProvider;
            this.eventProcessorClient = eventProcessorClient;
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
            this.landingPageHelper = landingPageHelper ?? new LandingPageHelper();

            ViewBag.IsEditMode = false;
            ViewBag.Layout = "Learner";
            ConfigHelper.FillInstitutionNamesMap(ViewBag);
        }

        /// <summary>
        /// Defaults this instance
        /// </summary>
        /// <returns>View Result</returns>
        [HttpGet]
        [Route("/")]
        [Route("learner")]
        public async Task<ActionResult> DefaultAsync(int organizationId = Constants.DefaultOrganizationId)
        {
            if (!HttpContext.User.Identity.IsAuthenticated)
            {
                return await this.GetLandingPageAsync(organizationId);
            }
            else
            {
                return await this.GetLearnerViewAsync();
            }
        }

        /// <summary>
        /// Get Webapp Manifest dynamically
        /// </summary>
        /// <returns>JSON object containing the webapp manifest data</returns>
        [HttpGet]
        [Route("/manifest.webmanifest")]
        public JsonResult GetWebAppManifest(int organizationId = Constants.DefaultOrganizationId)
        {
            OrganizationSetting orgSettings = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationSettings(organizationId);

            Dictionary<string, string> mobileLogoCollection = orgSettings.MobileLogoUrlCollection;
            if (mobileLogoCollection == null)
            {
                mobileLogoCollection = new Dictionary<string, string>();
            }

            bool isProperImageAvailable = true;
            if (!mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension512Key) ||
                string.IsNullOrWhiteSpace(mobileLogoCollection[Constants.MobileLogoDimension512Key]) ||
                !mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension192Key) ||
                string.IsNullOrWhiteSpace(mobileLogoCollection[Constants.MobileLogoDimension192Key]) ||
                !mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension144Key) ||
                string.IsNullOrWhiteSpace(mobileLogoCollection[Constants.MobileLogoDimension144Key]) ||
                !mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension96Key) ||
                string.IsNullOrWhiteSpace(mobileLogoCollection[Constants.MobileLogoDimension96Key]) ||
                !mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension72Key) ||
                string.IsNullOrWhiteSpace(mobileLogoCollection[Constants.MobileLogoDimension72Key]))
            {
                isProperImageAvailable = false;
            }

            // [Todo]: change bgcolor and themecolor to be darker than org primary color
            JArray iconList = new JArray
            {
                new JObject { { "src", isProperImageAvailable ? secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(mobileLogoCollection[Constants.MobileLogoDimension512Key])) : "icons/icon-512x512.png" }, { "sizes", "512x512" }, { "type", "image/png" } },
                new JObject { { "src", isProperImageAvailable ? secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(mobileLogoCollection[Constants.MobileLogoDimension192Key])) : "icons/icon-192x192.png" }, { "sizes", "192x192" }, { "type", "image/png" } },
                new JObject { { "src", isProperImageAvailable ? secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(mobileLogoCollection[Constants.MobileLogoDimension144Key])) : "icons/icon-144x144.png" }, { "sizes", "144x144" }, { "type", "image/png" } },
                new JObject { { "src", isProperImageAvailable ? secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(mobileLogoCollection[Constants.MobileLogoDimension96Key])) : "icons/icon-96x96.png" }, { "sizes", "96x96" }, { "type", "image/png" } },
                new JObject { { "src", isProperImageAvailable ? secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(mobileLogoCollection[Constants.MobileLogoDimension72Key])) : "icons/icon-72x72.png" }, { "sizes", "72x72" }, { "type", "image/png" } }
            };

            // splash screen bg color = manifest bg-color
            JObject webManifest = new JObject
            {
                { "short_name", orgSettings.MobileAppShortName },
                { "start_url", "/" },
                { "display", "standalone" },
                { "background_color", orgSettings.MobileBackgroundColour },
                { "icons", iconList }
            };

            webManifest["theme_color"] = orgSettings.PrimaryColourTheme;
            webManifest["name"] = orgSettings.MobileAppName;
            return new JsonResult(webManifest);
        }

        /// <summary>
        /// Default learner view
        /// </summary>
        /// <returns>View for learner</returns>
        [HttpGet]
        public async Task<ActionResult> LearnerViewAsync(int organizationId = Constants.DefaultOrganizationId)
        {
            if (!HttpContext.User.Identity.IsAuthenticated)
            {
                return await this.GetLandingPageAsync(organizationId);
            }
            else
            {
                return await this.GetLearnerViewAsync();
            }
        }

        /// <summary>
        /// Admin View when we view as administrator
        /// </summary>
        /// <returns>View of Admin</returns>
        public async Task<ActionResult> Admin(int organizationId = Constants.DefaultOrganizationId)
        {
            var user = HttpContext.User;
            if (user.Identity.IsAuthenticated && (!user.IsInRole(Roles.SuperAdministrator) && user.IsInRole(Roles.LearningPathAdministrator) && !user.IsInRole(Roles.Administrator) && !user.IsInRole(Roles.Instructor)))
            {
                return Redirect("/learningpath/home");
            }
            else if (user.Identity.IsAuthenticated && (user.IsInRole(Roles.SuperAdministrator) || user.IsInRole(Roles.LearningPathAdministrator) || user.IsInRole(Roles.Administrator) || user.IsInRole(Roles.Instructor)))
            {
                return Redirect("/Administration/Home");
            }
            else if (user.Identity.IsAuthenticated && user.IsInRole(Roles.GroupAdministrator))
            {
                return Redirect("/users/allusers");
            }
            else
            {
                return await this.GetLearnerViewAsync();
            }
        }

        /// <summary>
        /// About this instance
        /// </summary>
        /// <returns>View Result</returns>
        [HttpGet]
        public ViewResult About()
        {
            return View("About");
        }

        /// <summary>
        /// Return the custom error page for production environment
        /// </summary>
        /// <returns>Custom error page view</returns>
        [Route("/CustomError")]
        [Route("/MicrosoftIdentity/Account/Error")]
        public ActionResult CustomErrorPage()
        {
            // Microsoft.Identity.Web internally is configured to
            // Redirect to /MicrosoftIdentity/Account/Error in case of a remote failure
            return View("CustomError");
        }

        /// <summary>
        /// Return custom identity configuration error page
        /// </summary>
        [Route("/identity/configurationError")]
        public IActionResult IdentityConfigurationErrorPage()
        {
            return View("IdentityConfigurationError");
        }

        /// <summary>
        /// Defaults the sign in
        /// </summary>
        /// <returns>View Result</returns>
        /// Page displayed after sign in
        [HttpGet]
        public async Task<IActionResult> DefaultSignInAsync()
        {
            if (!HttpContext.User.Identity.IsAuthenticated)
            {
                if (HttpContext.Request.Query.ContainsKey(Constants.SourceParam) && !HttpContext.Request.Path.Equals(IdpConstants.SignInEndpoint))
                {
                    return await this.GetLandingPageAsync();
                }
                else
                {
                    return Challenge(FedLoginHelper.GetAuthenticationProperties(logger, HttpContext), new string[] { IdpConstants.OpenIdAuthenticationScheme });
                }
            }
            else
            {
                if (!HttpContext.Request.Query.ContainsKey(IdpConstants.TruncatedURLForRedirection) &&
                    !HttpContext.Request.Query.ContainsKey(Constants.Language))
                {
                    return await this.GetLearnerViewAsync();
                }

                string redirectUrl = string.Empty;

                if (HttpContext.Request.Query.ContainsKey(IdpConstants.TruncatedURLForRedirection))
                {
                    redirectUrl = FedLoginHelper.PopulateQueryParameterForRedirection(HttpContext.Request, IdpConstants.TruncatedURLForRedirection);
                }
                else if (HttpContext.Request.Query.ContainsKey(Constants.Language))
                {
                    redirectUrl = "/";
                }

                redirectUrl = FedLoginHelper.ProcessQueryParamsFromTruncatedUrl(logger, redirectUrl, HttpContext.Request);
                return Redirect(redirectUrl); // lgtm [cs/web/unvalidated-url-redirection] - This is a redirect to a trusted URL.
            }
        }

        /// <summary>
        /// My courses
        /// </summary>
        /// <returns>View Result</returns>
        [HttpGet]
        public ActionResult MyCourses()
        {
            if (!HttpContext.User.Identity.IsAuthenticated)
            {
                return Redirect("/");
            }

            return View("Courses");
        }

        /// <summary>
        /// Teams callback view in popup
        /// </summary>
        /// <returns>View result</returns>
        public ActionResult TeamsAuthCallback()
        {
            return View("TeamsAuthCallback");
        }

        /// <summary>
        /// Teams Sign In Page
        /// </summary>
        /// <returns>Action result</returns>
        [HttpGet]
        [Route("Home/Teams")]
        public ActionResult TeamsHome()
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                return Redirect("/");
            }

            ViewBag.IdpType = ConfigHelper.HubDevice ? AuthenticationIdentity.Phone : (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);
            return View("TeamsHome");
        }

        /// <summary>
        /// Renders error page
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet]
        public ActionResult Error()
        {
            return View("Error");
        }

        /// <summary>
        /// Uploads to BLOB
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="uploadType">Type of the upload</param>
        /// <param name="entityType">Type of the entity</param>
        /// <param name="file">The file</param>
        /// <returns>JSON Result</returns>
        [RequestFormLimits(MultipartBodyLengthLimit = 2110720000)]
        public async Task<JsonResult> UploadToBlobAsync(string courseId, string uploadType, string entityType, IFormFile file = null)
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Request.Form["fileName"].ToString()) && file == null)
            {
                throw new SangamException(ErrorResource.ErrorInvalidFile, ErrorResourceCode.ErrorInvalidFile, HttpStatusCode.BadRequest, Severity.Ordinary);
            }

            try
            {
                if (file != null)
                {
                    return new JsonResult(
                        await this.contentExchangeHelper.UploadGenericFileToBlobAsync(
                            file.OpenReadStream(),
                            file.FileName,
                            courseId,
                            uploadType,
                            entityType,
                            file.ContentType));
                }

                var contentUrls = await this.contentExchangeHelper.UploadFileToBlobAsync(
                    HttpContext.Request.Form["fileName"].ToString(),
                    courseId,
                    uploadType,
                    entityType);

                return new JsonResult(contentUrls);
            }
            catch (SangamException ex)
            {
                return ex.ErrorCode switch
                {
                    ErrorResourceCode.ErrorNoDefaultHTMLFileFoundInZip =>
                        new JsonResult(ErrorResourceCode.ErrorNoDefaultHTMLFileFoundInZip) { ContentType = MediaTypeNames.Application.Json },
                    ErrorResourceCode.ErrorFileExtensionNotSupported =>
                        new JsonResult(ErrorResourceCode.ErrorFileExtensionNotSupported) { ContentType = MediaTypeNames.Application.Json },
                    _ => new JsonResult(new Dictionary<string, object>
                        {
                            { "ErrorCode", ex.ErrorCode },
                            { "ErrorMessage", ex.Message }
                        })
                    {
                        StatusCode = (int)HttpStatusCode.InternalServerError,
                        ContentType = MediaTypeNames.Application.Json
                    },
                };
            }
        }

        /// <summary>
        /// Go to the profile
        /// </summary>
        /// <returns>Action Result</returns>
        [HttpGet]
        public ActionResult GotoProfile()
        {
            if (!HttpContext.User.Identity.IsAuthenticated)
            {
                return Redirect("/");
            }

            return this.GetProfileView();
        }

        /// <summary>
        /// Get the React App Learner view
        /// </summary>
        /// <returns>View Result</returns>
        public async Task<ActionResult> GetLearnerViewAsync()
        {
            IOrganization orgDAO = dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting orgSettings = orgDAO.GetOrganizationSettings(HttpContext.GetCurrentUser().OrganizationId);

            ViewBag.AppTitle = orgSettings.AppTitle;
            ViewBag.LogoUrl = !string.IsNullOrWhiteSpace(orgSettings.LogoUrl) ?
                string.Format(ManifestBlobStorageHelper.GetManifestBlobApiPath(orgSettings.LogoUrl), string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value)) : string.Empty;
            ViewBag.PrimaryColourTheme = HTMLHelper.CheckValidFormatHtmlColor(orgSettings.PrimaryColourTheme) ? orgSettings.PrimaryColourTheme : Constants.DefaultPrimaryColourTheme;
            ViewBag.DeploymentName = Constants.DefaultAppTitle;
            ViewBag.BannerTitle = orgSettings.BannerTitle ?? Constants.DefaultBannerTitle;
            ViewBag.BannerBgImage = string.IsNullOrWhiteSpace(orgSettings.BannerBgImage) ? Constants.DefaultBannerImageUrl :
                string.Format(ManifestBlobStorageHelper.GetManifestBlobApiPath(orgSettings.BannerBgImage), string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value));
            ViewBag.FooterTitle = orgSettings.FooterTitle ?? configuration["FooterTitle"];
            ViewBag.FooterText = orgSettings.FooterText ?? configuration["FooterText"];
            ViewBag.AppInsightsInstrumentationKey = ConfigHelper.AppInsightsInstrumentationKey;
            ViewBag.BlockedCountriesList = ConfigHelper.BlockedCountriesList;
            ViewBag.IdpType = ConfigHelper.HubDevice ? AuthenticationIdentity.Phone : (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);
            ViewBag.LanguagesSupported = orgSettings.LanguagesEnabled;
            ViewBag.IsTeamsDeployment = ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams);
            ViewBag.isHubDevice = ConfigHelper.HubDevice;
            ViewBag.isZeroRating = ConfigHelper.ZeroRating;
            ViewBag.ExternalWebsiteURL = ConfigHelper.ExternalWebsiteURL;
            ViewBag.ExternalWebsiteName = ConfigHelper.ExternalWebsiteName;
            ViewBag.EnableSeekVideo = ConfigHelper.EnableSeekVideo;
            ViewBag.VideoTraceLevel = ConfigHelper.VideoTraceLevel;

            string appleTouchIconUrl = orgSettings.MobileLogoUrlCollection != null ? orgSettings.MobileLogoUrlCollection.TryGetValue(MobileLogoDimension180Key, out appleTouchIconUrl) ? appleTouchIconUrl : null : null;
            ViewBag.AppleTouchIcon = !string.IsNullOrWhiteSpace(appleTouchIconUrl) ? string.Format(ManifestBlobStorageHelper.GetManifestBlobApiPath(ContentDeliveryHelper.GetAbsoluteContentUrl(appleTouchIconUrl)), string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value)) : string.Empty;
            ViewBag.MobileAppName = orgSettings.MobileAppName;

            IUser userDAO = dataAccessFactory.GetUserInstance();
            ViewBag.MigrationStatus = await userDAO.GetContactMigrationStatusAsync(HttpContext.GetCurrentUser().EmailAddress);
            return View("LearnerReact");
        }

        /// <summary>
        /// Get the Landing Page Razor View
        /// </summary>
        /// <returns>View Result</returns>
        public async Task<ActionResult> GetLandingPageAsync(int organizationId = Constants.DefaultOrganizationId)
        {
            var courses = new List<CategoryEntity>();
            if (!ConfigHelper.HideCoursesInLandingPage)
            {
                // For landing page by default all the default/parent courses will come.
                ContentEntity contentEntity = await courseService.GetAllCoursesAsync(HttpContext.GetCurrentUser().Id, string.Empty, Constants.DefaultOrganizationId);
                courses = ConfigHelper.HideCoursesInLandingPage ? new List<CategoryEntity>() : landingPageHelper.SortCategoriesAndCourses(contentEntity);
            }

            ViewBag.courses = courses;
            ViewBag.HubDevice = ConfigHelper.HubDevice;

            IOrganization orgDAO = dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting orgSettings = orgDAO.GetOrganizationSettings(organizationId);

            var languages = orgSettings.LanguagesEnabled?.Split(';');
            ViewBag.AppInsightsInstrumentationKey = ConfigHelper.AppInsightsInstrumentationKey;
            ViewBag.BlockedCountriesList = ConfigHelper.BlockedCountriesList;
            ViewBag.PhoneAuthLogout = configuration["ida:PhoneLogoutEndpoint"];
            ViewBag.AppTitle = orgSettings.AppTitle;
            ViewBag.LogoUrl = string.IsNullOrWhiteSpace(orgSettings.LogoUrl) ? Constants.DefaultAppLogoUrl :
                secureAccessHelper.GetBlobSasUri(orgSettings.LogoUrl);
            ViewBag.PrimaryColourTheme = HTMLHelper.CheckValidFormatHtmlColor(orgSettings.PrimaryColourTheme) ? orgSettings.PrimaryColourTheme : Constants.DefaultPrimaryColourTheme;
            ViewBag.BannerBgImage = string.IsNullOrWhiteSpace(orgSettings.BannerBgImage) ? Constants.DefaultBannerImageUrl :
                secureAccessHelper.GetBlobSasUri(orgSettings.BannerBgImage);
            ViewBag.BannerTitle = orgSettings.BannerTitle ?? Constants.DefaultBannerTitle;
            ViewBag.FooterTitle = orgSettings.FooterTitle ?? configuration["FooterTitle"];
            ViewBag.FooterText = orgSettings.FooterText ?? configuration["FooterText"];
            ViewBag.IdpType = ConfigHelper.HubDevice ? AuthenticationIdentity.Phone : (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);
            ViewBag.LanguagesSupported = new List<string>();

            string appleTouchIconUrl = orgSettings.MobileLogoUrlCollection != null ? orgSettings.MobileLogoUrlCollection.TryGetValue(MobileLogoDimension180Key, out appleTouchIconUrl) ? appleTouchIconUrl : null : null;
            ViewBag.AppleTouchIcon = !string.IsNullOrWhiteSpace(appleTouchIconUrl) ? string.Format(ManifestBlobStorageHelper.GetManifestBlobApiPath(ContentDeliveryHelper.GetAbsoluteContentUrl(appleTouchIconUrl)), string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value)) : string.Empty;
            ViewBag.MobileAppName = orgSettings.MobileAppName;

            foreach (var language in languages)
            {
                LanguagesSupported.TryGetValue(language, out string languageName);
                ViewBag.LanguagesSupported.Add(languageName);
            }

            ViewBag.IsTeamsDeployment = ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams);

            if (configHelper.ShouldSendHomePageViewEvent())
            {
                this.eventProcessorClient.SendHomePageViewEvent(new HomePageViewEvent());
            }

            return View("Landing");
        }

        /// <summary>
        /// Get the supported languages
        /// </summary>
        /// <param name="isPopup">if set to <c>true</c> [is popup]</param>
        /// <param name="organizationId">Organization Identifier</param>
        /// <returns>
        /// Returns the language view
        /// </returns>
        [HttpGet]
        public ActionResult GetSupportedLanguages(bool isPopup, int organizationId = Constants.DefaultOrganizationId)
        {
            var langsSupported = CommonHelper.GetLanguagesEnabled(dataAccessFactory.GetOrganizationInstance(), organizationId).Select(lang => LanguagesSupported[lang]).ToList();

            string view = isPopup ? "_LanguageSelector" : "_LanguageSelectionBar";
            if (langsSupported.Count > 1)
            {
                return PartialView(view, langsSupported);
            }

            return null;
        }

        /// <summary>
        /// Get the profile view
        /// </summary>
        /// <returns>View Result</returns>
        private ViewResult GetProfileView()
        {
            if (HttpContext.User.Identity.IsAuthenticated && HttpContext.GetCurrentUser().IsComplete == false)
            {
                ViewBag.IsOnSignIn = true;
                ViewBag.RedirectUrl = "\\";
                ViewBag.PageTitle = LocResources.GenericResource.CreateProfile;
            }

            return View("Profile");
        }
    }
}
