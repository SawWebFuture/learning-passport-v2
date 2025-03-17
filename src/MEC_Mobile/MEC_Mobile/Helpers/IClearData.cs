// ***********************************************************************
// <copyright file="IClearData.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System.Threading.Tasks;

    /// <summary>
    /// Interface for Clear Data
    /// </summary>
    public interface IClearData
    {
        /// <summary>
        /// Clears the cache.
        /// </summary>
        void ClearCache();

        /// <summary>
        /// Clears the content of the offline.
        /// </summary>
        /// <returns>Boolean Value</returns>
        Task<bool> ClearOfflineContent();

        /// <summary>
        /// Clears the database.
        /// </summary>
        /// <returns>Boolean Value</returns>
        Task<bool> ClearDB();
    }
}
