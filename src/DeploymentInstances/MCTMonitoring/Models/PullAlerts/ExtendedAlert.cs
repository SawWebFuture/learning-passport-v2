// <copyright file="ExtendedAlert.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Models.PullAlerts.AlertManagementRP;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using Newtonsoft.Json;

    /// <summary>
    /// ExtendedAlert is a union class of Deployment details and Alert details.
    /// </summary>
    public class ExtendedAlert
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedAlert"/> class.
        /// Default constructor to be used by activator.
        /// </summary>
        public ExtendedAlert()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedAlert"/> class.
        /// Populates ExtendedAlert using PullAlertEventTableModel and Alert.
        /// </summary>
        /// <param name="alertEvent">alertEvent contains deployment details.</param>
        /// <param name="alert">alert contains alert details.</param>
        public ExtendedAlert(PullAlertEventTableModel alertEvent, Alert alert)
        {
            this.RunId = alertEvent.RunId;
            this.DeploymentRunId = alertEvent.DeploymentRunId;
            this.Id = alert.Id;
            this.Name = alert.Name;
            this.Type = alert.Type;
            this.Essentials = alert.Properties.Essentials;
            this.Context = alert.Properties.Context;
            this.Deployment = new Deployment();
            this.PopulateDeploymentFields(alertEvent);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedAlert"/> class.
        /// Populates ExtendedAlert from dataReader.
        /// </summary>
        /// <param name="dataReader">IDataReader type. Containing ExtendedAlert.</param>
        public ExtendedAlert(IDataReader dataReader)
        {
            this.PopulateObjectFromDataReader(dataReader);
        }

        /// <summary>
        /// Gets or sets id to correlate all the activities.
        /// </summary>
        [JsonProperty("runId")]
        public string RunId { get; set; }

        /// <summary>
        /// Gets or sets id to correlate all the activities for a deployment.
        /// </summary>
        [JsonProperty("deploymentRunId")]
        public string DeploymentRunId { get; set; }

        /// <summary>
        /// Gets or sets alert resource id.
        /// Eg: "/subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/Microsoft.AlertsManagement/{alertUniqueIdentifier}",
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets alert resource name.
        /// Eg: "sql_db_cpu_usage_alert".
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets alert resource type.
        /// "Microsoft.AlertsManagement/alerts".
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Essentials.
        /// A set of standardized fields, common across all alert types,
        /// which describe what resource the alert is on along with additional common alert metadata (for example, severity or description).
        /// </summary>
        [JsonProperty("essentials")]
        public Essentials Essentials { get; set; }

        /// <summary>
        /// Gets or sets Context.
        /// A set of fields which describe the cause of the alert, with fields that vary based on the alert type.
        /// For example, a metric alert would have fields like the metric name and metric value in the alert context,
        /// whereas an activity log alert would have information about the event that generated the alert.
        /// </summary>
        [JsonProperty("context")]
        public dynamic Context { get; set; }

        /// <summary>
        /// Gets or sets deployment.
        /// Contains deployment details.
        /// </summary>
        [JsonProperty("deployment")]
        public Deployment Deployment { get; set; }

        private void PopulateObjectFromDataReader(IDataReader dataReader)
        {
            int index = 0;

            this.RunId = dataReader.GetString(index++);

            this.DeploymentRunId = dataReader.GetString(index++);

            // Id: string
            this.Id = dataReader.GetString(index++);

            // Type: string
            this.Type = dataReader.GetString(index++);

            // Name: string
            this.Name = dataReader.GetString(index++);

            // Context: dynamic
            this.Context = Utils.JsonStringToType<Dictionary<string, object>>(Utils.GetWrappedObject(nameof(ExtendedAlert.Context), dataReader.GetValue(index++)));

            this.Essentials = new Essentials();

            // ['Essentials_Severity']: string,
            this.Essentials.Severity = dataReader.GetString(index++);

            // ['Essentials_SignalType']: string
            this.Essentials.SignalType = dataReader.GetString(index++);

            // ['Essentials_AlertState']: string
            this.Essentials.AlertState = dataReader.GetString(index++);

            // ['Essentials_MonitorCondition']: string
            this.Essentials.MonitorCondition = dataReader.GetString(index++);

            // ['Essentials_MonitorService']: string
            this.Essentials.MonitorService = dataReader.GetString(index++);

            // ['Essentials_TargetResource']: string
            this.Essentials.TargetResource = dataReader.GetString(index++);

            // ['Essentials_TargetResourceName']: string
            this.Essentials.TargetResourceName = dataReader.GetString(index++);

            // ['Essentials_TargetResourceGroup']:string
            this.Essentials.TargetResourceGroup = dataReader.GetString(index++);

            // ['Essentials_TargetResourceType']: string
            this.Essentials.TargetResourceType = dataReader.GetString(index++);

            // ['Essentials_SourceCreatedId']: string
            this.Essentials.SourceCreatedId = dataReader.GetString(index++);

            // ['Essentials_SmartGroupId']: string
            this.Essentials.SmartGroupId = dataReader.GetString(index++);

            // ['Essentials_SmartGroupingReason']: string
            this.Essentials.SmartGroupingReason = dataReader.GetString(index++);

            // ['Essentials_AlertRule']: string
            this.Essentials.AlertRule = dataReader.GetString(index++);

            // ['Essentials_StartDateTime']: string
            this.Essentials.StartDateTime = Convert.ToDateTime(dataReader.GetString(index++));

            // ['Essentials_LastModifiedDateTime']: string
            this.Essentials.LastModifiedDateTime = Convert.ToDateTime(dataReader.GetString(index++));

            // ['Essentials_MonitorConditionResolvedDateTime']: string
            this.Essentials.MonitorConditionResolvedDateTime = Convert.ToDateTime(dataReader.GetString(index++));

            // ['Essentials_LastModifiedUserName']: string
            this.Essentials.LastModifiedUserName = dataReader.GetString(index++);

            // ['Essentials_ActionStatus']: dynamic
            this.Essentials.ActionStatus = Utils.JsonStringToType<ActionStatus>(Utils.GetWrappedObject(nameof(ExtendedAlert.Essentials.ActionStatus), dataReader.GetValue(index++)));

            // ['Essentials_Description']: string
            this.Essentials.Description = dataReader.GetString(index++);

            this.Deployment = new Deployment();

            // ['Deployment_SubscriptionId']: string
            this.Deployment.SubscriptionId = dataReader.GetString(index++);

            // ['Deployment_ResourceGroupName']: string
            this.Deployment.ResourceGroupName = dataReader.GetString(index++);

            // ['Deployment_ManagedResourceGroupName']: string
            this.Deployment.ManagedResourceGroupName = dataReader.GetString(index++);

            // ['Deployment_ResourceGroupLocation']: string
            this.Deployment.ResourceGroupLocation = dataReader.GetString(index++);

            // ['Deployment_Priority']: string
            this.Deployment.Priority = dataReader.GetString(index++);

            // ['Deployment_WebsiteName']: string
            this.Deployment.WebsiteName = dataReader.GetString(index++);

            // ['Deployment_PackageVersion']: string
            this.Deployment.PackageVersion = dataReader.GetString(index++);

            // ['Deployment_HealthStatus']: string
            this.Deployment.HealthStatus = dataReader.GetString(index++);

            // ['Deployment_ManagedResourcesStatus']: string
            this.Deployment.ManagedResourcesStatus = dataReader.GetString(index++);
        }

        private void PopulateDeploymentFields(PullAlertEventTableModel alertEvent)
        {
            this.Deployment.SubscriptionId = alertEvent.SubscriptionId;

            this.Deployment.ResourceGroupName = alertEvent.ResourceGroupName;

            this.Deployment.ManagedResourceGroupName = alertEvent.ManagedResourceGroupName;

            this.Deployment.ResourceGroupLocation = alertEvent.ResourceGroupLocation;

            this.Deployment.Priority = alertEvent.Priority;

            this.Deployment.WebsiteName = alertEvent.WebsiteName;

            this.Deployment.PackageVersion = alertEvent.PackageVersion;

            this.Deployment.HealthStatus = alertEvent.HealthStatus;

            this.Deployment.ManagedResourcesStatus = alertEvent.ManagedResourcesStatus;
        }
    }
}
