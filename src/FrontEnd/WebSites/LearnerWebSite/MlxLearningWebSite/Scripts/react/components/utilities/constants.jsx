export const defaultImage = "/Content/images/blank_profile.png";
export const AuthenticationIdentityType_Email = 1;
export const AuthenticationIdentityType_Phone = 2;
export const AuthenticationIdentityType_Azure_AD = 4;
export const AutoEnrollmentId = 1;
export const ClientContentUploadContainer = 'clientcontentuploadcontainer';
export const MicrosoftTeams = "MicrosoftTeams";
export const sampleCoursesFilePath = "/Content/SampleFiles/sample-courses.zip";
export const sampleLessonsFilePath = "/Content/SampleFiles/sample-lessons.zip";
export const sampleCertificateTemplateFilePath = "/Content/SampleFiles/sample-certificate-template.pptx";
export const MinimumLengthOfSearchQuery = 3;
export const HiddenIconImage = "/Content/images/Hidden_IconImage.svg"
export const MandatoryIconImage = "/Content/images/Mandatory_IconImage.svg"
export const NonEditableIconImage = "/Content/images/NonEditable_IconImage.svg"
export const AppConfig = {
  acceptedQuizImageTypes: ['image/jpeg', 'image/jpg', 'image/png'],
  acceptedQuizImageExts: ['.jpg', '.jpeg', '.png'],
  maxSize: 1000,
  optionHtmlWrapper: (src, fileName, caption) => `<figure><img src='${src}' alt='${fileName}'><figcaption>${caption}</figcaption></figure>`,
  systemDefaultTemplate: { key: 0, text: "System Default Template" },
  uploadTypes: Object.freeze({ "Certificate": "Certificate", "Image": "image" }),
  entityTypes: Object.freeze({ "College": "College" }),
  defaultOrganization: { key: 1, text: "Default" },
  defaultOrganizationIdNamePair: { id: 1, name: "Default" },
  signOutUrl: window.isHubDevice ? '/Account/LogOut' : '/FederatedSignIn/SignOut',
  commonOrganization: { key: 1, text: "Common" },
  commonOrganizationIdNamePair: { id: 1, name: "Common" },
  defaultOrganizationFilter: 'All',
}
export const ProfileConfig = {
  FirstNameMappingId: -1,
  LastNameMappingId: -2,
  FirstNameKey: "First Name",
  LastNameKey: "Last Name",
  PrimaryContactKeys: ["Phone Number", "Email Address", "Contact", "OfflineUniqueId"],
}

export const ProfileFormTranslationKeys = {
  'First Name': 'FirstName',
  'Last Name': 'LastName',
  'Email Address': 'EmailAdd',
  'Phone Number': 'AuthenticationIdentityType_2',
  'Contact': 'Contact',
  'OfflineUniqueId': 'OfflineContactInfo',
};

export const RulesScenarios = {
  create: 'CREATE_GROUP',
  edit: 'EDIT_RULES',
};

export const PrefillFeedbackFormLink = "https://docs.microsoft.com/en-us/azure/industry/training-services/microsoft-community-training/content-management/create-content/create-course-category/add-feedback-form-for-a-course#prefilling-the-feedback-form";

export const certificateTemplateStringInstructionsLink = "https://docs.microsoft.com/en-us/azure/industry/training-services/microsoft-community-training/settings/customize-the-certificate-template";
export const defaultCertificateTemplateString = `<div style='text-align:center;font-size:1em;line-height:1.9em'>
This is to certify that
<div style='font-size:1.54em'>
    <b>[First Name] [Last Name]</b>
</div>
<div>
    has successfully completed the course
</div>
<b>[Course Name]</b>
<div>
    offered by [Instance Name] on [Course Completion Date] with a score of [AVERAGE EXAM SCORE]%.
</div>
</div>`;

export const TimeInterval_100ms = 100;

export const appLanguages = {
  'en-US': { displayNativeName: 'English (United States)', displayEnglishName: 'English', code: 'en-US', enableRTL: false },
  'hi-IN': { displayNativeName: 'हिन्दी (भारत)', displayEnglishName: 'Hindi', code: 'hi-IN', enableRTL: false },
  'te-IN': { displayNativeName: 'తెలుగు (భారతదేశం)', displayEnglishName: 'Telugu', code: 'te-IN', enableRTL: false },
  'ar-SA': { displayNativeName: 'العربية (المملكة العربية السعودية)', displayEnglishName: 'Arabic', code: 'ar-SA', enableRTL: true },
  'vi-VN': { displayNativeName: 'Tiếng Việt (Việt Nam)', displayEnglishName: 'Vietnamese', code: 'vi-VN', enableRTL: false },
  'ms-MY': { displayNativeName: 'Melayu (Malaysia)', displayEnglishName: 'Malay (Latin)', code: 'ms-MY', enableRTL: false },
  'es-ES': { displayNativeName: 'Español (España, alfabetización internacional)', displayEnglishName: 'Spanish', code: 'es-ES', enableRTL: false },
  'fr-FR': { displayNativeName: 'Français (France)', displayEnglishName: 'French', code: 'fr-FR', enableRTL: false },
  'tt-TT': { displayNativeName: 'Tetum', displayEnglishName: 'Tetum', code: 'tt-TT', enableRTL: false },
  'lt-LT': { displayNativeName: 'Lietuvių (Lietuva)', displayEnglishName: 'Lithuanian', code: 'lt-LT', enableRTL: false },
  'sq-AL': { displayNativeName: 'Shqip (Shqipëri)', displayEnglishName: 'Albanian', code: 'sq-AL', enableRTL: false },
  'sr-Cyrl-CS': { displayNativeName: 'српски (Србија)', displayEnglishName: 'Serbian(Cyrillic, Serbia)', code: 'sr-Cyrl-CS', enableRTL: false },
  'uk-UA': { displayNativeName: 'У​країнська (Україна)', displayEnglishName: 'Ukrainian', code: 'uk-UA', enableRTL: false },
  'so-SO': { displayNativeName: 'Soomaali (Soomaaliya)', displayEnglishName: 'Somali (Latin)', code: 'so-SO', enableRTL: false },
  'tg-Cyrl-TJ': { displayNativeName: 'Т​оҷикӣ (Тоҷикистон)', displayEnglishName: 'Tajik (Cyrillic)', code: 'tg-Cyrl-TJ', enableRTL: false },
  'ku-Arab-IQ': { displayNativeName: 'کوردیی ناوەڕاست (عێراق)', displayEnglishName: 'Central Kurdish', code: 'ku-Arab-IQ', enableRTL: true },
  'lo-LA': { displayNativeName: 'ລາວ (ລາວ)', displayEnglishName: 'LAO', code: 'lo-LA', enableRTL: false },
  'or-IN': { displayNativeName: 'ଓଡ଼ିଆ (ଭାରତ)', displayEnglishName: 'Odia', code: 'or-IN', enableRTL: false },
  'pt-BR': { displayNativeName: 'Português (Brasil)', displayEnglishName: 'Portuguese', code: 'pt-BR', enableRTL: false },
  'pt-PT': { displayNativeName: 'português (Portugal)', displayEnglishName: 'Portuguese (Portugal)', code: 'pt-PT', enableRTL: false },
  'th-TH': { displayNativeName: 'ไทย (ไทย)', displayEnglishName: 'Thai', code: 'th-TH', enableRTL: false },
  'bn-IN': { displayNativeName: 'বাংলা (ভারত)', displayEnglishName: 'Bangla (India)', code: 'bn-IN', enableRTL: false },
  'fi-FI': { displayNativeName: 'Suomi (Suomi)', displayEnglishName: 'Finnish', code: 'fi-FI', enableRTL: false },
  'sv-SE': { displayNativeName: 'Svenska (Sverige)', displayEnglishName: 'Swedish', code: 'sv-SE', enableRTL: false },
  'zh-CN': { displayNativeName: '中文(中国)', displayEnglishName: 'Chinese (Simplified)', code: 'zh-CN', enableRTL: false },
  'zh-TW': { displayNativeName: '中文(台灣)', displayEnglishName: 'Chinese (Traditional)', code: 'zh-TW', enableRTL: false },
  'nl-NL': { displayNativeName: 'Nederlands (Nederland)', displayEnglishName: 'Dutch', code: 'nl-NL', enableRTL: false },
  'rw-RW': { displayNativeName: 'Kinyarwanda (U Rwanda)', displayEnglishName: 'Kinyarwanda', code: 'rw-RW', enableRTL: false },
  'id-ID': { displayNativeName: 'Indonesia (Indonesia)', displayEnglishName: 'Indonesian', code: 'id-ID', enableRTL: false },
  'fil-PH': { displayNativeName: 'Filipino (Pilipinas)', displayEnglishName: 'Filipino', code: 'fil-PH', enableRTL: false },
  'km-KH': { displayNativeName: 'ខ្មែរ (កម្ពុជា)', displayEnglishName: 'Khmer', code: 'km-KH', enableRTL: false },
  'ru-RU': { displayNativeName: '​русский (Россия)', displayEnglishName: 'Russian', code: 'ru-RU', enableRTL: false },
  'ja-JP': { displayNativeName: '日本語 (日本)', displayEnglishName: 'Japanese', code: 'ja-JP', enableRTL: false },
  'uz-Latn-UZ': { displayNativeName: '​o‘zbek (Oʻzbekiston)', displayEnglishName: 'Uzbek (Latin)', code: 'uz-Latn-UZ', enableRTL: false },
  'sr-Latn-ME': { displayNativeName: 'Crnogorski', displayEnglishName: 'Serbian(Latin, Montenegro)', code: 'sr-Latn-ME', enableRTL: false },
  'sr-Cyrl-ME': { displayNativeName: 'Црнoгорски', displayEnglishName: 'Serbian(Cyrillic, Montenegro)', code: 'sr-Cyrl-ME', enableRTL: false },
  'sr-Latn-BA': { displayNativeName: '​srpski (Srbija)', displayEnglishName: 'Serbian (Latin, Serbia)', code: 'sr-Latn-BA', enableRTL: false },
  'my-MM': { displayNativeName: 'မြန်မာ (မြန်မာ)', displayEnglishName: 'Burmese', code: 'my-MM', enableRTL: false },
  'it-IT': { displayNativeName: 'Italiano (Italia)', displayEnglishName: 'Italian', code: 'it-IT', enableRTL: false },
  'af-ZA': { displayNativeName: 'Afrikaans (Suid-Afrika)', displayEnglishName: 'Afrikaans', code: 'af-ZA', enableRTL: false },
  'am-ET': { displayNativeName: 'አማርኛ (ኢትዮጵያ)', displayEnglishName: 'Amharic', code: 'am-ET', enableRTL: false },
  'he-IL': { displayNativeName: 'עברית (ישראל)', displayEnglishName: 'Hebrew', code: 'he-IL', enableRTL: true },
  'de-DE': { displayNativeName: 'Deutsch (Deutschland)', displayEnglishName: 'German', code: 'de-DE', enableRTL: false },
  'ta-IN': { displayNativeName: 'தமிழ் (இந்தியா)', displayEnglishName: 'Tamil', code: 'ta-IN', enableRTL: false },
  'pl-PL': { displayNativeName: 'Polski (Polska)', displayEnglishName: 'Polish', code: 'pl-PL', enableRTL: false },
  'kk-KZ': { displayNativeName: '​қазақ тілі (Қазақстан)', displayEnglishName: 'Kazakh', code: 'kk-KZ', enableRTL: false },
  'hu-HU': { displayNativeName: '​magyar (Magyarország)', displayEnglishName: 'Hungarian', code: 'hu-HU', enableRTL: false },
  'ky-KG': { displayNativeName: '​кыргызча (Кыргызстан)', displayEnglishName: 'Kyrgyz', code: 'ky-KG', enableRTL: false },
  'bg-BG': { displayNativeName: '​български (България)', displayEnglishName: 'Bulgarian', code: 'bg-BG', enableRTL: false },
  'ur-PK': { displayNativeName: 'اُردو (پاکستان)', displayEnglishName: 'Urdu', code: 'ur-PK', enableRTL: true },
  'rm-CH': { displayNativeName: '​rumantsch (Svizra)', displayEnglishName: 'Romansh', code: 'rm-CH', enableRTL: false },
  'bs-Latn-BA': { displayNativeName: '​bosanski (Bosna i Hercegovina)', displayEnglishName: 'Bosnian (Latin)', code: 'bs-Latn-BA', enableRTL: false },
  'ro-RO': { displayNativeName: '​română (România)', displayEnglishName: 'Romanian', code: 'ro-RO', enableRTL: false },
  'fo-FO': { displayNativeName: '​føroyskt (Føroyar)', displayEnglishName: 'Faroese', code: 'fo-FO', enableRTL: false },
  'sk-SK': { displayNativeName: '​slovenčina (Slovensko)', displayEnglishName: 'Slovak', code: 'sk-SK', enableRTL: false },
  'hr-HR': { displayNativeName: '​hrvatski (Hrvatska)', displayEnglishName: 'Croatian', code: 'hr-HR', enableRTL: false },
  'pa-IN': { displayNativeName: 'ਪੰਜਾਬੀ (ਭਾਰਤ)', displayEnglishName: 'Punjabi (Gurmukhi)', code: 'pa-IN', enableRTL: false },
  'gu-IN': { displayNativeName: 'ગુજરાતી (ભારત)', displayEnglishName: 'Gujarati', code: 'gu-IN', enableRTL: false },
  'mr-IN': { displayNativeName: 'मराठी (भारत)', displayEnglishName: 'Marathi', code: 'mr-IN', enableRTL: false },
  'kn-IN': { displayNativeName: 'ಕನ್ನಡ (ಭಾರತ)', displayEnglishName: 'Kannada', code: 'kn-IN', enableRTL: false },
  'ml-IN': { displayNativeName: 'മലയാളം (ഇന്ത്യ)', displayEnglishName: 'Malayalam', code: 'ml-IN', enableRTL: false },
  'as-IN': { displayNativeName: 'অসমীয়া (ভাৰত)', displayEnglishName: 'Assamese', code: 'as-IN', enableRTL: false },
  'cy-GB': { displayNativeName: 'Cymraeg', displayEnglishName: 'Welsh', code: 'cy-GB', enableRTL: false },
  'sr-latn-rs': { displayNativeName: 'srpski (Srbija)', displayEnglishName: 'Serbian (Latin, Serbia)', code: 'sr-latn-rs', enableRTL: false },
  'sr-cyrl-rs': { displayNativeName: 'српски (Србија)', displayEnglishName: 'Serbian (Cyrillic, Serbia)', code: 'sr-cyrl-rs', enableRTL: false },
  'sr-Cyrl-BA': { displayNativeName: 'српски (Босна и Херцеговина)', displayEnglishName: 'Serbian (Cyrillic, Bosnia and Herzegovina)', code: 'sr-Cyrl-BA', enableRTL: false },
  'bn-BD': { displayNativeName: 'বাংলা (বাংলাদেশ)', displayEnglishName: 'Bangla (Bangladesh)', code: 'bn-BD', enableRTL: false },
  'prs-AF': { displayNativeName: 'درى (افغانستان)', displayEnglishName: 'Dari (Afghanistan)', code: 'prs-AF', enableRTL: true },
  'ps-AF': { displayNativeName: 'پښتو (افغانستان)', displayEnglishName: 'Pashto (Afghanistan)', code: 'ps-AF', enableRTL: true },
  'sw-CD': { displayNativeName: 'Kiswahili', displayEnglishName: 'Kiswahili', code: 'sw-CD', enableRTL: false },
  'ne-NP': { displayNativeName: 'नेपाली (नेपाल)', displayEnglishName: 'Nepali (Nepal)', code: 'ne-NP', enableRTL: false }
};

export const TeamsMaxParticipationLimit = 500;

export const MsLearnContentId = 1;
export const DigitalContentContentId = 2;
export const MctCourseContentId = 3;
export const MsLearnImportType = "MsLearn";
export const MsDigitalContentImportType = "MsDigitalContent";

export const MultiChoiceQuestionTypeId = 1;
export const SingleChoiceQuestionTypeId = 2;
export const FillInTheBlanksQuestionTypeId = 3;
export const TrueOrFalseQuestionTypeId = 4;

export const ExactAnswer = 0;
export const ContainsAnswer = 1;
export const OpenEntry = 0;

export const False = 0;
export const True = 1;
export const DefaultOrganizationKey = 1;

export const ProfileFieldTypes = {
  string: "TextfieldType",
  dropdown: "DropdownType",
  multiselect: "MultiselectType",
};

export const textFieldIcon = "/Content/images/group_textfield_icon.svg";
export const singleChoiceIcon = "/Content/images/group_singlechoice_icon.svg";
export const multiChoiceIcon = "/Content/images/group_multichoice_icon.svg";

export const defaultProfileFieldPossibleValue = {
  "associationValue": null,
  "value": "",
  "isEdit": true,
  "isDelete": true,
  "isNew": true
};

export const profileFieldDependency = Object.freeze({
  "checkbox": 1,
  "dropdown": 2
});

export const newDependentProfileFieldsLength = 2;
export const newIndependentProfileFieldsLength = 4;
export const defaultLanguageErrorData = { LanguageCode: '', Description: '', Value: '' };
export const defaultValidationData = { ErrorMessage: [{ ...defaultLanguageErrorData }], Regex: '', format: '' };

export const Default_Image = "/Content/images/media_fallback_icon_350px.png";

export const FileExtensionLessonType = {
  'ppt': 'Ppt',
  'pptx': 'Pptx',
  'pdf': 'Pdf',
  'epub': 'Epub',
  'doc': 'Doc',
  'docx': 'Docx',
  'xls': 'Xls',
  'xlsx': 'Xlsx'
}

export const scormLessonType = "Scorm1_2";

export const addSigleUserClickFromSelectedGroup = 'clicked_for_selected_group';
export const addSingleUserClickFromSideBar = 'clicked_from_users_side_bar';

export const MaxCustomProfileFieldOptions = 10;
export const defaultLogoImage = '/Content/images/default_logo.png';
export const defaultBannerImage = '/Content/images/default_bannerimage.png';
export const TWADocumentationLink = 'https://docs.microsoft.com/en-us/azure/industry/training-services/microsoft-community-training/infrastructure-management/install-your-platform-instance/create-publish-mobile-app#option-1-creating-a-progressive-web-application-pwa-for-android';

export const userActions = {
  UpdateLearningPathCourses: "UpdateLearningPathCourses",
  UploadProgress:"UploadProgress",
  DeletingUser:"DeletingUser",
  UploadingBulkUser:"UploadingBulkUser",
  UpdatingCategory:"UpdatingCategory",
  UpdatingCourseImage:"UpdatingCourseImage",
  UpdatingCourse:"UpdatingCourse",
  DeletingCourse:"DeletingCourse",
  PublishingCourse:"PublishingCourse",
  DeletingGroupUser:"DeletingGroupUser",
  UpdatingGroupCourse:"UpdatingGroupCourse",
  UpdatingRule:"UpdatingRule",
  AssigningLearningPath:"AssigningLearningPath",
  UpdatingSetting:"UpdatingSetting",
  BulkMigration : "BulkMigration"
};

export const asyncJobStatuses = {
  InProgress: "InProgress",
  Failed: "Failed",
  Succeeded: "Success",
  Submitted: "InProgress",
}