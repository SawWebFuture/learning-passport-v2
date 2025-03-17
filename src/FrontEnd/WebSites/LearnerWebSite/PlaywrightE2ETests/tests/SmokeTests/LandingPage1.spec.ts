import { test, expect, chromium } from '@playwright/test';
import { LandingPage } from '../pages/LandingPage';

test.beforeEach(async ({ page }) => {
  await page.goto('https://testsangam.azurewebsites.net');
  await page.waitForTimeout(3000);
});

 //describe breaks your test suite into components
test.describe('Landing Page Testing', () =>{
  

test('Verify Landing Page Components', async ({page}) => {
   const landingPage = new LandingPage(page);

  //Check if able to launch the url
  await landingPage.goto();

   //Check if logo is displayed
   await landingPage.getLogo();

   //Check if signin button is displayed
   await landingPage.getSigninButton();

   //Check if the welcome text is displayed
   await landingPage.getWelcomeText();

   //Check if GetStarted bitton is displayed
   await landingPage.getStarted();

   //Check if BannerImage is displayed
   await landingPage.getBannerImage();

   //Check if Footertitle is displayed
   await landingPage.getFooterTitle();

   //Check if Footermessage is displayed
   await landingPage.getFooterMessage();

   //Check if powered by Microsoft text is displayed
   await landingPage.getMicrosoftText();

});

   test('Verify Course container block', async ({page}) => {
    const landingPage = new LandingPage(page);

   //Check if Category container is displaying
   await landingPage.getCategoryName();
   
   //Check if course popup is displaying with the thumbnail, course name, lessons, Cancel and Register buttons are displaying by clicking on course block
    await landingPage.getCourseName();
  
   await landingPage.getRegisterButton();

   //Check if clicking on cancel button couse popup is closed
   await landingPage.getCancelButton();

});

test('Verify Landing Page Language dropdown', async ({page}) => {
  const landingPage = new LandingPage(page);

   await landingPage.getLanguageDropdown();

   //Check if landing page is translating into hindi language
   await landingPage.getHindiLanguage();

   //Check if langing page is translating back into default English language
   await landingPage.getEnglishLanguage();

   await page.waitForTimeout(2000);
   });

  });