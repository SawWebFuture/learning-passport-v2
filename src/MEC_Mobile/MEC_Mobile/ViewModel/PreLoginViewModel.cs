// ***********************************************************************
// <copyright file="PreLoginViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;

    /// <summary>
    /// Defines the <see cref="PreLoginViewModel" />
    /// </summary>
    internal class PreLoginViewModel : Helpers.ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PreLoginViewModel"/> class.
        /// </summary>
        public PreLoginViewModel()
        {
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
            throw new NotImplementedException();
        }
    }
}
