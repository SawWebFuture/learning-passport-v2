// ***********************************************************************
// <copyright file="ServiceAbstractionLayer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using MEC_Mobile.Manager.ServiceManager;

    /// <summary>
    /// Defines the <see cref="ServiceAbstractionLayer" />
    /// </summary>
    public sealed class ServiceAbstractionLayer
    {
        /// <summary>
        /// Defines the instanceServiceAbstractionLayer
        /// </summary>
        private static ServiceAbstractionLayer instanceServiceAbstractionLayer;

        /// <summary>
        /// Defines the _lockObject
        /// </summary>
        private static readonly object _lockObject = new object();

        /// <summary>
        /// Defines the _service
        /// </summary>
        private static readonly ServiceConfigurationManager _service = new ServiceConfigurationManager();

        /// <summary>
        /// The Instance
        /// </summary>
        /// <returns>The <see cref="ServiceAbstractionLayer"/></returns>
        public static ServiceAbstractionLayer Instance()
        {
            lock (_lockObject)
            {
                // Use 'Lazy initialization'
                if (instanceServiceAbstractionLayer == null)
                {
                    instanceServiceAbstractionLayer = new ServiceAbstractionLayer();
                }
            }
            return instanceServiceAbstractionLayer;
        }

        /// <summary>
        /// The GetDefaultService
        /// </summary>
        /// <returns>The <see cref="IServiceConfigurationManager"/></returns>
        public IServiceConfigurationManager GetDefaultService()
        {
            return _service;
        }
    }
}
