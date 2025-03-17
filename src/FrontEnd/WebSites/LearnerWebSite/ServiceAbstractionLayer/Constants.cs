// ***********************************************************************
// <copyright file="Constants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Collections.Generic;
using LessonType = Microsoft.Learning.Mlx.Models.LessonType;

namespace Microsoft.Learning.Mlx.SAL
{
    /// <summary>
    /// Class AppConstants.
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// The default organization identifier.
        /// </summary>
        public const int DefaultOrganizationId = 1;

        /// <summary>
        /// The default organization name.
        /// </summary>
        public const string DefaultOrganizationName = "Default";

        /// <summary>
        /// Upload Type video for Uploading files to azure storage.
        /// </summary>
        /// <value>Upload type value for videos</value>
        public const string UploadTypeVideo = "lesson";

        /// <summary>
        /// Upload Type Image for Uploading files to azure storage.
        /// </summary>
        /// <value>Upload type value for image</value>
        public const string UploadTypeImage = "image";

        /// <summary>
        /// Zip File Extration Directory.
        /// </summary>
        /// <value>Zip File Extraction Directory</value>
        public const string ZipFileExtractionDirectory = "extractedFiles";

        /// <summary>
        /// Entity Type Profile Picture for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Profile Picture</value>
        public const string EntityTypeProfilePicture = "profilePicture";

        /// <summary>
        /// Entity Type Organization for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Organization</value>
        public const string EntityTypeOrgLogo = "orgLogo";

        /// <summary>
        /// Entity Type logo of dimension 512X512 for Mobile screen for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Organization</value>
        public const string EntityTypeMobileLogo = "mobileLogo";

        /// <summary>
        /// Entity Type logo of dimension 192X192 for Mobile screen for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Organization</value>
        public const string EntityTypeMobileLogo192 = "mobileLogo192";

        /// <summary>
        /// Entityt type logo of dimension 180x180 for mobile screen for uploading files to azure storage
        /// </summary>
        public const string EntityTypeMobileLogo180 = "mobileLogo180";

        /// <summary>
        /// Entity Type logo of dimension 144X144 for Mobile screen for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Organization</value>
        public const string EntityTypeMobileLogo144 = "mobileLogo144";

        /// <summary>
        /// Entity Type logo of dimension 96X96 for Mobile screen for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Organization</value>
        public const string EntityTypeMobileLogo96 = "mobileLogo96";

        /// <summary>
        /// Entity Type logo of dimension 72X72 for Mobile screen for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Organization</value>
        public const string EntityTypeMobileLogo72 = "mobileLogo72";

        /// <summary>
        /// Entity Type Organization for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Organization</value>
        public const string EntityTypeOrgBanner = "orgBanner";

        /// <summary>
        /// Entity Type Course for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Course</value>
        public const string EntityTypeCourse = "Course";

        /// <summary>
        /// Entity Type College for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for College</value>
        public const string EntityTypeCollege = "College";

        /// <summary>
        /// Entity Type Learning Path for Uploading files to azure storage.
        /// </summary>
        /// <value>entity Type value for Learning Path</value>
        public const string EntityTypeLearningPath = "LearningPath";

        /// <summary>
        /// Entity Type CustomProfileFieldsOptions Path foruUploading files to azure storage.
        /// </summary>
        /// <value>Entity Type value for CustomProfileFieldsOptions Path</value>
        public const string CustomProfileFieldsOptionsPath = "Options";

        /// <summary>
        /// Length of the Search Query
        /// </summary>
        public const int MinimumSearchQueryLength = 3;

        /// <summary>
        /// Length of the Search Query
        /// </summary>
        public const int MaximumSearchQueryLength = 100;

        /// <summary>
        /// The upload type for regular lesson files
        /// </summary>
        public const string LessonUploadType = "lesson";

        /// <summary>
        /// The upload type for secure lesson files
        /// </summary>
        public const string SecureLessonUploadType = "securelesson";

        /// <summary>
        /// The upload type for scormm lesson files
        /// </summary>
        public const string ScormLessonUploadType = "scormLesson";

        /// <summary>
        /// The upload type for certificate files
        /// </summary>
        public const string CertificateUploadType = "Certificate";

        /// <summary>
        /// The upload type for custom profile fields
        /// </summary>
        public const string CustomProfileFieldUploadType = "CustomProfileFields";

        /// <summary>
        /// String to be shown for masked profile fields
        /// </summary>
        public static readonly string MaskedValue = "********";

        /// <summary>
        /// The entity mapping Dimensions dictionary
        /// </summary>
        /// <value>Dimensions dictionary map by entity type</value>
        public static readonly Dictionary<string, Dictionary<string, int>> EntityDimensionsDictionary = new Dictionary<string, Dictionary<string, int>>
        {
                { EntityTypeCollege, Commons.Constants.CourseImageSizes },
                { EntityTypeLearningPath, Commons.Constants.CourseImageSizes },
                { EntityTypeOrgBanner, Commons.Constants.BannerImageSizes },
                { EntityTypeOrgLogo, Commons.Constants.LogoImageSizes },
                { EntityTypeMobileLogo, Commons.Constants.MobileLogoImageSizes },
                { EntityTypeMobileLogo192, Commons.Constants.MobileLogo192ImageSizes },
                { EntityTypeMobileLogo180, Commons.Constants.MobileLogo180ImageSizes },
                { EntityTypeMobileLogo144, Commons.Constants.MobileLogo144ImageSizes },
                { EntityTypeMobileLogo96, Commons.Constants.MobileLogo96ImageSizes },
                { EntityTypeMobileLogo72, Commons.Constants.MobileLogo72ImageSizes },
                { EntityTypeCourse, Commons.Constants.CourseImageSizes },
                { EntityTypeProfilePicture, Commons.Constants.ProfilePictureImageSizes }
        };

        /// <summary>
        /// Field name for Email address
        /// </summary>
        public static readonly string EmailAddress = "EmailAddress";

        /// <summary>
        /// Field name for First Name
        /// </summary>
        public static readonly string FirstName = "FirstName";

        /// <summary>
        /// Field name for Last Name
        /// </summary>
        public static readonly string LastName = "LastName";

        /// <summary>
        /// Field name for Phone
        /// </summary>
        public static readonly string Phone = "Phone";

        /// <summary>
        /// Field name for Name
        /// </summary>
        public static readonly string Name = "Name";

        /// <summary>
        /// Profile field name for First Name
        /// </summary>
        public static readonly string ProfileFirstName = "First Name";

        /// <summary>
        /// Profile field name for Last Name
        /// </summary>
        public static readonly string ProfileLastName = "Last Name";

        /// <summary>
        /// Profile field name for Phone Number
        /// </summary>
        public static readonly string ProfilePhoneNumber = "Phone Number";

        /// <summary>
        /// Profile field name for Contact
        /// </summary>
        public static readonly string ProfileContact = "Contact";

        /// <summary>
        /// Profile field name for Email Address
        /// </summary>
        public static readonly string ProfileEmailAddress = "Email Address";

        /// <summary>
        /// Field name for Admin EmailID
        /// </summary>
        public static readonly string AdminEmailId = "AdminEmailId";

        /// <summary>
        /// Field name for Learner Name
        /// </summary>
        public static readonly string LearnerName = "LearnerName";

        /// <summary>
        /// Field name for Contact Info
        /// </summary>
        public static readonly string ContactInfo = "ContactInfo";

        /// <summary>
        /// Field name for NameOfUser
        /// </summary>
        public static readonly string NameOfUser = "NameOfUser";

        /// <summary>
        /// Field name for ContactOfUser
        /// </summary>
        public static readonly string ContactOfUser = "ContactOfUser";

        /// <summary>
        /// Field name for EmailOfuser
        /// </summary>
        public static readonly string EmailOfuser = "EmailOfUser";

        /// <summary>
        /// Set of Lesson types which corresponds to media files
        /// </summary>
        public static readonly HashSet<LessonType> MediaLessonTypes = new HashSet<LessonType>() { LessonType.Video, LessonType.Audio };

        /// <summary>
        /// Set of Lesson types which corresponds to document files
        /// </summary>
        public static readonly HashSet<LessonType> DocumentLessonTypes = new HashSet<LessonType>() { LessonType.Pptx, LessonType.Ppt, LessonType.Doc, LessonType.Docx, LessonType.Xls, LessonType.Xlsx, LessonType.Pdf, LessonType.Epub };

        /// <summary>
        /// List of doc types that can be indexed
        /// </summary>
        public static readonly HashSet<LessonType> IndexableDocumentTypes = new HashSet<LessonType>() { LessonType.Pptx, LessonType.Ppt, LessonType.Doc, LessonType.Docx, LessonType.Xls, LessonType.Xlsx, LessonType.Pdf, LessonType.Epub };

        /// <summary>
        /// List of keys that should be retrieved from doc index
        /// </summary>
        public static readonly List<string> DocIndexParameters = new List<string> { "id", "content", "metadata_storage_path", "metadata_storage_name" };

        /// <summary>
        /// Account ID key
        /// </summary>
        public static readonly string AccountId = "AccountId";

        /// <summary>
        /// Access Token Key
        /// </summary>
        public static readonly string AccessToken = "AccessToken";

        /// <summary>
        /// File name Key
        /// </summary>
        public static readonly string FileName = "FileName";

        /// <summary>
        /// Media Url Key
        /// </summary>
        public static readonly string MediaUrl = "MediaUrl";

        /// <summary>
        /// Language Code Key
        /// </summary>
        public static readonly string LangCode = "LangCode";

        /// <summary>
        /// Max Tokens limit for OpenAI Text Summarization API
        /// </summary>
        public static readonly int MaxTokensForOpenAISummarization = 700;

        /// <summary>
        /// Input token size size for OpenAI's Text Summarization API
        /// </summary>
        public static readonly int OpenAISummarizationInputTokenSize = 2800;

        /// <summary>
        /// Contributor Account Type
        /// </summary>
        public static readonly string Contributor = "Contributor";

        /// <summary>
        /// Account Key
        /// </summary>
        public static readonly string Account = "Account";

        /// <summary>
        /// Name of the Text Davinci 003 Model of OpenAI
        /// </summary>
        public static readonly string TextDavinci003Model = "text-davinci-003";
    }
}