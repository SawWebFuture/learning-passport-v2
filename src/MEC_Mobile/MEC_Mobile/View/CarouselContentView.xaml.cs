// ***********************************************************************
// <copyright file="CarouselContentView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;    

    /// <summary>
    /// Defines the <see cref="CarouselContentView" />
    /// </summary>
    public partial class CarouselContentView : ContentView
    {
        /// <summary>
        /// Defines the width
        /// </summary>
        private double width = 0;

        /// <summary>
        /// Defines the height
        /// </summary>
        private double height = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="CarouselContentView"/> class.
        /// </summary>
        public CarouselContentView()
        {
            this.InitializeComponent();           
            this.MainCarouselLayout.VerticalOptions = StringConstants.IsPhone ? LayoutOptions.StartAndExpand : LayoutOptions.CenterAndExpand;
            this.PortraitView.IsVisible = true;
            this.LandscapeView.IsVisible = false;
            this.AnsPicker.CheckedChanged += this.AnsPicker_CheckedChanged;
            this.AnsPicker1.CheckedChanged += this.AnsPicker_CheckedChanged;
            QuizDetailsView.OnCarouselContentViewChanged = OnSizeAllocated;
        }

        /// <summary>
        /// The AnsPicker_CheckedChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="int"/></param>
        private void AnsPicker_CheckedChanged(object sender, int e)
        {
            Question questioncontext = this.BindingContext as Question;
            if (questioncontext != null)
            {
                questioncontext.UserAnswer = e;
            }
        }

        /// <summary>
        /// The OnSizeAllocated
        /// </summary>
        /// <param name="width">The width<see cref="double"/></param>
        /// <param name="height">The height<see cref="double"/></param>
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            if (width != this.width || height != this.height)
            {
                this.width = width;
                this.height = height;
                if (width > height)
                {
                    /**
                     * Page in landscape mode
                     */

                    if (this.PortraitView != null)
                    {
                        this.PortraitView.IsVisible = false;
                    }
                    if (this.LandscapeView != null)
                    {
                        this.LandscapeView.IsVisible = true;
                        this.LandscapeView.HeightRequest = height * 0.9;
                    }
                }
                else
                {
                    /**
                        * Page in portrait mode
                        */
                    if (this.PortraitView != null)
                    {
                        this.PortraitView.IsVisible = true;
                        this.QuestionFrame.HeightRequest = height;
                    }
                    if (this.LandscapeView != null)
                    {
                        this.LandscapeView.IsVisible = false;
                    }
                }
            }
        }

        /// <summary>
        /// Handles the PropertyChanged event of the QuestionNumberLabel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.ComponentModel.PropertyChangedEventArgs"/> instance containing the event data.</param>
        private void QuestionNumberLabel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            try
            {
                if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
                {
                    if (QuizDetailsViewModel.QuestionsNumberLabels == null)
                    {
                        QuizDetailsViewModel.QuestionsNumberLabels = new System.Collections.Generic.List<View>();
                    }

                    if (e.PropertyName == nameof(this.QuestionNumberLabel.Text) && !String.IsNullOrWhiteSpace((sender as Label).Text)
                    && QuizDetailsViewModel.QuestionsNumberLabels.Where(x => x is Label && (x as Label).Text == (sender as Label).Text).Count() >= 0)
                    {
                        QuizDetailsViewModel.QuestionsNumberLabels.RemoveAll(x => x is Label && (x as Label).Text == (sender as Label).Text);
                        QuizDetailsViewModel.QuestionsNumberLabels.Add(sender as Label);
                    }
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on CarouselContentView.QuestionNumberLabel_PropertyChanged ", ex);
            }
        }

    }
}
