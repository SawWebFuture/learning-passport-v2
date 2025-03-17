// ***********************************************************************
// <copyright file="APIAccessFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.API
{
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.API.Contracts;
    using Microsoft.Learning.Mlx.SAL.API.Implementations;

    /// <summary>
    /// Class APIAccessFactory
    /// </summary>
    public class APIAccessFactory
    {
        /// <summary>
        /// Instance of UserAPIMicrosoftTeams.
        /// </summary>
        private readonly UserAPIMicrosoftTeams userAPIMicrosoftTeams;

        /// <summary>
        /// Initializes a new instance of the <see cref="APIAccessFactory"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Data Access Factory</param>
        public APIAccessFactory(IDataAccessFactory dataAccessFactory)
        {
            this.userAPIMicrosoftTeams = new UserAPIMicrosoftTeams(dataAccessFactory);
        }

        /// <summary>
        /// Get user instance based on deployment type
        /// </summary>
        /// <param name="deploymentType">Deployment type</param>
        /// <returns>User instance</returns>
        public IUserAPI GetUserInstance(DeploymentType deploymentType = DeploymentType.Default)
        {
            if (deploymentType == DeploymentType.MicrosoftTeams)
            {
                return userAPIMicrosoftTeams;
            }

            return UserAPIDefault.GetInstance();
        }
    }
}