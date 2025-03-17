import { expect, Locator, Page } from '@playwright/test';

export class LandingPage {
    readonly page: Page;
    readonly signinButton: Locator;
    readonly logo: Locator;
    readonly welcomeText: Locator;
    readonly pageBannerimage: Locator;
    readonly startButton: Locator;
    readonly categoryName: Locator;
    readonly courseName: Locator;
    readonly footerTitle: Locator;
    readonly footerMessage: Locator;
    readonly MicrosoftText: Locator;
    readonly languageDropdown: Locator;
    readonly hindiLanguage: Locator;
    readonly englishLanguage: Locator;
    readonly marathiLanguage: Locator;
    readonly thumbnail: Locator;
    readonly registerButton: Locator;
    readonly cancelButton: Locator;
    

    constructor(page: Page){
        this.page = page;
        this.signinButton = page.getByRole('button', { name: 'SIGN IN' });
        this.logo = page.getByRole('link', { name: 'TestSangam' });
        this.welcomeText = page.getByRole('heading', { name: 'Welcome to TestSangam' });
        this.pageBannerimage = page.getByRole('img', { name: 'Banner Image' });
        this.startButton = page.getByRole('button',{name :'GET STARTED'});
        this.categoryName = page.getByText('Basic Computers',{ exact: true });
        this.thumbnail = page.getByAltText('ApiTestForceOrderEnableCourse1 ImageApiTestForceOrderEnableCourse1 Image');
        this.courseName = page.getByRole('button', { name: 'ApiTestForceOrderEnableCourse1 Image ApiTestForceOrderEnableCourse1'}).first();
        this.footerTitle = page.getByText('Microsoft Community Training 123',{ exact: true });
        this.footerMessage = page.getByText('This page gives you an idea of all the courses you will be offered in this application 123.',{ exact: true });
        this.MicrosoftText = page.getByText('Powered by Microsoft',{ exact: true });
        this.languageDropdown = page.locator('[aria-label="select language"]');
        this.hindiLanguage= page.getByRole('combobox', { name: 'select language' }); 
        this.englishLanguage = page.getByRole('combobox', { name: 'select language' });
        this.marathiLanguage = page.getByRole('combobox', { name: 'select language' });
        this.registerButton = page.getByRole('button', {name: 'Register'});
        this.cancelButton = page.getByRole('button' ,{name: 'Cancel'});

    }


        async goto(){
        await this.page.goto("https://testsangam.azurewebsites.net/");
        }

        async getSigninButton(){
           await expect(this.signinButton).toBeVisible();
           //await this.signinButton.click();
        }
        async getLogo(){
            await expect(this.logo).toBeVisible();
        }
    
        async getWelcomeText(){
            await expect(this.welcomeText).toBeVisible();

        }
        async getBannerImage(){
            await expect(this.pageBannerimage).toBeVisible();
        }
        async getStarted(){
            await expect(this.startButton).toBeVisible();
    
        }
        async getCategoryName(){
            await expect(this.categoryName).toBeVisible();
        }
        async getCourseName(){

            await expect(this.courseName).toBeVisible();
            await this.courseName.click();
        }

        async getThumbnail(){
            await expect(this.thumbnail).toBeVisible();
        }
        async getRegisterButton(){
            await expect(this.registerButton).toBeVisible();

        }
        async getCancelButton(){
            await expect(this.cancelButton).toBeVisible();
            await this.cancelButton.click();
        }
        async getFooterTitle(){
            await expect(this.footerTitle).toBeVisible();
        }

        async getFooterMessage(){
            await expect(this.footerMessage).toBeVisible();
        }

        async getMicrosoftText(){
            await expect(this.MicrosoftText).toBeVisible();
        }

        async getLanguageDropdown(){
            await expect(this.languageDropdown).toBeVisible();
            await this.languageDropdown.click();
        }
        async getHindiLanguage(){
            await expect(this.hindiLanguage).toBeVisible();
            await this.hindiLanguage.selectOption('हिन्दी (भारत)');
        }

        async getMarathiLanguage(){
            await expect(this.marathiLanguage).toBeVisible();
            await this.marathiLanguage.selectOption('मराठी (भारत)');
        }

        async getEnglishLanguage(){
            await expect(this.englishLanguage).toBeVisible();
            await this.englishLanguage.selectOption('English (United States)');


        }
    }

      
        