// ***********************************************************************
// <copyright file="LoginViewModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Models
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Model for user login.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// Username for the user trying to login.
        /// </summary>
        [Required]
        public string Username { get; set; }

        /// <summary>
        /// Password for the user.
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        /// <summary>
        /// Flag to check if the user session should be persisted.
        /// </summary>
        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
