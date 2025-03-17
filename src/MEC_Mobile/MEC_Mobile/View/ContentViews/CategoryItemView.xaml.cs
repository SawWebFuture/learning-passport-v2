// ***********************************************************************
// <copyright file="CategoryItemView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System.Windows.Input;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="CategoryItemView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CategoryItemView : ContentView
    {
        /// <summary>
        /// The command parameter property
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
             BindableProperty.Create("CommandParameter", typeof(object), typeof(CategoryItemView));

        /// <summary>
        /// Gets or sets the command parameter.
        /// </summary>
        public object CommandParameter { get => this.GetValue(CommandParameterProperty); set => this.SetValue(CommandParameterProperty, value); }

        /// <summary>
        /// The command property
        /// </summary>
        public static readonly BindableProperty CommandProperty =
             BindableProperty.Create("Command", typeof(ICommand), typeof(CategoryItemView));

        /// <summary>
        /// Gets or sets the Command
        /// </summary>
        public ICommand Command { get => (ICommand)this.GetValue(CommandProperty); set => this.SetValue(CommandProperty, value); }

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryItemView"/> class.
        /// </summary>
        public CategoryItemView()
        {
            this.InitializeComponent();
        }
    }
}
