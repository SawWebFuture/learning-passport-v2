// ***********************************************************************
// <copyright file="CustomRadioButton.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using MEC_Mobile.Model;
    using System;
    using Xamarin.Forms;

    /// <summary>
    /// Custom Radio Button Class
    /// </summary>
    public class CustomRadioButton : Xamarin.Forms.View
    {
        /// <summary>
        /// The checked property
        /// </summary>
        public static readonly BindableProperty CheckedProperty =
            BindableProperty.Create(nameof(Checked), typeof(bool), typeof(CustomRadioButton), default(bool));

        /// <summary>
        /// The checked property
        /// </summary>
        public static readonly BindableProperty OptionValueProperty =
            BindableProperty.Create(nameof(OptionValue), typeof(Option), typeof(CustomRadioButton), default(Object));

        /// <summary>
        /// The default text property.
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
             BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(CustomRadioButton), Color.Default);

        /// <summary>
        /// The font size property
        /// </summary>
        public static readonly BindableProperty FontSizeProperty =
              BindableProperty.Create(nameof(FontSize), typeof(Font), typeof(Label), Font.Default);

        /// <summary>
        /// The font name property.
        /// </summary>
        public static readonly BindableProperty FontNameProperty =
            BindableProperty.Create(nameof(FontName), typeof(string), typeof(Label), string.Empty);

        /// <summary>
        /// The checked changed event.
        /// </summary>
        public EventHandler<bool> CheckedChanged;

        /// <summary>
        /// Gets or sets a value indicating whether Checked
        /// Gets or sets a value indicating whether the control is checked.
        /// </summary>
        public bool Checked
        {
            get => (bool)this.GetValue(CheckedProperty);

            set
            {
                this.SetValue(CheckedProperty, value);

                EventHandler<bool> eventHandler = this.CheckedChanged;

                if (eventHandler != null)
                {
                    eventHandler.Invoke(this, value);
                }
            }
        }

        /// <summary>
        /// Gets or sets the Text
        /// </summary>
        public Option OptionValue { get => (Option)this.GetValue(OptionValueProperty); set => this.SetValue(OptionValueProperty, value); }

        /// <summary>
        /// Gets or sets the color of the text.
        /// </summary>
        public Color TextColor { get => (Color)this.GetValue(TextColorProperty); set => this.SetValue(TextColorProperty, value); }

        /// <summary>
        /// Gets or sets the size of the font.
        /// </summary>
        public Font FontSize { get => (Font)this.GetValue(FontSizeProperty); set => this.SetValue(FontSizeProperty, value); }

        /// <summary>
        /// Gets or sets the name of the font.
        /// </summary>
        public string FontName { get => (string)this.GetValue(FontNameProperty); set => this.SetValue(FontNameProperty, value); }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public new int Id { get; set; }
    }
}
