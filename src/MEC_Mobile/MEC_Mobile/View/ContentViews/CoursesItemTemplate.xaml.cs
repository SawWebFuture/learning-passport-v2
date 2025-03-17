// ***********************************************************************
// <copyright file="CoursesItemTemplate.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System.Runtime.InteropServices;
    using Xamarin.Forms;

    /// <summary>
    /// CoursesItemTemplate is a template for each course
    /// </summary>
    [ComVisible(false)]
    public partial class CoursesItemTemplate : StackLayout
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CoursesItemTemplate"/> class.
        /// </summary>
        public CoursesItemTemplate()
        {
            this.InitializeComponent();
            this.CourseTile.SetBinding(WidthRequestProperty, new Binding("TileSize", source: CoursesViewModelLocator.CoursesViewModel));
        }
    }
}
