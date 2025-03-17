// ***********************************************************************
// <copyright file="ClientDBManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;

    /// <summary>
    /// Class For ClientDBManager
    /// </summary>
    public class ClientDBManager : IClientDBManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientDBManager> CDBManager =
            new Lazy<ClientDBManager>(() => new ClientDBManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientDBManager"/> class from being created.
        /// </summary>
        private ClientDBManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientDBManager Instance => CDBManager.Value;

        /// <summary>
        /// Initializes the data base.
        /// </summary>
        public void InitializeDataBase()
        {
            DBAbstractionLayer.Instance().GetDefaultDB();
        }
    }
}
