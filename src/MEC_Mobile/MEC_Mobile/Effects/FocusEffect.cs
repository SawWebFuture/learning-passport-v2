using MEC_Mobile.Helpers;
using Xamarin.Forms;

namespace MEC_Mobile.Effects
{
    /// <summary>
    /// The Effect that enables accessibility focus to a control
    /// </summary>
    /// <seealso cref="Xamarin.Forms.RoutingEffect" />
    public class FocusEffect : RoutingEffect
    {
        public FocusEffect() : base(AutomationConstants.FocusEffectGroupName)
        {
        }
    }
}
