//-------------------------------------------------------------------------------------
// <copyright file="AttributeHealthStatus.cs" company="Microsoft Corporation">           
//     (c) © Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace Management.Health
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Health attribute Model
    /// </summary>
    public class AttributeHealthStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AttributeHealthStatus"/> class with default values for thread timeout.
        /// </summary>
        /// <param name="status">health status</param>
        /// <param name="errorString">error string</param>
        /// <param name="responseTime">response time in milliseconds</param>
        public AttributeHealthStatus(HealthStatus status, string errorString, double responseTime)
        {
            this.Status = status;
            this.Error = errorString;
            this.ResponseTimeInMillis = responseTime;
        }

        /// <summary>
        /// Gets or sets the status of the health attribute
        /// </summary>
        public HealthStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the error received to get data for the health attribute
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets the time taken to get data for the health attribute in milliseconds
        /// </summary>
        public double ResponseTimeInMillis { get; set; }

        /// <summary>
        /// Overridden ToString method of the class, to get the health status in proper string form
        /// </summary>
        /// <returns>String equivalent of the class object</returns>
        public override string ToString()
        {
            JObject jsonObj = new JObject
            {
                { "Status", this.Status.ToString() },
                { "Error", this.Error },
                { "ResponseTimeInMillis", this.ResponseTimeInMillis.ToString() }
            };

            return JsonConvert.SerializeObject(jsonObj);
        }
    }
}