using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(ProgressBar),typeof(MEC.UWP.CustomRenderers.ProgressRenderer_UWP))]
namespace MEC.UWP.CustomRenderers {
    class ProgressRenderer_UWP : ProgressBarRenderer {
        protected override void OnElementChanged(ElementChangedEventArgs<ProgressBar> e)
        {
            base.OnElementChanged(e);
            if (e.NewElement == null)
            {
                System.Diagnostics.Debug.WriteLine("UWP_ProgressBar_NewELement_null");
                return;
            }
            if(Control != null)
            {
                // TODO: Change progressBar colors
                System.Diagnostics.Debug.WriteLine("Changing colors.");
            }
        }
    }
}