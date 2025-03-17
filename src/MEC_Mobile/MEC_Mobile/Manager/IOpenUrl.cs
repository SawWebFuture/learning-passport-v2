// ***********************************************************************
// <copyright file="IOpenUrl.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using MEC_Mobile.Manager.ClientManager;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.StringConstants;

    /// <summary>
    /// IOpenUrl Interface to manage view and download actions of lessons
    /// </summary>
    public interface IOpenUrl
    {
        /// <summary>
        /// Downloads the file.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="name">The name.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <param name="lessonMode">The lesson mode.</param>
        /// <param name="viewDownloadProgressListener">The viewDownloadProgressListener<see cref="ClientConstants.LessonDownloadProgressListener"/></param>
        /// <returns>returns the file path of the downloaded lesson</returns>
        System.Threading.Tasks.Task<DownloadResultData> DownloadFile(string url, string name, int id, string lessonName, LessonMode lessonMode, ClientConstants.LessonDownloadProgressListener viewDownloadProgressListener);

        /// <summary>
        /// Views the file.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="fileType">Type of the file.</param>
        /// <returns>returns true after transferring control to third party app to view file</returns>
        System.Threading.Tasks.Task<bool> ViewFile(string filePath, string fileType);

        /// <summary>
        /// Determines whether [is file exists] [the specified file name].
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>returns document path if file exists else null</returns>
        string IsFileExists(string fileName);

        /// <summary>
        /// Deletes the local file.
        /// </summary>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <returns>Returns the task</returns>
        Task DeleteLocalFile(string lessonUrl);

        /// <summary>
        /// Deletes the temporary files.
        /// </summary>
        void DeleteTempFiles();

        /// <summary>
        /// Initiates the video view MGR.
        /// </summary>
        /// <param name="source">The source.</param>
        void InitiateVideoViewMgr(string source);

        /// <summary>
        /// Pauses the video.
        /// </summary>
        void PauseVideo();

        /// <summary>
        /// Reads the user exam take images from local.
        /// </summary>
        /// <returns></returns>
        List<Stream> ReadUserExamTakeImagesFromLocal();

        /// <summary>
        /// Deletes the temporary files for camera images.
        /// </summary>
        void DeleteTempFilesForCameraImages();

        /// <summary>
        /// The UpdateDownloadProgressListener
        /// </summary>
        /// <param name="ViewDownloadProgressListener">The ViewDownloadProgressListener<see cref="ClientConstants.LessonDownloadProgressListener"/></param>
        void UpdateDownloadProgressListener(ClientConstants.LessonDownloadProgressListener ViewDownloadProgressListener);

        /// <summary>
        /// Checks the type of if any application can handle file.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="fileType">Type of the file.</param>
        /// <returns></returns>
        bool IsFileTypeSupported(string filePath, string fileType);

        /// <summary>
        /// Cancels the downlaod task.
        /// </summary>
        void CancelDownloadingTask();
    }
}
