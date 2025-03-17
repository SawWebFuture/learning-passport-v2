import { expect, Locator, Page } from '@playwright/test';
import * as data from './../Test-Data/testsangam.json'

export class LoginPage {
    readonly page: Page;
    readonly phoneNumber: Locator;
    readonly password: Locator;
    readonly submitPhoneNumber: Locator;
    readonly submitPassword: Locator;
   
    constructor(page: Page){
        this.page = page;
        this.phoneNumber = page.getByPlaceholder('Enter your mobile number');
        this.password = page.getByPlaceholder('Enter 6 digit code');
        this.submitPhoneNumber = page.locator('css=#id__0');
        this.submitPassword = page.locator('css=#id__5');
        
    }

    async getPhoneNumber(){
       await expect(this.phoneNumber).toBeVisible();
        await this.phoneNumber.fill(data.phoneNumber);
    }

    async toSubmitPhoneNumber(){
        await expect(this.submitPhoneNumber).toBeVisible();
        await this.submitPhoneNumber.click();

    }
    async getPassword(){
        await expect(this.password).toBeVisible();
        await this.password.fill('648389 ');
    }
    async toSubmitPassword(){
        await expect(this.submitPassword).toBeVisible();
        await this.submitPassword.click();
    }
    
    }
