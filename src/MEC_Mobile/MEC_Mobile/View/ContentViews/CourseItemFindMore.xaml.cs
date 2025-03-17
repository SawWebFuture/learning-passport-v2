// ***********************************************************************
// <copyright file="CourseItemFindMore.xaml.cs" 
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
    /// Defines the <see cref="CourseItemFindMore" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CourseItemFindMore : ViewCell
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseItemFindMore"/> class.
        /// </summary>
        public CourseItemFindMore()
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
