import { ApplicationInsights, SeverityLevel } from '@microsoft/applicationinsights-web'
import { ReactPlugin } from "@microsoft/applicationinsights-react-js";
import { detect } from 'detect-browser';
const browser = detect();

const appInsights = new ApplicationInsights({ config: {
  connectionString: window.appInsightsConnectionString,
  maxBatchInterval: 0,
  disableFetchTracking: true
} });

window.isAppInsightEnabled && appInsights.loadAppInsights();

export const IEventPages = {
    sideNavBar: 'SideNavBar',
    appNavBar: 'AppNavBar',
    analytics: 'Analytics',
    content: 'Content',
    marketplace: 'Marketplace',
    learningpath: 'Learningpath',
    organizationAdministrators: 'OrganizationAdministrators',
    manageSuperAdministrators: 'ManageSuperAdministrators',
    allUsers: 'AllUsers',
    groupUsers: 'GroupUsers',
    generalSettings: 'GeneralSettings',
    brandSettings: 'BrandSettings',
    certificateSettings: 'CertificateSettings',
    mobileAppSettings: 'MobileAppSettings',
    extendedProfileSettings: 'ExtendedProfileSettings',
};

export const IEventTypes = {
    click: 'Click',
    search: 'Search',
    change: 'Change',
};

export const IEventNames = {
    categoryDownloadAnalyticsClick: 'Category_Download_Analytics_Click',
    courseDownloadAnalyticsClick: 'Course_Download_Analytics_Click',
    lessonsDownloadAnalyticsClick: 'Lessons_Download_Analytics_Click',
    learnerPerformanceDownloadAnalyticsClick: 'Learner_Performance_Download_Analytics_Click',
    assessmentsDownloadAnalyticsClick: 'Assessments_Download_Analytics_Click',
    languageDropdownChange: 'Language_Dropdown_Change',
    addCourseAdministratorClick: 'Add_Course_Administrator_Click',
    addCategoryAdministratorClick: 'Add_Category_Administrator_Click',
    deleteCourseAdministratorClick: 'Delete_Course_Administrator_Click',
    deleteCategoryAdministratorClick: 'Delete_Category_Administrator_Click',
    bulkUploadCoursesClick: 'Bulk_Upload_Courses_Click',
    categoryDownloadClick: 'Category_Download_Click',
    downloadCourseContentClick: 'Download_Course_Content_Click',
    categoryDeleteClick: 'Category_Delete_Click',
    courseDeleteClick: 'Course_Delete_Click',
    addNewCourseClick: 'Add_New_Course_Click',
    editCourseClick: 'Edit_Course_Click',
    bulkUploadLessonsClick: 'Bulk_Upload_Lessons_Click',
    bulkUploadCoursesClick: 'Bulk_Upload_Courses_Click',
    marketplaceImportClick: 'Marketplace_Import_Click',
    deleteLearningPathClick: 'Delete_Learning_Path_Click',
    manageLearningPathAdminClick: 'Manage_Learning_Path_Admin_Click',
    deleteAdministratorLearningPathClick: 'Delete_Administrator_Learning_Path_Click',
    addUserLearningPathClick: 'Add_User_Learning_Path_Click',
    addCategoriesCoursesLearningPathClick: 'Add_Categories_Courses_Learning_Path_Click',
    removeCategoriesCoursesLearningPathClick: 'Remove_Categories_Courses_Learning_Path_Click',
    addLessonClick: 'Add_Lesson_Click',
    saveQuizClick: 'Save_Quiz_Click',
    saveLessonClick: 'Save_Lesson_Click',
    editLessonClick: 'Edit_Lesson_Click',
    editOrganizationClick: 'Edit_Organization_Click',
    deleteOrganizationClick: 'Delete_Organization_Click',
    removeGlobalAdminClick: 'Remove_Global_Admin_Click',
    addGlobalAdminClick: 'Add_Global_Admin_Click',
    bulkUploadUsersClick: 'Bulk_Upload_Users_Click',
    addSingleUserClick: 'Add_Single_User_click',
    deleteUsersClick: 'Delete_Users_Click',
    downloadAllUsersClick: 'Download_All_Users_Click',
    editUserClick: 'Edit_User_Click',
    addGroupClick: 'Add_Group_Click',
    removeGroupClick: 'Remove_Group_Click',
    addGroupAdminClick: 'Add_Group_Admin_Click',
    deleteGroupAdminClick: 'Delete_Group_Admin_Click',
    addRulesSmartGroupClick: 'Add_Rules_Smart_Group_Click',
    deleteUserClick: 'Delete_User_Click',
    deleteUserCommandbarClick: 'Delete_User_Commandbar_Click',
    sendNotificationsUserClick: 'Send_Notifications_User_Click',
    categoryCreateClick: 'Category_Create_Click',
    categoryEditClick: 'Category_Edit_Click',
    downloadGroupUsersClick: 'Download_Group_Users_Click',
    updateCoursesGroupClick: 'Update_Courses_Group_Click',
    upsertLearningPathCoursesClick: 'Upsert_Learning_Path_Courses_Click',
    createLearningPathClick: 'Create_Learning_Path_Click',
    editLearningPathClick: 'Edit_Learning_Path_Click',
    addOrganizationClick: 'Add_Organization_Click',
    addOrganizationAdminClick: 'Add_Organization_Admin_Click',
    deleteOrganizationAdminClick: 'Delete_Organization_Admin_Click',
    portalNameChange: 'Portal_Name_Change',
    privacyTermsChange: 'Privacy_Terms_Change',
    privacyTermsToggleChange: 'Privacy_Terms_Toggle_Change',
    defaultLanaguageChangeClick: 'Default_Lanaguage_Change_Click',
    restrictedUserAccessToggleChange: 'Restricted_User_Access_Toggle_Change',
    restrictedCourseAssignmentToggleChange: 'Restricted_Course_Assignment_Toggle_Change',
    generalSettingsUpdateClick: 'General_Settings_Update_Click',
    updateSelectedLanguagesClick: 'Update_Selected_Languages_Click',
    brandLogoReplaceClick: 'Brand_Logo_Replace_Click',
    bannerImageReplaceClick: 'Banner_Image_Replace_Click',
    welcomeTextChange: 'Welcome_Text_Change',
    themeColorChange: 'Theme_Color_Change',
    showColorPickerClick: 'Show_Color_Picker_Click',
    colorPickerChange: 'Color_Picker_Change',
    footerTitleChange: 'Footer_Title_Change',
    footerTextChange: 'Footer_Text_Change',
    brandSettingsSaveClick: 'Brand_Settings_Save_Click',
    showAddNewCertificateClick: 'Show_Add_New_Certificate_Click',
    previewCertificateClick: 'Preview_Certificate_Click',
    deleteCertificateClick: 'Delete_Certificate_Click',
    addNewCertificateClick: 'Add_New_Certificate_Click',
    updateCertificateClick: 'Update_Certificate_Click',
    hideAddCertificateClick: 'Hide_Add_New_Certificate_Click',
    cancelEditCertificateClick: 'Cancel_Edit_Certificate_Click',
    changeTemplateCertificateFileClick: 'Change_Template_Certificate_File_Click',
    deleteCertificateIconClick: 'Delete_Certificate_Icon_Click',
    certificateNameChange: 'Certificate_Name_Change',
    certificateLanguageChange: 'Certificate_Language_Change',
    toggleCustomizeCertificateText: 'Toggle_Customize_Certificate_Text',
    customizeCertificateTextChange: 'Customize_Certificate_Text_Change',
    applyMobileAppChangesClick: 'Apply_MobileApp_Changes_Click',
    mobileAppNameChange: 'MobileApp_Name_Change',
    mobileAppShortNameChange: 'MobileApp_Short_Name_Change',
    mobileAppThemeColorChange: 'MobileApp_Theme_Color_Change',
    mobileAppColorObjChange: 'MobileApp_Color_Obj_Change',
    mobileAppLogoChange: 'MobileApp_Logo_Change',
    addNewProfileFieldClick: 'Add_New_Profile_Field_Click',
    showPublishProfileFieldsClick: 'Show_Publish_Profile_Fields_Click',
    confirmPublishProfileFieldsClick: 'Confirm_Publish_Profile_Fields_Click',
    profileFieldTitleChange: 'Profile_Field_Title_Change',
    editProfileFieldClick: 'Edit_Profile_Field_Click',
    deleteProfileFieldClick: 'Delete_Profile_Field_Click',
    toggleMandatoryProfileFieldClick: 'Toggle_Mandatory_Profile_Field_Click',
    toggleReadOnlyProfileFieldClick: 'Toggle_ReadOnly_Profile_Field_Click',
    toggleHiddenProfileFieldClick: 'Toggle_Hidden_Profile_Field_Click',
    updateProfileFieldTranslationsClick: 'Update_Profile_Field_Translations_Click',
    addMoreLanguageTranslationsClick: 'AddMore_Language_Translations_Click',
    addProfileFieldOptionClick: 'Add_Profile_Field_Option_Click',
    profileFieldOptionTitleChange: 'Profile_Field_Option_Title_Change',
    removeProfileFieldOptionClick: 'Remove_Profile_Field_Option_Click',
    removeTranslationClick: 'Remove_Translation_Click',
    updateTranslationFieldChange: 'Update_Translation_Field_Change',
    updateTranslationFieldChange: 'Update_Translation_Field_Change',
    createMeetingClick: 'Create_Meeting_Click',
    downloadUserDataClick: 'Download_User_Data_Click',
    userSearchChange: 'User_Search_Change',
    categorySearchChange: 'Category_Search_Change',
    courseSearchChange: 'Course_Search_Change',
    groupSearchChange: 'Group_Search_Change',
    bulkUploadProfileFieldOptionsClick: 'BulkUpload_Profile_Field_Options_Click',
    updateUserRulesClick: 'Update_User_Rules_Click',
    removeUserRuleClick: 'Remove_User_Rule_Click',
    summarizeContentClick: "Summarize_content_click",
};

export function trackException(error, scenario){
    const properties = {
        'scenario': scenario,
        'stacktrace': error,
        'browser': browser.name,
        'os': browser.os,
        'version': browser.version,
        'url': window.location.href,
        'userIdHash': window.userIdHash
    };
    if(window.isAppInsightEnabled) {
        appInsights.trackException({exception: error, severityLevel: SeverityLevel.Error, properties: properties});
        appInsights.flush();
    }
};

export function trackTrace(traceMessage){
    if(window.isAppInsightEnabled) {
        appInsights.trackTrace({message: traceMessage});
        appInsights.flush();
    }
};

export function trackEvent(eventObject = {}) {
    const { name = "", pageName = "", eventType = "", metadata = {}} = eventObject;
    const { userIdHash, isAppInsightEnabled } = window;
    if(isAppInsightEnabled) {
        appInsights.trackEvent({
            name: name,
            properties: {
                userIdHash: userIdHash,
                event_type: eventType,
                page_name: pageName,
                publishedTelemetry: true,
                metadata: { ...metadata }
            }
        });
        appInsights.flush();
    }
};

let reactPlugin = new ReactPlugin();
let appInsightsStandard = null;

const createTelemetryService = () => {
  const initialize = (appInsightsConnectionString, browserHistory) => {
    if (browserHistory && appInsightsConnectionString) {
      appInsightsStandard = new ApplicationInsights({
        config: {
          connectionString: appInsightsConnectionString,
          maxBatchInterval: 0,
          autoTrackPageVisitTime: true,
          disableFetchTracking: false,
          extensions: [reactPlugin],
          extensionConfig: {
            [reactPlugin.identifier]: {
              history: browserHistory,
            },
          },
        },
      });
      
    isAppInsightEnabled && appInsightsStandard.loadAppInsights();
    }
  };

  return { reactPlugin, appInsightsStandard, initialize };
};

export const ai = createTelemetryService();
export const getAppInsights = () => appInsightsStandard;