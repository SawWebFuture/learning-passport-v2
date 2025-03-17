// ***********************************************************************
// <copyright file="CourseViewCellLandscape.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using MEC_Mobile.Helpers;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="CourseViewCellLandscape" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CourseViewCellLandscape : ViewCell
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseViewCellLandscape"/> class.
        /// </summary>
        public CourseViewCellLandscape()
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
