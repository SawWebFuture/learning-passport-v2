// ***********************************************************************
// <copyright file="DataContractFaultLevel.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Exceptions
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Enumeration Data Contract Fault Level
    /// </summary>
    [DataContract(Name = "DataContractFaultLevel")]
    public enum DataContractFaultLevel
    {
        /// <summary>
        /// The information
        /// </summary>
        [EnumMember(Value = "Information")]
        Information,

        /// <summary>
        /// The warning
        /// </summary>
        [EnumMember(Value = "Warning")]
        Warning,

        /// <summary>
        /// The error
        /// </summary>
        [EnumMember(Value = "Error")]
        Error,

        /// <summary>
        /// The fatal
        /// </summary>
        [EnumMember(Value = "Critical")]
        Fatal
    }
}