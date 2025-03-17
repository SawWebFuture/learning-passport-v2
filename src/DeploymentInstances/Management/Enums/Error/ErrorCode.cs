// ***********************************************************************
// <copyright file="ErrorCode.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Error
{
    /// <summary>
    /// Enum Error code
    /// </summary>
    public enum ErrorCode
    {
        /// <summary>
        /// Website name missing error
        /// </summary>
        WebsiteNameMissing,

        /// <summary>
        /// Deployment information missing error
        /// </summary>
        DeploymentInformationMissing,

        /// <summary>
        /// Empty Request body error
        /// </summary>
        EmptyRequestBody,

        /// <summary>
        /// Invalid notification type error
        /// </summary>
        InvalidNotificationType,

        /// <summary>
        /// Unauthorized request error
        /// </summary>
        UnauthorizedRequest,

        /// <summary>
        /// Invalid notification plan error
        /// </summary>
        InvalidNotificationPlan,

        /// <summary>
        /// Invalid function parameters
        /// </summary>
        InvalidFunctionParameters,

        /// <summary>
        /// Invalid function response
        /// </summary>
        InvalidFunctionResponse,

        /// <summary>
        /// Invalid application settings response
        /// </summary>
        InvalidApplicationSettingsResponse,

        /// <summary>
        /// Invalid MSI Token
        /// </summary>
        InvalidMSIToken,

        /// <summary>
        /// Invalid Managed application Id
        /// </summary>
        InvalidManagedApplicationId,

        /// <summary>
        /// Invalid Managed Application response
        /// </summary>
        InvalidManagedApplicationResponse,

        /// <summary>
        /// Invalid Mail
        /// </summary>
        InvalidMail,

        /// <summary>
        /// Invalid Mail parameters
        /// </summary>
        InvalidMailParameters,

        /// <summary>
        /// Invalid Table entry parameters
        /// </summary>
        InvalidTableEntryParamaters,

        /// <summary>
        /// Invalid deployment data passed for update
        /// </summary>
        InvalidDeploymentDataForUpdate,

        /// <summary>
        /// Invalid response for functions keys request
        /// </summary>
        InvalidFunctionKeysResponse,

        /// <summary>
        /// Invalid response for function trigger request
        /// </summary>
        InvalidFunctionTriggerResponse,

        /// <summary>
        /// Invalid bulk update deployment data
        /// </summary>
        InvalidBulkUpdateDeploymentData,

        /// <summary>
        /// Deployment data sync failure
        /// </summary>
        DeploymentDataSyncFailure,

        /// <summary>
        /// Subscriptions could not be retrieved while syncing deployment data
        /// </summary>
        InvalidSyncDeploymentSubscriptions,

        /// <summary>
        /// Could not fetch managed applications in a subscription
        /// </summary>
        InvalidSyncDeploymentSubscription,

        /// <summary>
        /// Application data could not be synced
        /// </summary>
        InvalidSyncDeploymentApplication,

        /// <summary>
        /// Table data could not be fetched
        /// </summary>
        InvalidTableFetchParameters,

        /// <summary>
        /// Resource group data could not be found
        /// </summary>
        InvalidResourceGroupDataResponse,

        /// <summary>
        /// Deployment Information table connector is not initialized
        /// </summary>
        InvalidDeploymentInfoTableConnector,

        /// <summary>
        /// Invalid response from get front door information endpoint
        /// </summary>
        InvalidFrontDoorResponse
    }
}
