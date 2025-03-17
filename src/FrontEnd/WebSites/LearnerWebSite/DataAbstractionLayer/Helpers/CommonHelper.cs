// ***********************************************************************
// <copyright file="CommonHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Net;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Serialization;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Commons.Constants;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class CommonHelper.
    /// </summary>
    public class CommonHelper
    {
        /// <summary>
        /// Valid user properties
        /// </summary>
        private static readonly Expression<Func<MLXUser, bool>> ValidUserFilter = u => u.UserID > 0 && u.ObjectType == (short)ObjectType.User && u.IsActive;

        /// <summary>
        /// Get database context based on whether Key Vault is integrated
        /// </summary>
        /// <returns>Database context</returns>
        public static MlxContainer GetDatabaseContext()
        {
            return new MlxContainer(Secrets.GetDatabaseConnectionString());
        }

        /// <summary>
        /// Checks if blob url can be deleted
        /// </summary>
        /// <param name="oldBlobUri">old blob url</param>
        /// <param name="newBlobUri">new blob url</param>
        /// <returns>Returns true if old url is not same as new url</returns>
        public static bool IsBlobDeletable(string oldBlobUri, string newBlobUri)
        {
            if (string.IsNullOrWhiteSpace(oldBlobUri) || string.IsNullOrWhiteSpace(newBlobUri))
            {
                return false;
            }

            if (!Uri.TryCreate(oldBlobUri, UriKind.Absolute, out Uri uri1))
            {
                return false;
            }

            if (Uri.TryCreate(newBlobUri, UriKind.Absolute, out Uri uri2) &&
                (!uri1.AbsolutePath.Equals(uri2.AbsolutePath) || !uri1.Host.Equals(uri2.Host)))
            {
                return true;
            }

            return false;
        }
 
        /// <summary>
        /// Converts the list of objects to XML string
        /// </summary>
        /// <param name="list">The Generic List of Objects to be converted to XML string.</param>
        /// <typeparam name="T">Type of the value to be returned</typeparam>
        /// <returns>XML string</returns>
        public static string GetXMLFromObject<T>(List<T> list)
        {
            var settings = new XmlWriterSettings
            {
                Indent = false,
                OmitXmlDeclaration = true,
                NewLineHandling = NewLineHandling.None
            };

            string output = string.Empty;
            var emptyNamepsaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                serializer.Serialize(writer, list, emptyNamepsaces);
                output = stream.ToString();
            }

            return output;
        }

        /// <summary>
        /// Get languages enabled
        /// </summary>
        /// <returns>LanguagesEnabled string</returns>
        /// <param name="organizationDAO">OrganizationDAO</param>
        /// <param name="orgId">Organization Id</param>
        /// <returns>List of enabled languages</returns>
        public static List<string> GetLanguagesEnabled(IOrganization organizationDAO, int orgId)
        { 
            OrganizationSetting orgSettings = organizationDAO.GetOrganizationSettings(orgId);

            if (string.IsNullOrWhiteSpace(orgSettings.LanguagesEnabled))
            {
                return new List<string>();
            }

            return new List<string>(orgSettings.LanguagesEnabled.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// Generates a random cipher for the profile pic URL
        /// </summary>
        /// <param name="size">Number of digits</param>
        /// <returns>Generated cipher</returns>
        public static string GenerateRandomString(int size = 5)
        {
            const string RandomString = "abcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < size; i++)
            {
                sb.Append(RandomString[i != 2 ? Utils.ConcurrentRandom.Next(RandomString.Length) : Utils.ConcurrentRandom.Next(RandomString.Length - 10, RandomString.Length)]);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Gets the Valid user properties
        /// </summary>
        /// <returns>Valid user properties</returns>
        public static Expression<Func<MLXUser, bool>> GetValidUserFilter()
        {
            return ValidUserFilter;
        }

        /// <summary>
        /// Create OrganizationConfig objects and copy only settings by serializing the organization setting.
        /// </summary>
        /// <param name="orgData">Organization Model </param>
        /// <returns>returns OrganizationConfig object</returns>
        public static OrganizationConfig ConvertToOrganizationConfig(OrganizationEditModel orgData)
        {
            OrganizationConfig organizationConfig = new OrganizationConfig
            {
                Settings = JsonConvert.SerializeObject(orgData.OrganizationSetting, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None })
            };
            return organizationConfig;
        }

        /// <summary>
        /// Clean the file name and remove any special characters, or any extra period(.)
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <param name="cipherLength">Cipher length</param>
        /// <returns>Cleaned file name</returns>
        public static string ConvertToValidFileName(string fileName, int cipherLength = 5)
        {
            string fileExtension = System.IO.Path.GetExtension(fileName);

            // Though we have a client side file extension check, the "accept" client-side attribute doesn't work on 
            // all the browsers and it is recommended to use a server side validation
            if (string.IsNullOrWhiteSpace(fileExtension) ||
                (!SupportedUploadContentVideoFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                !SupportedUploadContentAudioFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                !SupportedUploadContentDocumentFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                !SupportedThumbnailFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                !SupportedHTMLLessonContentExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                !SupportedHTMLLessonPackageExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                !SupportedVideoTextTracksFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                !ZipExtension.Equals(fileExtension, StringComparison.OrdinalIgnoreCase)))
            {
                throw new SangamException(ErrorResource.ErrorFileExtensionNotSupported, ErrorResourceCode.ErrorFileExtensionNotSupported, HttpStatusCode.PreconditionFailed, Severity.Minor);
            }

            // Remove all period(.) except the last one
            int index = fileName.LastIndexOf(".");
            string fileNameWithoutExtension = fileName.Substring(0, index).Replace(".", string.Empty);
            string extensionWithPeriod = fileName.Substring(index);

            // Reference: https://docs.microsoft.com/en-us/azure/media-services/previous/media-services-release-notes#a-idissuescurrently-known-issues
            // Removing the following characters: !*'();:@&=+$,/?%#[]\"
            fileNameWithoutExtension = Regex.Replace(fileNameWithoutExtension, Constants.CharactersToRemoveFromFilename, string.Empty);

            // Blob store accepts a limited length in FileName
            string limitedFileName = fileNameWithoutExtension[0..Math.Min(
                fileNameWithoutExtension.Length,
                BlobFileNameCharacterLimit - Math.Min(BlobFileNameCharacterLimit, cipherLength))];
            return string.Concat(limitedFileName, "_", GenerateRandomString(cipherLength), extensionWithPeriod);
        }

        /// <summary>
        /// Gets unique courses with maximum priority of the course across the user groups.
        /// </summary>
        /// <param name="courseList">List of the Courses, this list might contain duplicate courses.</param>
        /// <param name="maxCourseUserPriorities">Mapping of max priority for assigned courses.</param>
        /// <returns>List of Common Model.</returns>
        public static List<CommonModel> GetUniqueCourseListWithMaxPriority(List<CommonModel> courseList, Dictionary<int, int> maxCourseUserPriorities)
        {
            if (courseList == null || courseList.Count == 0)
            {
                return courseList;
            }

            foreach (CommonModel course in courseList)
            {
                if (maxCourseUserPriorities.ContainsKey(course.Id))
                {
                    if (Enum.IsDefined(typeof(CoursePriority), maxCourseUserPriorities[course.Id]))
                    {
                        course.Priority = (CoursePriority)maxCourseUserPriorities[course.Id];
                    }
                }
            }

            return courseList;
        }

        /// <summary>
        /// Gets only high priority courses, if any incompleted high priority course exists in list.
        /// </summary>
        /// <param name="courseList">List of the Courses</param>
        /// <param name="highCoursePriority">The higher course priority</param>
        /// <returns>List of Common Model.</returns>
        public static List<CommonModel> BlockLowerPriorityCourseViewBlockedForLearner(List<CommonModel> courseList, CoursePriority highCoursePriority)
        {
            if (courseList == null || courseList.Count == 0)
            {
                return courseList;
            }

            bool isHighPriorityUncompletedCourseExist = false;
            List<CommonModel> highPriorityCourseList = new List<CommonModel>();
            foreach (CommonModel course in courseList)
            {
                if (!isHighPriorityUncompletedCourseExist && course.Priority.Equals(highCoursePriority) && !course.CompletionPercentage.Equals(Constants.Hundred))
                {
                    isHighPriorityUncompletedCourseExist = true;
                }

                if (course.Priority.Equals(highCoursePriority))
                {
                    highPriorityCourseList.Add(course);
                }
            }

            return isHighPriorityUncompletedCourseExist ? highPriorityCourseList : courseList;
        }

        /// <summary>
        /// Handle child courses and their meta based on users language
        /// </summary>
        /// <param name="courseList">List of the Courses</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>List of Common Model.</returns>
        public static List<CommonModel> HandleChildCourseByLanguage(List<CommonModel> courseList, string contentLanguage)
        {
            if (courseList == null || courseList.Count == 0)
            {
                return courseList;
            }

            List<CommonModel> parentCourseList = new List<CommonModel>();
            IDictionary<int, IDictionary<string, CommonModel>> parentCourseToChildCoursesMap = new Dictionary<int, IDictionary<string, CommonModel>>();
            foreach (CommonModel commonModel in courseList)
            {
                // check if course is parent course or not.
                if (commonModel.ParentCourseId == commonModel.Id)
                {
                    parentCourseList.Add(commonModel);
                }
                else
                {
                    // Course is child course.
                    if (!parentCourseToChildCoursesMap.ContainsKey(commonModel.ParentCourseId))
                    {
                        IDictionary<string, CommonModel> languageToChildCourseMap = new Dictionary<string, CommonModel>();
                        parentCourseToChildCoursesMap.Add(commonModel.ParentCourseId, languageToChildCourseMap);
                    }

                    if (!parentCourseToChildCoursesMap[commonModel.ParentCourseId].ContainsKey(commonModel.ContentLanguage))
                    {
                        parentCourseToChildCoursesMap[commonModel.ParentCourseId].Add(commonModel.ContentLanguage, commonModel);
                    }
                }
            }

            List<CommonModel> finalCourseList = new List<CommonModel>();

            foreach (CommonModel parentCourse in parentCourseList)
            {
                if (parentCourseToChildCoursesMap.ContainsKey(parentCourse.Id))
                {
                    IDictionary<string, CommonModel> languageTochildCourseMap = parentCourseToChildCoursesMap[parentCourse.Id];

                    // If parent course has child course with required language.
                    if (languageTochildCourseMap.ContainsKey(contentLanguage.ToUpper()))
                    {
                        // Priority will be copied from the parent course
                        languageTochildCourseMap[contentLanguage.ToUpper()].Priority = parentCourse.Priority;
                        languageTochildCourseMap[contentLanguage.ToUpper()].Id = parentCourse.Id;
                        finalCourseList.Add(languageTochildCourseMap[contentLanguage.ToUpper()]);
                    }
                    else
                    {
                        finalCourseList.Add(parentCourse);
                    }
                }
                else
                {
                    finalCourseList.Add(parentCourse);
                }
            }

            return finalCourseList;
        }

        /// <summary>
        /// Process course list data and learning path data and list the blocked courses
        /// </summary>
        /// <param name="learningPathCourseList">Course list data and learning path data.</param>
        /// <returns>List of blocked courses.</returns>
        public virtual HashSet<int> GetBlockedCourses(List<CourseAndLearningPathDTO> learningPathCourseList)
        {
            // Processing completion status for the child courses
            // If any of child courses is completed for parent course then parent course will be considered as completed regardless of
            // parent course is completed or not.
            HashSet<int> completedParentCourses = new HashSet<int>();
            foreach (CourseAndLearningPathDTO courseAndLearningPathDTO in learningPathCourseList)
            {
                if (courseAndLearningPathDTO.CompletionStatus == 1)
                {
                    completedParentCourses.Add(courseAndLearningPathDTO.ParentCourseId);
                }
            }

            // Child courses are not required in analytis, only parent courses will be shown.
            // If course Id and parent course Id are equal then course is parent course, if that course exist in list which was processsed in
            // previous step in then we course will be marked as complete.
            List<CourseAndLearningPathDTO> parentCourseListWithCompletionStatus = new List<CourseAndLearningPathDTO>();
            foreach (CourseAndLearningPathDTO courseAndLearningPathDTO in learningPathCourseList)
            {
                if (courseAndLearningPathDTO.CourseID == courseAndLearningPathDTO.ParentCourseId)
                {
                    if (completedParentCourses.Contains(courseAndLearningPathDTO.CourseID))
                    {
                        courseAndLearningPathDTO.CompletionStatus = 1;
                    }

                    parentCourseListWithCompletionStatus.Add(courseAndLearningPathDTO);
                }
            }

            // Completed courses can't be blocked for the user, so we are removing all the completed courses from the list.
            List<CourseAndLearningPathDTO> incompleteParentCourses = parentCourseListWithCompletionStatus.FindAll(course => course.CompletionStatus != 1);

            HashSet<int> learningPathIds = new HashSet<int>();
            HashSet<int> blockedCourseIds = new HashSet<int>();
            HashSet<int> unBlockedCourseIds = new HashSet<int>();

            /*
             * learningPathCourseList contain learning path and courses, only incompleted courses.
             * First incomplete course of the learning path will not be blocked.
             * All other incomplete courses will be blocked.
            */
            foreach (CourseAndLearningPathDTO courseAndLearningPathDTO in incompleteParentCourses)
            {
                if (learningPathIds.Contains(courseAndLearningPathDTO.LearningPathID))
                {
                    blockedCourseIds.Add(courseAndLearningPathDTO.CourseID);
                }
                else
                {
                    learningPathIds.Add(courseAndLearningPathDTO.LearningPathID);
                    unBlockedCourseIds.Add(courseAndLearningPathDTO.CourseID);
                }
            }

            // First incompleted courses can't be in blocked state.
            unBlockedCourseIds.ToList().ForEach(courseId =>
            {
                if (blockedCourseIds.Contains(courseId))
                {
                    blockedCourseIds.Remove(courseId);
                }
            });

            return blockedCourseIds;
        }
    }
}
