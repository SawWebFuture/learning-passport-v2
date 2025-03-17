// ***********************************************************************
// <copyright file="IClientSyncHandler.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    /// <summary>
    /// Interface Client Update Factory
    /// </summary>
    /// <typeparam name="T">The first generic type parameter.</typeparam>
    public interface IClientSyncHandler<T>
    {
        /// <summary>
        /// Merge Local Completion Percentage
        /// </summary>
        /// <param name="obj1">Object 1 for merging and comparing.</param>
        /// <param name="obj2">Object 2 for merging and comparing.</param>
        void MergeLocalCompletionPercentage(T obj1, T obj2);
    }
}
