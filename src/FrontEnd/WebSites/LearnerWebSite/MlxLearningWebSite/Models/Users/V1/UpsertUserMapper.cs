// <copyright file="UpsertUserMapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using CsvHelper;
    using CsvHelper.Configuration;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Contains mapper functions to convert user views(list of identities, users csv file and user view model json) to user dto.
    /// </summary>
    public class UpsertUserMapper
    {
        // Delegate to store, user identity reader function from csv list of users.
        private delegate void IdentityReaderCsv(UserDto user, CsvReader csv);

        // Delegate to store, user identity reader function from json list of users.
        private delegate void IdentityReaderVm(UserDto user, UserVm userVm);

        // Current identity provider.
        private static readonly AuthenticationIdentity IdpType = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Contains identity validators.
        /// </summary>
        private readonly IdentityValidator identityValidator;

        /// <summary>
        /// Contains mapper functions to convert users csv file to user dto.
        /// </summary>
        private readonly UpsertUserCsvMapper csvMapper;

        /// <summary>
        /// Contains mapper functions to convert user view model to json user dto.
        /// </summary>
        private readonly UpsertUserJsonMapper jsonMapper;

        /// <summary>
        /// Function to read user identity from csv.
        /// Select function to read user identity from csv, based on the deployment identity provider.
        /// </summary>
        private readonly IdentityReaderCsv PopulateIdentityCsv;

        /// <summary>
        /// Function to read user identity from csv.
        /// </summary>
        private readonly IdentityReaderVm PopulateIdentityVm;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertUserMapper"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="identityValidator">The identity validator.</param>
        /// <param name="csvMapper">Contains mapper functions to convert users csv file to user dto.</param>
        /// <param name="jsonMapper">Contains mapper functions to convert user view model to json user dto.</param>
        public UpsertUserMapper(
            ILogger<UpsertUserMapper> logger,
            IdentityValidator identityValidator,
            UpsertUserCsvMapper csvMapper,
            UpsertUserJsonMapper jsonMapper)
        {
            this.logger = logger;
            this.identityValidator = identityValidator;
            this.csvMapper = csvMapper;
            this.jsonMapper = jsonMapper;

            // Select function to read user identity from csv, based on the deployment identity provider.
            // Select function to read user identity from json, based on the deployment identity provider.
            switch (IdpType)
            {
                case AuthenticationIdentity.Email:
                    this.PopulateIdentityCsv = new IdentityReaderCsv(csvMapper.ReadAdb2cId);
                    this.PopulateIdentityVm = new IdentityReaderVm(jsonMapper.ReadAdb2cId);
                    break;
                case AuthenticationIdentity.AzureAD:
                    this.PopulateIdentityCsv = new IdentityReaderCsv(csvMapper.ReadAzureAdId);
                    this.PopulateIdentityVm = new IdentityReaderVm(jsonMapper.ReadAzureAdId);
                    break;
                case AuthenticationIdentity.Phone:
                    this.PopulateIdentityCsv = new IdentityReaderCsv(csvMapper.ReadPhoneNumber);
                    this.PopulateIdentityVm = new IdentityReaderVm(jsonMapper.ReadPhoneNumber);
                    break;
                case AuthenticationIdentity.Offline:
                    this.PopulateIdentityCsv = new IdentityReaderCsv(csvMapper.ReadUserNamePassword);
                    this.PopulateIdentityVm = new IdentityReaderVm(jsonMapper.ReadUserNamePassword);
                    break;
                default:
                    throw new SangamException(ErrorResource.ErrorIdentityNotConfigured, ErrorResourceCode.ErrorIdentityNotConfigured, HttpStatusCode.PreconditionFailed, Severity.Critical);
            }
        }

        /// <summary>
        /// Converts json array of user contacts to list to user dto object.
        /// </summary>
        /// <param name="userIdentitiesJson">Json array of user identities.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public List<UserDto> ToUserDtos(string userIdentitiesJson, int errorLimit)
        {
            // Reading the user at.
            var userRowNumber = 1;
            List<UserDto> users = new List<UserDto>();

            if (!string.IsNullOrEmpty(userIdentitiesJson))
            {
                var userIdentities = JsonConvert.DeserializeObject<List<string>>(userIdentitiesJson);
                var exceptions = new List<Exception>();
                foreach (string identity in userIdentities)
                {
                    try
                    {
                        identityValidator.Validate(identity);
                        users.Add(new UserDto(identity)
                        {
                            RowNumber = userRowNumber,
                        });
                    }
                    catch (Exception exp)
                    {
                        exceptions.Add(new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: "UserValidationFailed",
                            message: string.Format(ErrorResource.UserValidationFailed, exp.Message),
                            target: string.Format("User identity at index: {0}", userRowNumber),
                            innerException: exp));

                        // Error limit encountered check.
                        // In case of 'errorLimit' is encountered return.
                        if (exceptions.Count >= errorLimit)
                        {
                            throw new HttpAggregateException(
                                string.Format(ErrorResource.AggregateException, errorLimit),
                                exceptions);
                        }
                    }

                    userRowNumber++;
                }

                if (exceptions.Count > 0)
                {
                    throw new HttpAggregateException(exceptions);
                }
            }

            return users;
        }

        /// <summary>
        /// Converts csv file containing user information to list to user dto object.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="file">Uploaded file containing user information.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public async Task<List<UserDto>> ToUserDtosAsync(int orgId, IFormFile file, int errorLimit)
        {
            var userRowNumber = 1;
            List<UserDto> users = new List<UserDto>();

            CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Encoding = System.Text.Encoding.UTF8,
                HasHeaderRecord = true,
                Delimiter = ","
            };

            // Read column headers from file
            CsvReader csv = new CsvReader(new StreamReader(file.OpenReadStream()), csvConfiguration);
            if (await csv.ReadAsync())
            {
                csv.ReadHeader();
                List<string> headers = csv.HeaderRecord.ToList();
                await csvMapper.ValidateHeadersAsync(headers);
            }

            var exceptions = new List<Exception>();

            while (await csv.ReadAsync())
            {
                try
                {
                    // TODO Qasim: Catch individual errors. Append them into a single error message. In case of more then 10 errors return.
                    var user = new UserDto()
                    {
                        RowNumber = userRowNumber,
                    };

                    this.PopulateIdentityCsv(user, csv);
                    await this.csvMapper.ReadOptionalFieldsAsync(orgId, user, csv);
                    users.Add(user);
                }
                catch (Exception exp)
                {
                    exceptions.Add(new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorResourceCode.ErrorInvalidUser.ToString(),
                        message: "Failed to validate user details." + exp.Message,
                        target: string.Format("User at row: {0}", userRowNumber),
                        innerException: exp));

                    // Error limit encountered check.
                    // In case of 'errorLimit' is touched return.
                    if (exceptions.Count >= errorLimit)
                    {
                        throw new HttpAggregateException(
                            string.Format(
                                "Multiple errors encountered. Returning first '{0}' errors and stopping further processing. There can be more errors.",
                                errorLimit),
                            exceptions);
                    }
                }

                userRowNumber++;
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }

            return users;
        }

        /// <summary>
        /// Converts list of user json view models to list to user dto object.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="upsertUserVm">List of user view models.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public async Task<List<UserDto>> ToUserDtosAsync(int orgId, UpsertUserVm upsertUserVm, int errorLimit)
        {
            if (upsertUserVm == null || upsertUserVm.Users == null || upsertUserVm.Users.Count == 0)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorResourceCode.ErrorInvalidUser.ToString(),
                        message: "Empty user list passed.");
            }

            IList<UserVm> userVMs = upsertUserVm.Users;

            var userRowNumber = 1;
            List<UserDto> users = new List<UserDto>();
            var exceptions = new List<Exception>();

            foreach (var userVm in userVMs)
            {
                try
                {
                    // TODO Qasim: Catch individual errors.
                    // Append them into a single error message.
                    // In case of more then 10 errors return.
                    var user = new UserDto()
                    {
                        RowNumber = userRowNumber,
                    };

                    this.PopulateIdentityVm(user, userVm);
                    await this.jsonMapper.ReadOptionalFieldsAsync(orgId, user, userVm);
                    users.Add(user);
                }
                catch (Exception exp)
                {
                    exceptions.Add(new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorResourceCode.ErrorInvalidUser.ToString(),
                        message: "Failed to validate user details." + exp.Message,
                        target: string.Format("User at row: {0}", userRowNumber),
                        innerException: exp));

                    // Error limit encountered check.
                    // In case of 'errorLimit' is touched return.
                    if (exceptions.Count >= errorLimit)
                    {
                        throw new HttpAggregateException(
                            string.Format("Multiple errors encountered. Returning first '{0}' errors and stopping further processing. There can be more errors.", errorLimit),
                            exceptions);
                    }
                }

                userRowNumber++;
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }

            return users;
        }
    }
}
