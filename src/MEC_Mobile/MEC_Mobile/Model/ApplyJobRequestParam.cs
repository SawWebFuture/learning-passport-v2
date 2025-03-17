// ***********************************************************************
// <copyright file="ApplyJobRequestParam.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;

    /// <summary>
    /// Defines the <see cref="ApplyJobRequestParam" />
    /// </summary>
    public class ApplyJobRequestParam
    {
        /// <summary>
        /// Gets or sets the jobId
        /// </summary>
        [JsonProperty(PropertyName = "jobId")]
        public int jobId { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplyJobRequestParam"/> class.
        /// </summary>
        /// <param name="jobId">The jobId<see cref="int"/></param>
        public ApplyJobRequestParam(int jobId)
        {
            this.jobId = jobId;
        }
    }
}
