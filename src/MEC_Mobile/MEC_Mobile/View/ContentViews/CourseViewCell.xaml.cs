// ***********************************************************************
// <copyright file="CourseViewCell.xaml.cs" 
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
    /// Defines the <see cref="CourseViewCell" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CourseViewCell : ViewCell
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseViewCell"/> class.
        /// </summary>
        public CourseViewCell()
        {
            this.InitializeComponent();
            this.CourseFrame.Margin = new Thickness(StringConstants.PhoneTileLeftMargin, 16, StringConstants.PhoneTileLeftMargin, 0);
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
