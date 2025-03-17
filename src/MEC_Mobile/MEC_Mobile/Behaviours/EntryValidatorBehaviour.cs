// ***********************************************************************
// <copyright file="EntryValidatorBehaviour.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Behaviours
{
    using System.Runtime.InteropServices;
    using Xamarin.Forms;

    /// <summary>
    /// Entry validation behavior to check empty value.
    /// </summary>
    [ComVisible(false)]
    public class EntryValidatorBehaviour : Behavior<Entry>
    {
        /// <summary>
        /// The is valid read only property key
        /// </summary>
        private static readonly BindablePropertyKey IsValidPropertyKey = BindableProperty.CreateReadOnly("IsValid", typeof(bool), typeof(EntryValidatorBehaviour), true);

        /// <summary>
        /// The is valid read only property
        /// </summary>
        public static readonly BindableProperty IsValidProperty = IsValidPropertyKey.BindableProperty;

        /// <summary>
        /// Gets a value indicating whether text value is valid.
        /// </summary>
        public bool IsValid { get => (bool)base.GetValue(IsValidProperty); private set => base.SetValue(IsValidPropertyKey, value); }

        /// <summary>
        /// Converts to .
        /// </summary>
        /// <param name="bindable">The bindable object to which the behavior was attached.</param>
        protected override void OnAttachedTo(Entry bindable)
        {
            bindable.TextChanged += this.HandleTextChanged;
        }

        /// <summary>
        /// Calls the <see cref="M:Xamarin.Forms.Behavior`1.OnDetachingFrom(T)" /> method and then detaches from the superclass.
        /// </summary>
        /// <param name="bindable">The bindable object from which the behavior was detached.</param>
        protected override void OnDetachingFrom(Entry bindable)
        {
            bindable.TextChanged -= this.HandleTextChanged;
        }

        /// <summary>
        /// Handles the text changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void HandleTextChanged(object sender, TextChangedEventArgs e)
        {
            if (e != null && !string.IsNullOrWhiteSpace(e.OldTextValue))
            {
                this.IsValid = !string.IsNullOrEmpty(e.NewTextValue);
            }
        }
    }
}
