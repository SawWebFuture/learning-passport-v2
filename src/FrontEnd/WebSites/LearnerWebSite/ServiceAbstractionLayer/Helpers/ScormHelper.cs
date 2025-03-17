// ***********************************************************************
// <copyright file="ScormHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Xml;
    using System.Xml.Serialization;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models.SCORM;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// This is a helper to validate input parameter values for XSS.
    /// </summary>
    public class ScormHelper
    {
        /// <summary>
        /// Check if it is a valid SCORM 1.2 zip structure or not.
        /// </summary>
        /// <param name="filePaths">Absolute Path of the Files to be checked.</param>
        /// <param name="directoryPath">Path of the directory, where files are extracted.</param>
        /// <returns>List of Scorm resource and item objects.</returns>
        public (List<Resource>, List<Item>) ParseSCORMContent(string[] filePaths, string directoryPath)
        {
            HashSet<string> filePathSet = new HashSet<string>(filePaths);
            string manifestFilePath = Path.Combine(directoryPath, Constants.ScormManifestFilename);
            Manifest scormManifest = null;
            if (!filePathSet.Contains(manifestFilePath))
            {
                throw new SangamException(ErrorResource.IncorrectScormFileStructure, ErrorResourceCode.IncorrectScormFileStructure, HttpStatusCode.BadRequest, Severity.Minor, new Exception("Manifest file doesn't exist!"));
            }
            else
            {
                XmlDocument xmlDoc = new XmlDocument();
                using FileStream fs = new FileStream(manifestFilePath, FileMode.Open, FileAccess.Read);
                xmlDoc.Load(fs);

                using TextReader textReader = new StringReader(xmlDoc.OuterXml);
                using XmlTextReader reader = new XmlTextReader(textReader);
                reader.Namespaces = false;
                XmlSerializer XMLSerializer = new XmlSerializer(typeof(Manifest));
                scormManifest = (Manifest)XMLSerializer.Deserialize(reader);

                // Validate The fields presence & value in Manifest
                ValidateScormManifestValues(scormManifest);

                // Resource File Validations
                // Check "href" attribute of every "resource" and "file", whether the mentioned files actualy exist or not
                // TODO later: use this as a mean to warn in future
                // ValidateResourceFileExistence(scormManifest, directoryPath, new HashSet<string>(filePaths));                
            }

            // Compute list of all files required for every resource
            Dictionary<string, Resource> resourcesById = new Dictionary<string, Resource>();
            foreach (Resource resource in scormManifest.Resources.ResourceList)
            {
                resourcesById[resource.Identifier] = resource;
            }

            foreach (Resource resource in scormManifest.Resources.ResourceList)
            {
                resource.ExpandedFiles = GetResourceFiles(resource, resourcesById);
            }

            return (scormManifest.Resources.ResourceList, GetDefaultOrganization(scormManifest).Items);
        }

        /// <summary>
        /// To ignore unknown attribute while parsing XML.
        /// </summary>
        /// <param name="scormItems">Scorm items</param>
        /// <param name="directoryPath">Path of the directory</param>
        /// <param name="resourcesById">Resource ID to SCORM Resource mapping</param>
        /// <param name="localPathToBlobUrlMap">Local file path to Blob Url mapping</param>
        /// <returns>List of hierarchical lessons.</returns>
        public List<HierarchicalLessonItem> GetLessonMetadata(List<Item> scormItems, string directoryPath, Dictionary<string, Resource> resourcesById, Dictionary<string, string> localPathToBlobUrlMap)
        {
            List<HierarchicalLessonItem> scormLessonItems = new List<HierarchicalLessonItem>();
            foreach (Item scormItem in scormItems)
            {
                HierarchicalLessonItem scormLessonItem = new HierarchicalLessonItem()
                {
                    Identifier = scormItem.Identifier,
                    Title = scormItem.Title,
                    Url = string.Empty,
                    ChildItems = new List<HierarchicalLessonItem>(),
                    FileUrls = new List<string>()
                };

                if (!string.IsNullOrWhiteSpace(scormItem.Identifierref))
                {
                    Resource resource = resourcesById[scormItem.Identifierref];
                    string absoluteLocalPath = Path.GetFullPath(resource.Href, directoryPath);
                    scormLessonItem.Url = string.Concat(localPathToBlobUrlMap[absoluteLocalPath], string.IsNullOrWhiteSpace(scormItem.Parameters) ? string.Empty : scormItem.Parameters);
                    
                    foreach (Models.SCORM.File file in resource.ExpandedFiles)
                    {
                        absoluteLocalPath = Path.GetFullPath(file.Href, directoryPath);
                        if (localPathToBlobUrlMap.ContainsKey(absoluteLocalPath))
                        {
                            scormLessonItem.FileUrls.Add(localPathToBlobUrlMap[absoluteLocalPath]);
                        }
                    }
                }
                else
                {
                    scormLessonItem.ChildItems = GetLessonMetadata(scormItem.ChildItems, directoryPath, resourcesById, localPathToBlobUrlMap);
                }

                scormLessonItems.Add(scormLessonItem);
            }

            return scormLessonItems;
        }

        /// <summary>
        /// Get all the files of the resources, flattening the dependency tree.
        /// </summary>
        /// <param name="resource">Scorm resource</param>
        /// <param name="resourcesById">Resource ID to Resource mapping</param>
        /// <returns>List of Scorm resource files.</returns>
        internal List<Models.SCORM.File> GetResourceFiles(Resource resource, Dictionary<string, Resource> resourcesById)
        {
            HashSet<Models.SCORM.File> files = new HashSet<Models.SCORM.File>();
            files.UnionWith(resource.Files);
            if (resource.Dependencies != null && resource.Dependencies.Count > 0)
            {
                foreach (Dependency dependency in resource.Dependencies)
                {
                    Resource dependencyResource = resourcesById[dependency.Identifierref];

                    files.UnionWith(dependencyResource.Files);

                    if (dependencyResource.Dependencies != null && dependencyResource.Dependencies.Count > 0)
                    {
                        foreach (Dependency nestedDependency in dependencyResource.Dependencies)
                        {
                            files.UnionWith(GetResourceFiles(resourcesById[nestedDependency.Identifierref], resourcesById));
                        }
                    }
                }
            }

            return new List<Models.SCORM.File>(files);
        }

        /// <summary>
        /// Recursive validation for items in SCORM Manifest.
        /// 11. Each "item" and child "item" should have "title" and "identifier"
        /// 12. Every leaf level "item" should have a valid identifierref, pointing to a valid resource
        /// </summary>
        /// <param name="item">item</param>
        /// <param name="resourceIdentifiers">Resource identifiers</param>
        internal void ValidateItems(Item item, HashSet<string> resourceIdentifiers)
        {
            if (string.IsNullOrWhiteSpace(item.Title) || string.IsNullOrWhiteSpace(item.Identifier))
            {
                throw new SangamException(ErrorResource.ScormItemDataError, ErrorResourceCode.ScormItemDataError, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (item.ChildItems != null && item.ChildItems.Count >= 1)
            {
                foreach (Item childItem in item.ChildItems)
                {
                    ValidateItems(childItem, resourceIdentifiers);
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(item.Identifierref) || !resourceIdentifiers.Contains(item.Identifierref))
                {
                    throw new SangamException(ErrorResource.ScormLeafItemDataError, ErrorResourceCode.ScormLeafItemDataError, HttpStatusCode.BadRequest, Severity.Minor);
                }
            }
        }

        /// <summary>
        /// Validate whether the parsed SCORM Manifest contains valid values or not .
        /// Validation Rules:
        /// 1. metadata->Schemaversion should be 1.2
        /// 2. There should be atleast one "resource" under "resources"
        /// 3. Each "resource" should have "identifier" and "href"
        /// 4. Each file inside each resource should have "href" defined
        /// 5. Each "resource" should have unique "href" except for dependent resources
        /// 6. "Organizations" can't be empty
        /// 7. There should be atleast one "organization"
        /// 8. In case of more than one "organization", the default org needs to have
        ///    one item defined and the "identifier" should be valid
        /// 9. The chosen "organization" should have "title" -> this will become the lesson title
        /// 10. There should be atleast one item in the default organization
        /// 11. Each "item" and child "item" should have "title" and "identifier" -> these titles will
        ///    become the parent and child lesson titles
        /// 12. Every leaf level "item" should have a valid identifierref, pointing to a valid resource
        /// 13. Check there shouldn't be any cycle of resource dependencies
        /// </summary>
        /// <param name="manifest">SCORM Manifest object</param>
        internal void ValidateScormManifestValues(Manifest manifest)
        {
            HashSet<string> resourceRefIdentifiers = new HashSet<string>(), dependencyResourceIdentifiers = new HashSet<string>();

            // 1. metadata->Schemaversion should be 1.2
            if (manifest.Metadata == null || string.IsNullOrWhiteSpace(manifest.Metadata.Schemaversion)
                || !manifest.Metadata.Schemaversion.Equals(Constants.SupportedScormVersion))
            {
                throw new SangamException(ErrorResource.UnsupportedScormVersion, ErrorResourceCode.UnsupportedScormVersion, HttpStatusCode.BadRequest, Severity.Minor);
            }

            // 2. There should be atleast one "resource" under "resources"
            if (manifest.Resources == null || manifest.Resources.ResourceList == null || manifest.Resources.ResourceList.Count == 0)
            {
                throw new SangamException(ErrorResource.ScormResourceMissing, ErrorResourceCode.ScormResourceMissing, HttpStatusCode.BadRequest, Severity.Minor);
            }

            foreach (Resource resource in manifest.Resources.ResourceList)
            {
                // Only the resources having href attribute can be referred by identifiers
                if (!string.IsNullOrWhiteSpace(resource.Href))
                {
                    resourceRefIdentifiers.Add(resource.Identifier);
                }

                if (resource.Dependencies != null && resource.Dependencies.Count > 0)
                {
                    foreach (Dependency dependency in resource.Dependencies)
                    {
                        dependencyResourceIdentifiers.Add(dependency.Identifierref);
                    }
                }
            }

            // 3. Each "resource" should have unique "identifier" and
            // 4. Each resource should have atleast one file and each file inside each resource should have "href" defined
            // 5. Each "resource" should have "href" defined except for dependent resources
            foreach (Resource resource in manifest.Resources.ResourceList)
            {
                if (string.IsNullOrWhiteSpace(resource.Identifier))
                {
                    throw new SangamException(ErrorResource.ScormResourceIdentifierMissing, ErrorResourceCode.ScormResourceIdentifierMissing, HttpStatusCode.BadRequest, Severity.Minor);
                }

                if (resource.Files == null || resource.Files.Count == 0)
                {
                    throw new SangamException(ErrorResource.ScormResourceFileMissing, ErrorResourceCode.ScormResourceFileMissing, HttpStatusCode.BadRequest, Severity.Minor);
                }

                foreach (Models.SCORM.File file in resource.Files)
                {
                    if (string.IsNullOrWhiteSpace(file.Href))
                    {
                        throw new SangamException(ErrorResource.ScormResourceFileHrefMissing, ErrorResourceCode.ScormResourceFileHrefMissing, HttpStatusCode.BadRequest, Severity.Minor);
                    }
                }

                if (!dependencyResourceIdentifiers.Contains(resource.Identifier) && string.IsNullOrWhiteSpace(resource.Href))
                {
                    throw new SangamException(ErrorResource.ScormResourceHrefMissing, ErrorResourceCode.ScormResourceHrefMissing, HttpStatusCode.BadRequest, Severity.Minor);
                }
            }

            // 6. "Organizations" can't be empty
            // 7. There should be atleast one "organization"
            if (manifest.Organizations == null || manifest.Organizations.OrganizationList == null || manifest.Organizations.OrganizationList.Count == 0)
            {
                throw new SangamException(ErrorResource.ScormOrganizationMissing, ErrorResourceCode.ScormOrganizationMissing, HttpStatusCode.BadRequest, Severity.Minor);
            }
            else
            {
                // 8. In case of more than one "organization", the default org needs to have
                //    one item defined and the "identifier" should be valid
                Organization defaultOrganization = GetDefaultOrganization(manifest);
                if (defaultOrganization == null)
                {
                    throw new SangamException(ErrorResource.ScormDefaultOrganizationMissing, ErrorResourceCode.ScormDefaultOrganizationMissing, HttpStatusCode.BadRequest, Severity.Minor);
                }

                // 9.The chosen "organization" should have "title"
                if (string.IsNullOrWhiteSpace(defaultOrganization.Title))
                {
                    throw new SangamException(ErrorResource.ScormDefaultOrganizationTitleMissing, ErrorResourceCode.ScormDefaultOrganizationTitleMissing, HttpStatusCode.BadRequest, Severity.Minor);
                }

                // 10.There should be atleast one item in the default organization
                if (defaultOrganization.Items == null || defaultOrganization.Items.Count == 0)
                {
                    throw new SangamException(ErrorResource.ScormDefaultOrganizationItemMissing, ErrorResourceCode.ScormDefaultOrganizationItemMissing, HttpStatusCode.BadRequest, Severity.Minor);
                }

                // 11. Each "item" and child "item" should have "title" & "identifier"
                // 12. Every leaf level "item" should have a valid identifierref, pointing to a valid resource
                foreach (Item item in defaultOrganization.Items)
                {
                    ValidateItems(item, resourceRefIdentifiers);
                }

                // 13. Check there shouldn't be any cycle of resource dependencies
                CheckResourceDependencyCycle(manifest);
            }
        }

        /// <summary>
        /// Get the default organization from SCORM Manifest object.
        /// </summary>
        /// <param name="manifest">SCorm manifest object</param>
        /// <returns>Get default organization</returns>
        internal Organization GetDefaultOrganization(Manifest manifest)
        {
            List<Organization> organizations = manifest.Organizations.OrganizationList;
            Organization defaultOrganization = null;
            if (organizations != null && organizations.Count > 0)
            {
                if (organizations.Count > 1)
                {
                    string defaultOrganizationReference = manifest.Organizations.Default;
                    defaultOrganization = organizations.Find(org => !string.IsNullOrWhiteSpace(defaultOrganizationReference) &&
                                                                    defaultOrganizationReference.Equals(org.Identifier));
                }
                else
                {
                    defaultOrganization = organizations[0];
                }
            }

            return defaultOrganization;
        }

        /// <summary>
        /// Validate resource Href attributes
        /// Check "href" attribute of every "resource" and "file", whether the mentioned files actualy exist or not
        /// </summary>
        /// <param name="manifest">SCORM manifest</param>
        /// <param name="directoryPath">Path of the directory, where the SCORM content has been extracted</param>
        /// <param name="filePaths">inside te directory, all file's complete path</param>
        internal void ValidateResourceFileExistence(Manifest manifest, string directoryPath, HashSet<string> filePaths)
        {
            foreach (Resource resource in manifest.Resources.ResourceList)
            {
                if (!string.IsNullOrWhiteSpace(resource.Href) && !filePaths.Contains(Path.GetFullPath(resource.Href, directoryPath)))
                {
                    throw new SangamException(ErrorResource.InvalidScormManifest, ErrorResourceCode.InvalidScormManifest, HttpStatusCode.BadRequest, Severity.Minor, new Exception("The resources should have valid href defined."));
                }

                foreach (Models.SCORM.File file in resource.Files)
                {
                    if (!filePaths.Contains(Path.GetFullPath(file.Href, directoryPath)))
                    {
                        throw new SangamException(ErrorResource.InvalidScormManifest, ErrorResourceCode.InvalidScormManifest, HttpStatusCode.BadRequest, Severity.Minor, new Exception("The resource files should have valid href defined."));
                    }
                }
            }
        }

        /// <summary>
        /// Check whether there's a cycle among dependencies of SCORM resources
        /// </summary>
        /// <param name="manifest">SCORM Manifest object</param>
        internal void CheckResourceDependencyCycle(Manifest manifest)
        {
            List<Resource> resources = manifest.Resources.ResourceList;
            int numOfResources = resources.Count;
            Dictionary<string, int> resourceIdIndexMap = new Dictionary<string, int>();
            for (int index = 0; index < numOfResources; index++)
            {
                resourceIdIndexMap[resources[index].Identifier] = index;
            }

            if (numOfResources > 1)
            {
                bool[] visitedResources = new bool[numOfResources], dfsStack = new bool[numOfResources];
                for (int resourcePosition = 0; resourcePosition < numOfResources; resourcePosition++)
                {
                    if (CheckDependencyCycleUtil(resources, resourceIdIndexMap, resourcePosition, visitedResources, dfsStack))
                    {
                        throw new SangamException(ErrorResource.ScormResourceDependencyError, ErrorResourceCode.ScormResourceDependencyError, HttpStatusCode.BadRequest, Severity.Minor);
                    }
                }
            }
        }

        /// <summary>
        /// Utility method for checking whether there's a cycle among dependencies of SCORM resources
        /// </summary>
        /// <param name="resources">SCORM resource object</param>
        /// <param name="resourceIdIndexMap">SCORM resource ID to resource position index mapping</param>
        /// <param name="position">SCORM resource index</param>
        /// <param name="visitedResources">Flag list for visited resource objects</param>
        /// <param name="dfsStack">Recursion stack for DFS on resource objects</param>
        /// <returns>Returns true if there's a cycle.</returns>
        private bool CheckDependencyCycleUtil(List<Resource> resources, Dictionary<string, int> resourceIdIndexMap, int position, bool[] visitedResources,  bool[] dfsStack)
        {
            if (dfsStack[position])
            {
                return true;
            }

            if (visitedResources[position])
            {
                return false;
            }

            visitedResources[position] = true;
            dfsStack[position] = true;

            List<int> depenendencyIndexes = new List<int>();            
            if (resources[position].Dependencies != null && resources[position].Dependencies.Count > 0)
            {
                foreach (Dependency dependency in resources[position].Dependencies)
                {
                    depenendencyIndexes.Add(resourceIdIndexMap[dependency.Identifierref]);
                }
            }

            foreach (int childIndex in depenendencyIndexes)
            {
                if (CheckDependencyCycleUtil(resources, resourceIdIndexMap, childIndex, visitedResources, dfsStack))
                {
                    return true;
                }
            }

            dfsStack[position] = false;
            return false;
        }
    }
}
