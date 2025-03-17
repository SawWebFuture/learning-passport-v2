// ***********************************************************************
// <copyright file="LicenseTermsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{    
    using System.IO;
    using System.Reflection;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="LicenseTermsView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LicenseTermsView : ContentPage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseTermsView"/> class.
        /// </summary>
        public LicenseTermsView()
        {
            this.InitializeComponent();  
            // Taking flow direction from device. 
            // If user select RTL on his/her device the English text also will render in RTL.
            this.FlowDirection = Device.FlowDirection;
            Assembly assembly = typeof(App).GetTypeInfo().Assembly;
            Stream stream = assembly.GetManifestResourceStream("MEC_Mobile.Content.ossLicenses.txt");
            using (StreamReader reader = new StreamReader(stream))
            {
                this.licensingTermsLabel.Text = reader.ReadToEnd();
            }
        }
    }
}
