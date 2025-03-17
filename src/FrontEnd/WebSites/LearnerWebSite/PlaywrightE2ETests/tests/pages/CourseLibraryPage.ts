import { expect, Locator, Page } from '@playwright/test';

export class CourseLibraryPage {
    readonly page: Page;
    readonly courseLibrary: Locator;
    readonly newCourse: Locator;
    readonly cancelButton: Locator;
    readonly registerButton: Locator;
    


constructor (page:Page){
    this.page = page;
    this.courseLibrary = page.locator("css=[data-automation-id='library-tab']");
    this.newCourse = page.locator("xpath=//*[@id='course-10']/div[1]/div/picture/img");
    this.cancelButton = page.locator("xpath=//*[@id='modal-button-container']/button[1]/span");
    this.registerButton = page.locator("//*[@id='modal-button-container']/button[2]/span");

}

async clickCourseLibrary(){
  await expect(this.courseLibrary).toBeVisible();
  await this.courseLibrary.click();
}

async openNewCourse(){
  await expect(this.newCourse).toBeVisible();
  await this.newCourse.click();
}

async clickCancelButton(){
  await expect(this.cancelButton).toBeVisible();
  await this.cancelButton.click();

}

async checkRegisterButton(){
  await expect(this.registerButton).toBeVisible();
}
}
