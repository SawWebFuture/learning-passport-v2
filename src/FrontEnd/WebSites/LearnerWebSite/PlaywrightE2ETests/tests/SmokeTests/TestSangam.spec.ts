import { test} from '@playwright/test';
import { LandingPage } from '../pages/LandingPage';
import { LoginPage } from '../pages/LoginPage';
import { MyCoursesPage } from '../pages/MyCoursesPage';
import { CoursePlayerPage } from '../pages/CoursePlayerPage';
import { AdminPage } from '../pages/AdminPage';


test('End to End Testing TestSangam',async({page}) =>{
const landingPage = new LandingPage(page);
const loginPage = new LoginPage(page);
const mycoursePage = new MyCoursesPage(page);
const courseplayerPage = new CoursePlayerPage(page);
const adminPage = new AdminPage(page);
//Landing Page
await landingPage.goto();
await landingPage.getSigninButton();
await loginPage.getPhoneNumber();
await loginPage.toSubmitPhoneNumber();
await loginPage.getPassword();
await loginPage.toSubmitPassword();
//Learner Page
await mycoursePage.getCategoryName();
await mycoursePage.getCourseName();
//Course Player Page
await courseplayerPage.getCertificate();
await courseplayerPage.getExitButton();
//MyCourse Page
await mycoursePage.getProfileImage();
await mycoursePage.getViewAdmin();
await page.waitForTimeout(1000);
// Admin View
await adminPage.getSettingsTab();
await adminPage.getContentTab();
await adminPage.profileImageAdmin();
await adminPage.signOut();
await page.waitForTimeout(2000);
})
