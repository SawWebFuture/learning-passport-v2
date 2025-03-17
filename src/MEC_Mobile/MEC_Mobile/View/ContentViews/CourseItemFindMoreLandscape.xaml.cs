// ***********************************************************************
// <copyright file="CourseItemFindMoreLandscape.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="CourseItemFindMoreLandscape" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CourseItemFindMoreLandscape : ViewCell
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseItemFindMoreLandscape"/> class.
        /// </summary>
        public CourseItemFindMoreLandscape()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Expands the course details.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ExpandCourseDetails(object sender, EventArgs e)
        {
            this.CourseName.LineBreakMode = (this.CourseName.LineBreakMode == LineBreakMode.TailTruncation) ? LineBreakMode.WordWrap : LineBreakMode.TailTruncation;
            this.CategoryName.LineBreakMode = (this.CategoryName.LineBreakMode == LineBreakMode.TailTruncation) ? LineBreakMode.WordWrap : LineBreakMode.TailTruncation;
        }
    }
}
