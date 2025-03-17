// ***********************************************************************
// <copyright file="ClientCourseItemComparator.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections;
    using MEC_Mobile.Model;
    using static Helpers.EnumHelper;

    /// <summary>
    /// Client Course Item Comparator
    /// </summary>
    public class ClientCourseItemComparator : IComparer, IClientSyncHandler<CourseItem>
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientCourseItemComparator> CCourseItemComparator =
            new Lazy<ClientCourseItemComparator>(() => new ClientCourseItemComparator());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientCourseItemComparator"/> class from being created.
        /// </summary>
        private ClientCourseItemComparator()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientCourseItemComparator Instance => CCourseItemComparator.Value;

        /// <summary>
        /// Compare server and local course item
        /// </summary>
        /// <param name="x">Course item server object.</param>
        /// <param name="y">Course item local object</param>
        /// <returns>1 if local copy should overwrite server copy</returns>
        public int Compare(object x, object y)
        {
            CourseItem server = (CourseItem)x;
            CourseItem local = (CourseItem)y;
            //// Today idea is to take local copy if there is any change on client .
            if (local.SyncStateEnum == (int)SyncState.NotSynced)
            {
                return 1;
            }

            return -1;
        }

        /// <summary>
        /// Merge Local Completion Percentage
        /// </summary>
        /// <param name="server">Course item server object.</param>
        /// <param name="local">Course item local object</param>
        public void MergeLocalCompletionPercentage(CourseItem server, CourseItem local)
        {
            if (this.Compare(server, local) == 1)
            {
                server.CompletionPercentage = local.CompletionPercentage;
                server.SyncStateEnum = local.SyncStateEnum;
            }
        }
    }
}
