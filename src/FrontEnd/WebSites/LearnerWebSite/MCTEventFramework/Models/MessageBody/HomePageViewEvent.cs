// <copyright file="HomePageViewEvent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody
{
    using System;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Home page view event Class.
    /// </summary>
    public class HomePageViewEvent : IMessageBody
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomePageViewEvent"/> class.
        /// </summary>
        public HomePageViewEvent()
        {
            ViewTime = DateTime.UtcNow;
        }

        /// <summary>
        /// Gets or sets the time when the user has viewed the home page.
        /// </summary>
        /// <value>
        /// The login time.
        /// </value>
        public DateTime ViewTime { get; set; }

        /// <summary>
        /// Logs the non pii data.
        /// </summary>
        /// <returns>
        /// Info to be logged
        /// </returns>
        public string LogNonPIIData()
        {
            dynamic obj = new JObject();
            obj.ViewTime = ViewTime;
           
            return Newtonsoft.Json.JsonConvert.SerializeObject(obj);
        }
    }
}
