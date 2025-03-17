// ***********************************************************************
// <copyright file="ListViewAccessibilityEffect.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Effects
{
    using MEC_Mobile.Helpers;
    using Xamarin.Forms;

    /// <summary>
    /// The Effect that enables List View Accessibility(ImportantforAccessibility) to a ListView control
    /// </summary>
    public class ListViewAccessibilityEffect : RoutingEffect
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ListViewAccessibilityEffect"/> class.
        /// </summary>
        public ListViewAccessibilityEffect() : base(AutomationConstants.ListViewEffectGroupName)
        {
        }
    }
}
