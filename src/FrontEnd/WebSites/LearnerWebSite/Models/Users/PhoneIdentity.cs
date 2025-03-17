// <copyright file="PhoneIdentity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Users
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Text.RegularExpressions;

    using ProtoBuf;

    /// <summary>
    /// Phone identity value type.
    /// </summary>
    [ProtoContract]
    public class PhoneIdentity
    {
        /// <summary>
        /// Gets or sets the timeout span for regex match.
        /// </summary>
        private const int RegexMatchTimeoutSpan = 2;

        /// <summary>
        /// Initializes a new instance of the <see cref="PhoneIdentity"/> class.
        /// </summary>
        public PhoneIdentity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PhoneIdentity"/> class.
        /// </summary>
        /// <param name="countryCode">Country code string value.</param>
        /// <param name="phoneNumber">PhoneNumber string value.</param>
        public PhoneIdentity(string countryCode, string phoneNumber)
        {
            this.CountryCode = ValidateCountryCode(countryCode);
            this.PhoneNumber = ValidatePhoneNumber(phoneNumber);
            this.Value = string.Format("{0} {1}", this.CountryCode, this.PhoneNumber);
        }

        /// <summary>
        /// Country code.
        /// </summary>
        [ProtoMember(1)]
        public string CountryCode { get; private set; }

        /// <summary>
        /// Phone number.
        /// </summary>
        [ProtoMember(2)]
        public string PhoneNumber { get; private set; }

        /// <summary>
        /// Formatted phone number => +{country_code}{space}{phone_number}.
        /// </summary>
        [ProtoMember(3)]
        public string Value { get; private set; }

        /// <summary>
        /// Validates and formats country code and phone number.
        /// </summary>
        /// <param name="countryCode">Country code.</param>
        /// <param name="phoneNumber">Phone number.</param>
        public static string Validate(string countryCode, string phoneNumber)
        {
            return string.Format("{0} {1}", ValidateCountryCode(countryCode), ValidatePhoneNumber(phoneNumber));
        }

        /// <summary>
        /// Validates and formats country code and phone number.
        /// </summary>
        /// <param name="completePhoneNumber">Formatted phone number => +{country_code}{space}{phone_number}.</param>
        public static string Validate(string completePhoneNumber)
        {
            var list = completePhoneNumber.Split(' ');
            if (list.Length != 2)
            {
                throw new ValidationException("Phone number is invalid.");
            }

            return string.Format("{0} {1}", ValidateCountryCode(list[0]), ValidatePhoneNumber(list[1]));
        }

        /// <summary>
        /// Validates and formats country code to append + at the beginning..
        /// </summary>
        /// <param name="countryCode">Country code.</param>
        public static string ValidateCountryCode(string countryCode)
        {
            // Trim spaces
            countryCode = countryCode.Trim();

            if (string.IsNullOrEmpty(countryCode))
            {
                throw new ValidationException("Country code value is empty.");
            }

            char[] charsToTrim = { '+', '0', ' ', '\t' };

            // Trim all the leading zeros and pluses
            // Trimming leading pluses to handle the case when multiple leading pluses are present
            countryCode = countryCode.TrimStart(charsToTrim);

            // Append a single plus as prefix
            return string.Format("{0}{1}", '+', countryCode);
        }

        /// <summary>
        /// Validates and formats phone number.
        /// </summary>
        /// <param name="phoneNumber">Phone number.</param>
        public static string ValidatePhoneNumber(string phoneNumber)
        {
            // Trim spaces
            phoneNumber = phoneNumber.Trim();

            if (string.IsNullOrEmpty(phoneNumber))
            {
                throw new ValidationException("Phone number value is empty.");
            }

            // Validates a generic international phone number
            var regex = @"^\+?(\d[\d-. ]+)?(\([\d-. ]+\))?[\d-. ]+\d$";
            if (!Regex.Match(phoneNumber, regex, RegexOptions.None, TimeSpan.FromSeconds(RegexMatchTimeoutSpan)).Success)
            {
                throw new ValidationException(string.Format("Phone number does not match with regex '{0}'.", regex));
            }

            return phoneNumber;
        }
    }
}
