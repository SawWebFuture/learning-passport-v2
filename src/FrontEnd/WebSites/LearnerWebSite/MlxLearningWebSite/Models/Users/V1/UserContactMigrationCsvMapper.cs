// <copyright file="UserContactMigrationCsvMapper.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models.Users;

    using Newtonsoft.Json;

    /// <summary>
    /// UserContactMigrationCsvMapper Class contains logic to convert user csv to user dto.
    /// </summary>
    public class UserContactMigrationCsvMapper
    {
        /// <summary>
        /// Required Headers.
        /// </summary>
        private static readonly List<string> RequiredHeaders = new List<string> { Constants.Phone, Constants.Country, Constants.NewContact };

        /// <summary>
        /// Check if the csv contains the required headers.
        /// </summary>
        /// <param name="headers">List of current headers.</param>
        public void ValidateHeaders(List<string> headers)
        {
            // Validate required header
            if (headers.Intersect(RequiredHeaders).Count() != RequiredHeaders.Count)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorResourceCode.ErrorInvalidHeader.ToString(),
                    message: string.Format("Missing one of the required headers: {0}", JsonConvert.SerializeObject(UsersCsvRequiredHeaders.Get())),
                    target: "CsvHeaders");
            }
        }

        /// <summary>
        /// Converts csv file containing user information to list to user dto object.
        /// </summary>
        /// <param name="file">Uploaded file containing user information.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public async Task<List<UserContactMigrationDto>> ToUserContactMigrationDtosAsync(IFormFile file, int errorLimit)
        {
            var userRowNumber = 1;
            List<UserContactMigrationDto> userContactMappings = new List<UserContactMigrationDto>();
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
                ValidateHeaders(headers);
            }

            var exceptions = new List<Exception>();
            while (await csv.ReadAsync())
            {
                try
                {
                    PhoneIdentity oldPhoneNumber = new PhoneIdentity(csv.GetField(Constants.Country), csv.GetField(Constants.Phone));
                    UserContactMigrationDto contactMapping = new UserContactMigrationDto(userRowNumber, oldPhoneNumber.Value, csv.GetField(Constants.NewContact));
                    userContactMappings.Add(contactMapping);
                    userRowNumber++;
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
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }

            return userContactMappings;
        }
    }
}
