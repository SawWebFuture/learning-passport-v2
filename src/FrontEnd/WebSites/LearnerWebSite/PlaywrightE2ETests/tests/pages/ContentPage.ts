import { expect, Locator, Page } from '@playwright/test';
import * as data from './../Test-Data/testsangam.json'

export class ContentPage {
    readonly page: Page;
    readonly ellipses: Locator;
    readonly editcategory: Locator;
    readonly categoryname: Locator;
    readonly update: Locator;
    readonly addcourse: Locator;
    readonly coursename: Locator;
    readonly coursedescription: Locator;
    readonly restrictlessonordering: Locator;
    readonly enablecertificate: Locator;
    readonly languagedropdown: Locator;
    readonly englishlanguage: Locator;
    readonly adminenroll: Locator;
    readonly selfenroll: Locator;
    readonly autoenroll: Locator;
    readonly cancel: Locator;
    readonly manageadministrators: Locator;
    readonly addadministrator: Locator;
    readonly addphonenumber: Locator;
    readonly addbutton: Locator;
    readonly canceladdadministrator: Locator;
    readonly deletecategory: Locator;
    readonly canceldeleteCat: Locator;
    readonly okbutton: Locator;
    readonly donebutton: Locator;
    readonly downloadcontentcategory: Locator;
    readonly bulkuploadcourses: Locator;
    readonly viewanalytics: Locator;
    readonly browswecourse: Locator;
    readonly ellipsesRt: Locator;
    readonly deletecourse: Locator;
    readonly manageusers: Locator;
    readonly enrolluser: Locator;
    readonly addphonenumberenrolluser: Locator;
    readonly createbutton: Locator;
constructor(page: Page){
        this.page = page;
        this.ellipses = page.locator("css = [data-automation-id='more-options-btn']");
        this.editcategory = page.locator("css = [data-automation-id='edit-category-menu-item']")
        this.categoryname = page.locator("css = [data-automation-id='category-name']");
        this.update = page.getByRole('button', { name: 'Update' });
        this.addcourse = page.locator("css = [data-automation-id='add-course-btn']");
        this.coursename = page.locator("css = [data-automation-id='course-name']");
        this.coursedescription = page.locator("css = [data-automation-id='course-description']");
        this.restrictlessonordering = page.locator("xpath = /html/body/div/div/div/div/div[2]/div[2]/div/div[2]/div[1]/div[5]/div/label/span");
        this.enablecertificate = page.locator("xpath = /html/body/div/div/div/div/div[2]/div[2]/div/div[2]/div[1]/div[6]/div[1]/label/span");
        this.languagedropdown = page.locator("xpath = //*[@id='language-select-course-id']/span[2]");
        this.englishlanguage = page.locator("css= #language-select-course-id-list0 > span");
        this.adminenroll = page.getByText('Only admin can enroll learners');
        this.selfenroll = page.getByText('Self enroll(Allow users to enroll on their own');
        this.autoenroll = page.getByText('Automatically enroll all learners');
        this.createbutton = page.getByRole('button' , {name: 'Create'});
        this.cancel = page.getByRole('button' , {name: 'Cancel'});
        this.manageadministrators = page.getByText('Manage administrators');
        this.addadministrator = page.locator("xpath = //*[@id='Add Administrator']");
        this.addphonenumber = page.getByPlaceholder('Enter phone number');
        this.addbutton = page.locator("css = [data-automation-id='add-admin-lp-add-btn']");
        this.canceladdadministrator = page.locator("css = [data-automation-id='add-admin-lp-cancel-btn']")
        this.donebutton = page.locator("xpath =/html/body/div/div/div/div/div[2]/div[2]/div/button/span/i");
        this.deletecategory = page.locator("css = [data-automation-id='delete-category-menu-item']");
        this.okbutton = page.locator("css = [data-automation-id='confirm-btn']");
        this.downloadcontentcategory = page.locator("css = [data-automation-id='download-category-menu-item']");
        this.viewanalytics = page.getByRole('button' , {name: 'View Analytics'});
        this.bulkuploadcourses = page.locator("css = [data-automation-id='bulk-upload-menu-item']");
        this.browswecourse = page.locator("css = [data-automation-id='bulk-upload-browse-btn']");
        this.ellipsesRt = page.locator("xpath = //*[@id='show-less-moreButton']/span/i[1]");
        this.deletecourse = page.locator("css = [data-automation-id='delete-course-link']");
        this.manageusers = page.locator("xpath = //*[@id='root']/div/div/section/div[2]/div[2]/div[2]/div[1]/div[2]/div/div[2]/div[1]/div[3]/button/span");
        this.enrolluser = page.locator("css = [data-automation-id='learningpath-add-user-btn']");
        this.addphonenumberenrolluser = page.getByPlaceholder("Enter phone number");
    }
    async clickEllipses(){
        await expect(this.ellipses).toBeVisible();
        await this.ellipses.click();
    }
    async clickEnrollUser(){
        await expect(this.enrolluser).toBeVisible();
        await this.enrolluser.click();
    }
    async clickCreateButton(){
        await expect(this.createbutton).toBeVisible();
        await this.createbutton.click();
    }
    async addEnrollPhoneNumber(){
        await expect(this.addphonenumberenrolluser).toBeVisible();
        await this.addphonenumberenrolluser.fill(data.enrollPhonenumber);
    }
    async clickDeleteCourse(){
        await expect(this.deletecourse).toBeVisible();
        await this.deletecourse.click();
    }
    async clickEllipsesRt(){
        await expect(this.ellipsesRt).toBeVisible();
        await this.ellipsesRt.click();
    }
    async clickDoneButton(){
        await expect(this.donebutton).toBeVisible();
        await this.donebutton.click();
    }
    async clickDownloadContent(){
        await expect(this.downloadcontentcategory).toBeVisible();
        await this.downloadcontentcategory.click();
    }
    async clickManageUsers(){
        await expect(this.manageusers).toBeVisible();
        await this.manageusers.click();
    }
    async clickViewAnalytics(){
        await expect(this.viewanalytics).toBeVisible();
        await this.viewanalytics.click()
    }
    async clickBulkuploadCourses(){
        await expect(this.bulkuploadcourses).toBeVisible();
        await this.bulkuploadcourses.click();
    }
    async clickBrowseCourse(){
        await expect(this.browswecourse).toBeVisible();
        await this.browswecourse.click();
    }
    async clickManageAdministrators(){
        await expect(this.manageadministrators).toBeVisible();
        await this.manageadministrators.click();
    }
    async cancelAddAdmin(){
        await expect(this.canceladdadministrator).toBeVisible();
        await this.canceladdadministrator.click();
    }
    async clickDeleteCategory(){
        await expect(this.deletecategory).toBeVisible();
        await this.deletecategory.click();
    }
    async clickAddButton(){
        await expect(this.addbutton).toBeVisible();
        await this.addbutton.click();
    }
    async clickAddAdministrators(){
        await expect(this.addadministrator).toBeVisible();
        await this.addadministrator.click();
    }
    async getAddPhoneNumber(){
        await expect(this.addphonenumber).toBeVisible();
        await this.addphonenumber.fill(data.addPhonenumber);
    }
    async selectSelfEnroll(){
        await expect(this.selfenroll).toBeVisible();
        await this.selfenroll.click();
    }
    async clickCancel(){
        await expect(this.cancel).toBeVisible();
        await this.cancel.click();
    }
    async selectAutoEnroll(){
        await expect(this.autoenroll).toBeVisible();
        await this.autoenroll.click();
    }
    async clickRestrictLessonOrdering(){
        await expect(this.restrictlessonordering).toBeVisible();
        await this.restrictlessonordering.click();
    }
    async clickEnableCertificate(){
        await expect(this.enablecertificate).toBeVisible();
        await this.enablecertificate.click();
    }
    async clickLanguageDropdown(){
        await expect(this.languagedropdown).toBeVisible();
        await this.languagedropdown.click();
    }
    async selectEnglishLanguage(){
        await expect(this.englishlanguage).toBeVisible();
        await this.englishlanguage.click();
    }
    async selectAdminEnroll(){
        await expect(this.adminenroll).toBeVisible();
        await this.adminenroll.click();
    }
    async getCourseDescription(){
        await expect(this.coursedescription).toBeVisible();
        await this.coursedescription.fill(data.coursedescription);
    }
    async getCourseName(){
        await expect(this.coursename).toBeVisible();
        await this.coursename.fill(data.coursename);
    }
    async editCategoryDetails(){
        await expect(this.editcategory).toBeVisible();
        await this.editcategory.click();
    }
    async getCategoryName(){
        await expect(this.categoryname).toBeVisible();
        await this.categoryname.fill(data.categoryname);
    }
    async clickUpdate(){
        await expect(this.update).toBeVisible();
        await this.update.click();
    }
    async clickAddCourse(){
        await expect(this.addcourse).toBeVisible();
        await this.addcourse.click()
    }
    async clickOkButton(){
        await expect(this.okbutton).toBeVisible();
        await this.okbutton.click();
    }

}