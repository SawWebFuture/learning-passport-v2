//-------------------------------------------------------------------------------------
// <copyright file="AccountController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Models;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Offline;

    /// <summary>
    /// Controller for managing local accounts for offline devices.
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<AccountController> logger;

        /// <summary>
        /// User manager class to add user details.
        /// </summary>
        private readonly UserManager<OfflineApplicationUser> userManager;

        /// <summary>
        /// SignInManager class to manage user login/logout functionality.
        /// </summary>
        private readonly SignInManager<OfflineApplicationUser> signInManager;

        /// <summary>
        /// Instance of data access factory object.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of class to get offline device details.
        /// </summary>
        private readonly OfflineDeviceDetails offlineDeviceDetails;

        /// <summary>
        /// Constructor for the class <see cref="AccountController"/>
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="userManager">Injected user manager class.</param>
        /// <param name="signInManager">Injected signin manager class.</param>
        /// <param name="dataAccessFactory">Injected dataacessfactory class.</param>
        /// <param name="offlineDeviceDetails">Injected instance of OfflineDeviceDetails class.</param>
        public AccountController(
            ILogger<AccountController> logger,
            UserManager<OfflineApplicationUser> userManager,
            SignInManager<OfflineApplicationUser> signInManager,
            IDataAccessFactory dataAccessFactory,
            OfflineDeviceDetails offlineDeviceDetails)
        {
            this.logger = logger;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.dataAccessFactory = dataAccessFactory;
            this.offlineDeviceDetails = offlineDeviceDetails;
        }

       /// <summary>
       /// Get login page that renders the login page view.
       /// </summary>
       /// <param name="returnUrl">Return url to which we should redirect after login completion</param>
       /// <returns>The login page.</returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LoginAsync(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["DevicePrefix"] = await offlineDeviceDetails.GetDevicePrefixAsync();
            return View();
        }

        /// <summary>
        /// Post login to verify user authentication.
        /// </summary>
        /// <param name="model">LoginModel</param>
        /// <param name="returnUrl">Return url to redirect to.</param>
        /// <returns>Logs in user if login succeeds.</returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> LoginAsync(LoginViewModel model, string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["DevicePrefix"] = await offlineDeviceDetails.GetDevicePrefixAsync();

            OfflineApplicationUser user = await userManager.FindByNameAsync(model.Username);

            // This doesn't count login failures towards account lockout
            // To enable password failures to trigger account lockout, set lockoutOnFailure: true
            var result = await signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            { 
                await AddMLXUserAsync(user);
                return LocalRedirect(returnUrl);
            }

            if (result.IsLockedOut)
            {
                return View("Lockout");
            }
            else
            {
                ModelState.AddModelError(string.Empty, ErrorResource.ErrorLoginFailure);
                return View(model);
            }
        }

        /// <summary>
        /// Logs out a user.
        /// </summary>
        /// <returns>Logs out user and redirects to home page.</returns>
        [HttpGet]
        public async Task<IActionResult> LogOutAsync()
        {
            await signInManager.SignOutAsync();
            logger.LogInformation("User logged out.");
            return LocalRedirect(Url.Content("~/"));
        }

        /// <summary>
        /// Renders register page
        /// </summary>
        /// <param name="returnUrl">Url to return to after registration</param>
        /// <returns>Register page view.</returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterAsync(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["DevicePrefix"] = await offlineDeviceDetails.GetDevicePrefixAsync();
            return View();
        }

        /// <summary>
        /// Facilitates creation of new users.
        /// </summary>
        /// <param name="model">RegisterViewModel</param>
        /// <param name="returnUrl">url to redirect to after registration.</param>
        /// <returns>Creates a new user.</returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterAsync(RegisterViewModel model, string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["DevicePrefix"] = await offlineDeviceDetails.GetDevicePrefixAsync();

            var user = new OfflineApplicationUser { UserName = model.Username };
            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                OfflineApplicationUser createdUser = await userManager.FindByNameAsync(user.UserName);
                
                await signInManager.SignInAsync(user, isPersistent: false);
                await AddMLXUserAsync(createdUser);

                logger.LogInformation("User created a new account with password.");
                return LocalRedirect(returnUrl);
            }

            AddErrors(result);
            return View(model);
        }

        /// <summary>
        /// Add the user detail in MLXUser table so that the rest of the flows work as it is.
        /// </summary>
        private async Task AddMLXUserAsync(OfflineApplicationUser user)
        {  
            IUser userInstance = dataAccessFactory.GetUserInstance();
            MLXUser mlxUser = await userInstance.GetUserBasedOnObjectIDorContactAsync(user.Id, user.UserName);

            if (mlxUser == null)
            {
                // Ensure that the user is added to the database
                userInstance.AddUpdateUser(user.UserName, null, null, user.Id, null, false, ObjectType.User);
            }
        }

        /// <summary>
        /// Adds error to the model.
        /// </summary>
        /// <param name="result">IdentityResult</param>
        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            { 
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }
}
