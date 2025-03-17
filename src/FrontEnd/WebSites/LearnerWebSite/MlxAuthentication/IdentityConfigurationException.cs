// ***********************************************************************
// <copyright file="IdentityConfigurationException.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "*", Justification = "Suppression is OK here.")]
[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.Auth
{
    using System;
    using System.Runtime.Serialization;
    using System.Security.Permissions;

    /// <summary>
    /// Class IdentityConfigurationException.
    /// </summary>
    /// <seealso cref="System.Exception" />
    /// <seealso cref="System.Runtime.Serialization.ISerializable" />
    [Serializable]
    public class IdentityConfigurationException : Exception, ISerializable
    {
        #region private variables
        
        /// <summary>
        /// The message identifier
        /// </summary>
        private int messageID;

        /// <summary>
        /// The message
        /// </summary>
        private string message;

        /// <summary>
        /// The method
        /// </summary>
        private string method;

        /// <summary>
        /// The configuration element
        /// </summary>
        private string configElement;
        #endregion private variables

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityConfigurationException"/> class.
        /// </summary>
        public IdentityConfigurationException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityConfigurationException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public IdentityConfigurationException(string message)
        {
            this.message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityConfigurationException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="exception">The exception.</param>
        public IdentityConfigurationException(string message, Exception exception)
        {
            if (message != null && exception != null)
            {
                this.message = message;
                this.IdentityExceptionMessage = exception.Message;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityConfigurationException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="method">The method.</param>
        /// <param name="configElement">The configuration element.</param>
        public IdentityConfigurationException(string message, string method, string configElement)
            : base(message)
        {
            this.IdentityExceptionMessage = message;
            this.Method = method;
            this.ConfigElement = configElement;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityConfigurationException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="method">The method.</param>
        /// <param name="configureElement">The configure element.</param>
        /// <param name="messageId">The message identifier.</param>
        public IdentityConfigurationException(string message, string method, string configureElement, int messageId)
            : base(message)
        {
            this.IdentityExceptionMessage = message;
            this.Method = method;
            this.ConfigElement = configureElement;
            this.MessageID = messageId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentityConfigurationException"/> class.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        protected IdentityConfigurationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            if (info != null)
            {
                this.messageID = info.GetInt32("messageID");
                this.message = info.GetString("message");
                this.method = info.GetString("method");
                this.configElement = info.GetString("configElement");
            }
        }

        /// <summary>
        /// Gets or sets the message identifier.
        /// </summary>
        /// <value>The message identifier.</value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "Justified")]
        public int MessageID
        {
            get
            {
                return this.messageID;
            }

            set
            {
                this.messageID = value;
            }
        }

        /// <summary>
        /// Gets or sets the identity exception message.
        /// </summary>
        /// <value>The identity exception message.</value>
        public string IdentityExceptionMessage
        {
            get
            {
                return this.message;
            }

            set
            {
                this.message = value;
            }
        }

        /// <summary>
        /// Gets or sets the method.
        /// </summary>
        /// <value>The method.</value>
        public string Method
        {
            get
            {
                return this.method;
            }

            set
            {
                this.method = value;
            }
        }

        /// <summary>
        /// Gets or sets the configuration element.
        /// </summary>
        /// <value>The configuration element.</value>
        public string ConfigElement
        {
            get
            {
                return this.configElement;
            }

            set
            {
                this.configElement = value;
            }
        }

        /// <summary>
        /// When overridden in a derived class, sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <PermissionSet>
        ///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Read="*AllFiles*" PathDiscovery="*AllFiles*" />
        ///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="SerializationFormatter" />
        /// </PermissionSet>
        [SecurityPermissionAttribute(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            if (info != null)
            {
                info.AddValue("messageID", this.messageID);
                info.AddValue("message", this.message);
                info.AddValue("method", this.method);
                info.AddValue("configElement", this.configElement);
            }
        }

        /// <summary>
        /// Returns a <see cref="string" /> that represents this instance.
        /// </summary>
        /// <returns>A <see cref="string" /> that represents this instance.</returns>
        /// <PermissionSet>
        ///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
        /// </PermissionSet>
        public override string ToString()
        {
            return string.Format("Method: {0} \n Message: {1} \n ConfigElement: {2}, \n StackTrace: {3}", this.Method, this.IdentityExceptionMessage, this.ConfigElement, StackTrace);
        }
    }
}
