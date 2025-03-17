using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MEC_Mobile.Manager;
using Microsoft.HockeyApp;
using Xamarin.Forms;
using MEC.UWP.Util;

[assembly: Dependency(typeof(HockeySDK_UWP))]
namespace MEC.UWP.Util {
    class HockeySDK_UWP : IHockeySDK {
        public void InitiateHockeySDK(string appid)
        {
            HockeyClient.Current.Configure(appid);
        }

        public void RegisterUpdateManager(string appid)
        {
            throw new NotImplementedException();
        }

        public void TrackCustomException(Exception e)
        {
            HockeyClient.Current.TrackException(e);
        }

        public void UnregisterUpdateManager()
        {
            throw new NotImplementedException();
        }
    }
}
