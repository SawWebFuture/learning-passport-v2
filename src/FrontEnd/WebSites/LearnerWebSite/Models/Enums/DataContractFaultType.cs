// ***********************************************************************
// <copyright file="DataContractFaultType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.Models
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