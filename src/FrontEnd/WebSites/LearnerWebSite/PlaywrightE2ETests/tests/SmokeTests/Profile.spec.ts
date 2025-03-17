import { test} from '@playwright/test';
import { ProfilePage } from '../pages/ProfilePage';
import { LandingPage } from '../pages/LandingPage';
import { LoginPage } from '../pages/LoginPage';
import { MyCoursesPage } from '../pages/MyCoursesPage';



test('My Profile Validation',async({page}) =>{

const landingPage = new LandingPage(page);
const loginPage = new LoginPage(page);
const profilePage = new ProfilePage(page);
const mycoursesPage = new MyCoursesPage(page);


await landingPage.goto();
await landingPage.getSigninButton();
await loginPage.getPhoneNumber();
await loginPage.toSubmitPhoneNumber();
await loginPage.getPassword();
await loginPage.toSubmitPassword();

await mycoursesPage.getProfileImage();

//Check if myprofile window is displayed
await profilePage.clickMyProfile();

//Enter First name
await profilePage.checkFirstName();

//Enter last name
await profilePage.checkLastName();

//Check if phone number is disabled
await profilePage.checkPhoneNumber();

//Click on Education
await profilePage.checkEducation();

//Select Stream
await profilePage.selectMe();

//Click on Confirmbutton
await profilePage.clickConfirm();

//Enter Location
await profilePage.checkLocation();

//Click on Skills
await profilePage.chooseSkills();

//Select skill
await profilePage.selectReactJS();
await profilePage.clickConfirm();

//Enter test
await profilePage.checkTest();

//Click on done button
await profilePage.clickDone();

})