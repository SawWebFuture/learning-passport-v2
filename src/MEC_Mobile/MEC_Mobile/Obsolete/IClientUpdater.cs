// ***********************************************************************
// <copyright file="IClientUpdater.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;
namespace MEC_Mobile.Manager.ClientManager
{
    using System.Threading.Tasks;
    using MEC_Mobile.Model.T;
    using static Helpers.StringConstants;
    using Model;
    using System.Collections.Generic;

    /// <summary>
    /// Interface Client Update Factory
    /// </summary>
    public interface IClientUpdater
    {
        /// <summary>
        /// Update course items status.
        /// </summary>
        /// <param name="list">The list of lessons to be updated.</param>
        /// <returns>List of responses.</returns>
        Task<CourseCompletionPercentageResponse> UpdateCourseModuleStatus(ModulesList list);
  
    }
}
