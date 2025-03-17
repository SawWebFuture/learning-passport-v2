// ***********************************************************************
// <copyright file="ClientCourseComparator.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections;
    using MEC_Mobile.Model;

    /// <summary>
    /// Client Course Comparator
    /// </summary>
    public class ClientCourseComparator : IComparer, IClientSyncHandler<Course>
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientCourseComparator> CCourseComparator =
            new Lazy<ClientCourseComparator>(() => new ClientCourseComparator());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientCourseComparator"/> class from being created.
        /// </summary>
        private ClientCourseComparator()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientCourseComparator Instance => CCourseComparator.Value;

        /// <summary>
        /// Compare server and local course
        /// </summary>
        /// <param name="x">Course server object.</param>
        /// <param name="y">Course local object</param>
        /// <returns>1 if local copy should overwrite server copy</returns>
        public int Compare(object x, object y)
        {
            Course server = (Course)x;
            Course local = (Course)y;
            //// Today idea is to take local copy if there is any change on client .
            if (local.EntitiesSyncCounter != 0)
            {
                return 1;
            }

            return -1;
        }

        /// <summary>
        /// Merge Local Completion Percentage
        /// </summary>
        /// <param name="server">Course server object.</param>
        /// <param name="local">Course local object</param>
        public void MergeLocalCompletionPercentage(Course server, Course local)
        {
            if (this.Compare(server, local) == 1)
            {
                server.CompletionPercentage = local.CompletionPercentage;
                server.EntitiesSyncCounter = local.EntitiesSyncCounter;
            }
        }
    }
}
