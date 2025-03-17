
import { test} from '@playwright/test';
import { MyCoursesPage } from '../pages/MyCoursesPage';
import { LandingPage } from '../pages/LandingPage';
import { LoginPage } from '../pages/LoginPage';
import { CoursePlayerPage } from '../pages/CoursePlayerPage';
import { CourseLibraryPage } from '../pages/CourseLibraryPage';


test.beforeEach(async ({ page }) => {
  const landingPage = new LandingPage(page);
  const loginPage = new LoginPage(page);
  await landingPage.goto()
  await landingPage.getSigninButton();
  await loginPage.getPhoneNumber();
  await loginPage.toSubmitPhoneNumber();
  await loginPage.getPassword();
  await loginPage.toSubmitPassword();;
  await page.waitForTimeout(3000);
});


test.describe('MyCourses Page Testing', () =>{


  test('Verify Language dorpdown on my course page whether the page is getting translated into selected language', async ({page}) => {
  const mycoursesPage = new MyCoursesPage(page)
  
  await mycoursesPage.clickLanguageDropdown();

  //Check if mycourses page is getting translated into Hindi
  await mycoursesPage.toSelectHindi();
  await mycoursesPage.clickHindiDropdown();
  await page.waitForTimeout(2000);

  ////Check if mycourses page is getting translated into Telugu
  await mycoursesPage.toSelectTelugu();
  await mycoursesPage.clickTeluguDropdown();
  await page.waitForTimeout(2000);

  //Check if mycourses page is getting translated into Arabic and Content moving from LtoR
  await mycoursesPage.toSelectArabic();
  await mycoursesPage.clickArabicDropdown();
  await page.waitForTimeout(2000);


  //Check if mycourses page is getting translated back to default language English
  await mycoursesPage.toSelectEnglish();
  });


  test('Verify Navbar Elements', async ({page}) => {
  const mycoursesPage = new MyCoursesPage(page) 
 
  //check if logo is displayed
  await mycoursesPage.toHaveHomePageLogo();

  //check if seacrhbox is dispalyed
  await mycoursesPage.toHaveSearchBox();

  //check if Notification button is displayed and window is opened
  await mycoursesPage.toHaveNotifications();
 
  //check if notification window is closed
  await mycoursesPage.getClosebutton();

  //check if Noticeboard button is displaye and window is opened 
  await mycoursesPage.toHaveNoticeBoard();

  //check if noticeboard window is closed
  await mycoursesPage.getClosebutton();

  //click if Profile button is displayed and window is opened
  await mycoursesPage.getProfileImage();

  //check if profile window is closed
  await mycoursesPage.getClosebutton();

  });

  test('Verify various Components in MyCourses Page', async ({page}) => {
  const mycoursesPage = new MyCoursesPage(page);
  const courseplayerPage = new CoursePlayerPage(page);

  //Check if MyProgess block is displayed
  await mycoursesPage.toHaveMyProgess();

  //check if able to view certificates by clicking on view certificates
  await mycoursesPage.toHaveMyCertificates();

  //check if navigating back to mycourses page by clicking on Back to mycourses
  await mycoursesPage.getBackToMyCourses();

  //check if categoryname is displayed
  await mycoursesPage.getCategoryName();

  //check if course is displayed and able to view the lesson.
  await mycoursesPage.getCourseName();

  //check if able to click on next after completing one lesson
  await courseplayerPage.getNextButton();

  //check if able to view completion certificate and close and exit from course
  await courseplayerPage.getExitButton();

  });

  test('Verify Course Library Content', async ({page}) => {
    const courseLibraryPage = new CourseLibraryPage(page);

    //Click course Library button and verify navigating to course library page
    await courseLibraryPage.clickCourseLibrary();

    //Click on any course and verify popup is displayed
    await courseLibraryPage.openNewCourse();

    //Check if Register button is displayed in the popup
    await courseLibraryPage.checkRegisterButton();

    //Check if Cancel  utton is displaye and click on cancel button navigated to Mycourses page
    await courseLibraryPage.clickCancelButton();
  
  })

 test('Verify Static Footer on My Courses page', async ({page}) => {
  const mycoursesPage = new MyCoursesPage(page)

  //Check if Powered By Microsoft is displayed 
  await mycoursesPage.toHavePoweredbyMicrosoftText();

  //Check if Privacy Statement element is displayed
  await mycoursesPage.toHavePrivacy();
  
});

});