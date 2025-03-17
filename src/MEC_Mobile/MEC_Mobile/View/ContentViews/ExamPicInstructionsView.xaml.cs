// ***********************************************************************
// <copyright file="ExamPicInstructionsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Capture pic instructions view for exam
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ExamPicInstructionsView : ContentView
    {
        /// <summary>
        /// The inovke start exam quiz
        /// </summary>
        public Action InovkeStartExamQuiz;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExamPicInstructionsView"/> class.
        /// </summary>
        public ExamPicInstructionsView()
        {
            this.InitializeComponent();

            this.ExamCaptureRule1.Text = string.Format(AppResource.ExamPicRule1, StringConstants.HtmlBoldStartTag, StringConstants.HtmlBoldEndTag);
        }

        /// <summary>
        /// Handles the Clicked event of the Start control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        public void Start_Clicked(object sender, EventArgs e)
        {
            if (this.InovkeStartExamQuiz != null)
            {
                this.InovkeStartExamQuiz.Invoke();
            }
        }
    }
}
