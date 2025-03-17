// ***********************************************************************
// <copyright file="RadioButtonRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(MEC_Mobile.View.ContentViews.CustomRadioButton), typeof(MEC_Mobile.Droid.CustomRenderers.RadioButtonRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using System.ComponentModel;
    using Android.Content;
    using Android.Content.Res;
    using Android.Runtime;
    using Android.Widget;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms.Platform.Android;

    /// <summary>
    /// Class RadioButtonRenderer.
    /// </summary>
    public class RadioButtonRenderer : ViewRenderer<CustomRadioButton, RadioButton>
    {
        /// <summary>
        /// Defines the defaultTextColor
        /// </summary>
        private ColorStateList defaultTextColor;

        /// <summary>
        /// Initializes a new instance of the <see cref="RadioButtonRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public RadioButtonRenderer(Context context)
           : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RadioButtonRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public RadioButtonRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
        }

        /// <summary>
        /// Called when [element changed].
        /// </summary>
        /// <param name="e">The e.</param>
        protected override void OnElementChanged(ElementChangedEventArgs<CustomRadioButton> e)
        {
            base.OnElementChanged(e);

            if (this.Control == null)
            {
                RadioButton radButton = new RadioButton(this.Context);
                this.defaultTextColor = radButton.TextColors;

                radButton.CheckedChange += this.RadButton_CheckedChange;

                this.SetNativeControl(radButton);
            }
           
            this.Control.Checked = e.NewElement.Checked;
            this.UpdateTextColor();
        }

        /// <summary>
        /// Handles the <see cref="E:ElementPropertyChanged" /> event.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="PropertyChangedEventArgs"/> instance containing the event data.</param>
        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);

            switch (e.PropertyName)
            {
                case "Checked":
                    this.Control.Checked = this.Element.Checked;
                    break;
                case "TextColor":
                    this.UpdateTextColor();
                    break;
            }
        }
       
        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        /// <summary>
        /// Handles the CheckedChange event of the radButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CompoundButton.CheckedChangeEventArgs"/> instance containing the event data.</param>
        private void RadButton_CheckedChange(object sender, CompoundButton.CheckedChangeEventArgs e)
        {
            this.Element.Checked = e.IsChecked;
        }

        /// <summary>
        /// Updates the color of the text
        /// </summary>
        private void UpdateTextColor()
        {
            if (this.Control == null || this.Element == null)
            {
                return;
            }

            if (this.Element.TextColor == Xamarin.Forms.Color.Default)
            {
                this.Control.SetTextColor(this.defaultTextColor);
            }
            else
            {
                this.Control.SetTextColor(this.Element.TextColor.ToAndroid());
            }
        }
    }
}
