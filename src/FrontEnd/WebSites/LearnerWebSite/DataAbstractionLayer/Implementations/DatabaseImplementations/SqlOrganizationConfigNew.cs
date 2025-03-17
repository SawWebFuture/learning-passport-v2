// <copyright file="SqlOrganizationConfigNew.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System.Data.Entity.Core.Objects;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL implementation for OrganizationConfigNew schema. It join the data from Organization schema also.
    /// </summary>
    public class SqlOrganizationConfigNew : SqlCommonTask, IDBOrganizationConfigNew
    {
        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOrganizationConfig"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlOrganizationConfigNew(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.Init(null, connectionTimeout);
        }

        /// <inheritdoc/>
        public async Task<OrganizationConfigNew> GetAsync(int orgId)
        {
            return await this.DbContext.OrganizationConfigNew.FindAsync(orgId);
        }

        /// <inheritdoc/>
        public async Task<OrganizationConfigNew> AddAsync(OrganizationConfigNew orgConfig)
        {
            var result = this.DbContext.OrganizationConfigNew.Add(orgConfig);
            await this.DbContext.SaveChangesAsync();
            return result;
        }

        /// <inheritdoc/>
        public async Task<OrganizationConfigNew> UpdateCustomProfileFieldsAsync(int orgId, string customProfileFields)
        {
            var orgConfig = await this.GetAsync(orgId);

            if (orgConfig == null)
            {
                return await this.AddAsync(new OrganizationConfigNew() { OrganizationID = orgId, CustomProfileFieldsV3 = customProfileFields });
            }

            orgConfig.CustomProfileFieldsV3 = customProfileFields;

            await this.DbContext.SaveChangesAsync();

            return orgConfig;
        }

        /// <inheritdoc/>
        public void CreateCustomerProfileFieldMappingIdSequence(int nextMappingId)
        {
            this.DbContext.spCustomProfileFieldMappingIDSequence(nextMappingId);
        }

        /// <inheritdoc/>
        public int GetNextMappingId()
        {
            ObjectParameter nextMappingID = new ObjectParameter("nextMappingId", typeof(int));
            this.DbContext.spGetCustomProfileFieldMappingID(nextMappingID);
            return (int)nextMappingID.Value;
        }
    }
}
