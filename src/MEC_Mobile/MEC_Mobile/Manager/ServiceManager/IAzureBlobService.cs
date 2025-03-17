// ***********************************************************************
// <copyright file="IAzureBlobService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="IAzureBlobService" />
    /// </summary>
    public interface IAzureBlobService
    {
        /// <summary>
        /// The ReadBlobData
        /// </summary>
        /// <param name="accountName">The accountName<see cref="string"/></param>
        /// <param name="accountKey">The accountKey<see cref="string"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> ReadBlobData(string accountName, string accountKey);
    }
}
