// ***********************************************************************
// <copyright file="NotificationUtilityHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Utilities for notifications
    /// </summary>
    public class NotificationUtilityHelper
    {
        /// <summary>
        /// Comparator for notification status
        /// </summary>
        /// <param name="status1">Notification status first element</param>
        /// <param name="status2">Notification status second element</param>
        /// <returns>Returns 0 if equal, 1 is first greater than second, else -1</returns>
        public static int NotificationStatusComparator(NotificationDataStructures.Status status1, NotificationDataStructures.Status status2)
        {
            int result = 0;

            if (!((int)status1 == (int)status2))
            {
                if ((status1 == NotificationDataStructures.Status.ActionPerformed && status2 != NotificationDataStructures.Status.ActionPerformed) || (status1 == NotificationDataStructures.Status.Read && status2 == NotificationDataStructures.Status.Unread))
                {
                    result = 1;
                }
                else
                {
                    result = -1;
                }
            }

            return result;
        }
    }
}