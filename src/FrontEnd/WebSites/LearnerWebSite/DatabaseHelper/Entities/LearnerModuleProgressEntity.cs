//-------------------------------------------------------------------------------------
// <copyright file="LearnerModuleProgressEntity.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Learner module progress entity
    /// </summary>
    public class LearnerModuleProgressEntity
    {
        /// <summary>
        /// Gets or sets a value indicating whether this instance is correct.
        /// </summary>
        public bool IsComplete { get; set; }

        /// <summary>
        /// Gets or sets Score
        /// </summary>
        public float? Score { get; set; }

        /// <summary>
        /// Gets or sets CompletedDate
        /// </summary>
        public DateTime? CompletedDate { get; set; }
    }
}
