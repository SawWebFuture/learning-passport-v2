// ***********************************************************************
// <copyright file="CourseItemTablet.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using System.Runtime.InteropServices;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="CourseItemTablet" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    [ComVisible(false)]
    public partial class CourseItemTablet : StackLayout
    {
        /// <summary>
        /// The command parameter property
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
             BindableProperty.Create("CommandParameter", typeof(object), typeof(CourseItemTablet));

        /// <summary>
        /// Gets or sets the command parameter.
        /// </summary>
        public object CommandParameter { get => this.GetValue(CommandParameterProperty); set => this.SetValue(CommandParameterProperty, value); }

        /// <summary>
        /// The command property
        /// </summary>
        public static readonly BindableProperty CommandProperty =
             BindableProperty.Create("Command", typeof(ICommand), typeof(CourseItemTablet));

        /// <summary>
        /// Gets or sets the Command
        /// </summary>
        public ICommand Command { get => (ICommand)this.GetValue(CommandProperty); set => this.SetValue(CommandProperty, value); }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseItemTablet"/> class.
        /// </summary>
        public CourseItemTablet()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// The ExpandCourseDetails
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void ExpandCourseDetails(object sender, EventArgs e)
        {
            this.CourseName.LineBreakMode = UtilityHelper.SwitchLineBreakMode(this.CourseName);
            this.CategoryName.LineBreakMode = UtilityHelper.SwitchLineBreakMode(this.CategoryName);
        }
    }
}
