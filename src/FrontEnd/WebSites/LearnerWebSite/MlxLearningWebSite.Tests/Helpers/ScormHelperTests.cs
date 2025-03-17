// ***********************************************************************
// <copyright file="ScormHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.Helpers
{
    using System.Collections.Generic;
    using System.IO.Compression;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Models.SCORM;
    using Xunit;

    public class ScormHelperTests
    {
        private readonly ScormHelper scormHelper;

        public static IEnumerable<object[]> MissingIDTitleData => new List<object[]>
        {
            new object[] { "Item 1", null },
            new object[] { "Item 1", string.Empty },
            new object[] { null, "Item_1" },
            new object[] { string.Empty, "Item_1" },
        };

        public static IEnumerable<object[]> IDRefFailureTestData => new List<object[]>
        {
            new object[] { "Resource_1", string.Empty },
            new object[] { null, "Resource_1" },
            new object[] { string.Empty, "Resource_1" },
        };

        public static IEnumerable<object[]> MetadataTestValues => new List<object[]>
        {
            new object[] { null },
            new object[] { new Metadata() { } },
            new object[] { new Metadata() { Schemaversion = string.Empty } },
            new object[] { new Metadata() { Schemaversion = "SCORM 2004" } },
        };

        public static IEnumerable<object[]> ResourceCountTestValues => new List<object[]>
        {
            new object[] { null },
            new object[] { new Resources() { } },
            new object[] { new Resources() { ResourceList = new List<Resource>() } },
        };

        public static IEnumerable<object[]> ResourceDataTestValues => new List<object[]>
        {
            new object[] { new Resources() { ResourceList = new List<Resource>() { new Resource() } }, "Each resource should have identifier defined.", 1544 },
            new object[] { new Resources() { ResourceList = new List<Resource>() { new Resource() { Identifier = string.Empty } } }, "Each resource should have identifier defined.", 1544 },
            new object[] { new Resources() { ResourceList = new List<Resource>() { new Resource() { Identifier = "Resource_1", Href = "Ref_1" } } }, "Each resource should have atleast one file.", 1545 },
            new object[] { new Resources() { ResourceList = new List<Resource>() { new Resource() { Identifier = "Resource_1", Href = "Ref_1", Files = new List<File>() } } }, "Each resource should have atleast one file.", 1545 },
            new object[] { new Resources() { ResourceList = new List<Resource>() { new Resource() { Identifier = "Resource_1", Href = "Ref_1", Files = new List<File>() { new File() } } } }, "Each resource file should have href defined.", 1546 },
            new object[] { new Resources() { ResourceList = new List<Resource>() { new Resource() { Identifier = "Resource_1", Href = "Ref_1", Files = new List<File>() { new File() { Href = string.Empty } } } } }, "Each resource file should have href defined.", 1546 },
            new object[] { new Resources() { ResourceList = new List<Resource>() { new Resource() { Identifier = "Resource_1", Files = new List<File>() { new File() { Href = "Dummy_ref1" } }, Dependencies = new List<Dependency>() { new Dependency() { Identifierref = "Resource_2" } } }, new Resource() { Identifier = "Resource_2", Href = "Ref_2", Files = new List<File>() { new File() { Href = "Dumy_ref2" } } } } }, "Each independent resource should have href defined.", 1547 }
        };

        private readonly Resources mockResources = new Resources()
        {
            ResourceList = new List<Resource>()
                {
                    new Resource()
                    {
                        Identifier = "Resource_1",
                        Href = "Ref_1",
                        Files = new List<File>() { new File() { Href = "Dummy_ref1" } },
                        Dependencies = new List<Dependency>() { new Dependency() { Identifierref = "Resource_2" } }
                    },
                    new Resource() { Identifier = "Resource_2", Href = "Ref_2", Files = new List<File>() { new File() { Href = "Dumy_ref2" } } }
                }
        };

        public static IEnumerable<object[]> EmptyOrganizationTestValues => new List<object[]>
        {
            new object[] { null },
            new object[] { new Organizations() { } },
            new object[] { new Organizations() { OrganizationList = new List<Organization>() } },
        };

        public static IEnumerable<object[]> DefaultOrgTestValues => new List<object[]>
        {
            new object[]
            { 
                new Organizations()
                {
                    Default = "Org_1",
                    OrganizationList = new List<Organization>() { new Organization() { Title = "Org 1" }, new Organization() { Title = "Org 2" } }
                }, "Default Organization not found.", 1549
            },
            new object[] { new Organizations() { OrganizationList = new List<Organization>() { new Organization() } }, "Default Organization title can't be empty.", 1550 },
            new object[] { new Organizations() { OrganizationList = new List<Organization>() { new Organization() { Title = string.Empty } } }, "Default Organization title can't be empty.", 1550 },
            new object[] { new Organizations() { OrganizationList = new List<Organization>() { new Organization() { Title = "Title 1" } } }, "Default Organization should have atleast one item.", 1551 },
            new object[] { new Organizations() { OrganizationList = new List<Organization>() { new Organization() { Title = "Title 1", Items = new List<Item>() } } }, "Default Organization should have atleast one item.", 1551 },
        };

        private Manifest TestManifest = new Manifest()
        {
            Metadata = new Metadata() { Schemaversion = Constants.SupportedScormVersion },
            Organizations = new Organizations()
            {
                OrganizationList = new List<Organization>()
                {
                    new Organization()
                    {
                        Title = "Org 1",
                        Identifier = "Org_1",
                        Items = new List<Item>()
                        {
                            new Item()
                            {
                                Title = "Item 1",
                                Identifier = "Item_1",
                                Identifierref = "resource_1"
                            }
                        }
                    }
                }
            },
            Resources = new Resources()
            {
                ResourceList = new List<Resource>()
                    {
                        new Resource()
                        {
                            Href = "shared/launchpage.html",
                            Identifier = "resource_1",
                            Files = new List<File>()
                            {
                                new File() { Href = "shared/assessmenttemplate.html" },
                                new File() { Href = "shared/background.jpg" },
                                new File() { Href = "shared/cclicense.png" },
                                new File() { Href = "shared/contentfunctions.js" },
                                new File() { Href = "shared/launchpage.html" },
                                new File() { Href = "shared/scormfunctions.js" },
                                new File() { Href = "shared/style.css" }
                            }
                        }
                    }
            }
        };

        public ScormHelperTests() 
        {
            scormHelper = new ScormHelper();
        }

        [Fact]
        public void ValidScormItems_SingleLevel_Success()
        {
            Item item = new Item()
            {
                Title = "Item 1",
                Identifier = "Item_1",
                Identifierref = "Resource_1"
            };
            HashSet<string> resourceIdentifiers = new HashSet<string>() { "Resource_1" };
            scormHelper.ValidateItems(item, resourceIdentifiers);
        }

        [Theory]
        [MemberData(nameof(MissingIDTitleData))]
        public void InvalidScormItemMissingTitleID_SingleLevel_Failure(string title, string id)
        {
            Item item = new Item()
            {
                Title = title,
                Identifier = id,
                Identifierref = "Resource_1"
            };
            HashSet<string> resourceIdentifiers = new HashSet<string>() { "Resource_1" };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateItems(item, resourceIdentifiers));

            Assert.Equal("Each item should have title and identitifer defined.", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ScormItemDataError, ex.ErrorCode);
        }

        [Theory]
        [MemberData(nameof(IDRefFailureTestData))]
        public void InvalidScormItem_SingleLevel_IDRefFailure(string idRef, string resourceId)
        {
            Item item = new Item()
            {
                Title = "Item 1",
                Identifier = "Item_1",
                Identifierref = idRef
            };
            HashSet<string> resourceIdentifiers = new HashSet<string>() { resourceId };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateItems(item, resourceIdentifiers));

            Assert.Equal("Each leaf level item should a valid identitiferRef defined.", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ScormLeafItemDataError, ex.ErrorCode);
        }

        [Fact]
        public void ValidScormItems_MultiLevel_Success()
        {
            Item childItem = new Item()
            {
                Title = "Item 2",
                Identifier = "Item_2",
                Identifierref = "Resource_1"
            };
            Item item = new Item()
            {
                Title = "Item 1",
                Identifier = "Item_1",
                ChildItems = new List<Item>() { childItem }
            };
            HashSet<string> resourceIdentifiers = new HashSet<string>() { "Resource_1" };
            scormHelper.ValidateItems(item, resourceIdentifiers);
        }

        [Theory]
        [MemberData(nameof(MissingIDTitleData))]
        public void ValidScormItems_MultiLevel_MissingIDTitle_Failure(string title, string id)
        {
            Item childItem = new Item()
            {
                Title = title,
                Identifier = id,
                Identifierref = "Resource_1"
            };
            Item item = new Item()
            {
                Title = "Item 1",
                Identifier = "Item_1",
                ChildItems = new List<Item>() { childItem }
            };
            HashSet<string> resourceIdentifiers = new HashSet<string>() { "Resource_1" };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateItems(item, resourceIdentifiers));

            Assert.Equal("Each item should have title and identitifer defined.", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ScormItemDataError, ex.ErrorCode);
        }

        [Theory]
        [MemberData(nameof(IDRefFailureTestData))]
        public void ValidScormItems_MultiLevel_IDRefFailure(string idRef, string resourceId)
        {
            Item childItem = new Item()
            {
                Title = "Item 2",
                Identifier = "Item_2",
                Identifierref = idRef
            };
            Item item = new Item()
            {
                Title = "Item 1",
                Identifier = "Item_1",
                ChildItems = new List<Item>() { childItem }
            };
            HashSet<string> resourceIdentifiers = new HashSet<string>() { resourceId };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateItems(item, resourceIdentifiers));

            Assert.Equal("Each leaf level item should a valid identitiferRef defined.", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ScormLeafItemDataError, ex.ErrorCode);
        }

        [Fact]
        public void GetDefaultOrganization_SingleOrg_Success()
        {
            Manifest manifest = new Manifest()
            {
                Organizations = new Organizations() { OrganizationList = new List<Organization>() { new Organization() { Title = "Org 1" } } }
            };

            var defaultOrg = scormHelper.GetDefaultOrganization(manifest);
            Assert.Equal("Org 1", defaultOrg.Title);
        }

        [Fact]
        public void GetDefaultOrganization_MultiOrg_Success()
        {
            Manifest manifest = new Manifest()
            {
                Organizations = new Organizations()
                {
                    Default = "Org_1",
                    OrganizationList = new List<Organization>()
                    {
                        new Organization()
                        {
                            Identifier = "Org_1",
                            Title = "Org 1"
                        },
                        new Organization()
                        {
                            Identifier = "Org_2",
                            Title = "Org 2"
                        }
                    }
                }
            };

            var defaultOrg = scormHelper.GetDefaultOrganization(manifest);
            Assert.Equal("Org 1", defaultOrg.Title);
        }

        [Theory]
        [InlineData("Org 1")]
        [InlineData("")]
        public void GetDefaultOrganization_MultiOrg_Failure(string defaultOrgTestValue)
        {
            Manifest manifest = new Manifest()
            {
                Organizations = new Organizations()
                {
                    Default = defaultOrgTestValue,
                    OrganizationList = new List<Organization>()
                    {
                        new Organization() { Title = "Org 1" },
                        new Organization() { Title = "Org 2" }
                    }
                }
            };

            var defaultOrg = scormHelper.GetDefaultOrganization(manifest);
            Assert.Null(defaultOrg);
        }

        [Fact]
        public void CheckResourceDependencyCycle_SingleResource_NoDependnecy_Success()
        {
            Manifest manifest = new Manifest()
            {
                Resources = new Resources()
                {
                    ResourceList = new List<Resource>()
                    {
                        new Resource() { Identifier = "Resource_1" },
                    }
                }
            };

            scormHelper.CheckResourceDependencyCycle(manifest);
        }

        [Fact]
        public void CheckResourceDependencyCycle_MultiResource_NoDependency_Success()
        {
            Manifest manifest = new Manifest()
            {
                Resources = new Resources()
                {
                    ResourceList = new List<Resource>()
                    {
                        new Resource() { Identifier = "Resource_1" },
                        new Resource() { Identifier = "Resource_2" },
                    }
                }
            };

            scormHelper.CheckResourceDependencyCycle(manifest);
        }

        [Fact]
        public void CheckResourceDependencyCycle_MultiResource_WithValidDependency_Success()
        {
            Manifest manifest = new Manifest()
            {
                Resources = new Resources()
                {
                    ResourceList = new List<Resource>()
                    {
                        new Resource()
                        {
                            Identifier = "Resource_1",
                            Dependencies = new List<Dependency>()
                            {
                                new Dependency() { Identifierref = "Resource_2"}
                            }
                        },
                        new Resource() { Identifier = "Resource_2" },
                    }
                }
            };

            scormHelper.CheckResourceDependencyCycle(manifest);
        }

        [Fact]
        public void CheckResourceDependencyCycle_MultiResource_WithInvalidDependency_Failure()
        {
            Manifest manifest = new Manifest()
            {
                Resources = new Resources()
                {
                    ResourceList = new List<Resource>()
                    {
                        new Resource()
                        {
                            Identifier = "Resource_1",
                            Dependencies = new List<Dependency>()
                            {
                                new Dependency() { Identifierref = "Resource_2"}
                            }
                        },
                        new Resource()
                        {
                            Identifier = "Resource_2",
                            Dependencies = new List<Dependency>()
                            {
                                new Dependency() { Identifierref = "Resource_1"}
                            }
                        },
                    }
                }
            };

            var ex = Assert.Throws<SangamException>(() => scormHelper.CheckResourceDependencyCycle(manifest));

            Assert.Equal("Resources contain cyclic dependency.", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ScormResourceDependencyError, ex.ErrorCode);
        }

        [Fact]
        public void GetResourceFiles_NoDependency_Success()
        {
            Resource resource = new Resource()
            {
                Identifier = "Resource_1",
                Files = new List<File>()
                {
                    new File() { Href = "1.html" },
                    new File() { Href = "2.html" }
                }
            };
            Dictionary<string, Resource> resourceById = new Dictionary<string, Resource>() { { "Resource_1", resource } };

            var files = scormHelper.GetResourceFiles(resource, resourceById);
            Assert.Equal(2, files.Count);
            Assert.Equal("1.html", files[0].Href);
            Assert.Equal("2.html", files[1].Href);
        }

        [Fact]
        public void GetResourceFiles_WithDependency_Success()
        {
            Resource resource1 = new Resource()
            {
                Identifier = "Resource_1",
                Files = new List<File>()
                {
                    new File() { Href = "1.html" },
                    new File() { Href = "2.html" }
                },
                Dependencies = new List<Dependency>() { new Dependency() { Identifierref = "Resource_2" } }
            };
            Resource resource2 = new Resource()
            {
                Identifier = "Resource_2",
                Files = new List<File>() { new File() { Href = "3.html" } }
            };
            Dictionary<string, Resource> resourceById = new Dictionary<string, Resource>()
            {
                { "Resource_1", resource1 },
                { "Resource_2", resource2 }
            };

            var files = scormHelper.GetResourceFiles(resource1, resourceById);
            Assert.Equal(3, files.Count);
            Assert.Equal("1.html", files[0].Href);
            Assert.Equal("2.html", files[1].Href);
            Assert.Equal("3.html", files[2].Href);
        }

        [Theory]
        [MemberData(nameof(MetadataTestValues))]
        public void ValidateScormManifestValues_InvalidMetadata_Failure(Metadata metadata)
        {
            Manifest manifest = new Manifest() { Metadata = metadata };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateScormManifestValues(manifest));

            Assert.Equal(ErrorResource.UnsupportedScormVersion, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.UnsupportedScormVersion, ex.ErrorCode);
        }

        [Theory]
        [MemberData(nameof(ResourceCountTestValues))]
        public void ValidateScormManifestValues_InvalidResourceCount_Failure(Resources resources)
        {
            Manifest manifest = new Manifest() { Metadata = new Metadata() { Schemaversion = Constants.SupportedScormVersion }, Resources = resources };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateScormManifestValues(manifest));

            Assert.Equal("There should be atleast one resource.", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ScormResourceMissing, ex.ErrorCode);
        }

        [Theory]
        [MemberData(nameof(ResourceDataTestValues))]
        public void ValidateScormManifestValues_InvalidResourceData_Failure(Resources resources, string exceptionMessage, int errorCode)
        {
            Manifest manifest = new Manifest() { Metadata = new Metadata() { Schemaversion = Constants.SupportedScormVersion }, Resources = resources };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateScormManifestValues(manifest));

            Assert.Equal(exceptionMessage, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(errorCode, ex.ErrorCode);
        }

        [Theory]
        [MemberData(nameof(EmptyOrganizationTestValues))]
        public void ValidateScormManifestValues_EmptyOrganization_Failure(Organizations organizations)
        {
            Manifest manifest = new Manifest() { Metadata = new Metadata() { Schemaversion = Constants.SupportedScormVersion }, Resources = mockResources, Organizations = organizations };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateScormManifestValues(manifest));

            Assert.Equal("Organization not present.", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ScormOrganizationMissing, ex.ErrorCode);
        }

        [Theory]
        [MemberData(nameof(DefaultOrgTestValues))]
        public void ValidateScormManifestValues_DefaultOrganizationData_Failure(Organizations organizations, string exceptionMessage, int errorCode)
        {
            Manifest manifest = new Manifest() { Metadata = new Metadata() { Schemaversion = Constants.SupportedScormVersion }, Resources = mockResources, Organizations = organizations };
            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateScormManifestValues(manifest));

            Assert.Equal(exceptionMessage, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(errorCode, ex.ErrorCode);
        }

        [Fact]
        public void ValidateResourceFileExistence_Success()
        {
            string scormFileName = "scorm-basic-shortened.zip";
            string basepath = FileTestHelper.GetTestDataFolder(scormFileName);
            string randomDirectoryString = CommonHelper.GenerateRandomString();
            string destinationDirectoryPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), randomDirectoryString);
            string targetZipFilePath = System.IO.Path.Combine(destinationDirectoryPath, scormFileName);
            System.IO.Directory.CreateDirectory(destinationDirectoryPath);
            System.IO.File.Copy(basepath, targetZipFilePath, true);
            ZipFile.ExtractToDirectory(targetZipFilePath, destinationDirectoryPath);

            HashSet<string> filePaths = new HashSet<string>()
            {
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "assessmenttemplate.html"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "background.jpg"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "cclicense.png"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "contentfunctions.js"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "launchpage.html"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "scormfunctions.js"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "style.css")
            };

            scormHelper.ValidateResourceFileExistence(TestManifest, destinationDirectoryPath, filePaths);
        }

        [Fact]
        public void ValidateResourceFileExistence_InvalidResourceHref_Failure()
        {
            string scormFileName = "scorm-basic-shortened.zip";
            string basepath = FileTestHelper.GetTestDataFolder(scormFileName);
            string randomDirectoryString = CommonHelper.GenerateRandomString();
            string destinationDirectoryPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), randomDirectoryString);
            string targetZipFilePath = System.IO.Path.Combine(destinationDirectoryPath, scormFileName);
            System.IO.Directory.CreateDirectory(destinationDirectoryPath);
            System.IO.File.Copy(basepath, targetZipFilePath, true);
            ZipFile.ExtractToDirectory(targetZipFilePath, destinationDirectoryPath);

            HashSet<string> filePaths = new HashSet<string>()
            {
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "assessmenttemplate.html"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "background.jpg"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "cclicense.png"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "contentfunctions.js"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "scormfunctions.js"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "style.css")
            };

            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateResourceFileExistence(TestManifest, destinationDirectoryPath, filePaths));

            Assert.Equal(ErrorResource.InvalidScormManifest, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.InvalidScormManifest, ex.ErrorCode);
            Assert.Equal("The resources should have valid href defined.", ex.InnerException.Message);
        }

        [Fact]
        public void ValidateResourceFileExistence_InvalidFileHref_Failure()
        {
            string scormFileName = "scorm-basic-shortened.zip";
            string basepath = FileTestHelper.GetTestDataFolder(scormFileName);
            string randomDirectoryString = CommonHelper.GenerateRandomString();
            string destinationDirectoryPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), randomDirectoryString);
            string targetZipFilePath = System.IO.Path.Combine(destinationDirectoryPath, scormFileName);
            System.IO.Directory.CreateDirectory(destinationDirectoryPath);
            System.IO.File.Copy(basepath, targetZipFilePath, true);
            ZipFile.ExtractToDirectory(targetZipFilePath, destinationDirectoryPath);

            HashSet<string> filePaths = new HashSet<string>()
            {
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "assessmenttemplate.html"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "background.jpg"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "cclicense.png"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "contentfunctions.js"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "launchpage.html"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "scormfunctions.js")
            };

            var ex = Assert.Throws<SangamException>(() => scormHelper.ValidateResourceFileExistence(TestManifest, destinationDirectoryPath, filePaths));

            Assert.Equal(ErrorResource.InvalidScormManifest, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.InvalidScormManifest, ex.ErrorCode);
            Assert.Equal("The resource files should have valid href defined.", ex.InnerException.Message);
        }

        [Fact]
        public void ParseSCORMContent_Nomanifest_Failure()
        {
            string scormFileName = "scorm-no-manifest.zip";
            string basepath = FileTestHelper.GetTestDataFolder(scormFileName);
            string randomDirectoryString = CommonHelper.GenerateRandomString();
            string destinationDirectoryPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), randomDirectoryString);
            string targetZipFilePath = System.IO.Path.Combine(destinationDirectoryPath, scormFileName);
            System.IO.Directory.CreateDirectory(destinationDirectoryPath);
            System.IO.File.Copy(basepath, targetZipFilePath, true);
            ZipFile.ExtractToDirectory(targetZipFilePath, destinationDirectoryPath);
            string[] filePaths = 
            {
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "assessmenttemplate.html"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "background.jpg"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "cclicense.png"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "contentfunctions.js"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "launchpage.html"),
                System.IO.Path.Combine(destinationDirectoryPath, "shared", "scormfunctions.js")
            };

            var ex = Assert.Throws<SangamException>(() => scormHelper.ParseSCORMContent(filePaths, destinationDirectoryPath));

            Assert.Equal(ErrorResource.IncorrectScormFileStructure, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.IncorrectScormFileStructure, ex.ErrorCode);
            Assert.Equal("Manifest file doesn't exist!", ex.InnerException.Message);
        }

        [Fact]
        public void GetLessonMetadata_NoChild_Success()
        {
            string randomDirectoryString = CommonHelper.GenerateRandomString();
            string destinationDirectoryPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), randomDirectoryString);
            List<Item> items = new List<Item>() { new Item() { Title = "Item 1", Identifier = "Item_1", Identifierref = "resource_1" } };
            Dictionary<string, Resource> resourcesById = new Dictionary<string, Resource>()
            {
                {
                    "resource_1", 
                    new Resource() { Href = "launchpage.html", ExpandedFiles = new List<File>() { new File() { Href = "Dummy_Exp_Ref1" } } } 
                }
            };
            Dictionary<string, string> localPathToBlobUrlMap = new Dictionary<string, string>()
            {
                { System.IO.Path.Combine(destinationDirectoryPath, "launchpage.html"), "Dummy_Blob_Url1" },
                { System.IO.Path.Combine(destinationDirectoryPath, "Dummy_Exp_Ref1"), "Dummy_Blob_Url2" }
            };

            List<HierarchicalLessonItem> lessons = scormHelper.GetLessonMetadata(items, destinationDirectoryPath, resourcesById, localPathToBlobUrlMap);
            Assert.Single(lessons);
            Assert.Single(lessons[0].FileUrls);
            Assert.Equal("Dummy_Blob_Url2", lessons[0].FileUrls[0]);
        }

        [Fact]
        public void GetLessonMetadata_WithChild_Success()
        {
            string randomDirectoryString = CommonHelper.GenerateRandomString();
            string destinationDirectoryPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), randomDirectoryString);
            List<Item> items = new List<Item>() { new Item() { Title = "Item 1", Identifier = "Item_1", ChildItems = new List<Item>() { new Item() { Title = "Item 2", Identifier = "Item_2", Identifierref = "resource_1" } } } };
            Dictionary<string, Resource> resourcesById = new Dictionary<string, Resource>()
            {
                {
                    "resource_1",
                    new Resource() { Href = "launchpage.html", ExpandedFiles = new List<File>() { new File() { Href = "Dummy_Exp_Ref1" } } }
                }
            };
            Dictionary<string, string> localPathToBlobUrlMap = new Dictionary<string, string>()
            {
                { System.IO.Path.Combine(destinationDirectoryPath, "launchpage.html"), "Dummy_Blob_Url1" },
                { System.IO.Path.Combine(destinationDirectoryPath, "Dummy_Exp_Ref1"), "Dummy_Blob_Url2" }
            };

            List<HierarchicalLessonItem> lessons = scormHelper.GetLessonMetadata(items, destinationDirectoryPath, resourcesById, localPathToBlobUrlMap);
            Assert.Single(lessons);
            Assert.Single(lessons[0].ChildItems);
            Assert.Single(lessons[0].ChildItems[0].FileUrls);
            Assert.Equal("Dummy_Blob_Url2", lessons[0].ChildItems[0].FileUrls[0]);
        }
    }
}
