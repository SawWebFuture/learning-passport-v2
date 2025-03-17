import { expect, Locator, Page } from '@playwright/test';

export class MyCoursesPage {
    readonly page: Page;
    readonly ProfileImg: Locator;
    readonly CategoryName: Locator;
    readonly CourseName: Locator;
    readonly ViewAdmin: Locator;
    readonly HomePageLogo: Locator;
    readonly SearchBox: Locator;
    readonly HomePageLanguageDropdown: Locator;
    readonly HindiDropdown: Locator;
    readonly Hindi: Locator;
    readonly Telugu: Locator;
    readonly English: Locator;
    readonly Arabic: Locator;
    readonly Notifications: Locator;
    readonly NoticeBoard: Locator;
    readonly Close: Locator;
    readonly MyProgress: Locator;
    readonly MyCertificates: Locator;
    readonly BackToMyCourses: Locator;
    readonly PoweredbyMicrosoft: Locator;
    readonly Privacy: Locator;
    readonly TeluguDropdown: Locator;
    readonly ArabicDropdown: Locator;

//#Dropdown5-list0
    constructor(page: Page){
        this.page = page;
        this.HomePageLogo = page.locator("css=[data-automation-id='nav-logo-img']");
        this.SearchBox = page.getByPlaceholder('Search for courses or lessons');
        this.ProfileImg = page.locator('css=#Profile');
        this.CategoryName = page.getByRole('button', { name: 'TestSangam_AutoCheck' });
        this.CourseName = page.getByRole('link', { name: 'TestSangam_Automation  100% completed' });
        this.ViewAdmin = page.locator("css=#menu-item-Generic_View_Admin");
        this.HomePageLanguageDropdown = page.locator("css=[data-automation-id='language-dropdown']");
        this.Hindi = page.getByRole('option', { name: 'Hindi' });
        this.HindiDropdown = page.getByRole('combobox', { name: 'Dropdown language options' }).getByText('हिन्दी (भारत)');
        this.Telugu = page.locator('#Dropdown5-list3')
        this.TeluguDropdown = page.getByRole('combobox', { name: 'Dropdown language options' }).getByText('తెలుగు (భారతదేశం)');
        this.Arabic = page.getByRole('option', { name: 'Arabic' });
        this.ArabicDropdown = page.getByRole('combobox', { name: 'Dropdown language options' }).getByText('العربية (المملكة العربية السعودية)');
        this.English = page.locator('#Dropdown5-list0');
        this.Notifications = page.getByRole('img', { name: 'Completed' }).first();
        this.NoticeBoard = page.getByRole('img', { name: 'Completed' }).nth(1);
        this.Close = page.getByRole('button', { name: 'Close' });
        this.MyProgress = page.getByRole('heading', { name: 'My Progress' });
        this.MyCertificates = page.getByText('My Certificates');
        this.BackToMyCourses = page.getByRole('link', { name: 'Back to My Courses' });
        this.PoweredbyMicrosoft = page.getByText('Powered by Microsoft');
        this.Privacy = page.getByText('Privacy');
    }

    async toHaveHomePageLogo(){
        await expect (this.HomePageLogo).toBeVisible();

    }
    async toHaveMyCertificates(){
        await expect (this.MyCertificates).toBeVisible();
        await this.MyCertificates.click();
    }

    async clickHindiDropdown(){
        await expect (this.HindiDropdown).toBeVisible();
        await this.HindiDropdown.click();
    }
    async clickTeluguDropdown(){
        await expect (this.TeluguDropdown).toBeVisible();
        await this.TeluguDropdown.click();
    }
    async clickArabicDropdown(){
        await expect (this.ArabicDropdown).toBeVisible();
        await this.ArabicDropdown.click();
    }

    async toHavePoweredbyMicrosoftText(){
        await expect (this.PoweredbyMicrosoft).toBeVisible();

    }
    async toHavePrivacy(){
        await expect (this.Privacy).toBeVisible();
        await this.Privacy.click();
        }
    async toSelectArabic(){
        await expect(this.Arabic).toBeVisible();
        await this.Arabic.click();
    }
    
    async getBackToMyCourses()
    {
        await expect (this.BackToMyCourses).toBeVisible();
        await this.BackToMyCourses.click();
    }

    async toHaveSearchBox(){
        await expect (this.SearchBox).toBeVisible();
    }
    async toHaveMyProgess(){
        await expect (this.MyProgress).toBeVisible();
    }
    async clickLanguageDropdown(){
        await expect (this.HomePageLanguageDropdown).toBeVisible();
        await this.HomePageLanguageDropdown.click();
    }
    
    async toHaveNotifications(){
        await expect (this.Notifications).toBeVisible();
        await this.Notifications.click();
    }
    async toSelectHindi(){
        await expect (this.Hindi).toBeVisible();
        await this.Hindi.click();
    }
    async toSelectTelugu(){
        await expect (this.Telugu).toBeVisible();
        await this.Telugu.click();
    }
    async toHaveNoticeBoard(){
        await expect (this.NoticeBoard).toBeVisible();
        await this.NoticeBoard.click();
    }

    async getClosebutton(){
        await expect (this.Close).toBeVisible();
        await this.Close.click();
    }
    async toSelectEnglish(){
        await expect (this.English).toBeVisible();
        await this.English.click();
    }
        
    async getCategoryName(){
      await expect (this.CategoryName).toBeVisible();
      await this.CategoryName.click();
        
    }

    async getCourseName(){
        await expect (this.CourseName).toBeVisible();
        await this.CourseName.click();
    }

    async getProfileImage(){
        await expect (this.ProfileImg).toBeVisible();
        await this.ProfileImg.click();
    }
async getViewAdmin(){
    await expect (this.ViewAdmin).toBeVisible();
    await this.ViewAdmin.click();
} 


    
}