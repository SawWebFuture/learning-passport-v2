// ***********************************************************************
// <copyright file="CourseModuleStatus.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model.T
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Defines the <see cref="CourseModule" />
    /// </summary>
    public class CourseModule
    {
        /// <summary>
        /// Gets or sets the id
        /// </summary>
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        public int id { get; set; }

        /// <summary>
        /// Gets or sets the status
        /// </summary>
        [JsonProperty(PropertyName = "status", Required = Required.Always)]
        public string status { get; set; }
    }

    /// <summary>
    /// Defines the <see cref="ModulesList" />
    /// </summary>
    public class ModulesList
    {
        /// <summary>
        /// Gets or sets the courseModuleStatus
        /// </summary>
        [JsonProperty(PropertyName = "courseModuleStatus", Required = Required.Always)]
        public List<CourseModule> courseModuleStatus { get; set; }
    }

    /// <summary>
    /// Defines the <see cref="CourseModuleResponse" />
    /// </summary>
    public class CourseModuleResponse
    {
        /// <summary>
        /// Gets or sets the id
        /// </summary>
        public int id { get; set; }

        /// <summary>
        /// Gets or sets the status
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// Gets or sets the errorCode
        /// </summary>
        public int errorCode { get; set; }

        /// <summary>
        /// Gets or sets the errorMessage
        /// </summary>
        public string errorMessage { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponse"/> class.
        /// </summary>
        public CourseModuleResponse()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponse"/> class.
        /// </summary>
        /// <param name="courseModuleId">The courseModuleId<see cref="int"/></param>
        /// <param name="courseModuleStatus">The courseModuleStatus<see cref="string"/></param>
        public CourseModuleResponse(int courseModuleId, string courseModuleStatus)
        {
            this.id = courseModuleId;
            this.status = courseModuleStatus;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponse"/> class.
        /// </summary>
        /// <param name="courseModuleId">The courseModuleId<see cref="int"/></param>
        /// <param name="CourseModuleStatus">The CourseModuleStatus<see cref="string"/></param>
        /// <param name="courseModuleErrorCode">The courseModuleErrorCode<see cref="int"/></param>
        /// <param name="courseModuleErrorMessage">The courseModuleErrorMessage<see cref="string"/></param>
        public CourseModuleResponse(int courseModuleId, string CourseModuleStatus, int courseModuleErrorCode, string courseModuleErrorMessage)
        {
            this.id = courseModuleId;
            this.status = CourseModuleStatus;
            this.errorCode = courseModuleErrorCode;
            this.errorMessage = courseModuleErrorMessage;
        }
    }

    /// <summary>
    /// Defines the <see cref="CourseModuleResponseList" />
    /// </summary>
    public class CourseModuleResponseList
    {
        /// <summary>
        /// Gets or sets the courseModuleResponseList
        /// </summary>
        [JsonProperty(PropertyName = "updateCourseModuleStatus")]
        public List<CourseModuleResponse> courseModuleResponseList { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponseList"/> class.
        /// </summary>
        public CourseModuleResponseList()
        {
            this.courseModuleResponseList = new List<CourseModuleResponse>();
        }
    }

    /// <summary>
    /// Defines the <see cref="CourseCompletionPercentageResponse" />
    /// </summary>
    public class CourseCompletionPercentageResponse
    {
        /// <summary>
        /// Gets or sets the courseResponse
        /// </summary>
        public CourseModuleResponseList courseResponse { get; set; }

        /// <summary>
        /// Gets or sets the coursePercentage
        /// </summary>
        public double coursePercentage { get; set; }
    }
}
