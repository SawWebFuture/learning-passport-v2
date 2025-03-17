// ***********************************************************************
// <copyright file="ErrorHelper.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;
namespace MEC_Mobile.Helpers
{
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager.ClientManager;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Helper class for handling error scenarios
    /// </summary>
    public class ErrorHelper
    {
        /// <summary>
        /// The name resolution failure
        /// </summary>
        public const int NameResolutionFailure = 1;

        /// <summary>
        /// enum for holding service API codes.
        /// </summary>
        public enum EnumRestApi
        {
            /// <summary>
            /// The none
            /// </summary>
            None = 1,
            /// <summary>
            /// The get course
            /// </summary>
            GetCourse = 2,
            /// <summary>
            /// The forum comment result
            /// </summary>
            ForumCommentResult = 3,
            /// <summary>
            /// The forum comment post
            /// </summary>
            ForumCommentPost = 4,
            /// <summary>
            /// The forum reply comment post
            /// </summary>
            ForumReplyCommentPost = 5,
            /// <summary>
            /// The download lesson
            /// </summary>
            DownloadLesson = 6,
            /// <summary>
            /// The get user status
            /// </summary>
            GetUserStatus = 7,
            /// <summary>
            /// The get course content
            /// </summary>
            GetCourseContent = 8,
            /// <summary>
            /// The get certificate
            /// </summary>
            GetCertificate = 9,
            /// <summary>
            /// The get notifications
            /// </summary>
            GetNotifications = 10,
            /// <summary>
            /// The update profile picture
            /// </summary>
            UpdateProfilePicture = 11,
            /// <summary>
            /// The get courses meta content
            /// </summary>
            GetCoursesMetaContent = 12,

            /// <summary>
            /// The search API
            /// </summary>
            GetCKBSearchResults = 13,
        }

        /// <summary>
        /// enum for holding service result status codes.
        /// </summary>
        public enum StatusCodes
        {
            /// <summary>
            /// The data fetch success
            /// </summary>
            Data_Fetch_Success = 1,
            /// <summary>
            /// The data fetch error
            /// </summary>
            Data_Fetch_Error = 2,
            /// <summary>
            /// The no internet connectivity
            /// </summary>
            No_Internet_Connectivity = 3,
            /// <summary>
            /// The user not registered
            /// </summary>
            User_Not_Registered = 4,
            /// <summary>
            /// The no content from service
            /// </summary>
            No_Content_From_Service = 5,
            /// <summary>
            /// The open PDF error
            /// </summary>
            Open_Pdf_Error = 6,

            /// <summary>
            /// The request cancelled error
            /// </summary>
            Request_Cancelled_Error = 7,
        }

        /// <summary>
        /// Gets the error message.
        /// </summary>
        /// <param name="serviceApiCode">The service API code.</param>
        /// <param name="statusCode">The status code.</param>
        /// <returns>Error message</returns>
        public static string GetErrorMessage(ErrorHelper.EnumRestApi serviceApiCode, ErrorHelper.StatusCodes statusCode)
        {
            string errorMessage;
            if (statusCode == StatusCodes.No_Internet_Connectivity)
            {
                errorMessage = AppResource.NetworkError;
                return errorMessage;
            }

            switch (serviceApiCode)
            {
                case EnumRestApi.ForumCommentResult:
                    errorMessage = AppResource.CommentsRetrieveFailure;
                    break;
                case EnumRestApi.ForumCommentPost:
                    errorMessage = AppResource.CommentPostError;
                    break;

                case EnumRestApi.ForumReplyCommentPost:
                    errorMessage = AppResource.ReplyCommentPostError;
                    break;

                case EnumRestApi.DownloadLesson:
                    errorMessage = (statusCode == StatusCodes.Open_Pdf_Error) ? AppResource.OpenFailedMsg : AppResource.DownloadFailedMsg;
                    break;
                case EnumRestApi.GetCourseContent:
                    errorMessage = AppResource.LessonsRetrieveFailure;
                    break;
                case EnumRestApi.GetUserStatus:
                    errorMessage = GetErrorMessageForUserStatus(statusCode);
                    break;
                case EnumRestApi.GetCourse:
                    errorMessage = GetErrorMessageForNoContent(statusCode);
                    break;
                case EnumRestApi.GetNotifications:
                    errorMessage = AppResource.NotificationsNotFound;
                    break;
                case EnumRestApi.UpdateProfilePicture:
                    errorMessage = AppResource.UpdateProfilePictureFailure;
                    break;
                default:
                    errorMessage = AppResource.ServiceFailureError;
                    break;
            }

            return errorMessage;
        }

        /// <summary>
        /// Handles the service error.
        /// </summary>
        /// <param name="loginObject">The log in object.</param>
        /// <param name="ex">The ex.</param>
        /// <param name="retryCount">The retry count.</param>
        /// <returns>Status Value</returns>
        public static async Task<Status> HandleServiceError(IClientLoginManager loginObject, Exception ex, int retryCount)
        {
            if (retryCount == 0 && loginObject != null && loginObject.TokenRefreshRequired(ex))
            {
                await loginObject.RefreshToken();

                if (Settings.AuthData != null)
                {
                    return Status.Success;
                }

                return Status.RefreshTokenFailure;
            }
            else
            {
                return Status.Failure;
            }
        }

        /// <summary>
        /// Gets the error message for user status.
        /// </summary>
        /// <param name="statusCode">The status code.</param>
        /// <returns>Error message string</returns>
        private static string GetErrorMessageForUserStatus(StatusCodes statusCode)
        {
            if (statusCode == StatusCodes.User_Not_Registered)
            {
                return string.Format(AppResource.UserNotRegistered, ApiConstants.BaseUrl);
            }
            else
            {
                return AppResource.ServiceFailureError;
            }
        }

        /// <summary>
        /// Gets the content of the error message for no.
        /// </summary>
        /// <param name="statusCode">The status code.</param>
        /// <returns>Error message</returns>
        private static string GetErrorMessageForNoContent(StatusCodes statusCode)
        {
            if (statusCode == StatusCodes.No_Content_From_Service)
            {
                return string.Format(AppResource.CoursesNotFound, ApiConstants.BaseUrl);
            }
            else
            {
                return AppResource.ServiceFailureError;
            }
        }
    }
}
