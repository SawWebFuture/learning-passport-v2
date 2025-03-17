using MEC_Mobile.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MEC_Mobile.Helpers.StringConstants;
using static MEC_Mobile.Helpers.EnumHelper;

namespace MEC_Mobile.Manager.ServiceManager
{
    interface IServiceAnalyticsTrackManager
    {
        Task<Status> SubmitPageViewEventAnalytics(List<PageViewAnalyticsData> pageViewAnalyticsDataList);
    }
}
