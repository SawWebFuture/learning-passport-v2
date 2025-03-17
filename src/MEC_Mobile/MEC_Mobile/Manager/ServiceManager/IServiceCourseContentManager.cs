// ***********************************************************************
// <copyright file="IServiceCourseContentManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IServiceCourseContentManager" />
    /// </summary>
    public interface IServiceCourseContentManager
    {
        /// <summary>
        /// The GetAllCourseContent
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="CourseContent"/></returns>
        Task<CourseContent> GetAllCourseContent(Course courseObj);
    }
}
