// ***********************************************************************
// <copyright file="BindableRadioGroup.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{    
    using System;
    using MEC_Mobile.Model;
    using System.Collections;
    using System.Collections.ObjectModel;
    using System.Linq;
    using Xamarin.Forms;

    /// <summary>
    /// Class BindableRadioGroup.
    /// </summary>
    public class BindableRadioGroup : StackLayout
    {
        /// <summary>
        /// The items source property
        /// </summary>
        public static BindableProperty ItemsSourceProperty =
              BindableProperty.Create(nameof(ItemsSource), typeof(IEnumerable), typeof(BindableRadioGroup), default(IEnumerable), propertyChanged: OnItemsSourceChanged);

        /// <summary>
        /// The selected index property
        /// </summary>
        public static BindableProperty SelectedIndexProperty =
            BindableProperty.Create(nameof(SelectedIndex), typeof(int), typeof(BindableRadioGroup), -1, BindingMode.TwoWay, propertyChanged: OnSelectedIndexChanged);

        /// <summary>
        /// The text color property
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
             BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(Label), Color.Black);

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
        /// The items
        /// </summary>
        public ObservableCollection<CustomRadioButton> Items;

        /// <summary>
        /// Initializes a new instance of the <see cref="BindableRadioGroup"/> class.
        /// </summary>
        public BindableRadioGroup()
        {
            this.Items = new ObservableCollection<CustomRadioButton>();
        }

        /// <summary>
        /// Occurs when [checked changed].
        /// </summary>
        public event EventHandler<int> CheckedChanged;

        /// <summary>
        /// Gets or sets the items source.
        /// </summary>
        public IEnumerable ItemsSource { get => (IEnumerable)this.GetValue(ItemsSourceProperty); set => this.SetValue(ItemsSourceProperty, value); }

        /// <summary>
        /// Gets or sets the index of the selected.
        /// </summary>
        public int SelectedIndex { get => (int)this.GetValue(SelectedIndexProperty); set => this.SetValue(SelectedIndexProperty, value); }

        /// <summary>
        /// Gets or sets the color of the text.
        /// </summary>
        public Color TextColor { get => (Color)this.GetValue(TextColorProperty); set => this.SetValue(TextColorProperty, value); }

        /// <summary>
        /// Gets or sets the size of the font.
        /// </summary>
        public double FontSize { get => (double)this.GetValue(FontSizeProperty); set => this.SetValue(FontSizeProperty, value); }

        /// <summary>
        /// Gets or sets the name of the font.
        /// </summary>
        public string FontName { get => (string)this.GetValue(FontNameProperty); set => this.SetValue(FontNameProperty, value); }

        /// <summary>
        /// The OnSelectedIndexChanged
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/></param>
        /// <param name="oldValue">The oldValue<see cref="object"/></param>
        /// <param name="newValue">The newValue<see cref="object"/></param>
        private static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (newValue.Equals(-1))
            {
                return;
            }

            BindableRadioGroup bindableRadioGroup = bindable as BindableRadioGroup;

            if (bindableRadioGroup == null)
            {
                return;
            }

            foreach (CustomRadioButton button in bindableRadioGroup.Items.Where(button => button.Id == bindableRadioGroup.SelectedIndex))
            {
                button.Checked = true;
            }
        }

        /// <summary>
        /// The OnItemsSourceChanged
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/></param>
        /// <param name="oldValue">The oldValue<see cref="object"/></param>
        /// <param name="newValue">The newValue<see cref="object"/></param>
        private static void OnItemsSourceChanged(BindableObject bindable, object oldValue, object newValue)
        {
            BindableRadioGroup radButtons = bindable as BindableRadioGroup;

            foreach (CustomRadioButton item in radButtons.Items)
            {
                item.CheckedChanged -= radButtons.OnCheckedChanged;
            }

            radButtons.Children.Clear();

            int radIndex = 0;

            foreach (Option item in radButtons.ItemsSource)
            {
                CustomRadioButton button = new CustomRadioButton
                {
                    OptionValue = item,
                    Id = radIndex++,
                    TextColor = Color.Black,
                    FontSize = Font.SystemFontOfSize(12),
                };

                button.CheckedChanged += radButtons.OnCheckedChanged;

                radButtons.Items.Add(button);

                radButtons.Children.Add(button);
            }
        }

        /// <summary>
        /// The OnCheckedChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="bool"/></param>
        private void OnCheckedChanged(object sender, bool e)
        {
            if (e == false)
            {
                return;
            }

            CustomRadioButton selectedItem = sender as CustomRadioButton;

            if (selectedItem == null)
            {
                return;
            }

            foreach (CustomRadioButton item in this.Items)
            {
                if (!selectedItem.Id.Equals(item.Id))
                {
                    item.Checked = false;
                }
                else
                {
                    this.SelectedIndex = selectedItem.Id;
                    if (this.CheckedChanged != null)
                    {
                        this.CheckedChanged.Invoke(sender, item.Id);
                    }
                }
            }
        }
    }
}
