// ***********************************************************************
// <copyright file="DataContractFault.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Exceptions
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Class DataContractFault.
    /// </summary>
    [DataContract(Name = "DataContractFault")]
    public class DataContractFault
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataContractFault"/> class.
        /// </summary>
        public DataContractFault()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataContractFault"/> class.
        /// </summary>
        /// <param name="reason">The reason.</param>
        /// <param name="errorCode">The error code.</param>
        /// <param name="level">The level.</param>
        public DataContractFault(string reason, int errorCode, DataContractFaultLevel level)
        {
            this.Reason = reason;
            this.Level = level;
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>The level.</value>
        [DataMember(IsRequired = false, Name = "Level")]
        public DataContractFaultLevel Level { get; set; }

        /// <summary>
        /// Gets or sets the reason.
        /// </summary>
        /// <value>The reason.</value>
        [DataMember(IsRequired = true, Name = "Reason")]
        public string Reason
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the error code.
        /// </summary>
        /// <value>The error code.</value>
        [DataMember(IsRequired = true, Name = "ErrorCode")]
        public int ErrorCode
        {
            get;
            set;
        }
    }
}