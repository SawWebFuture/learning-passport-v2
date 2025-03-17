// ***********************************************************************
// <copyright file="DBAbstractionLayer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using MEC_Mobile.Manager.DBManager;

    /// <summary>
    /// Defines the <see cref="DBAbstractionLayer" />
    /// </summary>
    public sealed class DBAbstractionLayer
    {
        /// <summary>
        /// Defines the instanceDBAbstractionLayer and instantiate single instance of DB
        /// </summary>
        private static DBAbstractionLayer instanceDBAbstractionLayer;

        /// <summary>
        /// Defines the _lockObject
        /// </summary>
        private static readonly object _lockObject = new object();

        /// <summary>
        /// Defines the _dbInstance
        /// </summary>
        private static readonly DBConfigurationManager _dbInstance = DBConfigurationManager.CreateDBConfiguration();

        /// <summary>
        /// The Instance
        /// </summary>
        /// <returns>The <see cref="DBAbstractionLayer"/></returns>
        public static DBAbstractionLayer Instance()
        {
            lock (_lockObject)
            {
                // Use 'Lazy initialization'
                if (instanceDBAbstractionLayer == null)
                {
                    instanceDBAbstractionLayer = new DBAbstractionLayer();
                }
            }
            return instanceDBAbstractionLayer;
        }

        /// <summary>
        /// The GetDefaultDB
        /// </summary>
        /// <returns>The <see cref="IDBConfigurationManager"/></returns>
        public IDBConfigurationManager GetDefaultDB()
        {
            return _dbInstance;
        }
    }
}
