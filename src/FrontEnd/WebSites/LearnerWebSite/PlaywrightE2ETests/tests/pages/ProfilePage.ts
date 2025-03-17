import { expect, Locator, Page } from '@playwright/test';
import * as data from './../test-data/profiledata.json'

export class ProfilePage {
    readonly page: Page;
    readonly myprofile:Locator;
    readonly firstname: Locator;
    readonly lastname: Locator;
    readonly education: Locator;
    readonly location: Locator;
    readonly skills: Locator;
    readonly test: Locator;
    readonly phoneNumber: Locator
    readonly confirmButton: Locator;
    readonly doneButton: Locator;
    readonly me: Locator;
    readonly reactJS: Locator;
    
constructor(page: Page){
    this.page = page;
    this.myprofile = page.locator("css=[id='menu-item-Generic_Profile']");
    this.firstname = page.getByRole('textbox', { name: 'First Name' })
    this.lastname = page.getByRole('textbox', { name: 'Last Name' });
    this.education = page.locator("css=[data-automation-id='Education-select-btn']");
    this.location = page.getByRole('textbox', { name: 'Location (Optional)' });
    this.skills =page.locator("css=[data-automation-id='Skills-select-btn']");
    this.reactJS = page.locator('text=ReactJS >> i');
    this.test = page.getByRole('textbox', { name: 'test (Optional)' });
    this.phoneNumber = page.getByRole('textbox', { name: 'Phone Number' });
    this.confirmButton = page.locator("css=[data-automation-id='profile-options-done-button']");
    this.doneButton = page.locator("css=[data-automation-id='profile-done-button']");
    this.me = page.locator('label').filter({ hasText: 'Mechanical Engineering' });
}

async clickMyProfile(){
    await expect(this.myprofile).toBeVisible();
    await this.myprofile.click();
}

async selectReactJS(){
    await expect(this.reactJS).toBeVisible();
    await this.reactJS.click();
}

async selectMe(){
    await expect(this.me).toBeVisible();
    await this.me.click();
}
async clickDone(){
    await expect(this.doneButton).toBeVisible();
    await this.doneButton.click();
}
async clickConfirm(){
    await expect(this.confirmButton).toBeVisible();
    await this.confirmButton.click();
}

async checkPhoneNumber(){
    await expect(this.phoneNumber).toBeVisible();
    await this.phoneNumber.isDisabled();
}

async checkFirstName(){
    await expect(this.firstname).toBeVisible();
    await this.firstname.fill(data.firstName);
}

async checkLastName(){
    await expect(this.lastname).toBeVisible();
    await this.lastname.fill(data.lastName);
}
async checkEducation(){
    await expect(this.education).toBeVisible();
    await this.education.click();
}

async checkLocation(){
    await expect(this.location).toBeVisible();
    await this.location.fill(data.Loaction);

}
async chooseSkills(){
    await expect(this.skills).toBeVisible();
    await this.skills.click();
    
}

async checkTest(){
    await expect(this.test).toBeVisible();
    await this.test.fill(data.test);
}};