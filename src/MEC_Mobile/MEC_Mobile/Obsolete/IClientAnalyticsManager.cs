using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MEC_Mobile.Helpers.EnumHelper;

namespace MEC_Mobile.Manager.ClientManager
{
    interface IClientAnalyticsManager
    {
        /// <summary>
        /// Synchronizes the page view analytics.
        /// </summary>
        /// <returns></returns>
        Task<Status> SyncPageViewAnalytics();
        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        void SetLoginObjectType(IClientLoginManager loginObject);
    }
}
