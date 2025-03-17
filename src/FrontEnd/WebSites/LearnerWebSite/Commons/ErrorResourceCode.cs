// ***********************************************************************
// <copyright file="ErrorResourceCode.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons
{
    /// <summary>
    /// Class ErrorResourceCode.
    /// </summary>
    public class ErrorResourceCode
    {
        /// <summary>
        /// The error invalid contact identifier
        /// </summary>
        public const int ErrorInvalidContactIdentifier = 10001;

        /// <summary>
        /// Gets or sets the error user not found.
        /// </summary>
        /// <value>The error user not found.</value>
        public const int ErrorUserNotFound = 1309;

        /// <summary>
        /// Gets or sets the error course not found.
        /// </summary>
        /// <value>The error course not found.</value>
        public const int ErrorCourseNotFound = 1310;

        /// <summary>
        /// Gets or sets the error lesson not found.
        /// </summary>
        /// <value>The error lesson not found.</value>
        public const int ErrorLessonNotFound = 1311;

        /// <summary>
        /// Gets or sets the error invalid user.
        /// </summary>
        /// <value>The error invalid user.</value>
        public const int ErrorInvalidUser = 1312;

        /// <summary>
        /// Gets or sets the error user course permission denied.
        /// </summary>
        /// <value>The error user course permission denied.</value>
        public const int ErrorUserCoursePermissionDenied = 1313;

        /// <summary>
        /// Gets or sets the error authentication failed.
        /// </summary>
        /// <value>The error authentication failed.</value>
        public const int ErrorAuthenticationFailed = 1314;

        /// <summary>
        /// Gets or sets the error course module not found.
        /// </summary>
        /// <value>The error course module not found.</value>
        public const int ErrorCourseModuleNotFound = 1315;

        /// <summary>
        /// Gets or sets the error user course lesson edit denied.
        /// </summary>
        /// <value>The error user course lesson edit denied.</value>
        public const int ErrorUserCourseLessonEditDenied = 1316;

        /// <summary>
        /// Gets or sets the error forum post length too large.
        /// </summary>
        /// <value>The error forum post length too large.</value>
        public const int ErrorForumPostLengthTooLarge = 1321;

        /// <summary>
        /// Gets or sets the error invalid parent post identifier.
        /// </summary>
        /// <value>The error invalid parent post identifier.</value>
        public const int ErrorInvalidParentPostId = 1322;

        /// <summary>
        /// Gets or sets the error forum message invalid.
        /// </summary>
        /// <value>The error forum message invalid.</value>
        public const int ErrorForumMessageInvalid = 1323;

        /// <summary>
        /// Gets or sets the error code for error in generating token.
        /// </summary>
        public const int ErrorGeneratingToken = 1324;

        /// <summary>
        /// Gets or sets the error code for invalid blob url format.
        /// </summary>
        public const int ErrorInvalidBlobUrlFormat = 1325;

        /// <summary>
        /// Gets or sets the error code for unable to get refresh token
        /// </summary>
        public const int ErrorGettingRefreshToken = 1326;

        /// <summary>
        /// Gets or sets the error code for unable to get refresh token
        /// </summary>
        public const int ErrorInvalidParameterName = 1327;

        /// <summary>
        /// Gets or sets the error code for value not a string
        /// </summary>
        public const int ErrorValueShouldBeString = 1328;

        /// <summary>
        /// Gets or sets the error code for mandatory value missing
        /// </summary>
        public const int ErrorMandatoryValueMissing = 1329;

        /// <summary>
        /// Gets or sets the error code for not able to change a non-editable field
        /// </summary>
        public const int ErrorCannotChangeNonEditableField = 1330;

        /// <summary>
        /// Gets or sets the error code for provided value being out of allowed values
        /// </summary>
        public const int ErrorProvidedValueOutOfValidFields = 1331;

        /// <summary>
        /// Gets or sets the error code for mandatory parameters missing
        /// </summary>
        public const int ErrorMandatoryParametersMissing = 1332;

        /// <summary>
        /// Gets or sets the error code for invalid profile fields
        /// </summary>
        public const int ErrorCustomProfileInvalidFields = 1333;

        /// <summary>
        /// Gets or sets the error code for field name not allowed
        /// </summary>
        public const int ErrorCustomProfileFieldNameNotAllowed = 1334;

        /// <summary>
        /// Gets or sets the error code for duplicate profile field
        /// </summary>
        public const int ErrorCustomProfileDuplicateField = 1335;

        /// <summary>
        /// Gets or sets the error code for incorrect mappingId
        /// </summary>
        public const int ErrorCustomProfileIncorrectMappingId = 1336;

        /// <summary>
        /// Gets or sets the error code for invalid profile field name
        /// </summary>
        public const int ErrorCustomProfileInvalidFieldName = 1337;

        /// <summary>
        /// Gets or sets the error code for unsupported profile field type
        /// </summary>
        public const int ErrorCustomProfileUnsupportedFieldType = 1338;

        /// <summary>
        /// Gets or sets the error code for empty possible values passed for dropdown field type
        /// </summary>
        public const int ErrorCustomProfileEmptyPossibleValuesForDropdownType = 1339;

        /// <summary>
        /// Gets or sets the error code for invalid display order
        /// </summary>
        public const int ErrorCustomProfileInvalidDisplayOrder = 1340;

        /// <summary>
        /// Gets or sets the error code for access denied to change organization settings
        /// </summary>
        public const int ErrorAccessDeniedForUpdatingOrgSettings = 1341;

        /// <summary>
        /// Gets or sets the error code for possible values not empty (in case the type is String)
        /// </summary>
        public const int ErrorCustomProfilePossibleValuesNotEmpty = 1342;

        /// <summary>
        /// Gets or sets the error code for duplicate name for custom profile
        /// </summary>
        public const int ErrorCustomProfileFieldAlreadyExists = 1343;

        /// <summary>
        /// Gets or sets the error code for changing type of profile field not allowed
        /// </summary>
        public const int ErrorCustomProfileChangingTypeNotAllowed = 1344;

        /// <summary>
        /// Gets or sets the error code for deployment identity not properly configured
        /// </summary>
        public const int ErrorIdentityNotConfigured = 1345;

        /// <summary>
        /// Gets or sets the error code for the Invalid Notification error
        /// </summary>
        public const int ErrorInvalidNotification = 1346;

        /// <summary>
        /// Gets or sets the error code for the Invalid User Id List Format
        /// </summary>
        public const int ErrorInvalidUserIdListFormat = 1347;

        /// <summary>
        /// Gets or sets the error code for Action Not Supported
        /// </summary>
        public const int ErrorActionNotSupported = 1348;

        /// <summary>
        /// Gets or sets the error code for unable to acquire lock
        /// </summary>
        public const int UnableToAcquireLock = 1349;

        /// <summary>
        /// Gets or sets the error code for Action Not Supported
        /// </summary>
        public const int ErrorNotificationNotGenerated = 1350;

        /// <summary>
        /// Gets or sets the error code for update course module status
        /// </summary>
        public const int ErrorUpdatingCourseModuleStatus = 1351;

        /// <summary>
        /// Gets or sets the error code for file extension not supported
        /// </summary>
        public const int ErrorFileExtensionNotSupported = 1352;

        /// <summary>
        /// Gets or sets the error code for file extension not supported
        /// </summary>
        public const int ErrorUserAttemptsExceededAllowedAttempts = 1353;

        /// <summary>
        /// Gets or sets the error code for file extension not supported
        /// </summary>
        public const int ErrorOccuredWhileSubmittingAnswers = 1355;

        /// <summary>
        /// Gets or sets the error code for invalid query parameter value
        /// </summary>
        public const int ErrorInvalidParameterValue = 1356;

        /// <summary>
        /// Gets or sets the error code for getting user courses
        /// </summary>
        public const int ErrorGettingUserCourses = 1357;

        /// <summary>
        /// Gets or sets the error code for no content
        /// </summary>
        public const int ErrorNoContent = 1358;

        /// <summary>
        /// Gets or sets the error code for Invalid File
        /// </summary>
        public const int ErrorInvalidFile = 1359;

        /// <summary>
        /// Gets or sets the error code for image file too big
        /// </summary>
        public const int ErrorImgTooBig = 1360;

        /// <summary>
        /// Gets or sets the error code for no questions found in a quiz
        /// </summary>
        public const int ErrorNoQuestionsFoundInQuiz = 1361;

        /// <summary>
        /// Gets or sets the error code for unsupported media type
        /// </summary>
        public const int ErrorUnsupportedMediaType = 1362;

        /// <summary>
        /// Gets or sets the error code for invalid user search
        /// </summary>
        public const int ErrorInvalidUserSearch = 1363;

        /// <summary>
        /// Gets or sets the error code for item does not exist
        /// </summary>
        public const int ErrorItemDoesNotExist = 1364;

        /// <summary>
        /// Gets or sets the error code for malformed notification details
        /// </summary>
        public const int ErrorMalformedNotificationDetails = 1365;

        /// <summary>
        /// Gets or sets the error code for invalid header
        /// </summary>
        public const int ErrorInvalidHeader = 1366;

        /// <summary>
        /// Gets or sets the error code for expected at least one option
        /// </summary>
        public const int ErrorExpectedAtleastOneOption = 1367;

        /// <summary>
        /// Gets or sets the error code for missing profile image
        /// </summary>
        public const int ErrorProfileImageMissing = 1368;

        /// <summary>
        /// Gets or sets the error code for invalid group
        /// </summary>
        public const int ErrorInvalidGroup = 1369;

        /// <summary>
        /// Gets or sets the error code for invalid picture
        /// </summary>
        public const int ErrorInvalidPicture = 1370;

        /// <summary>
        /// Gets or sets the error code for XSS Vulnerability
        /// </summary>
        public const int XSSVulnerability = 1371;

        /// <summary>
        /// Gets or sets the error code for invalid url format.
        /// </summary>
        public const int ErrorInvalidUrlFormat = 1372;

        /// <summary>
        /// Gets or sets the error code for Duplicate Question submitted in quiz
        /// </summary>
        public const int ErrorDuplicateQuestionSubmited = 1373;

        /// <summary>
        /// Gets or sets the error code if Profile field name has special characters.
        /// </summary>
        public const int ErrorCustomProfileInvalidFieldNameContainSplCharacters = 1374;

        /// <summary>
        /// Gets or sets the error code for Invalid Parameter Value in Profile
        /// </summary>
        public const int ErrorInvalidParameterInProfile = 1375;

        /// <summary>
        /// Gets or sets the error code for permission denied on a category
        /// </summary>
        public const int ErrorUserCategoryPermissionDenied = 1376;

        /// <summary>
        /// Gets or sets the error code for permission denied for operation
        /// </summary>
        public const int ErrorPermissionDeniedForOperation = 1377;

        /// <summary>
        /// Gets or sets the error code for invalid custom profile
        /// </summary>
        public const int ErrorInvalidCustomProfile = 1378;

        /// <summary>
        /// Gets or sets the error code for missing Id token in whitelist.
        /// </summary>
        public const int ErrorUnauthorizedUserForWhitelist = 1379;

        /// <summary>
        ///  Gets or sets the error code for azure media service job failed
        /// </summary>
        public const int ErrorFFmpegEncodingJobFailed = 1380;

        /// <summary>
        /// Gets or sets the error code for failure to update organization.
        /// </summary>
        public const int ErrorRemovingOrganizationConfig = 1381;

        /// <summary>
        /// Gets or sets the error code for failure to update organization.
        /// </summary>
        public const int ErrorUpdatingCustomProfileFields = 1382;

        /// <summary>
        /// Gets or sets the error code for failure to insert organization.
        /// </summary>
        public const int ErrorInsertingOrganization = 1384;

        /// <summary>
        /// Gets or sets the error code for failure to delete organization.
        /// </summary>
        public const int ErrorDeletingOrganization = 1385;

        /// <summary>
        /// Gets or sets the error code for category not found
        /// </summary>
        public const int ErrorCategoryNotFound = 1386;

        /// <summary>
        /// Gets or sets the error code for publishing a course
        /// </summary>
        public const int ErrorSelfEnrollmentCoursesRemoval = 1387;

        /// <summary>
        /// Gets or sets the error code for removing course metadata
        /// </summary>
        public const int ErrorCourseMetadataRemoval = 1388;

        /// <summary>
        /// Gets or sets the error code for asset not found
        /// </summary>
        public const int ErrorAssetNotFound = 1393;

        /// <summary>
        /// Gets or sets the error code for unsupported file size in content upload
        /// </summary>
        public const int ErrorFileSizeNotSupported = 1394;

        /// <summary>
        /// Gets or sets the error code for regex match timeout in CSV Parsing
        /// </summary>
        /// <value>The error user not found.</value>
        public const int ErrorRegexMatchTimeout = 1395;

        /// <summary>
        /// Gets or sets the error code for invalid data in CSV rows
        /// </summary>
        /// <value>The error user not found.</value>
        public const int ErrorParsingCSVRows = 1396;

        /// <summary>
        /// Gets or sets the error code for incorrect folder structure during bulk content upload
        /// </summary>
        /// <value>The error user not found.</value>
        public const int IncorrectFolderStructureForBulkUpload = 1397;

        /// <summary>
        /// Gets or sets the error code for missing country code in CSV rows
        /// </summary>
        /// <value>The error user not found.</value>
        public const int ErrorCountryCodeMissingIncorrect = 1398;

        /// <summary>
        /// Error is thrown when Admin try to remove self from admin List. 
        /// </summary>
        public const int ErrorSelfRemovalFromAdminNotAllowed = 1399;

        /// <summary>
        /// The request body provided is invalid or cannot be processed.
        /// </summary>
        public const int ErrorInvalidRequestBody = 1400;

        /// <summary>
        /// The error code for Invalid File Type
        /// </summary>
        public const int ErrorInvalidBulkUploadFileType = 1401;

        /// <summary>
        /// The error code for Null Output Parameter of Stored Procedure
        /// </summary>
        public const int ErrorNullOutputParameterStoredProcedure = 1402;

        /// <summary>
        /// Error code returned when progress metadata is invalid or inconsistent
        /// </summary>
        public const int ErrorInvalidProgressSyncMetadata = 1403;

        /// <summary>
        /// The error code for text track not found
        /// </summary>
        public const int ErrorTextTrackNotFound = 1404;

        /// <summary>
        /// Error code returned when an error occurs while bootstrapping lessons
        /// </summary>
        public const int ErrorBootstrapLessons = 1405;

        /// <summary>
        /// Error code returned when an error occurs while bootstrapping quizzes
        /// </summary>
        public const int ErrorBootstrapKCs = 1406;

        /// <summary>
        /// Error code returned when an error occurs while bootstrapping users lessons progress
        /// </summary>
        public const int ErrorBootstrapUsersLessonProgress = 1407;

        /// <summary>
        /// Error code returned when an error occurs while bootstrapping users quizzes answers
        /// </summary>
        public const int ErrorBootstrapUserAnswersToKC = 1408;

        /// <summary>
        /// Error code returned when an error occurs because the search service isn't enabled or has invalid configuration
        /// </summary>
        public const int ErrorSearchServiceInvalidConfiguration = 1409;

        /// <summary>
        /// Error code returned when there is no default HTML file in HTML content zip file.
        /// </summary>
        public const int ErrorNoDefaultHTMLFileFoundInZip = 1410;

        /// <summary>
        /// Error code returned when Media Encoding is failed.
        /// </summary>
        public const int ErrorMediaEncodingFailed = 1411;

        /// <summary>
        /// Error code returned when Course is not self Enrolled, but user try to enroll the course.
        /// </summary>
        public const int ErrorCourseIsNotSelfEnrolled = 1412;

        /// <summary>
        /// Gets or sets the error code for not able to change a hidden field
        /// </summary>
        public const int ErrorCannotChangeHiddenField = 1413;

        /// <summary>
        /// Gets or sets the error code for invalid parameters while publishing error details
        /// </summary>
        public const int ErrorInvalidErrorPublishParameters = 1414;

        /// <summary>
        /// Gets or sets the error code for invalid parameters while publishing telemetry details
        /// </summary>
        public const int ErrorInvalidTelemetryPublishParameters = 1415;

        /// <summary>
        /// Gets or sets the error code for error in fetching Key Vault secrets
        /// </summary>
        public const int ErrorFetchingKeyVaultSecret = 1416;

        /// <summary>
        /// Error code returned when an error occurs while concurrently updating cache control headers for blobs 
        /// </summary>
        public const int ErrorUpdateBlobsCacheControl = 1417;

        /// <summary>
        /// Gets or sets the error code for unique template name 
        /// </summary>
        public const int ErrorUniqueTemplateNameViolation = 1418;

        /// <summary>
        /// Gets or sets the error code for certificate template not found
        /// </summary>
        public const int ErrorCertificateTemplateNotFound = 1419;

        /// <summary>
        /// Gets or sets the generic certificate template operation error
        /// </summary>
        public const int ErrorCertificateTemplateGeneric = 1420;

        /// <summary>
        /// Gets or sets the generic create course operation error
        /// </summary>
        public const int ErrorCreateCourseGeneric = 1421;

        /// <summary>
        /// Gets or sets the error denoting the client is not a valid service auth client
        /// </summary>
        public const int ErrorInvalidServiceAuthClient = 1422;

        /// <summary>
        /// Gets or sets the error denoting the client has sent duplicate display order of courses inside a learning path
        /// </summary>
        public const int ErrorDuplicateDisplayOrder = 1423;

        /// <summary>
        /// Gets or sets the error denoting the client has sent a course for updating assignment to a learning path, but the course is not assigned to the learning path yet
        /// </summary>
        public const int ErrorLearningPathCourseMappingDoesNotExists = 1424;

        /// <summary>
        /// Gets or sets the error denoting the client has sent an already exisiting course for assigning to a learning path
        /// </summary>
        public const int ErrorLearningPathCourseMappingAlreadyExists = 1425;

        /// <summary>
        /// Gets or sets the error Learning path's courses not found.
        /// </summary>
        /// <value>The error Learning path's course not found.</value>
        public const int ErrorLearningPathCourseNotFound = 1426;

        /// <summary>
        /// Gets or sets the error code representing one or more exceptions during AMSv3 Migration.
        /// </summary>
        /// <value>The error code for AMSv3 Migration.</value>
        public const int ErrorAMSv3Migration = 1427;

        /// <summary>
        /// Gets or sets the error code representing an error during certificate retrieval
        /// </summary>
        /// <value>The error code for an error during certificate retrieval</value>
        public const int ErrorKeyVaultCertificateRetrieval = 1428;

        /// <summary>
        /// Gets or sets the error code represeting an error during certificate version list retrieval
        /// </summary>
        /// <value>The error code for an error during certificate version list retrieval</value>
        public const int ErrorKeyVaultCertificateVersionListRetrieval = 1429;

        /// <summary>
        /// Gets or sets the error user's current contact not found.
        /// </summary>
        /// <value>The error  user's current contact not found.</value>
        public const int ErrorUserContactNotFound = 1430;

        /// <summary>
        /// Gets or sets the error user's new contact already exists in the system.
        /// </summary>
        /// <value>The error user's new contact already exists in the system.</value>
        public const int ErrorUserContactPreexists = 1431;

        /// <summary>
        /// Gets or sets the error user's current contact is empty.
        /// </summary>
        /// <value>The error user's current contact is empty.</value>
        public const int ErrorCurrentUserContactEmpty = 1432;

        /// <summary>
        /// Gets or sets the error user's new contact is empty.
        /// </summary>
        /// <value>The error user's new contact is empty.</value>
        public const int ErrorNewUserContactEmpty = 1433;

        /// <summary>
        /// Gets or sets the error in updating user's contact.
        /// </summary>
        /// <value>The error in updating user's contact.</value>
        public const int ErrorUserContactUpdateGeneric = 1434;

        /// <summary>
        /// Gets or sets the error code for unique organization name
        /// </summary>
        public const int ErrorUniqueOrganizationNameViolation = 1435;

        /// <summary>
        /// Gets or sets the error code for organization not found
        /// </summary>
        public const int ErrorOrganizationNotFound = 1436;

        /// <summary>
        /// Gets or sets the error code for generic organization admin creation error.
        /// </summary>
        public const int ErrorGenericAddOrganizationAdmin = 1437;

        /// <summary>
        /// Gets or sets the error code for generic organization admin update error.
        /// </summary>
        public const int ErrorGenericUpdateOrganizationAdmin = 1438;

        /// <summary>
        /// Gets or sets the error code for generic organization admin delete error.
        /// </summary>
        public const int ErrorGenericDeleteOrganizationAdmin = 1439;

        /// <summary>
        /// Gets or sets the error code for exception during removal of organization data from cache.
        /// </summary>
        public const int ErrorOrganizationRemovalCache = 1440;

        /// <summary>
        /// Gets or sets the error code for exception during creation of learning path.
        /// </summary>
        public const int ErrorGenericAddLearningPath = 1441;

        /// <summary>
        /// Gets or sets the error code for exception during creation of group.
        /// </summary>
        public const int ErrorGenericAddGroup = 1442;

        /// <summary>
        /// Gets or sets the error code for one or more answers missing while uploading questions.
        /// </summary>
        public const int ErrorMissingAnswersUploadQuestions = 1443;

        /// <summary>
        /// Gets or sets the error code for one or more errors during AMSv3 migration of a media lesson.
        /// </summary>
        public const int ErrorAMSv3MigrationLesson = 1444;

        /// <summary>
        /// Gets or sets the error code for one or more user contacts invalid in the provided list.
        /// </summary>
        public const int ErrorInvalidUserContactsList = 1445;

        /// <summary>
        /// Gets or sets the error code for user course completion failure.
        /// </summary>
        public const int ErrorUserCourseCompletion = 1446;

        /// <summary>
        /// Gets or sets the error is an attempt to delete a user from an auto enroll course via the edit course users API.
        /// </summary>
        public const int ErrorAutoEnrollCourseUserDeletion = 1447;

        /// <summary>
        /// Gets or sets the error is an attempt to delete a user from a course via the edit course users API.
        /// </summary>
        public const int ErrorCourseUserDeletionGeneric = 1448;

        /// <summary>
        /// Gets or sets the error code for cache invalidation of user data based on contact.
        /// </summary>
        public const int ErrorUserContactRemovalCache = 1449;

        /// <summary>
        /// Gets or sets the error code when database could not deployed.
        /// </summary>
        public const int ErrorDatabaseDeploymentInvalidParameters = 1450;

        /// <summary>
        /// Gets or sets the error code for phone login client creation.
        /// </summary>
        public const int ErrorPhoneClientCreationInvalidParameters = 1451;

        /// <summary>
        /// Gets or sets the error in an attempt to edit more than one rules of a smart group at a time.
        /// </summary>
        public const int ErrorMultipleRulesEdit = 1453;

        /// <summary>
        /// Gets or sets the error in an attempt to delete pre-existing values from a rule in a smart group.
        /// </summary>
        public const int ErrorEditRulesValueRemoved = 1454;

        /// <summary>
        /// Gets or sets the error when there is no difference in the rules of a smart group pre and post edit rules operation.
        /// </summary>
        public const int ErrorEditRulesNoDifference = 1455;

        /// <summary>
        /// Gets or sets the error when the admin tries to delete a group that has user(s) assigned to it.
        /// </summary>
        public const int ErrorDeleteGroupUsersNotAllowed = 1456;

        /// <summary>
        /// Gets or sets the error when the admin tries to delete a group that has user(s) assigned to it.
        /// </summary>
        public const int ErrorRemoveUsersFromGroupLimitExceeded = 1457;

        /// <summary>
        /// Gets or sets the error code for removing learning path data
        /// </summary>
        public const int ErrorLearningPathRemoval = 1458;

        /// <summary>
        /// Gets or sets the error code for application startup errors.
        /// </summary>
        public const int ErrorStartupFailed = 1459;

        /// <summary>
        /// Gets or sets the error code when learning path is not found.
        /// </summary>
        public const int ErrorLearningPathNotFound = 1460;

        /// <summary>
        /// Error code for invalid user contact provided in the request.
        /// </summary>
        public const int ErrorInvalidUserContact = 1461;

        /// <summary>
        /// Gets or sets the error code when errors in deleting progress of user
        /// </summary>
        public const int ErrorDeleteProgressGeneric = 1462;

        /// <summary>
        /// Gets or sets the error code when mandatory header(s) are missing in questions CSV.
        /// </summary>
        public const int ErrorMandatoryQuestionHeadersMissing = 1463;

        /// <summary>
        /// Gets or sets the error code when header(s) are invalid in questions CSV.
        /// </summary>
        public const int ErrorInvalidQuestionHeader = 1464;

        /// <summary>
        /// Gets or sets the error code when a field could not be parsed in questions CSV.
        /// </summary>
        public const int ErrorParsingQuestionRowColumn = 1465;

        /// <summary>
        /// Gets or sets the error code when a mandatory value is missing in questions CSV.
        /// </summary>
        public const int ErrorMandatoryQuestionValueMissing = 1466;

        /// <summary>
        /// Gets or sets the error code when an answer is invalid in questions CSV.
        /// </summary>
        public const int ErrorInvalidQuestionAnswerValue = 1467;

        /// <summary>
        /// Gets or sets the error code when a choice is populated out of order in questions CSV.
        /// </summary>
        public const int ErrorInvalidQuestionChoicePopulated = 1468;

        /// <summary>
        /// Gets or sets the error code when a row could not be parsed in questions CSV.
        /// </summary>
        public const int ErrorGenericParsingQuestions = 1469;

        /// <summary>
        /// Gets or sets the error code when the question type is invalid in questions CSV.
        /// </summary>
        public const int ErrorQuestionTypeNotSupported = 1470;

        /// <summary>
        /// Gets or sets the error code when errors in content synchronization job of edge device
        /// </summary>
        public const int ErrorEdgeDeviceContentSyncJob = 1471;

        #region Custom Profile Field

        /// <summary>
        /// Gets or sets the error code when update profile field call is missing a required property.
        /// </summary>
        public const int ErrorCPFMendatoryProfileFieldMissing = 1472;

        /// <summary>
        /// Gets or sets the error code when unauthorized user tries to update non editable profile fields.
        /// </summary>
        public const int ErrorCPFNonEditableProfileFieldUpdated = 1473;

        /// <summary>
        /// Gets or sets the error code when unauthorized user tries to update a hidden profile fields.
        /// </summary>
        public const int ErrorCPFHiddenProfileFieldUpdated = 1474;

        /// <summary>
        /// Gets or sets the error code when CustomProfileField with given mapping id is not found in db.
        /// </summary>
        public const int ErrorCPFMappingIdNotFound = 1475;

        /// <summary>
        /// Gets or sets the error code when CustomProfileField with given mapping id is not found in db.
        /// </summary>
        public const int ErrorCPFCanNotUpdateProfileFieldType = 1476;

        /// <summary>
        /// Gets or sets the error code when CustomProfileField text field value type does not pass validation logic.
        /// </summary>
        public const int ErrorCPFInvalidTextfieldValue = 1477;

        /// <summary>
        /// Gets or sets the error code when CustomProfileField select field type value does not pass validation logic.
        /// </summary>
        public const int ErrorCPFInvalidSelectTypeValue = 1478;

        /// <summary>
        /// CustomProfileField create/update call payload contains duplicate mapping id.
        /// </summary>
        public const int ErrorCPFDuplicateMappingId = 1489;

        /// <summary>
        /// CustomProfileField create/update call payload is missing profile field name.
        /// </summary>
        public const int ErrorCPFNameMissing = 1490;

        /// <summary>
        /// CustomProfileField create/update call payload contains duplicate profile field names.
        /// </summary>
        public const int ErrorCPFDuplicateName = 1491;

        /// <summary>
        /// CustomProfileField create/update call payload is missing language code.
        /// </summary>
        public const int ErrorCPFLanguageCodeMissing = 1492;

        /// <summary>
        /// CustomProfileField create/update call payload contains invalid display order.
        /// </summary>
        public const int ErrorCPFDisplayOrderInvalidStart = 1493;

        /// <summary>
        /// CustomProfileField create/update call payload contains invalid display order.
        /// </summary>
        public const int ErrorCPFDisplayOrderInvalidEnd = 1494;

        /// <summary>
        /// CustomProfileField create/update call payload contains invalid display order.
        /// </summary>
        public const int ErrorCPFDuplicateDisplayOrder = 1495;

        /// <summary>
        /// Gets or sets the error code when CustomProfileField options contains duplicate values.
        /// </summary>
        public const int ErrorCPFDuplicateOption = 1496;

        /// <summary>
        /// Gets or sets the error code when CustomProfileField possible values filed download fails.
        /// </summary>
        public const int ErrorCPFOptionsFileDownloadFailed = 1497;

        /// <summary>
        /// Gets or sets the error code when unexpected exception is encountered.
        /// </summary>
        public const int ErrorCPFInternalServerError = 1498;

        /// <summary>
        /// Gets or sets the error code when user is not allowed to perform called action.
        /// </summary>
        public const int ErrorCPFUnauthorizedUser = 1499;

        /// <summary>
        /// Gets or sets the error code when user tries to perform unsupported action on type.
        /// </summary>
        public const int ErrorCPFUnsupportedOperationOnProfileFieldType = 1500;

        /// <summary>
        /// Gets or sets the error code when passed search term is missing or empty.
        /// </summary>
        public const int ErrorCPFMissingSearchTerm = 1501;

        /// <summary>
        /// Gets or sets the error code when regex for unknown data type is requested.
        /// </summary>
        public const int ErrorCPFUnknownDataType = 1502;

        /// <summary>
        /// Gets or sets the error code if Profile field name has special characters.
        /// </summary>
        public const int ErrorCPFNameContainSplCharacters = 1503;

        /// <summary>
        /// Gets or sets the error code if uploaded select type profile field options file is empty or invalid.
        /// </summary>
        public const int ErrorCPFEmptyOptionsFile = 1504;

        #endregion

        /// <summary>
        /// Gets or sets the error code when error in parsing correct answers in questions CSV.
        /// </summary>
        public const int ErrorParsingCorrectAnswerQuestionCSV = 1505;

        /// <summary>
        /// Gets or sets the error code when error in parsing optional header(s) in questions CSV.
        /// </summary>
        public const int ErrorParsingOptionalHeadersQuestionsCSV = 1506;

        /// <summary>
        /// Gets or sets the error code when CustomProfileField options contains duplicate values.
        /// </summary>
        public const int ErrorCPFDuplicateValues = 1507;

        /// <summary>
        /// Gets or sets the error code when default translation for custom profile field name is missing.
        /// </summary>
        public const int ErrorCPFDefaultNameMissing = 1508;

        /// <summary>
        /// Gets or sets the error code when error in migrating learner assessment responses in a brach transaction.
        /// </summary>
        public const int ErrorMigratingLearnerAssessmentResponsesBatchTransaction = 1509;

        /// <summary>
        /// Gets or sets the error code when error in migrating learner assessment responses.
        /// </summary>
        public const int ErrorMigratingLearnerAssessmentResponsesGeneric = 1510;

        /// <summary>
        /// Gets or sets the error code for unique tenant id
        /// </summary>
        public const int ErrorUniqueTenantIdViolation = 1511;

        /// <summary>
        /// Gets or sets the error code for trying to update lesson content
        /// </summary>
        public const int ErrorLessonContentUpdate = 1512;

        /// <summary>
        /// Gets or sets error code for unique edge device
        /// </summary>
        public const int ErrorUniqueEdgeDeviceViolation = 1513;

        /// <summary>
        /// Gets or sets error code for Edge Device registration error
        /// </summary>
        public const int ErrorEdgeDeviceUpdate = 1514;

        /// <summary>
        /// Gets or sets the error code for Edge Device not found error.
        /// </summary>
        public const int ErrorEdgeDeviceNotFound = 1515;

        /// <summary>
        /// Error code for user creation failure.
        /// </summary>
        public const int ErrorUserCreationFailed = 1516;

        /// <summary>
        /// Gets or sets the error code for fetching Edge Devices.
        /// </summary>
        public const int ErrorGetEdgeDevices = 1517;

        /// <summary>
        /// Gets or sets the error code for incorrect folder structure during scorm content upload
        /// </summary>
        public const int IncorrectScormFileStructure = 1518;

        /// <summary>
        /// Gets or sets the error code for a scorm version which is not supported
        /// </summary>
        public const int UnsupportedScormVersion = 1519;

        /// <summary>
        /// Gets or sets the error code for incorrect structure of scorm Manifest
        /// </summary>
        public const int InvalidScormManifest = 1520;

        /// <summary>
        /// Gets or sets the error code when match criterion for fill blanks type of question is invalid in questions CSV.
        /// </summary>
        public const int ErrorInvalidMatchCriterion = 1521;

        /// <summary>
        /// Gets or sets the error code when number of choices is invalid in questions CSV.
        /// </summary>
        public const int ErrorInvalidNumberOfChoices = 1522;

        /// <summary>
        /// Gets or sets the error code when choices for true false types of question is invalid in questions CSV.
        /// </summary>
        public const int ErrorInvalidChoicesTrueFalse = 1523;

        /// <summary>
        /// Gets or sets the error code when text for a fill blank type question does not have any blank in questions CSV.
        /// </summary>
        public const int ErrorBlankAbsentQuestion = 1524;

        /// <summary>
        /// Gets or sets the error code when text for a fill blank type question does not have any blank in questions CSV.
        /// </summary>
        public const int ErrorBlankCountQuestion = 1525;

        /// <summary>
        /// Gets or sets the error code when number of blanks in a fill blank type question does not match with number of match criterion.
        /// </summary>
        public const int ErrorBlankCountMatchCriterionCountMismatchQuestion = 1526;

        /// <summary>
        /// Gets or sets the error code when additional for a question type could not be serialized.
        /// </summary>
        public const int ErrorAdditionalInfoSerialization = 1527;

        /// <summary>
        /// Gets or sets the error code when additional information's value for a question type is not as expected.
        /// </summary>
        public const int ErrorAdditionalInfoValue = 1528;

        /// <summary>
        /// Gets or sets the error code when the value of blank identifier is incorrect.
        /// </summary>
        public const int ErrorInvalidBlankIdentifier = 1529;

        /// <summary>
        /// Gets or sets the error code when blank type is invalid.
        /// </summary>
        public const int ErrorInvalidBlankType = 1530;

        /// <summary>
        /// Gets or sets the error code when mandatory attributes of a question are missing.
        /// </summary>
        public const int ErrorMandatoryQuestionAttributesMissing = 1531;

        /// <summary>
        /// Gets or sets the error code when answer to a question could not deserialized.
        /// </summary>
        public const int ErrorAnswerDeserialization = 1532;

        /// <summary>
        /// Gets or sets the error code when answer(s) tp a question are missing.
        /// </summary>
        public const int ErrorAnswerMissing = 1533;

        /// <summary>
        /// Gets or sets the error code when number of blanks in a fill blank type question does not match with number of answers.
        /// </summary>
        public const int ErrorBlankCountAnswerCountMismatchQuestion = 1534;

        /// <summary>
        /// Gets or sets the error code when options to a question could not be deserialized.
        /// </summary>
        public const int ErrorQuestionOptionsDeserialization = 1535;

        /// <summary>
        /// Gets or sets the error code when the answer explanations are invalid in structure/ count for a fill blank type of question.
        /// </summary>
        public const int ErrorAnswerExplanationCountBlankCountMismatch = 1536;

        /// <summary>
        /// Gets or sets the error code when one or more possible answers to a blank of fill blank type question are empty.
        /// </summary>
        public const int ErrorFillBlankPossibleAnswer = 1537;

        /// <summary>
        /// Gets or sets the error code when the answer explanation corresponding to a true false type
        /// </summary>
        public const int ErrorTrueFalseAnswerExplanationNotSupported = 1538;

        /// <summary>
        /// Gets or sets the error code when one or more answer options are empty/ invalid.
        /// </summary>
        public const int ErrorInvalidAnswerOptions = 1539;

        /// <summary>
        /// Gets or sets the error code when one or more answer explanations could not be deserialized.
        /// </summary>
        public const int ErrorQuestionAnswerExplanationDeserialization = 1540;

        /// <summary>
        /// Gets or sets the error code when the answer explanations are invalid in structure/ count for a fill blank type of question.
        /// </summary>
        public const int ErrorAnswerExplanationCountOptionCountMismatch = 1541;

        /// <summary>
        /// Gets or sets the error code when more than one possible correct answers are provided for a blank with exact match crietrion for a fill blank type of question.
        /// </summary>
        public const int ErrorMultipleAnswersNotSupportedExactMatch = 1542;

        /// <summary>
        /// Gets or sets the error code for missing resources in scorm Manifest
        /// </summary>
        public const int ScormResourceMissing = 1543;

        /// <summary>
        /// Gets or sets the error code for missing resource identifier in scorm Manifest
        /// </summary>
        public const int ScormResourceIdentifierMissing = 1544;

        /// <summary>
        /// Gets or sets the error code for missing resource files in scorm Manifest
        /// </summary>
        public const int ScormResourceFileMissing = 1545;

        /// <summary>
        /// Gets or sets the error code for missing href in resource files inside scorm Manifest
        /// </summary>
        public const int ScormResourceFileHrefMissing = 1546;

        /// <summary>
        /// Gets or sets the error code for missing href in resources inside scorm Manifest
        /// </summary>
        public const int ScormResourceHrefMissing = 1547;

        /// <summary>
        /// Gets or sets the error code for missingorganization in scorm Manifest
        /// </summary>
        public const int ScormOrganizationMissing = 1548;

        /// <summary>
        /// Gets or sets the error code for missing default organization in scorm Manifest
        /// </summary>
        public const int ScormDefaultOrganizationMissing = 1549;

        /// <summary>
        /// Gets or sets the error code for missing default organization title in scorm Manifest
        /// </summary>
        public const int ScormDefaultOrganizationTitleMissing = 1550;

        /// <summary>
        /// Gets or sets the error code for missing default organization item in scorm Manifest
        /// </summary>
        public const int ScormDefaultOrganizationItemMissing = 1551;

        /// <summary>
        /// Gets or sets the error code for missing item data in scorm Manifest
        /// </summary>
        public const int ScormItemDataError = 1552;

        /// <summary>
        /// Gets or sets the error code for missing leaf item data in scorm Manifest
        /// </summary>
        public const int ScormLeafItemDataError = 1553;

        /// <summary>
        /// Gets or sets the error code for resource dependency in scorm Manifest
        /// </summary>
        public const int ScormResourceDependencyError = 1554;

        /// <summary>
        /// Gets or sets the error code for course delete content sync operation
        /// </summary>
        public const int ErrorContentSyncCourseDelete = 1555;

        /// <summary>
        /// Gets or sets the error job not found.
        /// </summary>
        /// <value>The error job not found.</value>
        public const int ErrorJobNotFound = 1556;

        /// <summary>
        /// Gets or sets the error invalid lesson ids.
        /// </summary>
        /// <value>The error invalid lesson ids.</value>
        public const int ErrorInvalidLessonIds = 1557;

        /// <summary>
        /// Gets or sets the error invalid course access.
        /// </summary>
        /// <value>The error invalid course access.</value>
        public const int ErrorInvalidCourseAccess = 1558;

        /// <summary>
        /// Gets or sets the error invalid quiz ids.
        /// </summary>
        /// <value>The error invalid quiz ids.</value>
        public const int ErrorInvalidQuizIds = 1559;

        /// <summary>
        /// Gets or sets the error invalid question ids.
        /// </summary>
        /// <value>The error invalid question ids.</value>
        public const int ErrorInvalidQuestionIds = 1560;

        /// <summary>
        /// Gets or sets the error failed quiz progress import.
        /// </summary>
        /// <value>The error failed quiz progress import.</value>
        public const int ErrorFailedQuizProgressImport = 1561;

        /// <summary>
        /// Gets or sets the error no. of answers mismatch.
        /// </summary>
        /// <value>The error no. of answers mismatch.</value>
        public const int ErrorNumberAnswersMismatch = 1562;

        /// <summary>
        /// Gets or sets the error answer not present.
        /// </summary>
        /// <value>The error answer not present.</value>
        public const int ErrorAnswerNotPresent = 1563;

        /// <summary>
        /// Error code for association value not specified in request
        /// </summary>
        public const int ErrorCPFAssociationValueNotSpecified = 1564;

        /// <summary>
        /// Error code for maximum custom profile field count reached
        /// </summary>
        public const int ErrorCPFMaxCountLimitReached = 1565;

        /// <summary>
        /// Error code for top level field missing in custom profile field list
        /// </summary>
        public const int ErrorCPFTopLevelFieldNotSpecified = 1566;

        /// <summary>
        /// Error code for invalid top level field type
        /// </summary>
        public const int ErrorCPFInvalidTopLevelFieldType = 1567;

        /// <summary>
        /// Error code for cannot delete top level field with active dependency
        /// </summary>
        public const int ErrorCPFCannotDeleteNestedField = 1568;

        /// <summary>
        /// Error code for top level field missing in smart group rule query
        /// </summary>
        public const int ErrorSGRTopLevelFieldNotSpecified = 1569;

        /// <summary>
        /// Error code for association value count zero in dependent field
        /// </summary>
        public const int ErrorCPFAssociationValueCount = 1570;

        /// <summary>
        /// Error code for invalid top level association value
        /// </summary>
        public const int ErrorCPFStrayAssociationValue = 1571;

        /// <summary>
        /// Error code for nested fields must always be editable
        /// </summary>
        public const int ErrorCPFNestedFieldsAlwaysEditable = 1572;

        /// <summary>
        /// Error code for nested fields must always be visible
        /// </summary>
        public const int ErrorCPFNestedFieldsAlwaysVisible = 1573;

        /// <summary>
        /// Error code for dependent field must inherit mandatory property
        /// </summary>
        public const int ErrorCPFDependentFieldInheritMandatory = 1574;

        #region User

        /// <summary>
        /// Gets or sets the error code when user identity is invalid.
        /// </summary>
        public const int InvalidUserIdentity = 1575;

        /// <summary>
        /// Gets or sets the error code when db operation fails.
        /// </summary>
        public const int DbOperationFailed = 1576;

        /// <summary>
        /// Invalid Global Setting JSON
        /// </summary>
        public const int InvalidGlobalSettingsJSON = 1577;

        /// <summary>
        /// Settings Not found for provided organization id
        /// </summary>
        public const int OrganizationSettingsNotFound = 1578;

        #endregion

        /// <summary>
        /// Error code returned when an error occurs while bootstrapping Course user registration
        /// </summary>
        public const int ErrorBootstrapCourseUserRegistrationProgress = 1579;
    }
}
