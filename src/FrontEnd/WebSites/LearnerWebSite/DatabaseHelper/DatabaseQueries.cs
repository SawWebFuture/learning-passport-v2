//-------------------------------------------------------------------------------------
// <copyright file="DatabaseQueries.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace DatabaseHelper
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Database Queries constants class
    /// </summary>
    public static class DatabaseQueries
    {
        /// <summary>
        /// Gets or sets the insert organization SQL query
        /// </summary>
        public static string InsertOrganizationQuery = @"INSERT INTO MSLCatalog.Organization (OrganizationName, Logo, CreateDateTime, ChangeDateTime, CreatedBy, UpdatedBy)" +
                       " OUTPUT INSERTED.OrganizationID" +
                       " VALUES (@OrganizationName, @Logo, @CreateDateTime, @ChangeDateTime, @CreatedBy, @UpdatedBy)";

        /// <summary>
        /// Gets or sets the delete organization SQL query
        /// </summary>
        public static string DeleteOrganizationQuery = @"DELETE FROM MSLCatalog.Organization where OrganizationID = @OrganizationID";

        /// <summary>
        /// Gets or sets the get offers under organization SQL query
        /// </summary>
        public static string GetOffersUnderOrganization = @"SELECT OfferId from MSLCatalog.Subscription where OrganizationId = @OrganizationId";

        /// <summary>
        /// Gets or sets the delete organization offer mapping SQL query
        /// </summary>
        public static string DeleteOrganizationOfferMapping = @"DELETE FROM MSLCatalog.Subscription where OrganizationId = @OrganizationId";

        /// <summary>
        /// Gets or sets the delete single offer to organization mapping SQL query
        /// </summary>
        public static string DeleteSingleOfferToOrganizationMapping = @"DELETE FROM MSLCatalog.Subscription where OfferID = @OfferID";

        /// <summary>
        /// Gets or sets the insert offer SQL query
        /// </summary>
        public static string InsertOfferQuery = @"INSERT INTO MSLCatalog.Offer (OfferName, CreateDateTime, ChangeDateTime, CreatedBy, UpdatedBy, Logo)" +
        " OUTPUT INSERTED.OfferID" +
        " VALUES (@OfferName, @CreateDateTime, @ChangeDateTime, @CreatedBy, @UpdatedBy, @Logo)";

        /// <summary>
        /// Gets or sets the delete offer query
        /// </summary>
        public static string DeleteOfferQuery = @"DELETE FROM MSLCatalog.Offer where OfferID = @OfferID";

        /// <summary>
        /// Gets or sets the get products under offer query
        /// </summary>
        public static string GetProductsUnderOffer = @"SELECT ProductID from MSLCatalog.OfferProduct where OfferID = @OfferID";

        /// <summary>
        /// Gets or sets the delete offer product mapping query
        /// </summary>
        public static string DeleteOfferProductMapping = @"DELETE FROM MSLCatalog.OfferProduct where OfferID = @OfferID";

        /// <summary>
        /// Gets or sets the delete single product to offer mapping query
        /// </summary>
        public static string DeleteSingleProductOfferMapping = @"DELETE FROM MSLCatalog.OfferProduct where ProductID = @ProductID";

        /// <summary>
        /// Gets or sets the insert offer to Organization mapping SQL query
        /// </summary>
        public static string InsertOfferToOrganizationMappingQuery = @"INSERT INTO MSLCatalog.Subscription (SubscriptionName, CreateDateTime, ChangeDateTime, CreatedBy, UpdatedBy, OrganizationID, OfferID)" +
                " VALUES (@SubscriptionName, @CreateDateTime, @ChangeDateTime, @CreatedBy, @UpdatedBy, @OrganizationID, @OfferID)";

        /// <summary>
        /// Gets or sets the insert product SQL query
        /// </summary>
        public static string InsertProductQuery = @"INSERT INTO MSLCatalog.Product (ProductName, CreateDateTime, ChangeDateTime, CreatedBy, UpdatedBy, ProductDesc,  CourseImage, ProductTypeID)" +
                " OUTPUT INSERTED.ProductID" +
                " VALUES (@ProductName, @CreateDateTime, @ChangeDateTime, @CreatedBy, @UpdatedBy, @ProductDesc, @CourseImage, @ProductTypeID)";

        /// <summary>
        /// Gets or sets the delete product query
        /// </summary>
        public static string DeleteProductQuery = @"DELETE FROM MSLCatalog.Product where ProductID = @ProductID";

        /// <summary>
        /// Gets or sets the insert offer to product mapping SQL query
        /// </summary>
        public static string InsertOfferProductQuery = @"INSERT INTO MSLCatalog.OfferProduct (OfferID, ProductID, CreateDateTime, ChangeDateTime, CreatedBy, UpdatedBy)" +
                " VALUES (@OfferID, @ProductID, @CreateDateTime, @ChangeDateTime, @CreatedBy, @UpdatedBy)";

        /// <summary>
        /// Gets or sets the insert course SQL query
        /// </summary>
        public static string InsertCourseQuery = @"INSERT INTO MSLCatalog.Course (CourseID, CourseName, Description, CourseRegistrationFlow, CreateDateTime, ChangeDateTime, CreatedBy, UpdatedBy, CourseStatusID, CourseIconFileURL)" +
                " VALUES (@CourseID, @CourseName, @Description, @CourseRegistrationFlow, @CreateDateTime, @ChangeDateTime, @CreatedBy, @UpdatedBy, 6,@CourseIconFileURL)";

        /// <summary>
        /// Gets or sets the delete course query
        /// </summary>
        public static string DeleteCourseQuery = @"DELETE FROM MSLCatalog.Course where CourseID = @CourseID";

        /// <summary>
        /// Gets or sets the delete course item query
        /// </summary>
        public static string DeleteCourseItemsQuery = @"DELETE FROM MSLCatalog.CourseItems where CourseItemId = @CourseItemId";

        /// <summary>
        /// Gets or sets the insert user to course SQL query
        /// </summary>
        public static string InsertUserToCourseQuery = @"INSERT INTO MSLCatalog.CourseUsers (CourseId, UserId, CreatedDate, CreatedBy)" +
                " VALUES (@CourseId, @UserId, @CreatedDate, @CreatedBy)";

        /// <summary>
        /// Gets or sets the delete course user mapping query
        /// </summary>
        public static string DeleteCourseUserMappingQuery = @"DELETE FROM MSLCatalog.CourseUsers where CourseId = @CourseId and UserId = @UserId";

        /// <summary>
        /// Gets or sets the delete course user mapping query
        /// </summary>
        public static string SelectCourseUserMappingQuery = @"SELECT * FROM MSLCatalog.CourseUsers where CourseId = @CourseId and UserId = @UserId";
    }
}
