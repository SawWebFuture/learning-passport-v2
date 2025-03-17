// ***********************************************************************
// <copyright file="CourseModule.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1402:FileMayOnlyContainASingleClass", Justification = "Central module containing data transfer object models")]
[module: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "OK to use property setters for data transfer object models")]

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using Newtonsoft.Json;

    /// <summary>
    /// Class CourseModule.
    /// </summary>
    public class CourseModule
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        [Required]
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        [Required]
        [JsonProperty(PropertyName = "status", Required = Required.Always)]
        public CourseModuleStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>The score.</value>
        [DefaultValue(0.0)]
        [JsonProperty(PropertyName = "score", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public double Score { get; set; }

        /// <summary>
        /// Gets or sets the metadata.
        /// </summary>
        /// <value>The metadata.</value>
        [DefaultValue("")]
        [JsonProperty(PropertyName = "metadata", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string Metadata { get; set; }
    }

    /// <summary>
    /// Class ModulesList.
    /// </summary>
    public class ModulesList
    {
        /// <summary>
        /// Gets or sets the course modules.
        /// </summary>
        /// <value>The course modules.</value>
        [Required]
        [JsonProperty(PropertyName = "courseModuleStatus", Required = Required.Default)]
        public List<CourseModule> CourseModules { get; set; }
    }

    /// <summary>
    /// Class CourseModuleResponse.
    /// </summary>
    public class CourseModuleResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponse"/> class.
        /// </summary>
        public CourseModuleResponse()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponse"/> class.
        /// </summary>
        /// <param name="courseModuleId">The course module identifier.</param>
        /// <param name="courseModuleStatus">The course module status.</param>
        public CourseModuleResponse(int courseModuleId, string courseModuleStatus)
        {
            this.Id = courseModuleId;
            this.Status = courseModuleStatus;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponse"/> class.
        /// </summary>
        /// <param name="courseModuleId">The course module identifier.</param>
        /// <param name="courseModuleStatus">The course module status.</param>
        /// <param name="courseModuleErrorCode">The course module error code.</param>
        /// <param name="courseModuleErrorMessage">The course module error message.</param>
        public CourseModuleResponse(int courseModuleId, string courseModuleStatus, int courseModuleErrorCode, string courseModuleErrorMessage)
        {
            this.Id = courseModuleId;
            this.Status = courseModuleStatus;
            this.ErrorCode = courseModuleErrorCode;
            this.ErrorMessage = courseModuleErrorMessage;
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the error code.
        /// </summary>
        /// <value>The error code.</value>
        public int ErrorCode { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>The error message.</value>
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Class CourseModuleResponseList.
    /// </summary>
    public class CourseModuleResponseList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseModuleResponseList"/> class.
        /// </summary>
        public CourseModuleResponseList()
        {
            this.CourseModuleResponseItemList = new List<CourseModuleResponse>();
        }

        /// <summary>
        /// Gets or sets the course module response list.
        /// </summary>
        /// <value>The course module response list.</value>
        [JsonProperty(PropertyName = "updateCourseModuleStatus")]
        public List<CourseModuleResponse> CourseModuleResponseItemList { get; set; }
    }

    /// <summary>
    /// Class CoursesModuleResponseList
    /// </summary>
    public class CoursesModuleResponseList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CoursesModuleResponseList"/> class.
        /// </summary>
        public CoursesModuleResponseList()
        {
            this.CourseModuleResponseList = new CourseModuleResponseList();
            this.CourseIds = new List<int>();
            this.CourseIdCourseItemIdsDict = new Dictionary<int, List<int>>();
        }

        /// <summary>
        /// Gets or sets the course module response list.
        /// </summary>
        /// <value>The course module response list</value>
        public CourseModuleResponseList CourseModuleResponseList { get; set; }

        /// <summary>
        /// Gets or sets the list of course Ids
        /// </summary>
        /// <value>Course Ids</value>
        public List<int> CourseIds { get; set; }

        /// <summary>
        /// Gets or sets the course identifier course item ids dictionary.
        /// </summary>
        /// <value>
        /// The course identifier course item ids dictionary.
        /// </value>
        public Dictionary<int, List<int>> CourseIdCourseItemIdsDict { get; set; }
    }

    /// <summary>
    /// Class CourseModuleProgress.
    /// </summary>
    public class CourseModuleProgress
    {
        /// <summary>
        /// Gets or sets the video progress duration.
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Video progress duration must be greater than 0.")]
        public int VideoProgressDuration { get; set; }
    }
}