import { test} from '@playwright/test';
import { LandingPage } from '../pages/LandingPage';
import { LoginPage } from '../pages/LoginPage';
import { MyCoursesPage } from '../pages/MyCoursesPage';
import { ContentPage } from '../pages/ContentPage';


test.beforeEach(async ({ page }) => {
    const landingPage = new LandingPage(page);
    const loginPage = new LoginPage(page);
    await landingPage.goto()
    await landingPage.getSigninButton();
    await loginPage.getPhoneNumber();
    await loginPage.toSubmitPhoneNumber();
    await loginPage.getPassword();
    await loginPage.toSubmitPassword();;
    
  })

  test.describe('Content Tab Testing', () =>{


    //* To Edit Category details
    test('Edit Category details', async ({page}) => {
    const mycoursesPage = new MyCoursesPage(page);
    const contentPage = new ContentPage(page);
    await mycoursesPage.getProfileImage();
    await mycoursesPage.getViewAdmin();
    await contentPage.clickEllipses();
    await contentPage.editCategoryDetails();
    await contentPage.getCategoryName();
    await contentPage.clickUpdate();
  })
    //* To Add New Course with Admin Enroll

    test('Create course with Admin Enroll', async ({page}) => {
    const mycoursesPage = new MyCoursesPage(page);
    const contentPage = new ContentPage(page);
    await mycoursesPage.getProfileImage();
    await mycoursesPage.getViewAdmin();
    await contentPage.clickAddCourse();
    await contentPage.getCourseName();
    await contentPage.getCourseDescription();
    await contentPage.clickRestrictLessonOrdering();
    await contentPage.clickEnableCertificate();
    await contentPage.clickLanguageDropdown();
    await contentPage.selectEnglishLanguage();
    await contentPage.selectAdminEnroll();
    await contentPage.clickCreateButton();
    //await contentPage.clickCancel();
  })

  //* To Add New Course with SelfEnroll

    test('Create course with Self Enroll', async ({page}) => {
    const mycoursesPage = new MyCoursesPage(page);
    const contentPage = new ContentPage(page);
    await mycoursesPage.getProfileImage();
    await mycoursesPage.getViewAdmin();
    await contentPage.clickAddCourse();
    await contentPage.getCourseName();
    await contentPage.getCourseDescription();
    await contentPage.clickRestrictLessonOrdering();
    await contentPage.clickEnableCertificate();
    await contentPage.clickLanguageDropdown();
    await contentPage.selectEnglishLanguage();
    await contentPage.selectSelfEnroll();
    await contentPage.clickCreateButton();
    })

    //* To Add New Course with AutoEnroll

    test('Create course with Auto Enroll', async ({page}) => {
    const mycoursesPage = new MyCoursesPage(page);
    const contentPage = new ContentPage(page);
    await mycoursesPage.getProfileImage();
    await mycoursesPage.getViewAdmin();
    await contentPage.selectAutoEnroll();
    await contentPage.clickAddCourse();
    await contentPage.getCourseName();
    await contentPage.getCourseDescription();
    await contentPage.clickRestrictLessonOrdering();
    await contentPage.clickEnableCertificate();
    await contentPage.clickLanguageDropdown();
    await contentPage.selectEnglishLanguage();
    await contentPage.selectAdminEnroll();
    await contentPage.clickCreateButton();
    })
    
    //* To Add Administrator

    test('Add Administrator', async ({page}) => {
    const mycoursesPage = new MyCoursesPage(page);
    const contentPage = new ContentPage(page);
    await mycoursesPage.getProfileImage();
    await mycoursesPage.getViewAdmin();
    await contentPage.clickEllipses();
    await contentPage.clickManageAdministrators();
    await contentPage.clickAddAdministrators();
    await contentPage.clickCancel();
    //await contentPage.clickAddButton();
    await contentPage.clickDoneButton();
    })

    //* To Delete Category

    test('To Delete Category and download Category Content', async ({page}) => {
    const mycoursesPage = new MyCoursesPage(page);
    const contentPage = new ContentPage(page);
    await mycoursesPage.getProfileImage();
    await mycoursesPage.getViewAdmin();
    await contentPage.clickEllipses();
    await contentPage.clickDeleteCategory();
    await contentPage.clickCancel();
    //await contentPage.clickOkButton();
    
    //* To Download Category Content
    await contentPage.clickEllipses();
    await contentPage.clickDownloadContent();
    })
    
    //* To Bulk upload courses

    test('To upload course, delete course, Manage users and View analytics from ellipses', async ({page}) => {
    const mycoursesPage = new MyCoursesPage(page);
    const contentPage = new ContentPage(page);
    await mycoursesPage.getProfileImage();
    await mycoursesPage.getViewAdmin();
    await contentPage.clickEllipses();
    await contentPage.clickBulkuploadCourses();
    await contentPage.clickBrowseCourse();
    await contentPage.clickCancel();

    //* To Delete Course
    await contentPage.clickEllipsesRt();
    await contentPage.clickDeleteCourse();
    //await contentPage.clickOkButton();
    await contentPage.clickCancel()

    //* To Manage users
    await contentPage.clickManageUsers();
    await contentPage.clickEnrollUser();
    await contentPage.addEnrollPhoneNumber();
    await contentPage.clickAddButton();
    await contentPage.clickDoneButton();

    //* To View Analytics
     await contentPage.clickEllipses();
     await contentPage.clickViewAnalytics();
     })
  })

