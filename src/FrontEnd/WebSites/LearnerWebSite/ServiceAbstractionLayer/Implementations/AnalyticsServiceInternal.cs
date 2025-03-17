// ***********************************************************************
// <copyright file="AnalyticsServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Class AnalyticsServiceInternal
    /// </summary>
    /// <seealso cref="IAnalyticsServiceInternal" />
    public class AnalyticsServiceInternal : IAnalyticsServiceInternal
    {
        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of IMapper class
        /// </summary>
        private readonly IMapper mapper;

        /// <summary>
        /// Instance of CommonHelper class
        /// </summary>
        private readonly CommonHelper commonHelper;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="AnalyticsServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAcessFactory</param>
        /// <param name="mapper"> Instance of Mapper.</param>
        /// <param name="commonHelper"> Instance of CommonHelper.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        public AnalyticsServiceInternal(
            IDataAccessFactory dataAccessFactory,
            IMapper mapper, 
            CommonHelper commonHelper, 
            MaskingHelper maskingHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.mapper = mapper;
            this.commonHelper = commonHelper;
            this.maskingHelper = maskingHelper;
        }

        /// <summary>
        /// Gets the course progress detail report for user.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerModulesProgressDetail</returns>
        public List<LearnerModulesProgressDetail> GetLearnerCourseProgressDetails(int courseId, int userId)
        {
            return dataAccessFactory.GetAdministratorAnalyticsInstance().GetLearnerCourseProgressDetails(courseId, userId);
        }

        /// <summary>
        /// Gets the quiz progress detail report for user.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>User Quiz Progress Details</returns>
        public UserQuizProgressDetails GetLearnerQuizProgressDetails(int courseId, int quizId, int userId)
        {
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            CourseDTO course = courseDAO.Get(courseId);
            DataAccess.Entities.Course courseDb = mapper.Map<DataAccess.Entities.Course>(course);
            return dataAccessFactory.GetAdministratorAnalyticsInstance().GetLearnerQuizProgressDetails(quizId, userId, courseDb);
        }

        /// <summary>
        /// Gets the learner report card.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="callerId">The calling user identifier.</param>
        /// <returns>Learner Report Card</returns>
        public async Task<LearnerReportCard> GetLearnerReportCardAsync(int userId, int callerId)
        {
            LearnerReportCard learnerReportCard = new LearnerReportCard();

            var moduleDetailsOfUser = dataAccessFactory.GetAdministratorAnalyticsInstance().GetLearnerReportCardData(userId).ToArray();
            HashSet<int> blockedCourseIds = commonHelper.GetBlockedCourses(this.dataAccessFactory.GetCourseInstance().GetCoursesDataForBlockedCoursesList(userId));
            List<CommonModel> courseListWithPriority = CommonHelper.GetUniqueCourseListWithMaxPriority(
                (await this.dataAccessFactory.GetCourseInstance().GetCoursesForUserAsync(userId)).ToList(),
                await this.dataAccessFactory.GetGroupInstance().GetCoursePrioritiesForUserAsync(userId));

            Dictionary<int, CoursePriority> coursePriorityMap = new Dictionary<int, CoursePriority>();
            courseListWithPriority.ForEach(course => coursePriorityMap.Add(course.Id, course.Priority));

            foreach (LearnerReportCardModuleDetails learnerReportCardModuleDetail in moduleDetailsOfUser)
            {
                if (blockedCourseIds.Contains(learnerReportCardModuleDetail.ModuleId))
                {
                    learnerReportCardModuleDetail.IsBlocked = true;
                }

                learnerReportCardModuleDetail.CoursePriority = coursePriorityMap[learnerReportCardModuleDetail.ModuleId].ToString();
            }

            double sumOfQuizScores = moduleDetailsOfUser.Select(x => (x.AvgQuizScoreStr * x.NumberOfQuizzesTaken)).Sum();
            var totalNumberOfQuizzesTaken = moduleDetailsOfUser.Select(x => x.NumberOfQuizzesTaken).Sum();

            MLXUser user = dataAccessFactory.GetUserInstance().Get(userId);

            learnerReportCard.NameOfUser = string.Format(CultureInfo.CurrentCulture, "{0} {1}", !string.IsNullOrWhiteSpace(user.FirstName) ? user.FirstName : string.Empty, !string.IsNullOrEmpty(user.LastName) ? user.LastName : string.Empty);
            learnerReportCard.ContactOfUser = user.Phone;
            learnerReportCard.EmailOfUser = user.EmailAddress;

            bool shouldMaskInputFields = ConfigHelper.IsProfileFieldsMaskEnabled && callerId != userId;

            if (shouldMaskInputFields)
            {
                maskingHelper.Mask(learnerReportCard, typeof(LearnerReportCard));
            } 

            learnerReportCard.ProfilePicURIOfUser = user.ProfilePicUrl;

            learnerReportCard.ModuleDetails = moduleDetailsOfUser;
            learnerReportCard.AverageQuizScoreForUser = Math.Round((totalNumberOfQuizzesTaken == 0) ? 0 : sumOfQuizScores / totalNumberOfQuizzesTaken, 2);
            learnerReportCard.NumberOfModulesCompleted = moduleDetailsOfUser.Where(x => x.ModuleCompletionPercentage == 100).Count();
            learnerReportCard.TotalNumberOfModulesEnrolled = moduleDetailsOfUser.Length;

            return learnerReportCard;
        }
    }
}
