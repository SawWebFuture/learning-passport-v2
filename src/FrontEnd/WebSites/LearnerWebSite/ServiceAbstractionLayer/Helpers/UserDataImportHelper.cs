// ***********************************************************************
// <copyright file="UserDataImportHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    using AuthIdentity = Microsoft.Learning.Mlx.Models.AuthenticationIdentity;

    /// <summary>
    /// All data validation common logics. 
    /// </summary>
    public class UserDataImportHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<UserDataImportHelper> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Private instance of UserManagerService.
        /// </summary>
        private readonly IManageUserService userManagerService;

        /// <summary>
        /// Private instance of the injected AddUserAsyncOperationProcessor
        /// </summary>
        private readonly UserAdditionAsyncProcessor userAdditionAsyncProcessor;

        /// <summary>
        /// Private instance of the injected SmartGroupUserUpdationAsyncProcessor
        /// </summary>
        private readonly SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDataImportHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Data Access Factory</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="userAdditionAsyncProcessor">Instance of UserAdditionAsyncProcessor </param>
        /// <param name="smartGroupUserUpdationAsyncProcessor">Instance of SmartGroupUserUpdationAsyncProcessor.</param>
        /// <param name="userManagerService">User manager service instance.</param>
        public UserDataImportHelper(ILogger<UserDataImportHelper> logger, IDataAccessFactory dataAccessFactory, AsyncOperationOrchestrator asyncOrchestrator, UserAdditionAsyncProcessor userAdditionAsyncProcessor, SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor, IManageUserService userManagerService = null)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.asyncOrchestrator = asyncOrchestrator;
            this.userAdditionAsyncProcessor = userAdditionAsyncProcessor;
            this.smartGroupUserUpdationAsyncProcessor = smartGroupUserUpdationAsyncProcessor;
            this.userManagerService = userManagerService;
        }

        /// <summary>
        /// Gets user stream from user json string.
        /// </summary>
        /// <param name="usersJson">User json string</param>
        /// <returns>User stream.</returns>
        public async Task<MemoryStream> GetUserStreamAsync(string usersJson)
        {
            MemoryStream streamData = new MemoryStream();

            if (!string.IsNullOrWhiteSpace(usersJson))
            {
                UserUploadData user = JsonConvert.DeserializeObject<UserUploadData>(usersJson);

                if (user != null)
                {
                    var writer = new StreamWriter(streamData, Encoding.UTF8);

                    // Use the name list function here as well 
                    List<string> customNameList = await dataAccessFactory.GetOrganizationConfigNewInstance().GetProfileFieldsDefaultNamesAsync(Constants.DefaultOrganizationId, ServiceHelper.GetUniqueIdName());
                    Dictionary<string, bool> dictCustomFields = GetCustomProfileFieldsUserInput(user.Users, customNameList);
                    WriteHeadersUserStream(writer, customNameList, dictCustomFields);

                    await writer.WriteLineAsync();

                    WriteDataUserStream(writer, user.Users, customNameList, dictCustomFields);

                    await writer.FlushAsync();
                }
            }

            streamData.Position = 0;

            return streamData;
        }

        /// <summary>
        /// Parses csv stream and validates user data
        /// </summary>
        /// <param name="stream">Csv stream with user data</param>
        /// <returns>List of user data</returns>
        public async Task<List<CsvUserData>> GetCsvUserDataAsync(Stream stream)
        {
            List<CsvUserData> userList = new List<CsvUserData>();
            if (stream != null)
            {
                var csvParser = new MecCsvParser(logger, stream, dataAccessFactory);

                StringResult messageToClient;
                AuthenticationIdentity idpType = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

                messageToClient = await ServiceHelper.ValidateImportedUsersAsync(csvParser, idpType);
                if (messageToClient.Error != null)
                {
                    throw new SangamException(messageToClient.Error, ErrorResourceCode.ErrorInvalidFile, HttpStatusCode.BadRequest, Severity.Ordinary);
                }

                ValidateIdentityImportUsers result = await ServiceHelper.ValidateIdentityImportUsersAsync(csvParser, idpType, userManagerService);
                if (!result.IsValidIdp)
                {
                    throw new SangamException(result.MessageToClient.Error ?? ErrorResource.ErrorInvalidFile, ErrorResourceCode.ErrorInvalidFile, HttpStatusCode.BadRequest, Severity.Ordinary);
                }

                userList.AddRange(csvParser.GetCsvUserDataList());
            }

            return userList;
        }

        /// <summary>
        /// Populates list of csv user data from user contacts
        /// </summary>
        /// <param name="usersContacts">Comma separated user contacts</param>
        /// <returns>List of csv user data populated from user Contacts</returns>
        public virtual List<CsvUserData> GetCsvUserData(string usersContacts)
        {
            List<CsvUserData> userList = new List<CsvUserData>();

            if (!string.IsNullOrWhiteSpace(usersContacts))
            {
                string[] userContacts;

                try
                {
                    userContacts = JsonConvert.DeserializeObject<string[]>(usersContacts);
                }
                catch (JsonSerializationException ex)
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, ex.Message), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor, ex);
                }

                foreach (string userContact in userContacts)
                {
                    ServiceHelper.ValidateIdentityFormat(logger, userContact);

                    userList.Add(new CsvUserData()
                    {
                        FirstName = string.Empty,
                        LastName = string.Empty,
                        CustomProfileFields = string.Empty,
                        Contact = userContact
                    });
                }
            }

            return userList;
        }

        /// <summary>
        /// API to add or update users. Users will be added to the group if group id is passed.
        /// This will also add/remove the users to/from smart groups as per the smart group rules and the new values of 
        /// the user's profile fields in asynchronous manner.
        /// </summary>
        /// <param name="userList">List of users to be added</param>
        /// <param name="currentUserId">User id of the logged in user</param>
        /// <param name="groupId">Optional group id if the users are to be added in a group</param>
        /// <param name="isAsync">Flag for forcefully making an operation asynchronous.</param>
        /// <param name="organizationId">Group organization identifier.</param>
        /// <returns> Returns true if the users are added to the group </returns>
        public virtual async Task<bool> ImportUserAsync(
            List<CsvUserData> userList,
            int currentUserId,
            int? groupId = null,
            bool isAsync = false,
            int? organizationId = null)
        {
            List<string> userContacts = new List<string>();
            List<CsvUserData> userSublist = new List<CsvUserData>();

            //// Perform import of users in batches with each batch (except the last at times) being of size 100
            if (userList != null && userList.Count() > 0)
            {
                int listsize = userList.Count();
                int startindex = 0;

                //// TODO : sanray - need to investigate whether increasing batch size improves performance
                int batchsize = 100;
                int countOfUsers = batchsize;
                while (startindex < listsize)
                {
                    if (startindex + batchsize >= listsize)
                    {
                        countOfUsers = listsize - startindex;
                    }

                    //// Generate XML user list
                    try
                    {
                        userSublist = userList.GetRange(startindex, countOfUsers);
                        userContacts = userSublist.Select(user => user.Contact).ToList();
                    }
                    catch (Exception ex)
                    {
                        //// Log Exception
                        logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.XMLConversionBulkImport));
                    }

                    if (userSublist.Count > 0)
                    {
                        UserAdditionMessage userAdditionMessage = new UserAdditionMessage
                        {
                            OrganizationId = organizationId,
                            GroupId = groupId,
                            AdminUserId = currentUserId,
                            UserList = userSublist
                        };

                        await AddOfflineApplicationUsersAsync(userSublist);
                        await asyncOrchestrator.ProcessAsync(userAdditionAsyncProcessor, userAdditionMessage, AsyncTaskActionType.AddUsers, !isAsync);

                        // Add the user to the smart group accordingly
                        SmartGroupUserAdditionDeletionMessage smartGroupUserAdditionMessage = new SmartGroupUserAdditionDeletionMessage
                        {
                            CreatorId = currentUserId,
                            UserContacts = userContacts
                        };

                        await asyncOrchestrator.ProcessAsync(smartGroupUserUpdationAsyncProcessor, smartGroupUserAdditionMessage, AsyncTaskActionType.SmartGroupUserUpdation, !isAsync);
                    }

                    startindex += batchsize;
                }
            }

            return true;
        }

        /// <summary>
        /// Gets a dictionary indicative of custom profile field names present in list of users.
        /// </summary>
        /// <param name="userList">List of Users</param>
        /// <param name="customNameList">List of Names of Custom Profile Fields.</param>
        /// <returns>A dictionary indicative of custom profile field names present in list of users.</returns>
        private static Dictionary<string, bool> GetCustomProfileFieldsUserInput(List<UserData> userList, List<string> customNameList)
        {
            Dictionary<string, bool> dictCustomFields = new Dictionary<string, bool>();

            if (customNameList != null && customNameList.Any())
            {
                foreach (var elem in customNameList)
                {
                    dictCustomFields.Add(elem, false);
                }

                if (userList != null && userList.Any())
                {
                    foreach (var user in userList)
                    {
                        if (user.CustomProfileFields != null)
                        {
                            JObject userCustomProfile = user.CustomProfileFields;
                            foreach (KeyValuePair<string, JToken> customProfileDataField in userCustomProfile)
                            {
                                if (customProfileDataField.Value == null || customProfileDataField.Value.Type == JTokenType.Null || string.IsNullOrWhiteSpace(customProfileDataField.Value.ToString()))
                                {
                                    continue;
                                }

                                dictCustomFields[customProfileDataField.Key] = true;
                            }
                        }
                    }
                }
            }

            return dictCustomFields;
        }

        /// <summary>
        /// Writes Headers of user stream.
        /// </summary>
        /// <param name="writer">Stream Writer.</param>
        /// <param name="customFieldNameList">List of Names of Custom Profile Fields.</param>
        /// <param name="dictCustomFields">Dictionary of Custom Profile Field Names.</param>
        private static void WriteHeadersUserStream(StreamWriter writer, List<string> customFieldNameList, Dictionary<string, bool> dictCustomFields)
        {
            string idpColumn = string.Empty;
            AuthenticationIdentity authenticationIdentity = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

            switch (authenticationIdentity)
            {
                case AuthenticationIdentity.Phone:
                    idpColumn = Constants.Phone;
                    break;
                case AuthenticationIdentity.Email:
                    idpColumn = Constants.Contact;
                    break;
                case AuthenticationIdentity.AzureAD:
                    idpColumn = Constants.Email;
                    break;
            }

            if (idpColumn.Equals(Constants.Phone))
            {
                writer.Write(string.Format(
                CultureInfo.InvariantCulture,
                "{0},",
                Constants.Country));
            }

            writer.Write(string.Format(
            CultureInfo.InvariantCulture,
            "{0}, {1}, {2}",
            idpColumn,
            Constants.FirstName,
            Constants.LastName));

            if (customFieldNameList != null && customFieldNameList.Any())
            {
                foreach (var customFieldName in customFieldNameList)
                {
                    if (dictCustomFields != null && dictCustomFields.Any())
                    {
                        if (dictCustomFields[customFieldName])
                        {
                            writer.Write(
                            string.Format(
                            CultureInfo.InvariantCulture,
                            ",{0}",
                            customFieldName));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets custom profile field names and values for a user.
        /// </summary>
        /// <param name="user">User data.</param>
        /// <returns>Dictionary of custom profile field names and values for a user.</returns>
        private static Dictionary<string, string> GetUserCustomProfileFields(UserData user)
        {
            Dictionary<string, string> dictUserCustomFields = new Dictionary<string, string>();
            if (user != null && user.CustomProfileFields != null)
            {
                JObject userCustomProfile = user.CustomProfileFields;
                foreach (KeyValuePair<string, JToken> customProfileDataField in userCustomProfile)
                {
                    if (customProfileDataField.Value != null && customProfileDataField.Value.Type == JTokenType.Array)
                    {
                        JArray userMultiSelectValues = customProfileDataField.Value as JArray;
                        string multiValues = string.Join<string>(Constants.CSVMultivalueDelimeter.ToString(), userMultiSelectValues.ToObject<List<string>>());
                        dictUserCustomFields.Add(customProfileDataField.Key, multiValues);
                    }
                    else if (customProfileDataField.Value != null)
                    {
                        dictUserCustomFields.Add(customProfileDataField.Key, customProfileDataField.Value.ToObject<string>());
                    }
                }
            }

            return dictUserCustomFields;
        }

        /// <summary>
        /// Writes user data from stream.
        /// </summary>
        /// <param name="writer">Stream Writer</param>
        /// <param name="userList">List of Users</param>
        /// <param name="customNameList">List of Names of Custom Profile Fields.</param>
        /// <param name="dictCustomFields">Dictionary of Custom Profile Field Names.</param>
        private static void WriteDataUserStream(StreamWriter writer, List<UserData> userList, List<string> customNameList, Dictionary<string, bool> dictCustomFields)
        {
            if (userList != null && userList.Any())
            {
                AuthIdentity authenticationIdentity = (AuthIdentity)Enum.ToObject(typeof(AuthIdentity), ConfigHelper.IdpSelection);
                foreach (var user in userList)
                {
                    // dictUserCustomFields is a dictionary which contains custom field name as key and the user's custom profile field value for that custom field name as the value. 
                    // An entry is made in this only for those custom fields which exist in the user's custom profile
                    Dictionary<string, string> dictUserCustomFields = GetUserCustomProfileFields(user);

                    int maxPropCount = user.GetType().GetProperties().Count();
                    int countProps = 1;
                    foreach (var prop in user.GetType().GetProperties())
                    {
                        if (!authenticationIdentity.Equals(AuthenticationIdentity.Phone) && prop.Name.Equals("CountryCode"))
                        {
                            countProps++;
                            continue;
                        }

                        if (!prop.Name.Equals("CustomProfileFields"))
                        {
                            if (countProps < maxPropCount - 1)
                            {
                                writer.Write(string.Format(
                                CultureInfo.InvariantCulture,
                                "{0},",
                                (prop.GetValue(user, null) ?? string.Empty).ToString()));
                            }
                            else
                            {
                                writer.Write(string.Format(
                                CultureInfo.InvariantCulture,
                                "{0}",
                                (prop.GetValue(user, null) ?? string.Empty).ToString()));
                            }
                        }

                        countProps++;
                    }

                    if (customNameList != null && customNameList.Any() && dictCustomFields != null && dictCustomFields.Any())
                    {
                        foreach (var customFieldName in customNameList)
                        {
                            if (dictCustomFields[customFieldName])
                            {
                                if (dictUserCustomFields != null && dictUserCustomFields.Any())
                                {
                                    if (dictUserCustomFields.ContainsKey(customFieldName))
                                    {
                                        writer.Write(
                                        string.Format(
                                        CultureInfo.InvariantCulture,
                                        ",{0}",
                                        (dictUserCustomFields[customFieldName] ?? string.Empty).Replace(',', ' ')));
                                    }
                                    else
                                    {
                                        writer.Write(
                                        string.Format(
                                        CultureInfo.InvariantCulture,
                                        ",{0}",
                                        string.Empty));
                                    }
                                }
                            }
                        }
                    }

                    writer.WriteLine();
                }
            }
        }

        /// <summary>
        /// Adding users to identity database.
        /// </summary>
        /// <param name="userList">List of users.</param>
        /// <returns>Add to the identity database.</returns>
        private async Task AddOfflineApplicationUsersAsync(List<CsvUserData> userList)
        {
            if (ConfigHelper.HubDevice)
            {
                foreach (var user in userList)
                {
                    await userManagerService.AddUserAsync(user.Contact, user.Password, user.FirstName, user.LastName, true);
                }
            }
        }
    }
}
