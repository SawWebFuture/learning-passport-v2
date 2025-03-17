using MEC_Mobile.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MEC_Mobile.Helpers.EnumHelper;

namespace MEC_Mobile.Manager.ServiceManager
{
   public class ServiceAnalyticsTrackManager: IServiceAnalyticsTrackManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceAnalyticsTrackManager> SAnalyticsTrackManager =
            new Lazy<ServiceAnalyticsTrackManager>(() => new ServiceAnalyticsTrackManager());

        private IRestService irest;

        private ServiceAnalyticsTrackManager()
        {

        }

        public static ServiceAnalyticsTrackManager Instance
        {
            get
            {
                return SAnalyticsTrackManager.Value;
            }
        }

        public async Task<Status> SubmitPageViewEventAnalytics(List<PageViewAnalyticsData> pageViewAnalyticsDataList)
        {
            try
            {
                irest = IRestService.Instance();
                Status resultStatus= await irest.SubmitPageViewEventAnalytics(pageViewAnalyticsDataList);
                return resultStatus;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
