// <copyright file="AssignCourseToUserCsvMapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Courses.V1
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;

    using CsvHelper;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models.Users;

    using Newtonsoft.Json;

    /// <summary>
    /// Contains function to convert user csv to user dto.
    /// </summary>
    public class AssignCourseToUserCsvMapper
    {
        /// <summary>
        /// Check if the csv contains the required headers.
        /// </summary>
        /// <param name="headers">List of current headers.</param>
        public static void ValidateHeaders(List<string> headers)
        {
            if (headers.Intersect(UsersCsvRequiredHeaders.Get()).Count() != UsersCsvRequiredHeaders.Get().Count())
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorMissingRequiredHeader, JsonConvert.SerializeObject(UsersCsvRequiredHeaders.Get())),
                    target: "CsvHeaders");
            }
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
        public void ReadUserName(UserDto user, CsvReader csv)
        {
            user.OfflineIdentity = new OfflineIdentity(csv.GetField(Constants.Username));
        }
    }
}
