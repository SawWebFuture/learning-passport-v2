# Installation
**Install Prerequisites**
1. Open an elevated Command line/elevated Powershell command prompt (not &quot;Powershell ISE&quot;) (Right click to run, &quot;As Administrator&quot;)
2. Run the command:
    `\\reddog\public\build\bootstrap\install.cmd`
    This command will take ~5 minutes, it installs Windows Azure Bootstrap (+git.bootstrap, nuget.commandline, repo,BuildReq packages),  Choco (The package manager for Windows ).

**Initialize Working Directory**
1. Open a new elevated cmd.
2. Create a directory that you want to use as your working directory (e.g. &quot;md c:\myWorkingDirectory&quot;). **Please limit to a maximum of 260 characters**.
3. Change into that directory (e.g. &quot;cd c:\myWorkingDirectory&quot;)
4. Initialize that directory with the Azure Manifest by running the following command:
    `repo init -u https://msazure.visualstudio.com/One/_git/Manifest`

**Sync Repositories**
1. Open an elevated command prompt and navigate to your working directory
2. Run the command:
    `repo sync DI-ProjectSangam`
**Note** : Do not run &quot;repo sync&quot; without any argument. This would sync all Azure repositories. To sync with  a specific repository <Repo Name> Must change to Dev.

**Create desktop shortcut:**
1. change working directory to projectsangam(e.g. cd C:\myWorkingDirectory\DI\ProjectSangam)
2. Run the following command to create a desktop shortcut:
    `repo env --shortcut`

  **Open Development Environment**
Launch repository from desktop shortcut as administrator:  right click on it and click "Run as administrator"

![Open Development Environment](Documentation_assets\Desktop_shortcut.png)

It will restore the all nuget packages which are required.
If this issue is faced _&quot;**init.ps1 is not digitally signed. You cannot run this script on the current system**_&quot;, please change your powershell script execution policy.

**Setting up Utility Software:**
1. Install latest version of SQL Server Management Studio (SSMS :- _a UI environment for managing SQL resources_). ([https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)).
2. Install Azure Storage Explorer(a UI tool used for managing Azure Storage resources) from here: [https://azure.microsoft.com/en-in/features/storage-explorer/](https://azure.microsoft.com/en-in/features/storage-explorer/).

**Managing Dependencies:**
Go to **Control Panel -> Programs -> Programs and Features -> Turn Windows Feature On or Off**
1. Check &quot;Windows Identity Foundation 3.5&quot;
2. Under Internet Information Services -> Check &quot;Web Management Tools&quot;
3. Under Internet Information Services -> Check &quot;World Wide Web Services&quot;
4. Under Internet Information Services -> Expand &quot;World Wide Web Services&quot; -> Expand &quot;Application Development Features&quot; -> Check &quot;ASP.NET 4.7&quot;
5. Under Internet Information Services -> Expand &quot;World Wide Web Services&quot; -> Check everything in &quot;Common HTTP Features&quot;
6. Under Internet Information Services -> Expand &quot;World Wide Web Services&quot; -> Expand &quot;Security&quot; -> Check &quot;Basic Authentication&quot;, &quot;Digest Authentication&quot;, &quot;Windows Authentication&quot;, &quot;IIS Client Certificate Mapping Authentication&quot;, and &quot;Request Filtering&quot;
7. Check &quot;Internet Information Services Hostable Web Core&quot;
8. Check .NET Framework 4.7 Advanced Series
9. After selecting these features, choose OK to have them installed
10. It might require you to restart your system

**Update \etc\hosts**
Open Command Prompt in admin mode and type in the following command –
        `notepad C:\Windows\System32\drivers\etc\hosts`
Add the entry &quot; **127.0.0.1 mslearningmlx.cloudapp.net&quot;** in a new line and save. Close the notepad &amp; the Command Prompt.
**Note** : You can verify if this step is done correctly using the ping command on mslearningmlx.cloudapp.net

**Configuring the Internet Information Services (IIS)**:
Run &quot;Internet Information Services (IIS) Manager&quot;
    *Edit bindings*
    Under Connections -> Sites -> Default Web Site -> Right click and Edit Bindings.
    Add new Binding:
    1. Type -> http, IP Address -> All Unassigned, Port -> 80 and Hostname -> mslearningmlx.cloudapp.net
    2. Type -> https, IP Address -> All Unassigned, Port -> 443, Hostname -> mslearningmlx.cloudapp.net and Choose mslearningmlx.cloudapp.net certificate (installed in earlier step) under the SSL Certificate dropdown and save.
    **Note** : If there exists a default Binding to port 80, Remove it.
    *Rewrite module installation*
    Install the IIS Rewrite module on your local machine as shown here: [https://hostadvice.com/how-to/how-to-enable-mod\_rewrite-on-iis/](https://hostadvice.com/how-to/how-to-enable-mod_rewrite-on-iis/)
    
**Build Projects:**
1. Open command prompt from the desktop shortcut created for this project.
2. Run the following command to build the project
    `build`
	
 ![build project](Documentation_assets\build_project.png)

**Open Project Solution**  **:**

1. Move to the directory "..\DI\ProjectSangam\src\FrontEnd\WebSites\LearnerWebsite\MlxLearningWebsite"
2. run the command:
`"C:\Program Files (x86)\Microsoft Visual Studio\2017\Enterprise\Common7\IDE\devenv" MlxLearningWebSite.csproj`

![Open project](Documentation_assets\Open_project.png)

**Note** : while building the project from solution please uncheck this option from this path, tools->options->Nuget Package Manager.

![Build Option](Documentation_assets\build_options.png)

**Running the project in local machine:**

1. Replace the contents of the main **web.config** file in the Solution with that of the file received from administrator. A sample is available [here!](Documentation_assets\Web.config). The credentials has been masked for security reason.
2. Hit mslearningmlx.cloudapp.net from the web browser.


**Troubleshooting**

**Failure while running build command:**

If it fails, while running build command, then build each project separately.
Execute build command on below given paths in respective order (refer below screenshot)

 ![build order](Documentation_assets\build_order.png)

C:\<reponame>\DI\ProjectSangam\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\
C:\<reponame>\DI\ProjectSangam\src\MiddleTier\Entities\AdminEntities
C:\<reponame>\DI\ProjectSangam\src\FrontEnd\WebSites\LearnerWebSite\DatabaseHelper
C:\<reponame>\DI\ProjectSangam\src\WebJobs\DataPublisherJob
C:\<reponame>\DI\ProjectSangam\src\MiddleTier\Security\IdentityExtensions
C:\<reponame>\DI\ProjectSangam\src\MiddleTier\Entities\LearningEntities
C:\<reponame>\DI\ProjectSangam\src\FrontEnd\WebSites\LearnerWebSite\LocResources
C:\<reponame>\DI\ProjectSangam\src\WebJobs\MediaServicesWebJob
C:\<reponame>\DI\ProjectSangam\src\WebJobs\ComputeJob
C:\<reponame>\DI\ProjectSangam\src\MiddleTier\DataAccess\Mlx.DataAccess
C:\<reponame>\DI\ProjectSangam\src\FrontEnd\WebSites\LearnerWebSite\MlxAzureResourceGroup
C:\<reponame>\DI\ProjectSangam\src\Databases\MlxDatabase
C:\<reponame>\DI\ProjectSangam\src\MiddleTier\Security\MlxProtectedConfigurationProvider\MlxProtectedConfigurationProvider

**Failure during Opening project in Visual Studio:**

If the solution throws any error, add all existing dependent projects Manually:

![Project solution](Documentation_assets\solution_explorer.png)

Save the solution and rebuild the entire project.

*After rebuilding the solution, these are some of the commonly seen errors:*
1. Errors related to the MySQL database. If there is an issue related to the MySQL database, replace the missing DLL in folder path -\&gt; C:\Program Files (x86)\Microsoft Visual Studio 14.0\Common7\IDE\Extensions\Microsoft\SQLDB\DAC\130 with  [\\wscidcshare\team\DigitalIndia\MEC\MobileApk\naga-sqldb-dac-130-dll](./../../%5C%5Cwscidcshare%5Cteam%5CDigitalIndia%5CMEC%5CMobileApk%5Cnaga-sqldb-dac-130-dll)
2. Errors seen with dependencies (DLLs). If you see the error cannot find dependency &quot;Microsoft.WindowsAzure.Diagnostics&quot; after hitting the URL mslearningmlx.cloudapp.net in the browser, comment out the line with &quot;Microsoft.WindowsAzure.Diagnostics&quot; in the main web.config file in the project. Rebuild solution
3. If you do a build on OneBranch and see the following error, then replace /130 with /140 in the Microsoft.Data.Tools.Schema.Tasks.Sql.DataTask

[C:\CxCache\.A\MsBuild.Corext.B\_KnfUUWiN0Jmq\_1hiJBHQ\Extensions\Microsoft\VisualStudio\v14.0\SSDT\Microsoft.Data](../../C:%5CCxCache%5C.A%5CMsBuild.Corext.B_KnfUUWiN0Jmq_1hiJBHQ%5CExtensions%5CMicrosoft%5CVisualStudio%5Cv14.0%5CSSDT%5CMicrosoft.Data).Tools.Schema.SqlTasks.targets(468,5): error MSB4061: System.TypeInitializationException: The type initializer for &#39;Microsoft.Data.Tools.Schema.Tasks.Sql.DataTask&#39; threw an exception. ---\&gt; System.IO.FileNotFoundException: Could not load file or assembly &#39;Microsoft.Data.Tools.Schema.Utilities.Sql, Version=14.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a&#39; or one of its dependencies. The system cannot find the file specified.\r [[C:\OneBra](../../C:%5COneBra)nch\DI\ProjectSangam\src\Databases\MlxDatabase\MlxDatabase.sqlproj]


1. If you get error  **The value of the Project attribute in element <Import> is invalid** or **&quot;The Project can not be initialized properly&quot;,** do the following:

- In cxcache folder -> delete folders starting with &#39;resolvecorextconfig.{version}&#39; and the file corext.resolvecorext.config. If there are multiple version of corext present in the CxCache folder, then delete all the versions.
- On Build cmd prompt, from project root, run init clear\_cache

___

# Controller

Handles incoming HTTP requests and send response back to the caller.

## Folder Structure

There are two folders for controller classes

```
DI/ProjectSangam/src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/API/v1
```

API endpoints are exposed from these controllers. Controllers are categorized according to the functionality.  For example, all group related APIs like create/delete group, add/remove admin to a group etc are put inside GroupController. Controller APIs call [service](.\SAL) endpoints. 

```
DI/ProjectSangam/src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/Controllers
```

Most of the controllers like FileController, ForumController are deprecated. Some of the controllers like HomeController are still in use.


# SAL - Service Access Layer

Contains internal services linking Controller Layer to Data Access Layer.

## Folder Structure

- Path to SAL folder is
```
DI/ProjectSangam/src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/SAL
```

Folder structure within SAL is
* ***InterfacesFolder*** -         *SAL/Interfaces* :              Path to folder containing service interface files
* The service implementation files are located in SAL folder itself and there is no speciic subfolder for them.


## Usage
- Internal services contain business logic 
- All logical/ analytical operations on data fetched from Data Access Layer are done in SAL.
- The final concise output is propogated outwards to thin Controller Layer from SAL.
- A new service Interface and corresponding service Implementation is added or an existing one is modified when business logic is added/ changed.

## Existing Internal Services

The functionality of each service resonates with its name.

- ActivityAndUsageServiceInternal - deals with learner activity and usage data 
- AnalyticsServiceInternal - deals with analytics on learner data that is displayed to admin
- CategoryServiceInternal - deals with getting information related to category etc.
- CourseServiceInternal - deals with getting course metadata, registering for a course etc and other course related operations.
- EditCourseServiceInternal - deals with adding/ removing course items, bootstrapping course items etc.
- GroupServiceInternal - deals with creating a group, user import/ removal from a group etc and other group related operations
- LessonServiceInternal - deals with getting and submitting forums data in lessons.
- ManageResourcesServiceInternal - deals with updating video policies.
- ManifestProxyServiceInternal - deals with getting top and second level playlists.
- NotificationServiceInternal - deals with generating and sending notifications.
- OrganizationServiceInternal - deals with updating organization related information.
- ProfileServiceInternal - delas with getting / updating profile and other profile related operations.
- QuizServiceInternal - deals with creating/ editing quiz and other quiz related operations.
- ReportsServiceInternal - deals with generating reports.
- SearchServiceInternal - deals with searching courses and lessons.
- UserServiceInternal - deals with generic user related operations.

## Tests
- These services do not have specific unit tests for them as of now.
- APIHealthFramework (a project in the codebase) can be used to test the controller layer APIs which internally call these services.

# DAL - Data Access Layer

Contains the logic of accessing data from cache & databases through data accessors.

## Folder Structure

- Path to DAL folder is
```
DI/ProjectSangam/src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/DAL
```

Folder structure within DAL is
* ***Contracts Folder*** -         *DAL/Contracts* :              Path to folder containing the interface files
* ***Implementations Folder*** -         *DAL/Implementations* :              Path to folder containing the Implementations of the interfaces
* ***Models Folder*** -         *DAL/Models* :              Path to folder containing the models related to the database files
* ***Validators Folder*** -         *DAL/Validators* :              Path to folder containing the Validators used in DAL

* The Factory class is located in the DAL folder itself and that's responsible for object creation.


## Usage
- Access the database directly.
- The final concise output is propogated outwards to SAL Layer from DAL.


#Authentication

The authentication is taken care of by an [OWIN](https://docs.microsoft.com/en-us/aspnet/aspnet/overview/owin-and-katana/getting-started-with-owin-and-katana) layer. The [OWIN layer](.\App_Start\OwinStartup.Auth.cs) uses multiple middlewares for different identity providers: Azure Active Directory, Azure Active Directory B2C, Phone authentication etc. The middlewares are defined in the [ExternalAuthProviders folder](.\ExternalAuthProviders). The Web version of project uses Cookies to authenticate, whereas the mobile client uses a Bearer token to authenticate.

Based on the claims extracted from the logged-in user’s context in the [MlxAuthorizationModule](.\Security\MlxAuthorizationModule.cs), the corresponding user’s data is retrieved from the Sangam database and user roles are populated. 

The [Authorization folder](.\Authorization) contains resource-access helper methods and [Attributes](https://docs.microsoft.com/en-us/dotnet/api/system.web.mvc.authorizeattribute?view=aspnet-mvc-5.2), and a CSRFAuthorizeAttribute class which validates whether a successful anti-forgery token is present in the input request.

# Storage

This folder contains classes and corresponding helper methods built over the blob storage SDK. All our content files including course icons, certificates, profile pictures, video and non-video lessons etc. are hosted on the Azure blob storage. The methods in this folder allow the web-app to post these content files onto the blob storage.

For the offline scenario, this particular folder should be expanded to have an interface which is agnostic of storage type. Multiple implementations, including the existing one for blob storage, and a new one over file storage can be added respectively.

# Logging

This folder is responsible for logging all errors etc. in the correct format, and with the correct tags and error codes. 
It inserts the following metadata wherever applicable
1) Request url
2) User agent
3) User id hash
4) http status codes
5) Inner exceptions
6) Stack traces
7) Severity

All API controllers add an additional scenario tag describing a user scenario that gets affected pertaining to a given error. All such scenarios are 
defined inside the LoggerHelper.cs class during their respective development phases. Also, all of these scenarios have a default severity level that is automatically logged as mentioned above for appropriately filtering out and highlighting important errors from a large amount of logs.