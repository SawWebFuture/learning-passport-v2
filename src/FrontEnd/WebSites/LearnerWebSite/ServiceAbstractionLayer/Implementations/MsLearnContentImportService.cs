// ***********************************************************************
// <copyright file="MsLearnContentImportService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Newtonsoft.Json;

    /// <summary>
    /// Class MsLearnContentImportService
    /// </summary>
    /// <seealso cref="Microsoft.Learning.Mlx.SAL.Interfaces.IExternalContentService" />
    public class MsLearnContentImportService : IContentImportService
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected EditCourseServiceInternal.
        /// </summary>
        private readonly IEditCourseServiceInternal editCourseServiceInternal;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsDigitalContentImportService" /> class from being created.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="editCourseServiceInternal">Instance of edit course service internal.</param>
        public MsLearnContentImportService(IDataAccessFactory dataAccessFactory, IEditCourseServiceInternal editCourseServiceInternal)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.editCourseServiceInternal = editCourseServiceInternal;
        }

        /// <inheritdoc/>
        public async System.Threading.Tasks.Task ImportContentAsync(string content, int categoryId, int userId, string requestBaseUrl)
        {
            MsLearnContent msLearnContent = JsonConvert.DeserializeObject<MsLearnContent>(content);

            msLearnContent.CourseMetadata.ImportContentType = ImportContentType.MsLearn;
            msLearnContent.CourseMetadata.ImportContentURL = msLearnContent.MsLearnCourseURL;
            int courseId = dataAccessFactory.GetCourseInstance().AddCourse(categoryId, userId, msLearnContent.CourseMetadata);

            // Dummy lesson
            Lesson lesson = new Lesson()
            {
                DownloadUrl = msLearnContent.MsLearnCourseURL,
                Url = msLearnContent.MsLearnCourseURL,
                ThumbnailUrl = msLearnContent.MsLearnCourseURL,
                Title = msLearnContent.CourseMetadata.CourseName,
                Description = ImportContentType.MsLearn.ToString(),
                LessonType = LessonType.ExternalLink,
                FileExtension = string.Concat(".", LessonType.ExternalLink.ToString())
            };

            dataAccessFactory.GetLessonInstance().AddUpdateLesson(lesson, courseId, userId);
            await this.editCourseServiceInternal.PublishCourseAsync(courseId, userId, requestBaseUrl);
        }
    }
}
