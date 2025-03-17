// ***********************************************************************
// <copyright file="ClassPropertyHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons
{
    using System;
    using System.Reflection;

    /// <summary>
    /// Class Property helper
    /// </summary>
    public class ClassPropertyHelper
    {
        /// <summary>
        /// Utility for shallow copying class properties from one class to another.
        /// </summary>
        /// <param name="source">Source Object</param>
        /// <param name="type">Type information</param>
        /// <param name="target">Target Object</param>
        /// <param name="nonVirtualOnly">Flag for whether only nonVirtual properties to be copied or not</param>
        public static void CopyProperties(object source, Type type, object target, bool nonVirtualOnly)
        {
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo item in properties)
            {
                if (nonVirtualOnly && item.GetGetMethod().IsVirtual == false)
                {
                    item.SetValue(target, item.GetValue(source));
                }
            }
        }
    }
}