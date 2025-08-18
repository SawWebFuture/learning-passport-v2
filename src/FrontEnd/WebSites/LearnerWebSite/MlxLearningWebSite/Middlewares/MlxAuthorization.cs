// ***********************************************************************
// <copyright file="MlxAuthorization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.FrontEnd.Middlewares
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Claims;
    using System.Security.Principal;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Auth.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Triggers.UserLogin;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Authentication;
    using Microsoft.Learning.Mlx.FrontEnd.Security;
    using Microsoft.Learning.Mlx.Models;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// MLX authorization module
    /// </summary>
    public class MlxAuthorization
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<MlxAuthorization> logger;

        /// <summary>
        /// Request delegate object
        /// </summary>
        private readonly RequestDelegate next;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of user login service.
        /// </summary>
        private readonly IUserLoginService userLoginService;

        /// <summary>
        /// Injected class of service scope factory.
        /// </summary>
        private readonly IServiceScopeFactory serviceScopeFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="MlxAuthorization"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="requestDelegate">Request delegate object</param>
        /// <param name="dataAccessFactory">Instance of DataAccessorFactory</param>
        /// <param name="userLoginService">Instance of IUserLoginService</param>
        /// <param name="serviceScopeFactory">Instance of IServiceScopeFactory.</param>
        public MlxAuthorization(ILogger<MlxAuthorization> logger, RequestDelegate requestDelegate, IDataAccessFactory dataAccessFactory, IUserLoginService userLoginService, IServiceScopeFactory serviceScopeFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.userLoginService = userLoginService;
            this.serviceScopeFactory = serviceScopeFactory;
            next = requestDelegate;
        }

        /// <summary>
        /// Class Task
        /// </summary>
        /// <param name="context">context</param>
        /// <returns>context</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User != null && context.User.Identity != null &&
                context.User.Identity.IsAuthenticated && context.GetCurrentUser().Id == 0)
            {
                bool isServiceAuthentication = context.User.Identity.AuthenticationType.Equals(IdpConstants.ServiceTokenAuthenticationScheme);

                MlxUser mlxUser = null;
                MLXUser databaseUser = null;
                SAL.Models.User learner = null;
                IUser userInstance = dataAccessFactory.GetUserInstance();
                if (isServiceAuthentication)
                {
                    FedLoginHelper loginHelper = new FedLoginHelper(
                        logger,
                        context,
                        (AuthenticationIdentity)ConfigHelper.IdpSelection);
                    List<Claim> claims = loginHelper.ReadUserClaims();
                    string serviceObjectId = claims.Where(c => c.Type == ClaimTypes.NameIdentifier).First().Value;

                    // Add this user to database if it doesn't already exist. Unlike user, the login for service  
                    // happens outside MCT context, so this row is not yet populated
                    userInstance.AddUpdateUser(
                        serviceObjectId,
                        IdpConstants.ServiceObjectFirstName,
                        IdpConstants.ServiceObjectLastName,
                        serviceObjectId,
                        string.Empty,
                        false,
                        ObjectType.Service);

                    databaseUser = await userInstance.GetUserBasedOnContactAsync(serviceObjectId);
                }
                else
                {
                    learner = GetAuthenticatedUser(context);
                    databaseUser = await userInstance.GetUserBasedOnObjectIDorContactAsync(learner.ObjectID, learner.Email);

                    // If the user exists but the objectId is not populated, we update it here
                    if (databaseUser != null && !string.IsNullOrWhiteSpace(learner.ObjectID) && !learner.ObjectID.Equals(databaseUser.ObjectID))
                    {
                        dataAccessFactory.GetUserInstance().AddUpdateUser(databaseUser.EmailAddress, databaseUser.FirstName, databaseUser.LastName, learner.ObjectID, databaseUser.ProfilePicUrl, true, ObjectType.User);
                    }

                    if (ConfigHelper.DeploymentType == DeploymentType.MicrosoftTeams && databaseUser == null && ConfigHelper.IsMultiOrgDeployment)
                    {
                        // Check if Org and Tenant mapping exists
                        IOrganization organization = dataAccessFactory.GetOrganizationInstance();
                        Organization org = organization.GetOrganizationByTenantId(learner.TenantId);

                        if (org == null)
                        {
                            // [ToDO] Add custom error widget for not whitelisted tenant
                            if (!context.Request.Path.Value.Contains(IdpConstants.SignOutEndpoint))
                            {
                                logger.LogInformation("The user's tenant is not mapped. Logging out the user");
                                context.Response.Redirect(string.Concat(IdpConstants.SignOutEndpoint, IdpConstants.ErrorQueryString, ErrorResourceCode.ErrorUnauthorizedUserForWhitelist));
                            }
                            else
                            {
                                await next(context);
                            }
                        }
                    }

                    // user is not whitelisted and needs to be logged out
                    if (databaseUser == null)
                    {
                        if (!context.Request.Path.Value.Contains(IdpConstants.SignOutEndpoint))
                        {
                            logger.LogInformation("Restricted access enabled for learning portal. User does not have access to the learning instance. Redirecting to sign out.");
                            context.Response.Redirect(string.Concat(IdpConstants.SignOutEndpoint, IdpConstants.ErrorQueryString, ErrorResourceCode.ErrorUnauthorizedUserForWhitelist));
                        }
                        else
                        {
                            await next(context);
                        }

                        return;
                    }
                }

                mlxUser = new MlxUser()
                {
                    // If the user is not active in an org, set least privileges
                    RoleBitmask = isServiceAuthentication ? Roles.GetBitmaskForRoles(Roles.SuperAdministrator) : (databaseUser.IsActive ? databaseUser.RoleTypeBitMaskList : Roles.GetBitmaskForRoles(Roles.AnonymousAuthenticatedUser)),
                    IsActive = databaseUser.IsActive,
                    Id = databaseUser.UserID,
                    SignInName = databaseUser.SignInName,
                    FirstName = databaseUser.FirstName,
                    LastName = databaseUser.LastName,
                    EmailAddress = databaseUser.EmailAddress,
                    College = databaseUser.College,
                    SignInEmailAddress = isServiceAuthentication ? databaseUser.EmailAddress : learner.Email,
                    Phone = databaseUser.Phone,
                    IsReferrer = databaseUser.IsReferrer,
                    CollegeId = databaseUser.CollegeId,
                    StateName = databaseUser.StateName,
                    CityName = databaseUser.CityName,
                    ProfilePicUrl = !string.IsNullOrWhiteSpace(databaseUser.ProfilePicUrl) ?
                                        string.Format(
                                            ManifestBlobStorageHelper.GetManifestBlobApiPath(databaseUser.ProfilePicUrl),
                                            string.Concat(context.Request.Scheme, Uri.SchemeDelimiter, context.Request.Host.Value)) :
                                        databaseUser.ProfilePicUrl,
                    IsComplete = databaseUser.IsComplete == true,
                    OrganizationId = databaseUser.OrganizationID,
                    CreateDatetime = databaseUser.CreateDatetime
                };

                if (!context.UserExists())
                {
                    OfflineApplicationUser offlineUser = null;
                    if (ConfigHelper.HubDevice)
                    {
                        using IServiceScope scope = serviceScopeFactory.CreateScope();
                        var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

                        offlineUser = await userManager.FindByIdAsync(learner.ObjectID);
                    }

                    mlxUser.PasswordResetRequired = offlineUser?.PasswordChangeRequired ?? false;

                    context.SetCurrentUser(mlxUser);
                    PopulateRolesInClaims(logger, context, mlxUser.RoleBitmask);
                    var user = context.User;
                    var highestRole = user.IsInRole(Roles.SuperAdministrator) ? Roles.SuperAdministrator
                        : user.IsInRole(Roles.Administrator) ? Roles.Administrator
                        : user.IsInRole(Roles.GroupAdministrator) ? Roles.GroupAdministrator
                        : user.IsInRole(Roles.LearningPathAdministrator) ? Roles.LearningPathAdministrator
                        : user.IsInRole(Roles.Instructor) ? Roles.Instructor
                        : user.IsInRole(Roles.Learner) ? Roles.Learner
                        : Roles.AnonymousAuthenticatedUser;
                    context.SetCurrentUserRole(highestRole);

                    HashSet<string> userRoles = GetAllRolesForUser(user);
                    context.SetCurrentUserRoles(userRoles);
                }

                if (!isServiceAuthentication && ConfigHelper.DeploymentType == DeploymentType.MicrosoftTeams)
                {
                    if (ConfigHelper.VerboseAuthenticationLoggingEnabled)
                    {
                        logger.LogInformation("Processing user login for Microsoft Teams");
                    }

                    // ProcessUserLogin
                    _ = Task.Run(() =>
                    {
                        _ = userLoginService.ProcessUserLoginAsync(mlxUser.Id, learner.ObjectID, learner.TenantId);
                    });
                }
            }

            await next(context);
        }

        /// <summary>
        /// Gets the user role bitmask.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="currentContext">The current context.</param>
        /// <param name="userRoleBitmask">The user role bitmask.</param>
        private static void PopulateRolesInClaims(ILogger<MlxAuthorization> logger, HttpContext currentContext, long userRoleBitmask)
        {
            var roles = Roles.GetRolesForBitmask(userRoleBitmask).ToList();
            var identity = currentContext.User.Identity as ClaimsIdentity;

            lock (currentContext.User.Identity)
            {
                try
                {
                    var existingRoleClaims = identity.Claims.Where(claim => claim.Type == ClaimTypes.Role).ToList();

                    foreach (var roleClaim in existingRoleClaims)
                    {
                        if (!roles.Contains(roleClaim.Value))
                        {
                            identity.RemoveClaim(roleClaim);
                        }
                        else
                        {
                            roles.Remove(roleClaim.Value);
                        }
                    }

                    // Refresh the role claims by clearning the roles and adding the roles
                    // returned by the user provider
                    foreach (string role in roles)
                    {
                        identity.AddClaim(new Claim(ClaimTypes.Role, role));
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.Authorization));
                }
            }
        }

        /// <summary>Gets all allowed roles for user.</summary>
        /// <param name="user">The user.</param>
        /// <returns> List of all roles.</returns>
        private static HashSet<string> GetAllRolesForUser(IPrincipal user)
        {
            HashSet<string> userRoles = new HashSet<string>();

            foreach (string role in Roles.AllRoles)
            {
                if (user.IsInRole(role))
                {
                    userRoles.Add(role);
                }
            }

            return userRoles;
        }

        private static SAL.Models.User GetAuthenticatedUser(HttpContext context)
        {
            if (!context.User.Identity.IsAuthenticated)
            {
                return default;
            }

            var federatedUser = IdentityConfiguration.BuildFederatedUser(context.User);
            return new SAL.Models.User
            {
                FirstName = federatedUser.FirstName,
                LastName = federatedUser.LastName,
                Email = federatedUser.Email,
                ObjectID = federatedUser.ObjectID,
                TenantId = federatedUser.TenantId,
            };
        }
    }
}