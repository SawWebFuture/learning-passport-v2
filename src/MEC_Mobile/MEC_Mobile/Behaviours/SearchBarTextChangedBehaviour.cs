// ***********************************************************************
// <copyright file="SearchBarTextChangedBehaviour.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Behaviours
{
    using Xamarin.Forms;

    /// <summary>
    /// Behavior class to trigger on text changed event on a search bar control.
    /// </summary>
    public class SearchBarTextChangedBehaviour : Behavior<Entry>
    {
        /// <summary>
        /// Converts to .
        /// </summary>
        /// <param name="bindable">The Binding object to which the behavior was attached.</param>
        protected override void OnAttachedTo(Entry bindable)
        {
            base.OnAttachedTo(bindable);
            bindable.Focused += this.Bindable_Focused;
            bindable.Unfocused += this.Bindable_Unfocused;
            bindable.TextChanged += this.Bindable_TextChanged;
        }

        /// <summary>
        /// Handles the Unfocused event of the control with Binding.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FocusEventArgs"/> instance containing the event data.</param>
        private void Bindable_Unfocused(object sender, FocusEventArgs e)
        {
            ((Entry)sender).PlaceholderColor = Color.White;
        }

        /// <summary>
        /// Handles the Focused event of the control with Binding.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FocusEventArgs"/> instance containing the event data.</param>
        private void Bindable_Focused(object sender, FocusEventArgs e)
        {
            ((Entry)sender).PlaceholderColor = Color.Gray;
        }

        /// <summary>
        /// Calls the <see cref="M:Xamarin.Forms.Behavior`1.OnDetachingFrom(`0)" /> method and then detaches from the superclass.
        /// </summary>
        /// <param name="bindable">The Binding object from which the behavior was detached.</param>
        protected override void OnDetachingFrom(Entry bindable)
        {
            base.OnDetachingFrom(bindable);
            bindable.Focused -= this.Bindable_Focused;
            bindable.Unfocused -= this.Bindable_Unfocused;
            bindable.TextChanged -= this.Bindable_TextChanged;
        }

        /// <summary>
        /// Handles the TextChanged event of the control with Binding.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void Bindable_TextChanged(object sender, TextChangedEventArgs e)
        {
                ((Entry)sender).ReturnCommand?.Execute(e);
        }
    }
}
