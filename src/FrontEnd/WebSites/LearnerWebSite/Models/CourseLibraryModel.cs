// <copyright file="CourseLibraryModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Common Model class.
    /// </summary>
    public class CourseLibraryModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier.
        /// </summary>
        /// <value>The parent identifier.</value>
        public int ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Parent Name.
        /// </summary>
        /// <value>The Parent Name.</value>
        public string ParentName { get; set; }

        /// <summary>
        /// Gets or sets the localized parent names.
        /// </summary>
        /// <value>
        /// The localized parent names.
        /// </value>
        public string LocalizedParentNames { get; set; }

        /// <summary>
        /// Gets or sets the default language code.
        /// </summary>
        /// <value>
        /// The default language code.
        /// </value>
        public string ParentDefaultLanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the Parent description.
        /// </summary>
        /// <value>
        /// The Parent description.
        /// </value>
        public string ParentDescription { get; set; }

        /// <summary>
        /// Gets or sets the Parent logo.
        /// </summary>
        /// <value>
        /// The Parent logo.
        /// </value>
        public string ParentLogo { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the logo.
        /// </summary>
        /// <value>
        /// The logo.
        /// </value>
        public string Logo { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id of course.
        /// </summary>
        /// <value>The parent course Id of course</value>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the content language of course.
        /// </summary>
        /// <value>The content language of course</value>
        public int ContentLanguage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is registered.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is registered; otherwise, <c>false</c>.
        /// </value>
        public string IsRegistered { get; set; }

        /// <summary>
        /// Gets or sets the Enrollment Type.
        /// </summary>
        /// <value>
        /// The Enrollment Type.
        /// </value>
        public byte EnrollmentType { get; set; }

        /// <summary>
        /// Gets or sets the number of child items
        /// </summary>
        /// <value>
        /// Number of course items in the course
        /// </value>
        public int ChildCount { get; set; }

        /// <summary>
        /// Gets or sets The Import content type, this indicates if course is imported from the external content provider or not, if yes 
        /// then which content provider.
        /// </summary>
        /// <value>
        /// Import content type
        /// </value>
        public int ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets The Import content URL, if course is imported from the external content provider and content provider 
        /// supports course URL then this field will be populated for the course.
        /// </summary>
        /// <value>
        /// Import content URL.
        /// </value>
        public string ImportContentURL { get; set; }

        /// <summary>
        /// Overridden equals method for object comparison.
        /// </summary>
        /// <param name="obj">The second object.</param>
        /// <returns>Returns true if both the object are equal</returns>
        public override bool Equals(object obj)
        {
            var model = obj as CommonModel;
            return model != null && this.CourseId == model.Id;
        }

        /// <summary>
        /// Overridden HashCode method for object comparison.
        /// </summary>
        /// <returns>Returns the hash code of the object</returns>
        public override int GetHashCode()
        {
            return this.CourseId.GetHashCode();
        }
    }
}
