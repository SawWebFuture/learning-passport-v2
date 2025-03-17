// <copyright file="AssignCourseToUserMapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Courses.V1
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
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;

    using Newtonsoft.Json;

    /// <summary>
    /// Contains mapper functions to convert user views(list of identities, users csv file and user view model json) to user dto.
    /// </summary>
    public class AssignCourseToUserMapper
    {
        // Delegate to store, user identity reader function from csv list of users.
        private delegate void IdentityReaderCsv(UserDto user, CsvReader csv);

        // Delegate to store, user identity reader function from json list of users.
        private delegate void IdentityReaderVm(UserDto user, UserVm userVm);

        // Current identity provider.
        private static readonly AuthenticationIdentity IdpType = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

        /// <summary>
        /// Contains identity validators.
        /// </summary>
        private readonly IdentityValidator identityValidator;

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
        /// Initializes a new instance of the <see cref="AssignCourseToUserMapper"/> class.
        /// </summary>
        /// <param name="identityValidator">The identity validator.</param>
        /// <param name="csvMapper">Contains mapper functions to convert users csv file to user dto.</param>
        /// <param name="jsonMapper">Contains mapper functions to convert users json vm to user dto.</param>
        public AssignCourseToUserMapper(IdentityValidator identityValidator, AssignCourseToUserCsvMapper csvMapper, AssignCourseToUserJsonMapper jsonMapper)
        {
            this.identityValidator = identityValidator;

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
                    this.PopulateIdentityCsv = new IdentityReaderCsv(csvMapper.ReadUserName);
                    this.PopulateIdentityVm = new IdentityReaderVm(jsonMapper.ReadUserName);
                    break;
                default:
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorIdentityNotConfigured);
            }
        }

        /// <summary>
        /// Converts json array of user contacts to list to user dto object.
        /// </summary>
        /// <param name="contacts">Json array of user identities.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public List<UserDto> ToUserDtos(string contacts, int errorLimit)
        {
            var userRowNumber = 1;
            List<UserDto> users = new List<UserDto>();

            if (!string.IsNullOrEmpty(contacts))
            {
                var userIdentityList = JsonConvert.DeserializeObject<List<string>>(contacts);
                var exceptions = new List<Exception>();
                foreach (string identity in userIdentityList)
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
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorUserValidationFailure,
                            target: string.Format("User contacts at index: {0}", userRowNumber),
                            innerException: exp));

                        // Error limit encountered check.
                        // In case of 'errorLimit' is touched return.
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
        /// <param name="file">Uploaded file containing user information.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public async Task<List<UserDto>> ToUserDtosAsync(IFormFile file, int errorLimit)
        {
            var userRowNumber = 1;
            List<UserDto> users = new List<UserDto>();

            CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ","
            };

            // Read column headers from file
            CsvReader csv = new CsvReader(new StreamReader(file.OpenReadStream()), csvConfiguration);
            if (await csv.ReadAsync())
            {
                csv.ReadHeader();
                List<string> headers = csv.HeaderRecord.ToList();
                AssignCourseToUserCsvMapper.ValidateHeaders(headers);
            }

            var exceptions = new List<Exception>();

            while (await csv.ReadAsync())
            {
                try
                {
                    var user = new UserDto()
                    {
                        RowNumber = userRowNumber,
                    };

                    this.PopulateIdentityCsv(user, csv);
                    users.Add(user);
                }
                catch (Exception exp)
                {
                    exceptions.Add(new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Concat(ErrorResource.ErrorUserValidationFailure, exp.Message),
                        target: string.Format("User at row: {0}", userRowNumber),
                        innerException: exp));

                    // Error limit encountered check.
                    // In case of 'errorLimit' is touched return.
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

            return users;
        }

        /// <summary>
        /// Converts list of user json view models to list to user dto object.
        /// </summary>
        /// <param name="usersVm">List of user view models.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public List<UserDto> ToUserDtos(AssignCourseToUserVm usersVm, int errorLimit)
        {
            if (usersVm == null || usersVm.Users == null || usersVm.Users.Count == 0)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorEmptyUserList);
            }

            IList<UserVm> userVMs = usersVm.Users;

            var userRowNumber = 1;
            List<UserDto> users = new List<UserDto>();

            // List of exception encountered during converting users vm to user dto.
            var exceptions = new List<Exception>();

            foreach (var userVm in userVMs)
            {
                try
                {
                    var user = new UserDto()
                    {
                        RowNumber = userRowNumber,
                    };

                    this.PopulateIdentityVm(user, userVm);
                    users.Add(user);
                }
                catch (Exception exp)
                {
                    exceptions.Add(new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Concat(ErrorResource.ErrorUserValidationFailure, exp.Message),
                        target: string.Format("User at row: {0}", userRowNumber),
                        innerException: exp));

                    // Error limit encountered check.
                    // In case of 'errorLimit' is touched return.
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

            return users;
        }
    }
}
