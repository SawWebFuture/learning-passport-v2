// <copyright file="UpsertUserJsonMapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.Users;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Contains function to convert user view model to user dto.
    /// </summary>
    public class UpsertUserJsonMapper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertUserJsonMapper"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="dataAccessFactory">The data access factory.</param>
        public UpsertUserJsonMapper(
            ILogger<UpsertUserJsonMapper> logger,
            IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Reads user identity.
        /// Reads Azure AD B2C identity. It can be a email address or user created identifier.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadAdb2cId(UserDto user, UserVm userVm)
        {
            user.Adb2cIdentity = new Adb2cIdentity(userVm.Contact);
        }

        /// <summary>
        /// Reads user identity.
        /// Reads email address.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadAzureAdId(UserDto user, UserVm userVm)
        {
            user.AzureAdIdentity = new AzureAdIdentity(userVm.Contact);
        }

        /// <summary>
        /// Reads user identity.
        /// Reads country code and phone number from user view model and populates user dto.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadPhoneNumber(UserDto user, UserVm userVm)
        {
            user.PhoneIdentity = new PhoneIdentity(userVm.CountryCode, userVm.Contact);
        }

        /// <summary>
        /// Reads user identity.
        /// Reads user name and password from user view model and populates user dto.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadUserNamePassword(UserDto user, UserVm userVm)
        {
            user.OfflineIdentity = new OfflineIdentity(userVm.UserName);
            user.Password = userVm.Password;
        }

        /// <summary>
        /// Reads optional fields from user view model.
        /// First name, last name and custom profile fields and store into user dto.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public async Task ReadOptionalFieldsAsync(int orgId, UserDto user, UserVm userVm)
        {
            user.FirstName = userVm.FirstName;
            user.LastName = userVm.LastName;
            await ValidateCustomProfileFieldNamesAsync(orgId, userVm);
            user.CustomProfileFields.AddRange(await this.ReadCustomProfileFieldsAsync(orgId, userVm));
        }

        private async Task ValidateCustomProfileFieldNamesAsync(int orgId, UserVm userVm)
        {
            List<string> cpfDefaultNames = await this.dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsDefaultNamesAsync(Constants.DefaultOrganizationId);
            var exceptions = new List<Exception>();

            foreach (var keyValue in userVm.CustomProfileFields)
            {
                if (!cpfDefaultNames.Contains(keyValue.Key))
                {
                    exceptions.Add(new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorResourceCode.ErrorInvalidHeader.ToString(),
                        message: string.Format(
                            "Custom profile field name: '{0}' does not match with any of the supported customer profile fields: '{1}'.",
                            keyValue.Key,
                            string.Join(", ", cpfDefaultNames)),
                        target: "CsvHeaders"));
                }
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }
        }

        private async Task<List<CustomProfileField>> ReadCustomProfileFieldsAsync(int orgId, UserVm userVm)
        {
            List<ProfileField> customPFs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);
            List<CustomProfileField> userCPFs = new List<CustomProfileField>();

            var exceptions = new List<Exception>();
            foreach (var cpf in customPFs)
            {
                try
                {
                    var defaultName = cpf.GetDefaultName();
                    var cpfValueToken = userVm.CustomProfileFields[defaultName];                    
                    if (cpfValueToken != null && cpfValueToken.Type != JTokenType.Null && cpfValueToken.ToString() != string.Empty)
                    {
                        var cpfValue = cpfValueToken.ToString();
                        string associationValue = CommonUtils.GetAssociationValueFromJsonObject(cpf.TopLevelMappingId, customPFs, userVm.CustomProfileFields);

                        userCPFs.Add(new CustomProfileField(
                            cpf.MappingId,
                            defaultName,
                            CommonUtils.ValidateCustomProfileField(logger, cpf, cpfValue, associationValue, false)));
                    }
                }
                catch (Exception exp)
                {
                    exceptions.Add(new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorResourceCode.ErrorInvalidCustomProfile.ToString(),
                        message: string.Format(
                            "Custom profile field: '{0}' validation failed. {1}", cpf.GetDefaultName(), exp.Message),
                        target: "CsvHeaders",
                        innerException: exp));
                }
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }

            return userCPFs;
        }
    }
}
