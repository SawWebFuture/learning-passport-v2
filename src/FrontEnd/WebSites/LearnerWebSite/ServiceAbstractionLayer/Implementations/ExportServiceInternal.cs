// ***********************************************************************
// <copyright file="ExportServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;

    /// <summary>
    /// Class Category Service Internal hosting service methods for courses with respect to an admin user
    /// </summary>
    public class ExportServiceInternal : IExportServiceInternal
    {
        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of CourseDataProvider
        /// </summary>
        private readonly CourseDataProvider courseDataProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportServiceInternal"/> class.
        /// </summary>
        /// <param name="secureAccessHelper">Injected instance of SecureAccessHelper.</param>
        /// <param name="dataAccessFactory">Instace of IDataAccessFactory</param>
        /// <param name="courseDataProvider">Intance of CourseDataProvider</param>
        public ExportServiceInternal(SecureAccessHelper secureAccessHelper, IDataAccessFactory dataAccessFactory, CourseDataProvider courseDataProvider)
        {
            this.secureAccessHelper = secureAccessHelper;
            this.dataAccessFactory = dataAccessFactory;
            this.courseDataProvider = courseDataProvider;
        }

        /// <summary>
        /// Download all content for the specified course ids
        /// </summary>
        /// <param name="courseIds">The list of course ids to be exported</param>
        /// <param name="userId">The user id.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>Local address of the resulting content zip file</returns>
        public async Task<CategoryBulk> ExportCoursesAsync(List<int> courseIds, int userId, string requestBaseUrl)
        {
            List<CourseBulk> courses = new List<CourseBulk>();
            foreach (int courseId in courseIds)
            {
                CourseBulk courseBulk = new CourseBulk(await dataAccessFactory.GetCourseInstance().GetAsync(courseId), true)
                {
                    Lessons = (await courseDataProvider.GetCourseLessonsAsync(courseId, true, userId, requestBaseUrl, !ConfigHelper.HubDevice)).Select(x => new LessonBulk(x, true)).ToList(),
                    Quizzes = (await courseDataProvider.GetCourseQuizzesAsync(true, userId, courseId)).Select(y => new KCBulk(y, true)).ToList(),
                };
                courseBulk.ImgUrl = secureAccessHelper.GetBlobSasUri(courseBulk.ImgUrl);
                courses.Add(courseBulk);
            }

            return new CategoryBulk()
            {
                CategoryName = Constants.BulkDownloadCategoryName,
                Courses = courses
            };
        }
    }
}
