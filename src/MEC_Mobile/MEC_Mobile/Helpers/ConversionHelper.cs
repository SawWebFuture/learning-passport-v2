// ***********************************************************************
// <copyright file="ConversionHelper.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Helper class for convert one data type to another with culture
    /// </summary>
    public static class ConversionHelper
    {
        /// <summary>
        /// Converts the value from object to generic type.
        /// </summary>
        /// <typeparam name="T">Takes object as parameter</typeparam>
        /// <param name="value">The object</param>
        /// <returns>Returns a generic value</returns>
        public static T ConvertValue<T>(object value)
        {
            if (typeof(T) == typeof(int))
            {
                return (T)(object)Convert.ToInt32(value, CultureInfo.InvariantCulture);
            }
            else if (typeof(T) == typeof(bool))
            {
                return (T)(object)Convert.ToBoolean(value, CultureInfo.InvariantCulture);
            }
            else if (typeof(T) == typeof(double))
            {
                return (T)(object)Convert.ToDouble(value, CultureInfo.InvariantCulture);
            }
            else if (typeof(T) == typeof(DateTime))
            {
                return (T)(object)Convert.ToDateTime(value, CultureInfo.InvariantCulture);
            }
            else if (typeof(T) == typeof(string))
            {
                return (T)(object)Convert.ToString(value, CultureInfo.InvariantCulture);
            }

            return default(T);
        }
    }
}
