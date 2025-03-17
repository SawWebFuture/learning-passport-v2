// ***********************************************************************
// <copyright file="TestConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace MlxLearningWebSite.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Security.Cryptography;
    using System.Security.Cryptography.X509Certificates;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.Users;

    using MlxLearningWebSite.Tests.Database;

    using Newtonsoft.Json;

    using rm.Trie;

    /// <summary>
    /// Constants file.
    /// </summary>
    public static class TestConstants
    {
        /// <summary>
        /// Registration status registered.
        /// </summary>
        public const string Registered = "Registered";

        /// <summary>
        /// Hundred Percent Completion Percentage.
        /// </summary>
        public const int HundredPercentCompletion = 100;

        /// <summary>
        /// Default Organization Id
        /// </summary>
        public const int DefaultOrganizationId = 1;

        /// <summary>
        /// Default Organization name.
        /// </summary>
        public const string DefaultOrganizationName = "Default";

        /// <summary>
        /// Test Organization Id
        /// </summary>
        public const int TestOrganizationId = 2;

        /// <summary>
        /// Sample email.
        /// </summary>
        public const string TestEmail1 = "janedoe@gmail.com";

        /// <summary>
        /// Sample email.
        /// </summary>
        public const string TestEmail2 = "doejane@gmail.com";

        /// <summary>
        /// Sample phone contact
        /// </summary>
        public const string TestPhoneContact = "+91 9999999999";

        /// <summary>
        /// Sample name.
        /// </summary>
        public const string TestName = "Jane Doe";

        /// <summary>
        /// Test Search Service Key
        /// </summary>
        public const string TestSearchAdminApiKey = "dummysearchadminapikey";

        /// <summary>
        /// Test Search Service Key
        /// </summary>
        public const string TestSearchServiceName = "dummysearchservicename";

        /// <summary>
        /// Test storage account name
        /// </summary>
        public const string TestStorageAccountName = "dummystorageaccountname";

        /// <summary>
        /// Test media services account name
        /// </summary>
        public const string TestMediaServicesAccountName = "dummymediaservicesaccountname";

        /// <summary>
        /// Test storage account name
        /// </summary>
        public const string TestStorageAccountKey = "dummyKey";

        /// <summary>
        /// Sample Organization name.
        /// </summary>
        public const string TestOrganizationName = "SampleOrganization";

        /// <summary>
        /// Sample Learning path Identifier.
        /// </summary>
        public const int TestLearningPathId = 1;

        /// <summary>
        /// Sample Group Identifier.
        /// </summary>
        public const int TestGroupId = 1;

        /// <summary>
        /// Sample Learning path User Count.
        /// </summary>
        public const int TestLearningPathUserCount = 3;

        /// <summary>
        /// Sample value for page skipping.
        /// </summary>
        public const int TestSkipPage = 0;

        /// <summary>
        /// Sample page size.
        /// </summary>
        public const int TestPageSize = 10;

        /// <summary>
        /// Sample user search term.
        /// </summary>
        public const string TestUserSearchTerm = "Jane";

        /// <summary>
        /// Sample priority for learning path.
        /// </summary>
        public const string LearningPathPriority = "Required";

        /// <summary>
        /// Sample percentage for learning path.
        /// </summary>
        public const double LearningPathCompletionPercentage = 50.0;

        /// <summary>
        /// integer value of Required priority.
        /// </summary>
        public const int RequiredPriority = 3;

        /// <summary>
        /// integer value of Optional priority.
        /// </summary>
        public const int OptionalPriority = 1;

        /// <summary>
        /// The context current user
        /// </summary>
        public const string ContextCurrentUser = "ContextCurrentUser";

        /// <summary>
        /// The sample smart group rule
        /// </summary>
        public const string TestSmartGroupRule = "{\"Query\":[{\"Field\":\"Dropdown\",\"FieldKey\":\"118\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"DD01\"]}}],\"QueryOp\":\"and\"}";

        /// <summary>
        /// The sample profile field Config
        /// </summary>
        public const string TestCustomProfileFieldConfig = "[{\"defaultValue\":null,\"validationLogic\":[{\"regex\":\"^[0-9]*$\",\"errorMessage\":[{\"languageCode\":\"en-US\",\"description\":\"Onlynumbersaresupported.\",\"value\":\"Invalidnumber.\"}],\"associationValue\":null}],\"mappingId\":117,\"name\":[{\"languageCode\":\"en-US\",\"value\":\"Textfield\",\"isDefault\":true}],\"type\":\"TextfieldType\",\"displayOrder\":6,\"editable\":true,\"mandatory\":false,\"hidden\":false},{\"defaultValue\":null,\"possibleValuesFileUri\":null,\"possibleValues\":[{\"value\":\"DD01\",\"associationValue\":null},{\"value\":\"DD02\",\"associationValue\":null},{\"value\":\"DD03\",\"associationValue\":null},{\"value\":\"DD04\",\"associationValue\":null}],\"mappingId\":118,\"name\":[{\"languageCode\":\"en-US\",\"value\":\"Dropdown\",\"isDefault\":true}],\"type\":\"DropdownType\",\"displayOrder\":7,\"editable\":true,\"mandatory\":false,\"hidden\":false},{\"defaultValues\":null,\"possibleValuesFileUri\":null,\"possibleValues\":[{\"value\":\"MS01\",\"associationValue\":null},{\"value\":\"MS02\",\"associationValue\":null},{\"value\":\"MS03\",\"associationValue\":null},{\"value\":\"MS04\",\"associationValue\":null}],\"mappingId\":119,\"name\":[{\"languageCode\":\"en-US\",\"value\":\"Multiselect\",\"isDefault\":true}],\"type\":\"MultiselectType\",\"displayOrder\":8,\"editable\":true,\"mandatory\":false,\"hidden\":false}]";

        /// <summary>
        /// The sample custom profile field value for a user
        /// </summary>
        public const string TestUserCustomProfileFieldValue = "{\"100\":\"AdminNew\",\"102\":\"[\\\"JavaScript\\\",\\\"PHP\\\",\\\"ReactJS\\\"]\",\"2\":\"A\",\"7\":null,\"8\":\"Noida\",\"106\":null,\"107\":null,\"1\":\"Optionalfield\",\"3\":null,\"4\":null,\"5\":null,\"6\":null,\"109\":\"DD01\",\"117\":null,\"118\":\"DD01\",\"119\":null}";

        /// <summary>
        /// Test object representing a sample Version Model.
        /// </summary>
        public static readonly VersionModel TestVersionModel = new VersionModel()
        {
            Version = "1.7.7",
            AppVersion = "2019-04-01 11:06:24Z",
            DatabaseVersion = "2021-02-15 03:09:44Z",
            DatabaseBuildDate = "_DATABASE_BUILD_DATE_",
            PackageBuildDate = "2021-07-16 19:03:03Z",
            VideoCertificateVersion = new VideoCertificate()
            {
                Id = "https://samplekeyvault.vault.azure.ne/certificatesampleselfsignedcert",
                KeyId = "https://samplekeyvault.vault.azure.net/keysdevsangamselfsignedcert",
                SecretId = "https://samplekeyvault.vault.azure.net/secretssampleselfsignedcert"
            }
        };

        /// <summary>
        /// Sample Organization Config.
        /// </summary>
        public static OrganizationConfig GetSampleOrganizationConfig()
        {
            return new OrganizationConfig()
            {
                OrganizationID = 1,
                OrganizationCode = "basedomain",
                Settings = "{\"Whitelist\":false,\"AppTitle\":\"Training Portal MS\",\"BannerBgImage\":\"{ContentEndpoint}images18kArt_nz6vv.png\",\"BannerTitle\":\"Welcome To Microsoft Community Training\",\"LogoUrl\":\"{ContentEndpoint}images1Microsoftlogo_n77k1.png\",\"OrganizationName\":\"DEFAULT\",\"FooterTitle\":\"Microsoft Powered LMS - Azure\",\"FooterText\":\"Azure powered LMS for the next billion learners.\",\"PrimaryColourTheme\":\"#480080\",\"PrivacyTerms\":\"\",\"LanguagesEnabled\":\"en-US;sq-AL;ar-BH;id-ID;bn-IN;zh-CN;nl;fi;fr-FR;hi-IN;it-IT;ja-JP;km-KH;ku-Arab;lo-LA;lt-LT;ms-MY;pt-BR;tg-Cyrl-TJ;te-IN;tt-TT;th;uk-UA;uz-UZ\",\"CertificateTemplateURL\":\"\",\"CertificateTemplateConfig\":{\"URL\":\"{ContentEndpoint}certificatetemplatestawarcert_rz5jb.pdf\",\"Language\":\"en-US\"},\"RestrictedGroup\":false}",
                Idp = "1",
                CustomProfileFields = "[{\"Type\":1,\"Hidden\":false,\"DisplayOrder\":6,\"Name\":\"City\",\"Editable\":true,\"Mandatory\":true,\"PossibleValues\":[\"Hyderabad\",\"Mumbai\",\"Bengaluru\",\"Delhi\"],\"ValidationLogic\":\"\",\"MappingId\":20,\"Value\":null},{\"Type\":1,\"Hidden\":false,\"DisplayOrder\":7,\"Name\":\"Color\",\"Editable\":true,\"Mandatory\":true,\"PossibleValues\":[\"Red\",\"Yellow\",\"Green\",\"Blue\"],\"ValidationLogic\":\"\",\"MappingId\":21,\"Value\":null},{\"Type\":1,\"Hidden\":false,\"DisplayOrder\":8,\"Name\":\"Model\",\"Editable\":true,\"Mandatory\":true,\"PossibleValues\":[\"1\",\"2\",\"3\",\"4\"],\"ValidationLogic\":\"\",\"MappingId\":22,\"Value\":null},{\"Type\":0,\"Hidden\":false,\"DisplayOrder\":9,\"Name\":\"Interests\",\"Editable\":true,\"Mandatory\":false,\"PossibleValues\":null,\"ValidationLogic\":\"\",\"MappingId\":23,\"Value\":null},{\"Type\":2,\"Hidden\":false,\"DisplayOrder\":10,\"Name\":\"Skills\",\"Editable\":true,\"Mandatory\":false,\"PossibleValues\":[\"JavaScript\",\"PHP\",\"ReactJS\",\"NodeJS\"],\"ValidationLogic\":\"\",\"MappingId\":24,\"Value\":null},{\"Type\":1,\"Hidden\":false,\"DisplayOrder\":11,\"Name\":\"Country\",\"Editable\":true,\"Mandatory\":true,\"PossibleValues\":[\"India\",\"US\",\"China\",\"Other\"],\"ValidationLogic\":\"\",\"MappingId\":25,\"Value\":null},{\"Type\":2,\"Hidden\":false,\"DisplayOrder\":12,\"Name\":\"Skill\",\"Editable\":true,\"Mandatory\":true,\"PossibleValues\":[\"UI\",\"Database\",\"Testing\",\"Design\"],\"ValidationLogic\":\"\",\"MappingId\":26,\"Value\":null}]",
                Version = JsonConvert.SerializeObject(TestVersionModel)
            };
        }

        /// <summary>
        /// Sample First Name Db Profile Field.
        /// </summary>
        public static DBProfileField GetFirstNameProfileField()
        {
            return new DBProfileField()
            {
                Type = ProfileFieldType.String,
                Hidden = false,
                DisplayOrder = 1,
                Name = "First Name",
                Editable = true,
                Mandatory = true,
                PossibleValues = null,
                ValidationLogic = string.Empty,
                MappingId = -1,
                Value = null
            };
        }

        /// <summary>
        /// Sample Last Name Db Profile Field.
        /// </summary>
        public static DBProfileField GetLastNameProfileField()
        {
            return new DBProfileField()
            {
                Type = ProfileFieldType.String,
                Hidden = false,
                DisplayOrder = 2,
                Name = "Last Name",
                Editable = true,
                Mandatory = true,
                PossibleValues = null,
                ValidationLogic = string.Empty,
                MappingId = -2,
                Value = null
            };
        }

        /// <summary>
        /// Sample Hidden Db Profile Field.
        /// </summary>
        public static DBProfileField GetHiddenProfileField()
        {
            return new DBProfileField()
            {
                Type = ProfileFieldType.String,
                Hidden = true,
                DisplayOrder = 1,
                Name = "Color",
                Editable = true,
                Mandatory = true,
                PossibleValues = null,
                ValidationLogic = string.Empty,
                MappingId = 3,
                Value = null
            };
        }

        /// <summary>
        /// Sample First Name Db Profile Field.
        /// </summary>
        public static DBProfileField GetCustomProfileField()
        {
            return new DBProfileField()
            {
                Type = ProfileFieldType.String,
                Hidden = false,
                DisplayOrder = 1,
                Name = "City",
                Editable = true,
                Mandatory = true,
                PossibleValues = null,
                ValidationLogic = string.Empty,
                MappingId = 2,
                Value = null
            };
        }

        /// <summary>
        /// Sample Organization Setting
        /// </summary>
        public static OrganizationSetting GetSampleOrganizationSetting()
        {
            return new OrganizationSetting()
            {
                Whitelist = false,
                AppTitle = "Training Portal MS",
                BannerBgImage = "{ContentEndpoint}/images/1/8kArt_nz6vv.png",
                BannerTitle = "Welcome To Microsoft Community Training",
                LogoUrl = "{ContentEndpoint}/images/1/Microsoftlogo_n77k1.png",
                OrganizationName = "DEFAULT",
                FooterTitle = "FooterTitle",
                FooterText = "Azure powered LMS for the next billion learners.",
                PrimaryColourTheme = "#480080",
                PrivacyTerms = string.Empty,
                LanguagesEnabled = "en-US;sq-AL;ar-BH;id-ID;bn-IN;zh-CN;nl;fi;fr-FR;hi-IN;it-IT;ja-JP;km-KH;ku-Arab;lo-LA;lt-LT;ms-MY;pt-BR;tg-Cyrl-TJ;te-IN;tt-TT;th;uk-UA;uz-UZ",
                CertificateTemplateURL = string.Empty,
                CertificateTemplateConfig = new CertificateTemplateConfig()
                {
                    URL = "{ContentEndpoint}/certificatetemplates/tawarcert_rz5jb.pdf",
                    Language = "en-US"
                },
                RestrictedGroup = false
            };
        }

        /// <summary>
        /// Sample course.
        /// </summary>
        public static readonly spGetRegisteredCourses_Result Course1 = new spGetRegisteredCourses_Result()
        {
            CourseID = 1,
            OfferID = 1,
            OfferName = "Test Offer Name",
            OfferDesc = "Test Offer Description",
            Logo = string.Empty,
            CourseName = "Test Course Name",
            Description = "Test Course Description",
            CourseIconFileURL = string.Empty,
            CompletionPercentage = 100,
            ChildCount = 2,
            CertificateStatus = 1,
            CourseEndDateTime = new DateTime(2020, 1, 1),
        };

        /// <summary>
        /// Sample data entity course.
        /// </summary>
        public static readonly Microsoft.Learning.Mlx.Models.CourseDTO EntityCourse = new Microsoft.Learning.Mlx.Models.CourseDTO()
        {
            CourseID = 1,
            ContentLanguage = 1033
        };

        /// <summary>
        /// Sample DateTime for CourseCompletionDate.
        /// </summary>
        public static readonly DateTime CourseCompletionDate = new DateTime(2020, 1, 1);

        /// <summary>
        /// Sample Organization
        /// </summary>
        public static readonly OrganizationDTO TestOrganization = new OrganizationDTO
        {
            Id = 2,
            Name = "SampleOrganizationName",
            Description = "SampleOrganizationDescription"
        };

        /// <summary>
        /// Sample Organization Setting
        /// </summary>
        public static readonly OrganizationSetting TestOrganizationSetting = new OrganizationSetting
        {
            OrganizationName = "SampleOrganizationName",
            AppTitle = "SampleAppTitle",
            BannerBgImage = string.Empty,
            BannerTitle = "SampleBannerTitle",
            CertificateTemplateConfig = null,
            CertificateTemplateURL = null,
            PrimaryColourTheme = "SamplePrimaryColourTheme",
            PrivacyTerms = "SamplePrivacyTerms",
            FooterText = "SampleFooterText",
            FooterTitle = "SampleFooterTitle",
            LanguagesEnabled = "SampleLanguagesEnabled",
            LogoUrl = string.Empty,
            RestrictedGroup = false,
            Whitelist = false
        };

        public static List<Name> TextFieldNames()
        {
            var n1 = new Name
            {
                LanguageCode = Constants.DefaultLanguage,
                IsDefault = true,
                Value = "Name"
            };

            var n2 = new Name
            {
                LanguageCode = "hi-IN",
                IsDefault = true,
                Value = "नाम"
            };

            var n3 = new Name
            {
                LanguageCode = "zh-CHT",
                IsDefault = true,
                Value = "姓名"
            };

            return new List<Name> { n1, n2, n3 };
        }

        public static List<Name> CityNames()
        {
            var n1 = new Name
            {
                LanguageCode = Constants.DefaultLanguage,
                IsDefault = true,
                Value = "City"
            };

            var n2 = new Name
            {
                LanguageCode = "hi-IN",
                IsDefault = true,
                Value = "शहर"
            };

            var n3 = new Name
            {
                LanguageCode = "zh-CHT",
                IsDefault = true,
                Value = "城市"
            };

            return new List<Name> { n1, n2, n3 };
        }

        public static ITrieMap<string> CitiesOptionsMap()
        {
            var optionsMap = new TrieMap<string>();
            optionsMap.Add("mumbai", "mumbai");
            optionsMap.Add("delhi", "delhi");
            optionsMap.Add("bangalore", "bangalore");
            optionsMap.Add("hyderabad", "hyderabad");

            return optionsMap;
        }

        public static ITrieMap<string> ColorsOptionsMap()
        {
            var optionsMap = new TrieMap<string>();
            optionsMap.Add("red", "red");
            optionsMap.Add("yellow", "yellow");
            optionsMap.Add("green", "green");
            optionsMap.Add("blue", "blue");

            return optionsMap;
        }

        /// <summary>
        /// Sample UI Profile Field
        /// </summary>
        public static readonly ProfileField TestTextfieldUnit = new TextfieldType
        {
            DisplayOrder = 1,
            Editable = true,
            Mandatory = true,
            MappingId = 1,
            Name = TextFieldNames(),
            ValidationLogic = null
        };

        /// <summary>
        /// Sample DB Profile Field
        /// </summary>
        public static readonly ProfileField TestTextfieldType = new TextfieldType
        {
            DisplayOrder = 1,
            Editable = true,
            Mandatory = true,
            MappingId = 1,
            Name = TextFieldNames(),
            ValidationLogic = null,
            Hidden = false
        };

        /// <summary>
        /// Sample DB Profile Field
        /// </summary>
        public static readonly ProfileField TestTextfieldTypeNonEditable = new TextfieldType
        {
            DisplayOrder = 1,
            Editable = false,
            Mandatory = false,
            MappingId = 1,
            Name = TextFieldNames(),
            ValidationLogic = null,
            Hidden = false
        };

        /// <summary>
        /// Sample DB Profile Field
        /// </summary>
        public static readonly ProfileField TestTextfieldTypeHidden = new TextfieldType
        {
            DisplayOrder = 1,
            Editable = true,
            Mandatory = false,
            MappingId = 1,
            Name = TextFieldNames(),
            ValidationLogic = null,
            Hidden = true
        };

        /// <summary>
        /// Sample Organization Admin.
        /// </summary>
        public static readonly OrganizationAdminDTO TestOrganizationAdmin = new OrganizationAdminDTO
        {
            Contact = TestEmail1,
            Name = TestName,
            Organizations = new List<OrganizationDTO> { TestOrganization }
        };

        /// <summary>
        /// Sample learner user.
        /// </summary>
        public static readonly MLXUser TestLearner = new MLXUser()
        {
            RoleTypeBitMaskList = 3,
            FirstName = "Jane",
            LastName = "Doe",
            UserID = 1,
            EmailAddress = "+91 1012640639",
            OrganizationID = 1,
            CustomProfileFields = string.Empty,
            ObjectID = "objectId"
        };

        /// <summary>
        /// Sample organization from dataAccess module.
        /// </summary>
        public static readonly OrganizationDTO TestDbOrganization = new OrganizationDTO()
        {
            Id = 3,
            Name = "SampleOrganization",
        };

        /// <summary>
        /// Sample super admin user.
        /// </summary>
        public static readonly MlxUser SuperAdmin = new MlxUser()
        {
            RoleBitmask = 127,
            FirstName = "Jane",
            LastName = "Doe",
            Id = 1,
            EmailAddress = "+91 1048523706",
            OrganizationId = 2
        };

        /// <summary>
        /// Sample learning path admin user.
        /// </summary>
        public static readonly MlxUser LearningPathAdmin = new MlxUser()
        {
            RoleBitmask = 8,
            FirstName = "Jane",
            LastName = "Doe",
            Id = 2,
            EmailAddress = "+91 1007965429",
            OrganizationId = 2
        };

        /// <summary>
        /// Get test X509Certificate2 instance
        /// </summary>
        /// <param name="certificateName">Name of the certificate to be used</param>
        /// <returns>X509Certificate2 instance of a test certificate</returns>
        public static X509Certificate2 GetTestCertificate(string certificateName)
        {
            X500DistinguishedName distinguishedName = new X500DistinguishedName($"CN={certificateName}");
            SubjectAlternativeNameBuilder sanBuilder = new SubjectAlternativeNameBuilder();
            sanBuilder.AddIpAddress(IPAddress.Loopback);
            sanBuilder.AddIpAddress(IPAddress.IPv6Loopback);
            sanBuilder.AddDnsName(certificateName);
            sanBuilder.AddDnsName(Environment.MachineName);

            using RSA rsa = RSA.Create(2048);
            var request = new CertificateRequest(distinguishedName, rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            request.CertificateExtensions.Add(
                new X509KeyUsageExtension(X509KeyUsageFlags.DataEncipherment | X509KeyUsageFlags.KeyEncipherment | X509KeyUsageFlags.DigitalSignature, false));
            request.CertificateExtensions.Add(
               new X509EnhancedKeyUsageExtension(
                   new OidCollection { new Oid("1.3.6.1.5.5.7.3.1") }, false));

            request.CertificateExtensions.Add(sanBuilder.Build());
            var certificate = request.CreateSelfSigned(new DateTimeOffset(DateTime.UtcNow.AddDays(-1)), new DateTimeOffset(DateTime.UtcNow.AddYears(10)));
            certificate.FriendlyName = certificateName;
            return new X509Certificate2(certificate.Export(X509ContentType.Pfx, "TestPassword"), "TestPassword", X509KeyStorageFlags.MachineKeySet);
        }

        /// <summary>
        /// Get Sample Practice Quiz data.
        /// </summary>
        public static Microsoft.Learning.Mlx.Models.KC GetTestPracticeQuiz()
        {
            return new Microsoft.Learning.Mlx.Models.KC
            {
                Id = "-1",
                IsAnswerCorrectnessHidden = true,
                IsCertificationKc = false,
                IsShuffleQuestions = false,
                NumOfAttempts = int.MaxValue,
                PassingPercent = 0,
                QuizType = (byte)QuizType.Practice,
                Title = "Mock Practice Quiz",
                TotalScore = "100",
                StartTime = DateTime.UtcNow.ToString(),
                EndTime = DateTime.UtcNow.ToString()
            };
        }

        /// <summary>
        /// Get Sample Exam data.
        /// </summary>
        public static Microsoft.Learning.Mlx.Models.KC GetTestExam()
        {
            return new Microsoft.Learning.Mlx.Models.KC
            {
                Id = "-1",
                IsAnswerCorrectnessHidden = true,
                IsCertificationKc = true,
                IsShuffleQuestions = true,
                NumOfAttempts = 2,
                PassingPercent = 75,
                QuizType = (byte)QuizType.Exam,
                Title = "Mock Exam",
                TotalScore = "100",
                DisplayOrder = 10,
                StartTime = DateTime.UtcNow.ToString(),
                EndTime = DateTime.UtcNow.ToString()
            };
        }

        /// <summary>
        /// Sample question data.
        /// </summary>
        public static AddUpdateQuestion GetTestQuestion()
        {
            return new AddUpdateQuestion
            {
                Answer = "{\"correctAnswers\":[1]}",
                AnswerOptions = "{\"answerOptions\":[\"Option1\",\"Option2\",\"Option3\",\"Option4\"]}",
                Comments = "{\"answerExplanations\":[\"Explanation1\",\"Explanation2\",\"Explanation3\",\"Explanation4\"]}",
                Content = "<div><div>What is Microsoft Community Training?</div></div>",
                Type = 2
            };
        }

        /// <summary>
        /// Sample question data.
        /// </summary>
        public static AddUpdateQuestion GetTestFillBlankQuestion()
        {
            return new AddUpdateQuestion
            {
                Answer = JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()),
                AdditionalInfo = DbTestsHelper.PopulateAdditionalInfo(),
                Content = "| is a continent and Paris is the | of France",
                Type = 3,
                AnswerOptions = string.Empty
            };
        }

        /// <summary>
        /// Creates the lesson.
        /// </summary>
        /// <returns>New Lesson</returns>
        public static Microsoft.Learning.Mlx.Models.Lesson CreateLesson()
        {
            return new Microsoft.Learning.Mlx.Models.Lesson()
            {
                DisplayOrder = 1,
                Title = "Title",
                Description = "Description",
                Url = "https://dummyUrl.com",
                DownloadUrl = "https://dummyDownloadUrl.com",
                ThumbnailUrl = "https://dummyThumbnailUrl.com",
                Tags = "Tag",
                FileType = FileType.ExternalLink.ToString()
            };
        }

        /// <summary>
        /// Prepares the home model.
        /// </summary>
        /// <returns>Home Model</returns>
        public static HomeModel PrepareHomeModel()
        {
            var homeModel = new HomeModel
            {
                RestrictedCourseItems = new List<CourseCategoryInfo>(),
                CourseItems = new List<CourseCategoryInfo>()
            };

            CourseCategoryInfo courseCategoryInfo = new CourseCategoryInfo
            {
                Id = 1,
                CertificateTemplateId = 1,
                ContentLanguage = "EN-US",
                EnrollmentType = 2,
                FeedbackFormUrl = "https://microsoft.com",
                ParentCourseId = 1,
                OrganizationId = 1,
                OrganizationName = "Microsoft",
                ParentId = 1
            };

            homeModel.RestrictedCourseItems.Add(courseCategoryInfo);
            homeModel.CourseItems.Add(courseCategoryInfo);

            courseCategoryInfo = new CourseCategoryInfo
            {
                Id = 2,
                CertificateTemplateId = 1,
                ContentLanguage = "EN-US",
                EnrollmentType = 2,
                FeedbackFormUrl = "https://microsoft.com",
                ParentCourseId = 2,
                OrganizationId = 2,
                OrganizationName = "Microsoft",
                ParentId = 2
            };

            homeModel.RestrictedCourseItems.Add(courseCategoryInfo);
            homeModel.CourseItems.Add(courseCategoryInfo);

            homeModel.Offers = new List<CategoryListInfo>();
            var categoryListInfo = new CategoryListInfo
            {
                Id = 1,
                Name = "DummyCategory",
                OrganizationId = 1,
                OrganizationName = "Microsoft"
            };

            homeModel.Offers.Add(categoryListInfo);

            categoryListInfo = new CategoryListInfo
            {
                Id = 2,
                Name = "DummyCategory",
                OrganizationId = 2,
                OrganizationName = "Microsoft"
            };
            homeModel.Offers.Add(categoryListInfo);

            return homeModel;
        }

        /// <summary>
        /// Prepares the home model.
        /// </summary>
        /// <returns>Home Model</returns>
        public static HomeModelLocalized PrepareHomeModelLocalized()
        {
            var homeModel = new HomeModelLocalized
            {
                RestrictedCourseItems = new List<CourseCategoryLocalizedInfo>(),
                CourseItems = new List<CourseCategoryLocalizedInfo>()
            };

            var courseCategoryInfo = new CourseCategoryLocalizedInfo
            {
                Id = 1,
                CertificateTemplateId = 1,
                ContentLanguage = "EN-US",
                EnrollmentType = 2,
                FeedbackFormUrl = "https://microsoft.com",
                ParentCourseId = 1,
                OrganizationId = 1,
                OrganizationName = "Microsoft",
                ParentId = 1
            };

            homeModel.RestrictedCourseItems.Add(courseCategoryInfo);
            homeModel.CourseItems.Add(courseCategoryInfo);

            courseCategoryInfo = new CourseCategoryLocalizedInfo
            {
                Id = 2,
                CertificateTemplateId = 1,
                ContentLanguage = "EN-US",
                EnrollmentType = 2,
                FeedbackFormUrl = "https://microsoft.com",
                ParentCourseId = 2,
                OrganizationId = 2,
                OrganizationName = "Microsoft",
                ParentId = 2
            };

            homeModel.RestrictedCourseItems.Add(courseCategoryInfo);
            homeModel.CourseItems.Add(courseCategoryInfo);

            homeModel.Offers = new List<CategoryListLocalizedInfo>();
            var categoryListInfo = new CategoryListLocalizedInfo
            {
                Id = 1,
                Name = "DummyCategory",
                OrganizationId = 1,
                OrganizationName = "Microsoft"
            };

            homeModel.Offers.Add(categoryListInfo);

            categoryListInfo = new CategoryListLocalizedInfo
            {
                Id = 2,
                Name = "DummyCategory",
                OrganizationId = 2,
                OrganizationName = "Microsoft"
            };
            homeModel.Offers.Add(categoryListInfo);

            return homeModel;
        }

        /// <summary>
        /// Prepares the home model.
        /// </summary>
        /// <returns>Home Model</returns>
        public static HomeModelLocalized DefaultOrgHomeModel()
        {
            var homeModel = new HomeModelLocalized()
            {
                Offers = new List<CategoryListLocalizedInfo>(),
                CourseItems = new List<CourseCategoryLocalizedInfo>(),
            };

            var courseCategoryInfo = new CourseCategoryLocalizedInfo
            {
                Id = 10,
                CertificateTemplateId = 1,
                ContentLanguage = "EN-US",
                EnrollmentType = 2,
                FeedbackFormUrl = "https://microsoft.com",
                ParentCourseId = 10,
                OrganizationId = DefaultOrganizationId,
                OrganizationName = DefaultOrganizationName,
                ParentId = 5
            };
            homeModel.CourseItems.Add(courseCategoryInfo);

            courseCategoryInfo = new CourseCategoryLocalizedInfo
            {
                Id = 11,
                CertificateTemplateId = 1,
                ContentLanguage = "EN-US",
                EnrollmentType = 2,
                FeedbackFormUrl = "https://microsoft.com",
                ParentCourseId = 11,
                OrganizationId = DefaultOrganizationId,
                OrganizationName = DefaultOrganizationName,
                ParentId = 5
            };
            homeModel.CourseItems.Add(courseCategoryInfo);

            var categoryListInfo = new CategoryListLocalizedInfo
            {
                Id = 5,
                Name = "DummyCategory",
                OrganizationId = DefaultOrganizationId,
                OrganizationName = DefaultOrganizationName
            };
            homeModel.Offers.Add(categoryListInfo);

            return homeModel;
        }

        /// <summary>
        /// Prepares the default organization.
        /// </summary>
        /// <returns>Home Model</returns>
        public static OrganizationDTO GetDefaultOrganization()
        {
            return new OrganizationDTO
            {
                Id = DefaultOrganizationId,
                Name = DefaultOrganizationName,
            };
        }

        /// <summary>
        /// Prepares the default organization.
        /// </summary>
        /// <returns>Home Model</returns>
        public static OrganizationDTO GetTestOrganization()
        {
            return new OrganizationDTO
            {
                Id = TestOrganizationId,
                Name = TestOrganizationName,
            };
        }

        /// <summary>
        /// Prepares the default organization.
        /// </summary>
        /// <returns>Home Model</returns>
        public static CategoryCourseInfo GetCategoryCourseInfo()
        {
            return new CategoryCourseInfo
            {
                CategoryList = new List<CategoryInfo>(),
                CourseList = new List<CourseInfo>(),
            };
        }

        public static List<UserDto> GetUserDtos()
        {
            var users = new List<UserDto>();

            for (int i = 0; i < 3; i++)
            {
                var user = new UserDto("+91 999000000" + i.ToString())
                {
                    RowNumber = i,
                    PhoneIdentity = new PhoneIdentity("+91", "999000000" + i.ToString()),
                    FirstName = "FN_" + i.ToString(),
                    LastName = "LN_" + i.ToString(),
                };

                users.Add(user);
            }

            return users;
        }

        public static List<MLXUser> GetDefaultOrgMLXUsers()
        {
            var users = new List<MLXUser>();

            for (int i = 0; i < 3; i++)
            {
                var user = new MLXUser
                {
                    UserID = i,
                    EmailAddress = "+91 999000000" + i.ToString(),
                    FirstName = "FN_" + i.ToString(),
                    LastName = "LN_" + i.ToString(),
                    OrganizationID = DefaultOrganizationId,
                };

                users.Add(user);
            }

            return users;
        }

        public static List<MLXUser> GetTestOrgMLXUsers()
        {
            var users = new List<MLXUser>();

            for (int i = 10; i < 13; i++)
            {
                var user = new MLXUser
                {
                    UserID = i,
                    EmailAddress = "+91 999000001" + i.ToString(),
                    FirstName = "TestOrg_FirstName_" + i.ToString(),
                    LastName = "TestOrg_LastName_" + i.ToString(),
                    OrganizationID = TestOrganizationId,
                };

                users.Add(user);
            }

            return users;
        }

        public static List<RegisteredCourse> GetRegisteredCourseWithChildCoursesDummyData()
        {
            var parentCourse1 = new RegisteredCourse
            {
                CourseId = 1,
                ParentCourseId = 1,
                ContentLanguage = ContentLanguage.EN_US
            };

            var childCourse1French = new RegisteredCourse
            {
                CourseId = 2,
                ParentCourseId = 1,
                ContentLanguage = ContentLanguage.FR_FR
            };

            var childCourse1Spanish = new RegisteredCourse
            {
                CourseId = 3,
                ParentCourseId = 1,
                ContentLanguage = ContentLanguage.ES_ES
            };

            var childCourse1Hindi = new RegisteredCourse
            {
                CourseId = 4,
                ParentCourseId = 1,
                ContentLanguage = ContentLanguage.HI_IN
            };

            var registeredCourses = new List<RegisteredCourse>
            {
                parentCourse1,
                childCourse1French,
                childCourse1Spanish,
                childCourse1Hindi
            };

            return registeredCourses;
        }

        public static List<RegisteredCourse> GetRegisteredCourseWithoutChildCourseDummyData()
        {
            var parentCourse1 = new RegisteredCourse
            {
                CourseId = 1,
                ParentCourseId = 1,
                ContentLanguage = ContentLanguage.EN_US
            };

            var parentCourse2 = new RegisteredCourse
            {
                CourseId = 2,
                ParentCourseId = 2,
                ContentLanguage = ContentLanguage.FR_FR
            };

            var parentCourse3 = new RegisteredCourse
            {
                CourseId = 3,
                ParentCourseId = 3,
                ContentLanguage = ContentLanguage.ES_ES
            };

            return new List<RegisteredCourse> { parentCourse1, parentCourse2, parentCourse3 };
        }

        public static List<RegisteredCourse> GetRegisteredCoursesWithDuplicatesDummyData()
        {
            var list = GetRegisteredCourseWithoutChildCourseDummyData();
            list.ForEach(c => c.Priority = 0);

            list.Add(new RegisteredCourse { CourseId = 1, ParentCourseId = 1, Priority = 3, ContentLanguage = ContentLanguage.EN_US });
            list.Add(new RegisteredCourse { CourseId = 2, ParentCourseId = 2, Priority = 2, ContentLanguage = ContentLanguage.FR_FR });
            list.Add(new RegisteredCourse { CourseId = 3, ParentCourseId = 3, Priority = 1, ContentLanguage = ContentLanguage.ES_ES });

            return list;
        }

        public static List<RegisteredCourse> GetCoursesWithPriorityAndCompletionPercentage(bool requiredCoursesComplete = true)
        {
            var course1 = new RegisteredCourse
            {
                CourseId = 1,
                ParentCourseId = 1,
                Priority = (int)CoursePriority.Required,
                CompletionPercentage = requiredCoursesComplete ? 100 : 0,
                CourseRegistrationFlow = 3
            };

            var course2 = new RegisteredCourse
            {
                CourseId = 2,
                ParentCourseId = 2,
                Priority = (int)CoursePriority.Default,
                CompletionPercentage = 50,
                CourseRegistrationFlow = 2
            };

            var course3 = new RegisteredCourse
            {
                CourseId = 3,
                ParentCourseId = 3,
                Priority = (int)CoursePriority.Required,
                CompletionPercentage = 100,
                CourseRegistrationFlow = 2
            };

            var course4 = new RegisteredCourse
            {
                CourseId = 4,
                ParentCourseId = 4,
                Priority = (int)CoursePriority.Recommended,
                CompletionPercentage = 0,
                CourseRegistrationFlow = 2
            };

            var registeredCourses = new List<RegisteredCourse>
            {
                course1,
                course2,
                course3,
                course4
            };

            return registeredCourses;
        }

        public static List<LearningPathCourseWrapper> GetLearningPathCoursesForUserDummyData()
        {
            var lpCourses = new List<LearningPathCourseWrapper>();
            var learningPathLocalizedNames = new List<LocalizedData>
            {
                new LocalizedData
                {
                    LanguageCode = "en-US",
                    Value = "learning path name - en-US"
                },
                new LocalizedData
                {
                    LanguageCode = "es-ES",
                    Value = "learning path name - es-ES"
                },
                new LocalizedData
                {
                    LanguageCode = "fr-FR",
                    Value = "learning path name - fr-FR"
                },
                new LocalizedData
                {
                    LanguageCode = "hi-IN",
                    Value = "learning path name - hi-IN"
                },
            };

            var learningPathLocalizedDescriptions = new List<LocalizedData>
            {
                new LocalizedData
                {
                    LanguageCode = "en-US",
                    Value = "learning path desc. - en-US"
                },
                new LocalizedData
                {
                    LanguageCode = "es-ES",
                    Value = "learning path desc. - es-ES"
                },
                new LocalizedData
                {
                    LanguageCode = "fr-FR",
                    Value = "learning path desc. - fr-FR"
                },
                new LocalizedData
                {
                    LanguageCode = "hi-IN",
                    Value = "learning path desc. - hi-IN"
                },
            };

            for (int i = 1; i < 5; i++)
            {
                var lpCourse = new LearningPathCourseWrapper
                {
                    CourseId = i,
                    LearningPathId = (i + 1) % 2,
                    LearningPathLocalizedNames = JsonConvert.SerializeObject(learningPathLocalizedNames),
                    LearningPathLocalizedDescriptions = JsonConvert.SerializeObject(learningPathLocalizedDescriptions),
                    LearningPathDefaultLanguageCode = "en-US"
                };

                lpCourses.Add(lpCourse);
            }

            return lpCourses;
        }
    }
}
