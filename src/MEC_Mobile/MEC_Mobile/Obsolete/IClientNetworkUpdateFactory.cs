// ***********************************************************************
// <copyright file="IClientNetworkUpdateFactory.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;
namespace MEC_Mobile.Manager.ClientManager
{
    using System.Threading.Tasks;
    using MEC_Mobile.Model.T;

    /// <summary>
    /// Interface Client Network Update Factory
    /// </summary>
    public interface IClientNetworkUpdateFactory
    {

        /// <summary>
        /// Gets the course updater.
        /// </summary>
        /// <param name="networkAvailable">if set to <c>true</c> [network available].</param>
        /// <returns></returns>
        IClientUpdater GetCourseUpdater(bool networkAvailable);

        /// <summary>
        /// Gets the quiz updater.
        /// </summary>
        /// <param name="networkAvailable">if set to <c>true</c> [network available].</param>
        /// <returns></returns>
        IClientQuizUpdater GetQuizUpdater(bool networkAvailable);
    }
}
