// ***********************************************************************
// <copyright file="ClientAbstractionLayer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager.ClientManager;

    /// <summary>
    /// Defines the <see cref="ClientAbstractionLayer" />
    /// </summary>
    public sealed class ClientAbstractionLayer
    {
        /// <summary>
        /// Defines the instanceAbstractionLayer
        /// </summary>
        private static ClientAbstractionLayer instanceAbstractionLayer;

        /// <summary>
        /// Defines the _lockObject
        /// </summary>
        private static readonly object _lockObject = new object();

        /// <summary>
        /// Defines the _clientConfigMgr
        /// </summary>
        private static readonly ClientConfigurationManager _clientConfigMgr = new ClientConfigurationManager(StringConstants.loginFlowType);

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientAbstractionLayer"/> class from being created.
        /// </summary>
        private ClientAbstractionLayer()
        {
        }

        /// <summary>
        /// The Instance
        /// </summary>
        /// <returns>The <see cref="ClientAbstractionLayer"/></returns>
        public static ClientAbstractionLayer Instance()
        {
            lock (_lockObject)
            {
                // Use 'Lazy initialization'
                if (instanceAbstractionLayer == null)
                {
                    instanceAbstractionLayer = new ClientAbstractionLayer();
                }
            }
            return instanceAbstractionLayer;
        }

        /// <summary>
        /// The GetDefaultClient
        /// </summary>
        /// <returns>The <see cref="IClientConfigurationManager"/></returns>
        public IClientConfigurationManager GetDefaultClient()
        {
            /**
             * Provides the default client config manager. Client configuration
             * Manager provides the Default Service, DB config managers. 
             */
            return _clientConfigMgr;
        }
    }
}
