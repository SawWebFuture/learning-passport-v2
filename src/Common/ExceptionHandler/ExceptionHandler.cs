//-----------------------------------------------------------------------------
// <copyright file="ExceptionHandler.cs" company="Microsoft Corporation">           
//     (c) Copyright Microsoft Learning. All rights reserved.               
// </copyright>                                                                
//-----------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.ExceptionHandler
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// A singleton type for triggering an event from a exception handler
    /// </summary>
    public class ExceptionHandler
    {
        /// <summary>
        /// Private field for a type of ExceptionHandler
        /// </summary>
        private static ExceptionHandler instance = null;

        static ExceptionHandler()
        {
            instance = new ExceptionHandler();
        }

        private ExceptionHandler()
        {
        }

        /// <summary>
        /// Return a single instance of ExceptionHandler
        /// </summary>
        public static ExceptionHandler Singleton
        {
            get { return instance; }
        }

        /// <summary>
        /// Event handler for ExceptionEventArgs type
        /// </summary>
        public event EventHandler<ExceptionEventArgs> OnExceptionHandler;

        /// <summary>
        /// Firing an event for an exception
        /// </summary>
        /// <param name="e">Type of Exception</param>
        public void SendExceptionMessageEvent(Exception e)
        {
            EventHandler<ExceptionEventArgs> l = OnExceptionHandler;
            if (l != null)
            {
                l(this, new ExceptionEventArgs(e));
            }
        }
    }
}
