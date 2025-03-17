// <copyright file="AlertSourceIncidentHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper.PullAlerts
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Text;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Models.PullAlerts;
    using Microsoft.AzureAd.Icm.Types;
    using Microsoft.AzureAd.Icm.XhtmlUtility;
    using Newtonsoft.Json;

    /// <summary>
    /// Contains utility functions for IcM AlertSourceIncident.
    /// </summary>
    public static class AlertSourceIncidentHelper
    {
        // Custom fields
        private const string AlertId = "alertId";
        private const string AlertName = "alertName";
        private const string Deployment = "deployment";
        private const string Essentials = "essentials";
        private const string Context = "context";

        /// <summary>
        /// Populates AlertSourceIncident using ExtendedAlert, IcmConnectorName, AlertFilterTableModel.
        /// </summary>
        /// <param name="extendedAlert">ExtendedAlert containing alert and deployment details.</param>
        /// <param name="alertFilter">AlertFilter containing filter details.</param>
        /// <param name="icmConnectorName">IcM connector name.</param>
        /// <returns>Populated AlertSourceIncident object.</returns>
        public static AlertSourceIncident CreateAlertSourceIncident(ExtendedAlert extendedAlert, AlertFilterTableModel alertFilter, string icmConnectorName)
        {
            DateTime now = DateTime.UtcNow;

            // Note that this does not specify all possible incident fields, but does specify the recommended minimum fields and some
            //  of those that folks explicitly ask about
            return new AlertSourceIncident
            {
                // Alert source information is source-specific information provided by the alert source
                Source = GetAlertSourceInfo(extendedAlert.Deployment.WebsiteName, now),

                CorrelationId = GetCorrelationId(extendedAlert, icmConnectorName, alertFilter.CorrelationType),

                // TODO: Check if we will need a routing rule. Form now default should suffice
                RoutingId = string.Format("{0}://dri", icmConnectorName),

                // Location
                OccurringLocation = GetIncidentLocation(extendedAlert),

                // This is the location of the monitor reporting the problem.
                RaisingLocation = GetRaisingLocation(),

                Severity = alertFilter.IcmSeverity,

                Status = IncidentStatus.Active,

                // One or more description entries may be submitted
                DescriptionEntries = new[]
                {
                    GeneratePlainTextDescription(icmConnectorName, alertFilter.Query, now),
                },

                // Ideally title will depend on selection of correlation type,
                Title = GetTitle(extendedAlert),

                CustomFields = GetCustomField(extendedAlert),

                // TODO remove email address hard coding
                // Populate a set of contact aliases or email addresses that will be subscribed to all notifications for this incident
                EmailNotificationSubscribers = new CollectionsToUpdate<EmailNotificationSubscriptionRef>
                {
                    Mode = CollectionUpdateMode.Append, // Append is the only value supported here, replace is not supported.
                    Values = new[]
                    {
                        new EmailNotificationSubscriptionRef
                        {
                            Type = IcmConstants.IncidentSubscriberIdTypes.EmailAddressIdType,
                            Value = Environment.GetEnvironmentVariable(EnvironmentVariableName.IcmTeamEmailId),
                        },
                    },
                },
            };
        }

        // Creates AlertSourceInfo
        private static AlertSourceInfo GetAlertSourceInfo(string websiteName, DateTime now)
        {
            return new AlertSourceInfo()
            {
                IncidentId = Guid.NewGuid().ToString("N"),

                // TODO: check if there a guid identifier available for a deployment to fill in sourceId
                // For now origin name should also work
                Origin = websiteName,

                CreatedBy = Environment.UserName,
                CreateDate = now,
                ModifiedDate = now,
            };
        }

        // Select correlationId generation logic that will be used to correlate incidents.
        private static string GetCorrelationId(ExtendedAlert extendedAlert, string icmConnectorName, CorrelationType selection)
        {
            string correlationId = selection switch
            {
                CorrelationType.Website => FormCorrelationIdWebsiteName(extendedAlert, icmConnectorName),
                CorrelationType.Priority => FormCorrelationIdPriority(extendedAlert, icmConnectorName),
                _ => FormCorrelationIdWebsiteName(extendedAlert, icmConnectorName),
            };
            return correlationId;
        }

        // Creates correlationId based on Deployment.WebsiteName and Alert.Name.
        private static string FormCorrelationIdWebsiteName(ExtendedAlert extendedAlert, string icmConnectorName)
        {
            return string.Format("{0}://{1}/{2}", icmConnectorName, extendedAlert.Deployment.WebsiteName, extendedAlert.Name);
        }

        // Creates correlationId based on Deployment.Priority and Alert.Name.
        private static string FormCorrelationIdPriority(ExtendedAlert extendedAlert, string icmConnectorName)
        {
            return string.Format("{0}://{1}/{2}", icmConnectorName, extendedAlert.Deployment.Priority, extendedAlert.Name);
        }

        // Resource details for which the alert was fired.
        private static IncidentLocation GetIncidentLocation(ExtendedAlert extendedAlert)
        {
            return new IncidentLocation
            {
                Environment = "PROD",
                DataCenter = extendedAlert.Deployment.SubscriptionId,
                DeviceGroup = extendedAlert.Essentials.TargetResourceGroup,
                DeviceName = extendedAlert.Essentials.TargetResourceName,

                // TODO check serviceInstanceId
                // ServiceInstanceId = "Instance1",
            };
        }

        // Resource details generating the incident.
        private static IncidentLocation GetRaisingLocation()
        {
            return new IncidentLocation
            {
                Environment = "PROD",
                DataCenter = Environment.GetEnvironmentVariable(EnvironmentVariableName.FunctionAppSubscriptionId),
                DeviceGroup = Environment.GetEnvironmentVariable(EnvironmentVariableName.FunctionAppResourceGroupName),
                DeviceName = Environment.GetEnvironmentVariable(EnvironmentVariableName.FunctionAppName),

                // TODO check serviceInstanceId
                // ServiceInstanceId = "Instance1",
            };
        }

        // Creates incident title.
        private static string GetTitle(ExtendedAlert extendedAlert)
        {
            return string.Format("alert: {0} website: {1}", extendedAlert.Name, extendedAlert.Deployment.WebsiteName);
        }

        // Creates Incident CustomField.
        private static IncidentConnectorCustomField[] GetCustomField(ExtendedAlert extendedAlert)
        {
            return new[]
                {
                    new IncidentConnectorCustomField
                    {
                        // Indicates that the field set is a tenant field set.  If ContainerPublicId were populated, this would
                        // indicate that the id should be interpreted as a tenant id.  However, by specifying null for
                        // ContainerPublicId, we instruct the IcM server to use the id of the tenant to which the incident will be
                        // assigned
                        ContainerType = IncidentCustomFieldContainerType.Tenant,
                        ContainerPublicId = null,

                        FieldSet = new Dictionary<string, string>
                        {
                            { AlertId, extendedAlert.Id },
                            { AlertName, extendedAlert.Name },
                            { Deployment, JsonConvert.SerializeObject(extendedAlert.Deployment) },
                            { Essentials, JsonConvert.SerializeObject(extendedAlert.Essentials) },
                            { Context, JsonConvert.SerializeObject(extendedAlert.Context) },
                        },
                    },
                };
        }

        // Generates a plain text description entry.
        private static DescriptionEntry GeneratePlainTextDescription(string icmConnectorName, string query, DateTime now)
        {
            return new DescriptionEntry
            {
                // Description type
                Cause = DescriptionEntryCause.Created,
                ChangedBy = Environment.UserName,
                SubmittedBy = icmConnectorName,
                RenderType = DescriptionTextRenderType.Plaintext,
                Text = string.Format("This IcM was created using IcM Connector: {0}, alert selection criteria: {1}", icmConnectorName, query),
                SubmitDate = now,
                Date = now,
            };
        }

        // Generates an XHTML description entry.
        private static DescriptionEntry GenerateAdditionalTroubleshootingInformationDescription(ExtendedAlert extendedAlert, string icmConnectorName, DateTime date)
        {
            string xhtmlValid;
            string errors;

            StringBuilder htmlBuilder = new StringBuilder();
            htmlBuilder.Append("<html xmlns=\"http://www.w3.org/1999/xhtml\" xml:lang=\"en\">");
            htmlBuilder.Append("<br/>");
            htmlBuilder.Append("<h1 style=\"color: black;\">Additional troubleshooting information</h1>");
            htmlBuilder.Append("<br/>");
            htmlBuilder.Append("<table border=\"1\">");

            foreach (PropertyInfo property in extendedAlert.GetType().GetProperties())
            {
                htmlBuilder.Append("<tr>");
                htmlBuilder.AppendFormat("<td>{0}</td>", property.Name);
                object value = property.GetValue(extendedAlert);
                if (value != null)
                {
                    htmlBuilder.AppendFormat("<td>{0}</td>", Utils.JsonTokenReplaceNewLineWithHtmlBrTag(JsonConvert.SerializeObject(value)));
                }

                htmlBuilder.Append("</tr>");
            }

            htmlBuilder.Append("</html>");

            // IcM's web method WILL NOT run this as it expects the connector to submit valid XHTML
            if (XmlSanitizer.TryMakeXHtml(htmlBuilder.ToString(), out xhtmlValid, out errors) == false)
            {
                throw new Exception("HTML could not be made into valid XHTML\n" + errors);
            }

            // IcM's web method WILL run this sanitization on all XHMTL it receives as it must validate that no non-whitelisted tags
            //  or attributes are present.  The two "false" parameters are intended to match the way the server calls this utility
            //  method, which causes non-whitelisted elements to be stripped out and will require at least one XHTML tag.
            if (XmlSanitizer.SanitizeXml(xhtmlValid, false, false, out string xhtmlSanitized, out errors) == false)
            {
                //// instead of rejecting the incident by throwing an exception, the IcM server will does the following the event that
                ////  a DescriptionEntry fails the SanitizeXml() method to turn the DescriptionEntry into a plain text description.
                ////  1. HtmlEncode the Text field
                ////  2. Set RenderType to DescriptionTextRenderType.Plaintext

                throw new Exception("XHTML could not be sanitized\n" + errors);
            }

            return new DescriptionEntry
            {
                Cause = DescriptionEntryCause.Created,
                Date = date,
                ChangedBy = Environment.UserName,
                SubmitDate = date,
                SubmittedBy = icmConnectorName,
                RenderType = DescriptionTextRenderType.Html,

                // this text field must be 2MB or fewer characters, including all markup characters
                Text = xhtmlSanitized,
            };
        }
    }
}
