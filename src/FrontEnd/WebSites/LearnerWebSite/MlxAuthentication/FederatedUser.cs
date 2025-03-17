// ***********************************************************************
// <copyright file="FederatedUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.Auth
{
    using System;
    using System.Collections.Generic;
    using System.Security.Claims;

    /// <summary>
    /// Class FederatedUser.
    /// </summary>
    public class FederatedUser
    {
        #region Private variables

        #region string variables

        /// <summary>
        /// The private personal identifier
        /// </summary>
        private string privatePersonalIdentifier;

        /// <summary>
        /// The unique identifier
        /// </summary>
        private string uniqueIdentifier;

        /// <summary>
        /// The country
        /// </summary>
        private string country;

        /// <summary>
        /// The fedIDP
        /// </summary>
        private string fedIDP;

        /// <summary>
        /// The organization name
        /// </summary>
        private string organizationName;

        /// <summary>
        /// The access token
        /// </summary>
        private string accessToken;

        #endregion string variables

        #region collection variables

        /// <summary>
        /// The additional claims
        /// </summary>
        private Dictionary<string, string> additionalClaims;

        /// <summary>
        /// The unwrapped claims
        /// </summary>
        private List<Claim> unwrappedClaims;

        /// <summary>
        /// The applied rule stack
        /// </summary>
        private Stack<AppliedRule> appliedRuleStack = new Stack<AppliedRule>();

        #endregion collection variables

        #endregion Private variables

        #region Properties

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>The first name.</value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>The last name.</value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>The email.</value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the profile image.
        /// </summary>
        /// <value>The profile image.</value>
        public string ProfileImage { get; set; }

        /// <summary>
        /// Gets or sets the User ObjectID.
        /// </summary>
        /// <value>The Object ID.</value>
        public string ObjectID { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        /// <value>
        /// The tenant identifier.
        /// </value>
        public string TenantId { get; set; }

        /// <summary>
        /// Gets the private personal identifier.
        /// </summary>
        /// <value>The private personal identifier.</value>
        public string PrivatePersonalIdentifier
        {
            get
            {
                return this.privatePersonalIdentifier;
            }

            internal set
            {
                this.privatePersonalIdentifier = value;
            }
        }

        /// <summary>
        /// Gets the access token.
        /// </summary>
        /// <value>The access token.</value>
        public string AccessToken
        {
            get
            {
                return this.accessToken;
            }

            internal set
            {
                this.accessToken = value;
            }
        }

        /// <summary>
        /// Gets the unique identifier.
        /// </summary>
        /// <value>The unique identifier.</value>
        public string UniqueIdentifier
        {
            get
            {
                return this.uniqueIdentifier;
            }

            internal set
            {
                this.uniqueIdentifier = value;
            }
        }

        /// <summary>
        /// Gets the country.
        /// </summary>
        /// <value>The country.</value>
        public string Country
        {
            get
            {
                return this.country;
            }

            internal set
            {
                this.country = value;
            }
        }

        /// <summary>
        /// Gets the fed IDP.
        /// </summary>
        /// <value>The fed IDP.</value>
        public string FedIDP
        {
            get
            {
                return this.fedIDP;
            }

            internal set
            {
                this.fedIDP = value;
            }
        }

        /// <summary>
        /// Gets or sets the fed WHR IDP.
        /// </summary>
        /// <value>The fed WHR IDP.</value>
        public string FedWhrIdp { get; set; }

        /// <summary>
        /// Gets the name of the organization.
        /// </summary>
        /// <value>The name of the organization.</value>
        public string OrganizationName
        {
            get
            {
                return this.organizationName;
            }

            internal set
            {
                this.organizationName = value;
            }
        }

        /// <summary>
        /// Gets the additional claims.
        /// </summary>
        /// <value>The additional claims.</value>
        public Dictionary<string, string> AdditionalClaims
        {
            get
            {
                return this.additionalClaims;
            }

            internal set
            {
                this.additionalClaims = value;
            }
        }

        /// <summary>
        /// Gets the unwrapped claims.
        /// </summary>
        /// <value>The unwrapped claims.</value>
        public List<Claim> UnwrappedClaims
        {
            get
            {
                return this.unwrappedClaims;
            }

            internal set
            {
                this.unwrappedClaims = value;
            }
        }

        /// <summary>
        /// Gets the applied rule stack.
        /// </summary>
        /// <value>The applied rule stack.</value>
        public Stack<AppliedRule> AppliedRuleStack
        {
            get
            {
                return this.appliedRuleStack;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is o365 login.
        /// </summary>
        /// <value><c>true</c> if this instance is o365 login; otherwise, <c>false</c>.</value>
        public bool IsO365Login
        {
            get
            {
                return !string.IsNullOrWhiteSpace(this.FedIDP) && this.FedIDP.Equals("O365", StringComparison.OrdinalIgnoreCase);
            }
        }

        #endregion Properites

        #region Methods

        /// <summary>
        /// This method helps to modify the claim properties using a custom rule implementation.
        /// one rule can be processed by this method
        /// </summary>
        /// <param name="rule">The rule.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool ApplyRule(ICustomClaimRule rule)
        {
            FederatedUserUpdate beforeObject = this.GetFedUserUpdateObject();
            FederatedUserUpdate updateObject = this.GetFedUserUpdateObject();

            AppliedRule ruleApplied = new AppliedRule(rule, beforeObject, updateObject);

            if (rule.ProcessRule(updateObject))
            {
                this.UpdateThisObject(updateObject);
                ruleApplied.AfterUpdate = updateObject;
                this.appliedRuleStack.Push(ruleApplied);
            }

            return true;
        }

        /// <summary>
        /// Applies the rule.
        /// </summary>
        /// <param name="rules">The rules.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        /// <exception cref="System.Exception">One or more rules failed to apply on federated user object</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes", Justification = "Justified")]
        public bool ApplyRule(List<ICustomClaimRule> rules)
        {
            bool retVal = false;

            foreach (ICustomClaimRule rule in rules)
            {
                retVal = this.ApplyRule(rule);
                if (!retVal)
                {
                    throw new Exception("One or more rules failed to apply on federated user object");
                }
            }

            return retVal;
        }

        /// <summary>
        /// Gets the fed user update object.
        /// </summary>
        /// <returns>Federated User Update.</returns>
        private FederatedUserUpdate GetFedUserUpdateObject()
        {
            FederatedUserUpdate fedUpdate = new FederatedUserUpdate();

            fedUpdate.FirstName = this.FirstName;
            fedUpdate.LastName = this.LastName;
            fedUpdate.Email = this.Email;
            fedUpdate.OrganizationName = this.OrganizationName;
            fedUpdate.PrivatePersonalIdentifier = this.PrivatePersonalIdentifier;
            fedUpdate.UniqueIdentifier = this.UniqueIdentifier;
            fedUpdate.Country = this.Country;
            fedUpdate.AdditionalClaims = this.AdditionalClaims;
            fedUpdate.FedIDP = this.FedIDP;
            fedUpdate.AccessToken = this.AccessToken;
            fedUpdate.ProfileImage = this.ProfileImage;
            return fedUpdate;
        }

        /// <summary>
        /// This method updates the FederateUser with the values given by Apply rule process.
        /// </summary>
        /// <param name="fedUpdate">The fed update.</param>
        private void UpdateThisObject(FederatedUserUpdate fedUpdate)
        {
            this.FirstName = fedUpdate.FirstName;
            this.LastName = fedUpdate.LastName;
            this.Email = fedUpdate.Email;
            this.OrganizationName = fedUpdate.OrganizationName;
            this.UniqueIdentifier = fedUpdate.UniqueIdentifier;
            this.Country = fedUpdate.Country;
            this.ProfileImage = fedUpdate.ProfileImage;
            this.AdditionalClaims = fedUpdate.AdditionalClaims;
        }

        #endregion Methods
    }

    /// <summary>
    /// Class AppliedRule.
    /// </summary>
    public class AppliedRule
    {
        /// <summary>
        /// The rule object
        /// </summary>
        private ICustomClaimRule ruleObject;

        /// <summary>
        /// The before update object
        /// </summary>
        private FederatedUserUpdate beforeUpdateObject;

        /// <summary>
        /// The after update object
        /// </summary>
        private FederatedUserUpdate afterupdateObject;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppliedRule"/> class.
        /// </summary>
        /// <param name="customRule">The custom rule.</param>
        /// <param name="beforeUpdate">The before update.</param>
        /// <param name="afterUpdate">The after update.</param>
        internal AppliedRule(ICustomClaimRule customRule, FederatedUserUpdate beforeUpdate, FederatedUserUpdate afterUpdate)
        {
            this.RuleObject = customRule;
            this.BeforeUpdate = beforeUpdate;
            this.AfterUpdate = afterUpdate;
        }

        /// <summary>
        /// Gets the rule object.
        /// </summary>
        /// <value>The rule object.</value>
        public ICustomClaimRule RuleObject
        {
            get
            {
                return this.ruleObject;
            }

            internal set
            {
                this.ruleObject = value;
            }
        }

        /// <summary>
        /// Gets the before update.
        /// </summary>
        /// <value>The before update.</value>
        public FederatedUserUpdate BeforeUpdate
        {
            get
            {
                return this.beforeUpdateObject;
            }

            internal set
            {
                this.beforeUpdateObject = value;
            }
        }

        /// <summary>
        /// Gets the after update.
        /// </summary>
        /// <value>The after update.</value>
        public FederatedUserUpdate AfterUpdate
        {
            get
            {
                return this.afterupdateObject;
            }

            internal set
            {
                this.afterupdateObject = value;
            }
        }
    }

    /// <summary>
    /// Class FederatedUserUpdate.
    /// </summary>
    public class FederatedUserUpdate
    {
        #region Private variables

        #region string variables

        /// <summary>
        /// The first name
        /// </summary>
        private string firstName;

        /// <summary>
        /// The last name
        /// </summary>
        private string lastName;

        /// <summary>
        /// The email
        /// </summary>
        private string email;

        /// <summary>
        /// The private personal identifier
        /// </summary>
        private string privatePersonalIdentifier;

        /// <summary>
        /// The unique identifier
        /// </summary>
        private string uniqueIdentifier;

        /// <summary>
        /// The country
        /// </summary>
        private string country;

        /// <summary>
        /// The fedIDP
        /// </summary>
        private string fedIDP;

        /// <summary>
        /// The organization name
        /// </summary>
        private string organizationName;

        /// <summary>
        /// The access token
        /// </summary>
        private string accessToken;

        /// <summary>
        /// The profile image
        /// </summary>
        private string profileImage;

        #endregion string variables

        #region collection variables

        /// <summary>
        /// The additional claims
        /// </summary>
        private Dictionary<string, string> additionalClaims;

        #endregion collection variables

        #endregion Private variables

        #region Properties

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>The first name.</value>
        public string FirstName
        {
            get
            {
                return this.firstName;
            }

            set
            {
                this.firstName = value;
            }
        }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>The last name.</value>
        public string LastName
        {
            get
            {
                return this.lastName;
            }

            set
            {
                this.lastName = value;
            }
        }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>The email.</value>
        public string Email
        {
            get
            {
                return this.email;
            }

            set
            {
                this.email = value;
            }
        }

        /// <summary>
        /// Gets or sets the profile image.
        /// </summary>
        /// <value>The profile image.</value>
        public string ProfileImage
        {
            get
            {
                return this.profileImage;
            }

            set
            {
                this.profileImage = value;
            }
        }

        /// <summary>
        /// Gets the access token.
        /// </summary>
        /// <value>The access token.</value>
        public string AccessToken
        {
            get
            {
                return this.accessToken;
            }

            internal set
            {
                this.accessToken = value;
            }
        }

        /// <summary>
        /// Gets the private personal identifier.
        /// </summary>
        /// <value>The private personal identifier.</value>
        public string PrivatePersonalIdentifier
        {
            get
            {
                return this.privatePersonalIdentifier;
            }

            internal set
            {
                this.privatePersonalIdentifier = value;
            }
        }

        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>The unique identifier.</value>
        public string UniqueIdentifier
        {
            get
            {
                return this.uniqueIdentifier;
            }

            set
            {
                this.uniqueIdentifier = value;
            }
        }

        /// <summary>
        /// Gets or sets the country.
        /// </summary>
        /// <value>The country.</value>
        public string Country
        {
            get
            {
                return this.country;
            }

            set
            {
                this.country = value;
            }
        }

        /// <summary>
        /// Gets the fed IDP.
        /// </summary>
        /// <value>The fed IDP.</value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "IDP", Justification = "Justified")]
        public string FedIDP
        {
            get
            {
                return this.fedIDP;
            }

            internal set
            {
                this.fedIDP = value;
            }
        }

        /// <summary>
        /// Gets or sets the name of the organization.
        /// </summary>
        /// <value>The name of the organization.</value>
        public string OrganizationName
        {
            get
            {
                return this.organizationName;
            }

            set
            {
                this.organizationName = value;
            }
        }

        /// <summary>
        /// Gets or sets the additional claims.
        /// </summary>
        /// <value>The additional claims.</value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Justified")]
        public Dictionary<string, string> AdditionalClaims
        {
            get
            {
                return this.additionalClaims;
            }

            set
            {
                this.additionalClaims = value;
            }
        }

        #endregion Properites
    }
}
