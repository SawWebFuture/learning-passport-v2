// ***********************************************************************
// <copyright file="CustomRadioGroup.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections;    
    using System.Collections.ObjectModel;
    using System.Runtime.InteropServices;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;

    /// <summary>
    /// Custom Radio Button Implementation
    /// </summary>
    [ComVisible(false)]
    public class CustomRadioGroup : BindableRadioGroup
    {
        /// <summary>
        /// Defines the CustomSourceProperty
        /// </summary>
        public static BindableProperty CustomSourceProperty =
                    BindableProperty.Create("CustomSource", typeof(IEnumerable), typeof(CustomRadioGroup), null, BindingMode.OneWay, propertyChanged: HandleCustomSourcePropertyChanged);

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomRadioGroup"/> class.
        /// </summary>
        public CustomRadioGroup()
        {
        }

        /// <summary>
        /// Gets or sets the CustomSource
        /// </summary>
        public IEnumerable CustomSource
        {
            get => (IEnumerable)this.GetValue(CustomSourceProperty);
            set
            {
                this.SetValue(CustomSourceProperty, value);
                this.ItemsSource = value;
            }
        }

        /// <summary>
        /// The HandleCustomSourcePropertyChanged
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void HandleCustomSourcePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is CustomRadioGroup bindableRadioGroup)
            {
                bindableRadioGroup.ItemsSource = bindableRadioGroup.CustomSource;
                CreateCustomRadioButtons(bindableRadioGroup);
            }
        }

        /// <summary>
        /// Creates the layout for the option with rich content
        /// </summary>
        /// <param name="item">The item <see cref="CustomRadioButton"/></param>
        /// <returns>The optionGrid <see cref="Grid"/></returns>
        private static StackLayout CreateOptionLayout(CustomRadioButton item)
        {
            StackLayout optionLayout = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Start
            };
            optionLayout.Children.Add(item);
            Label textLabel = new Label { Text = item.OptionValue.Text, TextColor = item.TextColor, VerticalOptions = LayoutOptions.Center };
            if (item.OptionValue.ImageUrl != null)
            {
                // LTR margin
                if (UtilityHelper.FlexDirection() == FlowDirection.LeftToRight)
                {
                    textLabel.Margin = new Thickness(1, 0, 0, 0);
                }
                else
                {
                    textLabel.Margin = new Thickness(0, 0, 1, 0);
                }

                Image optionImage = new Image { Source = item.OptionValue.ImageUrl, Margin = new Thickness(0, 5, 0, 5) };
                optionImage.SizeChanged += OptionImage_SizeChanged;
                optionLayout.Children.Add(optionImage);
            }

            optionLayout.Children.Add(textLabel);
            return optionLayout;
        }

        /// <summary>
        /// The event listener to set the Image Control Width and Height
        /// Image control max height cannot be set so explicitly setting here
        /// </summary>
        /// <param name="sender">The sender <see cref="object"/></param>
        /// <param name="e">The event arguments <see cref="EventArgs"/></param>
        private static void OptionImage_SizeChanged(object sender, System.EventArgs e)
        {
            Image optionImage = (Image)sender;
            if (optionImage.Width > 80)
            {
                optionImage.WidthRequest = 80;
            }

            if (optionImage.Height > 80)
            {
                optionImage.HeightRequest = 80;
            }
        }

        /// <summary>
        /// The CreateCustomRadioButtons
        /// </summary>
        /// <param name="customRadioGroup">The customRadioGroup<see cref="CustomRadioGroup"/></param>
        private static void CreateCustomRadioButtons(CustomRadioGroup customRadioGroup)
        {
            ObservableCollection<CustomRadioButton> customItems = customRadioGroup.Items;
            customRadioGroup.Children.Clear();
            foreach (CustomRadioButton item in customItems)
            {
                CustomRadioButton radiobutton = item;

                radiobutton.Margin = new Thickness(1);
                radiobutton.HorizontalOptions = LayoutOptions.StartAndExpand;
                radiobutton.FontSize = Font.SystemFontOfSize(12);

                radiobutton.VerticalOptions = LayoutOptions.Center;
                StackLayout optionLayout = CreateOptionLayout(radiobutton);

                Frame frame = new Frame
                {
                    BackgroundColor = UtilityHelper.GetColorFromKey("QuizOptionBackGroundColor"),
                    CornerRadius = 5,
                    IsClippedToBounds = true,
                    BorderColor = UtilityHelper.GetColorFromKey("QuizOptionBorderColor"),
                    HasShadow = false,
                    Padding = 1,
                    Content = optionLayout
                };
                TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
                tapGestureRecognizer.Tapped += (sender, e) =>
                {
                    radiobutton.Checked = !radiobutton.Checked;
                };
                frame.GestureRecognizers.Add(tapGestureRecognizer);
                frame.Margin = new Thickness(18, 0, 15, 5);
                customRadioGroup.Children.Add(frame);
                if (customRadioGroup.SelectedIndex == 0)
                {
                    customRadioGroup.SelectedIndex = -1;
                }
            }
        }
    }
}
