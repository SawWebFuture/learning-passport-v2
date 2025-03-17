// <copyright file="IdentityValidator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Utils
{
    using System;
    using System.Net;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Models.Users;

    using AuthIdentity = Microsoft.Learning.Mlx.Models.AuthenticationIdentity;

    /// <summary>
    /// TODO: Qasim This class is needed because 'Commons' project has taken dependency on 'Models' project.
    /// Once it is removed. This class can be merged with <see cref="Identity"/>
    /// </summary>
    public class IdentityValidator
    {
        private delegate string ContactValidator(string value);

        private readonly AuthIdentity IdpType;
        private readonly ContactValidator Validator;

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityValidator"/> class.
        /// </summary>
        public IdentityValidator()
        {
            IdpType = (AuthIdentity)Enum.ToObject(typeof(AuthIdentity), ConfigHelper.IdpSelection);

            Validator = IdpType switch
            {
                AuthIdentity.Email => new ContactValidator(Adb2cIdentity.Validate),
                AuthIdentity.AzureAD => new ContactValidator(AzureAdIdentity.Validate),
                AuthIdentity.Phone => new ContactValidator(PhoneIdentity.Validate),
                AuthIdentity.Offline => new ContactValidator(this.ValidateUserName),
                _ => throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorIdentityNotConfigured),
            };
        }

        /// <summary>
        /// Validates user contact value.
        /// </summary>
        /// <param name="identity">User identity.</param>
        public string Validate(string identity)
        {
            try
            {
                return Validator(identity);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: exp.Message);
            }
        }

        /// <summary>
        /// Validates user name in case of offline deployments.
        /// </summary>
        private string ValidateUserName(string userName)
        {
            userName = OfflineIdentity.Validate(userName);
            return userName;
        }
    }
}
