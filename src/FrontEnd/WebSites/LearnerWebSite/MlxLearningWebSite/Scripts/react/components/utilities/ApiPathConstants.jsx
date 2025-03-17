const BASE_URL = '/api/v1';
const v2_BASE_URL = '/api/v2';

export const categoriesDownloadUrl = '/api/v1/Reports/Overview/Categories/';

export const uploadToBlobUrl = '/home/UploadToBlob';

export const getCoursesDownloadUrl = (offerId) => `/api/v1/Reports/Category/${offerId}/Courses`;

export const getLearnersDownloadUrl = (courseId) => `/api/v1/Reports/Course/${courseId}/Learners`;

export const getLessonsDownloadUrl = (courseId) => `/api/v1/Reports/Course/${courseId}/Lessons`;

export const getQuizzesDownloadUrl = (courseId) => `/api/v1/Reports/Course/${courseId}/Quizzes`;

export const getCategoryPageUrl = (offerId, offerName) => `/analytics/catergory?offerId=${offerId}&OfferName=${encodeURIComponent(offerName)}`;

export const getCoursePageUrl = (offerId, moduleId, moduleName) => `/analytics/course?offerId=${offerId}&courseId=${moduleId}&courseName=${encodeURIComponent(moduleName)}`;

export const addUserUrl = (organizationId) => `/api/v1/Users?orgId=${organizationId}`
export const getAllUsersAjaxUrl = (orgFilterId, page, limit) => {
  return `/api/v1/admin/users?skip=${page * limit}${
    typeof orgFilterId === "number" ? `&orgId=${orgFilterId}` : ""
  }`;
};

export const getSearchBoxUrl = (val, orgFilterId) => {
  return `/api/v1/users?searchTerm=${val}${
    typeof orgFilterId === "number" ? `&orgId=${orgFilterId}` : ""
  }`;
};

export const apiConstants = {
  getOrganizations: `${BASE_URL}/organization`,
  addOrganization: `${BASE_URL}/organization`,
  updateOrganization: (divId) => `${BASE_URL}/organization/${divId}`,
  deleteOrganization: (divId) => `${BASE_URL}/organization/${divId}`,
  getOrganizationAdmins: `${BASE_URL}/organizationadministrator`,
  addOrganizationAdmin: `${BASE_URL}/organizationadministrator`,
  updateOrganizationAdmin: `${BASE_URL}/organizationadministrator`,
  deleteOrganizationAdmin: `${BASE_URL}/organizationadministrator`,
  getOrganizationsForAdmin: `${BASE_URL}/organizationadministrator/organizations`,
  getOrganizationConfig: (orgId) => `${BASE_URL}/organization/${orgId}/config`,
  updateOrganizationConfig: (orgId) => `${BASE_URL}/organization/${orgId}/config`,
  downloadSelectedUsersList:(orgId) =>`${v2_BASE_URL}/Reports/SelectedUsers${ typeof orgId === "number"?`?orgId=${orgId}`:''}`,
  getAllTemplates: `${BASE_URL}/Certificate/Templates`,
  addTemplate: `${BASE_URL}/Certificate/Template`,
  updateTemplate: (templateId) => `${BASE_URL}/Certificate/Template/${templateId}`,
  deleteTemplate: (templateId) => `${BASE_URL}/Certificate/Template/${templateId}`,
  getPreviewCertificate: `${BASE_URL}/Certificate/Template/Preview`,
  getUserDetails: `${BASE_URL}/users/GetByContact`,
  getUserGroups: (userId) => `${BASE_URL}/users/${userId}/groups`,
  getUserLearningPaths: (userId) => `${BASE_URL}/users/${userId}/learningpaths`,
  getLearningPathGroups: (learningPathId) => `${BASE_URL}/learningpaths/${learningPathId}/groups`,
  getCourseGroups: (courseId) => `${BASE_URL}/courses/${courseId}/groups`,
  getCategoriesAndCoursesUrl: (learningPathId) => `${BASE_URL}/learningpath/${learningPathId}/categoriesAndCourses`,
  externalProvidersUrl: `${BASE_URL}/externalcontent/contentproviders`,
  getExternalProviderContentUrl: (providerId, pagesize, skip) => `${BASE_URL}/externalContent/contentProvider/${providerId}/content?pagesize=${pagesize}&skip=${skip}`,
  getExternalProviderSearchContentUrl: (providerId, pagesize, skip, searchTerm = "") => `${BASE_URL}/externalContent/contentProvider/${providerId}/search?pagesize=${pagesize}&skip=${skip}&searchTerm=${searchTerm}`,
  getMarketPlaceImportCourseUrl: (categoryId) => `${BASE_URL}/Category/${categoryId}/Courses`,
  validateTenant : (tenantId) => `https://login.microsoftonline.com/${tenantId}/v2.0/.well-known/openid-configuration`,
  getJobsStatuses : `${BASE_URL}/Notifications/AsyncJobsProgress`,
  RemoveUserCourseEnrollment: (courseId, userId) => `${BASE_URL}/courses/${courseId}/users/${userId}/enrollments`,
  RemoveUserLearningPathEnrollment: (learningPathId, userId) => `${BASE_URL}/learningpaths/${learningPathId}/users/${userId}/enrollments`,
  getofflineDeviceList: () => `${BASE_URL}/offline/devices`,
  getOfflineDeviceDetails: (deviceId) => `${BASE_URL}/device/${deviceId}/space`,
  getPendingCourses: (deviceId) => `${BASE_URL}/device/${deviceId}/syncinfo`,
  getOfflineEdgeDeviceDetails: () => `${BASE_URL}/space`,
  downloadEdgeDeviceLogs: () => `${BASE_URL}/logs/mct`,
};
