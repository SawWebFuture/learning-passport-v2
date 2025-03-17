// <copyright file="MaskingHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Helper methods for Masking Profile fields
    /// </summary>
    public class MaskingHelper
    {
        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaskingHelper" /> class.
        /// </summary>
        /// <param name="configHelper">The configuration helper.</param>
        public MaskingHelper(ConfigHelper configHelper)
        {
            this.configHelper = configHelper;
        }

        private static readonly Dictionary<string, Dictionary<string, List<string>>> FieldToTypeFieldsMap = new Dictionary<string, Dictionary<string, List<string>>>
        {
            {
                SAL.Constants.ProfileFirstName, new Dictionary<string, List<string>>
                {
                    { typeof(Mlx.Models.MlxUser).Name, new List<string> { SAL.Constants.FirstName } },
                    { typeof(Mlx.DataAccess.Entities.MLXUser).Name, new List<string> { SAL.Constants.FirstName } },
                    { typeof(Mlx.Models.User).Name, new List<string> { SAL.Constants.FirstName } },
                    { typeof(UserInfo).Name, new List<string> { SAL.Constants.FirstName } },
                    { typeof(GroupAdminInfo).Name, new List<string> { SAL.Constants.FirstName } },
                    { typeof(spGetCourseUsersProgressForAdmin_Result).Name, new List<string> { SAL.Constants.FirstName } },
                }
            },
            {
                SAL.Constants.ProfileLastName, new Dictionary<string, List<string>>
                {
                    { typeof(Mlx.Models.MlxUser).Name, new List<string> { SAL.Constants.LastName } },
                    { typeof(Mlx.DataAccess.Entities.MLXUser).Name, new List<string> { SAL.Constants.LastName } },
                    { typeof(Mlx.Models.User).Name, new List<string> { SAL.Constants.LastName } },
                    { typeof(UserInfo).Name, new List<string> { SAL.Constants.LastName } },
                    { typeof(GroupAdminInfo).Name, new List<string> { SAL.Constants.LastName } },
                    { typeof(spGetCourseUsersProgressForAdmin_Result).Name, new List<string> { SAL.Constants.LastName } },
                }
            },
            {
                SAL.Constants.Name, new Dictionary<string, List<string>>
                {
                    { typeof(Mlx.Models.User).Name, new List<string> { SAL.Constants.Name } },
                    { typeof(Mlx.DataAccess.Entities.MLXUser).Name, new List<string> { SAL.Constants.Name } },
                    { typeof(UserInfo).Name, new List<string> { SAL.Constants.Name } },
                    { typeof(LearnerAnalyticsDTO).Name, new List<string> { SAL.Constants.LearnerName } },
                    { typeof(LearnerReportCard).Name, new List<string> { SAL.Constants.NameOfUser } },
                    { typeof(GroupAdminInfo).Name, new List<string> { SAL.Constants.Name } },
                    { typeof(OrganizationAdminDTO).Name, new List<string> { SAL.Constants.Name } },
                    { typeof(spGetCourseUsersProgressForAdmin_Result).Name, new List<string> { SAL.Constants.Name } },
                }
            },
            {
                SAL.Constants.ProfileContact, new Dictionary<string, List<string>>
                {
                    { typeof(Mlx.Models.MlxUser).Name, new List<string> { SAL.Constants.EmailAddress, SAL.Constants.Phone, } },
                    { typeof(Mlx.DataAccess.Entities.MLXUser).Name, new List<string> { SAL.Constants.EmailAddress, SAL.Constants.Phone, } },
                    { typeof(Mlx.Models.User).Name, new List<string> { SAL.Constants.EmailAddress, SAL.Constants.Phone, } },
                    { typeof(UserInfo).Name, new List<string> { SAL.Constants.ContactInfo } },
                    { typeof(LearnerAnalyticsDTO).Name, new List<string> { SAL.Constants.ProfileContact } },
                    { typeof(LearnerReportCard).Name, new List<string> { SAL.Constants.ContactOfUser, SAL.Constants.EmailOfuser } },
                    { typeof(Admin).Name, new List<string> { SAL.Constants.AdminEmailId } },
                    { typeof(GroupAdminInfo).Name, new List<string> { SAL.Constants.ContactInfo } },
                    { typeof(LearningPathAdministrator).Name, new List<string> { SAL.Constants.ProfileContact } },
                    { typeof(OrganizationAdminDTO).Name, new List<string> { SAL.Constants.ProfileContact } },
                    { typeof(spGetCourseUsersProgressForAdmin_Result).Name, new List<string> { SAL.Constants.EmailAddress, SAL.Constants.Phone } },
                }
            }
        };

        /// <summary>
        /// Method to Mask specified properties based on the type and configuration
        /// </summary>
        /// <param name="objToMask">object to mask</param>
        /// <param name="type">Type of the object</param>
        public void Mask(object objToMask, Type type)
        {
            List<PropertyInfo> propInfoList = GetPropertyInfoList(type);

            foreach (var prop in propInfoList)
            {
                prop.SetValue(objToMask, SAL.Constants.MaskedValue);
            }
        }

        /// <summary>
        /// Method to Mask specified properties
        /// </summary>
        /// <param name="objects">List of admins</param>
        /// <param name="type">Type of the object</param>
        public void Mask(IEnumerable<object> objects, Type type)
        {
            List<PropertyInfo> propInfoList = GetPropertyInfoList(type);

            foreach (var obj in objects)
            {
                foreach (var prop in propInfoList)
                {
                    prop.SetValue(obj, SAL.Constants.MaskedValue);
                }
            }
        }

        /// <summary>
        /// Get PropertyInfo list for the given type
        /// </summary>
        /// <param name="type">Type of the object</param>
        /// <returns>list of PropertyInfo objects</returns>
        private List<PropertyInfo> GetPropertyInfoList(Type type)
        {
            List<PropertyInfo> propInfoList = new List<PropertyInfo>();
            List<string> propsToMask = GetFieldsToMask(type);
            foreach (var prop in propsToMask)
            {
                PropertyInfo propInfo = type.GetProperty(prop);
                if (propInfo != null)
                {
                    propInfoList.Add(propInfo);
                }
            }

            return propInfoList;
        }

        /// <summary>
        /// Get List of fields to be masked for a type
        /// </summary>
        /// <param name="type">Class type</param>
        /// <returns>List of Fields to mask</returns>
        private List<string> GetFieldsToMask(Type type)
        {
            List<string> configuredFields = configHelper.GetMaskedProfileFields();
            List<string> fieldsToMask = new List<string>() { };

            foreach (var configuredField in configuredFields)
            {
                if (FieldToTypeFieldsMap.TryGetValue(configuredField, out Dictionary<string, List<string>> typeToFields))
                {
                    if (typeToFields.TryGetValue(type.Name, out List<string> fieldsAllowedForMasking))
                    {
                        fieldsToMask.AddRange(fieldsAllowedForMasking);
                    }
                }
            }

            return fieldsToMask;
        }
    }
}
