// ***********************************************************************
// <copyright file="MasterDetailsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using MEC_Mobile.Helpers;
    using Xamarin.Forms;

    /// <summary>
    /// MasterDetailsView is the mainview. App starts with the master detail view.
    /// </summary>
    public partial class MasterDetailsView : MasterDetailPage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MasterDetailsView"/> class.
        /// </summary>
        public MasterDetailsView()
        {
            this.InitializeComponent();
            this.Title = DeploymentConstants.AppTitle;
        }
    }
}
