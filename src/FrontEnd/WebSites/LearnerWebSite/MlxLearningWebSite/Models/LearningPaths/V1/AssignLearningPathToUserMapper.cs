// <copyright file="AssignLearningPathToUserMapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.LearningPaths.V1
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models.Users;

    /// <summary>
    /// Contains mapper functions to convert user views(list of identities, users csv file and user view model json) to user dto.
    /// </summary>
    public class AssignLearningPathToUserMapper
    {
        /// <summary>
        /// Contains identity validators.
        /// </summary>
        private readonly IdentityValidator identityValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignLearningPathToUserMapper"/> class.
        /// </summary>
        /// <param name="identityValidator">The identity validator.</param>
        public AssignLearningPathToUserMapper(IdentityValidator identityValidator)
        {
            this.identityValidator = identityValidator;
        }

        /// <summary>
        /// Converts json array of user contacts to list to user dto object.
        /// </summary>
        /// <param name="userIdentities">List of user identities.</param>
        /// <param name="errorLimit">Number of errors after which program needs to stop processing the request.</param>
        /// <returns>List of user dtos.</returns>
        public virtual List<UserDto> ToUserDtos(List<string> userIdentities, int errorLimit)
        {
            var userRowNumber = 1;
            var users = new List<UserDto>();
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
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorUserValidationFailure,
                        target: string.Format("User contacts at index: {0}", userRowNumber),
                        innerException: exp));

                    // Error limit encountered check.
                    // In case of 'errorLimit' is touched return.
                    if (exceptions.Count >= errorLimit)
                    {
                        throw new HttpAggregateException(string.Format(ErrorResource.AggregateException, errorLimit), exceptions);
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
