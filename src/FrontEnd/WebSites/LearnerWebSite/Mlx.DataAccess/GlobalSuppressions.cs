//-------------------------------------------------------------------------------------
// <copyright file="GlobalSuppressions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
// This file is used by Code Analysis to maintain SuppressMessage 
// attributes that are applied to this project.
// Project-level suppressions either have no target or are given 
// a specific target and scoped to a namespace, type, member, etc.
//
// To add a suppression to this file, right-click the message in the 
// Code Analysis results, point to "Suppress Message", and click 
// "In Suppression File".
// You do not need to add suppressions to this file manually.

[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1824:MarkAssembliesWithNeutralResourcesLanguage", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Scope = "member", Target = "~M:Microsoft.Learning.Mlx.DataAccess.ForumsTableStoreContext.GetForumThreadTableName~System.String", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Scope = "member", Target = "~M:Microsoft.Learning.Mlx.DataAccess.ForumsTableStoreContext.GetForumPostTableName(System.String)~System.String", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "4#", Scope = "member", Target = "Microsoft.Learning.Mlx.DataAccess.IForumsProvider.#DeleteForumPosts(System.String,System.String,System.String,System.String,System.String)", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Scope = "member", Target = "Microsoft.Learning.Mlx.DataAccess.ForumsTableStoreContext.#GetForumPostDeleteAuditTableName()", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security.Web.Configuration", "CA3103:EnableFormsRequireSSL", MessageId = "mlx.dataaccess.dll.config#configuration/system.web/authentication[@mode]/forms[@requireSSL]", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security.Web.Configuration", "CA3122:DisableHttpRuntimeEnableVersionHeader", MessageId = "mlx.dataaccess.dll.config#configuration/system.web/httpRuntime[@enableVersionHeader]", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security.Web.Configuration", "CA3135:EnableRoleManagerCookieRequireSSL", MessageId = "mlx.dataaccess.dll.config#configuration/system.web/roleManager[@cookieRequireSSL]", Justification = "Justified")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security.Web.Configuration", "CA3120:EnableHttpCookiesHttpOnly", MessageId = "mlx.dataaccess.dll.config#configuration/system.web/httpCookies[@httpOnlyCookies]", Justification = "Justified")]
