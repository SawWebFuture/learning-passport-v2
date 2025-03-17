// ***********************************************************************
// <copyright file="ClientNetworkUpdateFactory.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace MEC_Mobile.Manager
{ 
    using System;
    using MEC_Mobile.Manager.ClientManager;
    using System.Threading.Tasks;
    using MEC_Mobile.Model.T;

    /// <summary>
    /// Client Network Update Factory
    /// </summary>
    public class ClientNetworkUpdateFactory :IClientNetworkUpdateFactory
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientNetworkUpdateFactory> CNetworkUpdateFactory =
            new Lazy<ClientNetworkUpdateFactory>(() => new ClientNetworkUpdateFactory());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientOfflineCourseManager" /> class from being created.
        /// </summary>
        private ClientNetworkUpdateFactory()
        {
        }

        /// <summary>
        /// Gets the instance.
        /// </summary>
        /// <value>Gets The instance.</value>
        public static ClientNetworkUpdateFactory Instance
        {
            get
            {
                return CNetworkUpdateFactory.Value;
            }
        }
        /// <summary>
        /// Get course updater.
        /// </summary>
        /// <param name="isOnline">The network connection status.</param>
        /// <returns>Appropriate Course Updater.</returns>
        public IClientUpdater GetCourseUpdater(bool networkAvailable)
        {
            switch (networkAvailable)
            {
                case true:
                    return ClientCourseManager.Instance();
                case false:
                    return ClientOfflineCourseManager.Instance;
                default:
                    return ClientCourseManager.Instance(); /* Unreachable code */
            }
        }


        /// <summary>
        /// Gets the quiz updater.
        /// </summary>
        /// <param name="networkAvailable">if set to <c>true</c> [network available].</param>
        /// <returns></returns>
        /// <exception cref="System.Exception"></exception>
        public IClientQuizUpdater GetQuizUpdater(bool networkAvailable)
        {
            switch (networkAvailable)
            {
                case true:
                    return ClientQuizManager.Instance();
                case false:
                    return ClientOfflineCourseManager.Instance;
                default:
                    return ClientQuizManager.Instance(); /* Unreachable code */
            }
        }
    }
}
