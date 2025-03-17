// ***********************************************************************
// <copyright file="IEmailer.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Email.Contracts
{
    using System.Collections.Generic;

    /// <summary>
    /// Interface IEmailer
    /// </summary>
    public interface IEmailer
    {
        /// <summary>
        /// Send mail
        /// </summary>
        /// <param name="recipients">List of recipients</param>
        /// <param name="subject">Subject of the mail</param>
        /// <param name="body">Body of the mail</param>
        void SendEmail(List<string> recipients, string subject, string body);
    }
}
