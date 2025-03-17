// ***********************************************************************
// <copyright file="KCQuestion.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>Quiz question class</summary>
// ***********************************************************************

namespace MigrateSangamDeployment
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// KCQuestion class
    /// </summary>
    public class KCQuestion
    {
        /// <summary>
        /// Gets or sets the Quiz Id
        /// </summary>
        public int KCId { get; set; }

        /// <summary>
        /// Gets or sets the Question Id
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the Display Order
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
