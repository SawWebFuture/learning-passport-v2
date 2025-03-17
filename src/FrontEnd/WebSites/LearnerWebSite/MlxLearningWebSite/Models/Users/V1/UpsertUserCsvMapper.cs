// <copyright file="UpsertUserCsvMapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using CsvHelper;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.Users;

    using Newtonsoft.Json;

    /// <summary>
    /// Contains function to convert user csv to user dto.
    /// </summary>
    public class UpsertUserCsvMapper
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
        /// Initializes a new instance of the <see cref="UpsertUserCsvMapper"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="dataAccessFactory">The data access factory.</param>
        public UpsertUserCsvMapper(ILogger<UpsertUserCsvMapper> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Check if the csv contains the required headers.
        /// </summary>
        /// <param name="headers">List of current headers.</param>
        public async Task ValidateHeadersAsync(List<string> headers)
        {
            // Validate required header
            ValidateRequiredHeader(headers);
            await ValidateCustomProfileFieldHeaderAsync(headers);
        }

        /// <summary>
        /// Reads user identity.
        /// Reads Azure AD B2C identity. It can be a email address or user created identifier.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="csv">Csv reader</param>
        public void ReadAdb2cId(UserDto user, CsvReader csv)
        {
            user.Adb2cIdentity = new Adb2cIdentity(csv.GetField(Constants.Contact));
        }

        /// <summary>
        /// Reads user identity.
        /// Reads email address.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="csv">Csv reader</param>
        public void ReadAzureAdId(UserDto user, CsvReader csv)
        {
            user.AzureAdIdentity = new AzureAdIdentity(csv.GetField(Constants.Email));
        }

        /// <summary>
        /// Reads user identity.
        /// Reads country code and phone number from csv and populates user dto.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="csv">Csv reader</param>
        public void ReadPhoneNumber(UserDto user, CsvReader csv)
        {
            user.PhoneIdentity = new PhoneIdentity(csv.GetField(Constants.Country), csv.GetField(Constants.Phone));
        }

        /// <summary>
        /// Reads user identity.
        /// Reads user name and password from csv and populates user dto.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="csv">Csv reader</param>
        public void ReadUserNamePassword(UserDto user, CsvReader csv)
        {
            user.OfflineIdentity = new OfflineIdentity(csv.GetField(Constants.Username));
            user.Password = csv.GetField(Constants.Password);
        }

        /// <summary>
        /// Reads optional fields from csv.
        /// First name, last name and custom profile fields and store into user dto.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="user">User dto.</param>
        /// <param name="csv">Csv reader</param>
        public async Task ReadOptionalFieldsAsync(int orgId, UserDto user, CsvReader csv)
        {
            if (csv.TryGetField<string>(Constants.FirstName, out string firstName))
            {
                user.FirstName = firstName;
            }

            if (csv.TryGetField<string>(Constants.LastName, out string lastName))
            {
                user.LastName = lastName;
            }

            user.CustomProfileFields.AddRange(await this.ReadCustomProfileFieldsAsync(orgId, csv));
        }

        private static void ValidateRequiredHeader(List<string> headers)
        {
            if (headers.Intersect(UsersCsvRequiredHeaders.Get()).Count() != UsersCsvRequiredHeaders.Get().Count())
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorResourceCode.ErrorInvalidHeader.ToString(),
                    message: string.Format("Missing one of the required headers: {0}", JsonConvert.SerializeObject(UsersCsvRequiredHeaders.Get())),
                    target: "CsvHeaders");
            }
        }

        private async Task ValidateCustomProfileFieldHeaderAsync(List<string> headers)
        {
            List<string> cpfDefaultNames = await this.dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsDefaultNamesAsync(Constants.DefaultOrganizationId);

            // Remove required and optional header.
            // Remaining header will the custom profile fields names.
            List<string> copy = new List<string>(headers);
            copy.RemoveAll(x => UsersCsvRequiredHeaders.Get().Any(y => x.Equals(y)));
            copy.Remove(Constants.FirstName);
            copy.Remove(Constants.LastName);

            var exceptions = new List<Exception>();
            foreach (var header in copy)
            {
                if (!cpfDefaultNames.Contains(header))
                {
                    exceptions.Add(new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorResourceCode.ErrorInvalidHeader.ToString(),
                        message: string.Format(
                            "Csv header: '{0}' does not match with any of the supported custom profile fields: '{1}'.",
                            header,
                            string.Join(", ", cpfDefaultNames)),
                        target: "CsvHeaders"));
                }
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }
        }

        private async Task<List<CustomProfileField>> ReadCustomProfileFieldsAsync(int orgId, CsvReader csv)
        {
            List<ProfileField> customPFs = await this.dataAccessFactory.
                GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);
            List<CustomProfileField> userCPFs = new List<CustomProfileField>();

            var exceptions = new List<Exception>();
            foreach (var cpf in customPFs)
            {
                try
                {
                    var defaultName = cpf.GetDefaultName();
                    if (csv.TryGetField(defaultName, out string cpfValue))
                    {
                        // In case value is not passed through the csv: Continue.
                        if (string.IsNullOrEmpty(cpfValue))
                        {
                            continue;
                        }

                        string associationValue = CommonUtils.GetAssociationValueFromCsvReader(csv, cpf.TopLevelMappingId, customPFs);

                        userCPFs.Add(new CustomProfileField(
                            cpf.MappingId,
                            defaultName,
                            CommonUtils.ValidateCustomProfileField(logger, cpf, cpfValue, associationValue, true)));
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
