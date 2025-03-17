// ***********************************************************************
// <copyright file="CourseContent.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using System.ComponentModel;

    /// <summary>
    /// Defines the <see cref="CourseContent" />
    /// </summary>
    public class CourseContent : BaseModel
    {
        /// <summary>
        /// Gets or sets the CourseItems
        /// </summary>
        public List<CourseItem> CourseItems { get; set; }

        /// <summary>
        /// Defines the _LearningFlowType
        /// </summary>
        private bool learningFlowType;

        /// <summary>
        /// Gets or sets a value indicating whether LearningFlowType
        /// Gets or sets the LearningFlowFlag
        /// </summary>
        public bool LearningFlowType
        {
            get => this.learningFlowType;
            set
            {
                this.learningFlowType = value;
                this.RaisePropertyChanged("LearningFlowType");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseContent"/> class.
        /// </summary>
        public CourseContent(List<CourseItem> CourseItems = null)
        {
            this.CourseItems = CourseItems;
            this.learningFlowType = false;
        }
    }
}
