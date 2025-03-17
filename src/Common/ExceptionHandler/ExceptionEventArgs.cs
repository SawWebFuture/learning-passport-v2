//-----------------------------------------------------------------------------
// <copyright file="ExceptionEventArgs.cs" company="Microsoft Corporation">           
//     (c) Copyright Microsoft Learning. All rights reserved.               
// </copyright>                                                                
//-----------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.ExceptionHandler
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Custom type that inherits from EventArgs
    /// </summary>
    public class ExceptionEventArgs : EventArgs
    {
        /// <summary>
        /// Gets or privately sets an Exception property
        /// </summary>
        public Exception ExceptionObject { get; private set; }

        /// <summary>
        /// Public constructor
        /// </summary>
        /// <param name="e">Type of Exception</param>
        public ExceptionEventArgs(Exception e)
        {
            ExceptionObject = e;
        }
    }
}
