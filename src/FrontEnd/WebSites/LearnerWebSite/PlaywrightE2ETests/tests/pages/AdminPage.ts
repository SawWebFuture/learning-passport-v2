import { expect, Locator, Page } from '@playwright/test';

export class AdminPage {
    readonly page: Page;
    readonly settingstab: Locator;
    readonly privacytoggle: Locator;
    readonly applychangesbutton: Locator;
    readonly contenttab: Locator;
    readonly profileimgadmin: Locator;
    readonly signout: Locator;
//("css=[id='menu-item-Generic_Profile']");

    constructor(page: Page){
        this.page = page;
        this.settingstab = page.locator("css=[data-automation-id='admin-settings-link']");
        this.privacytoggle = page.getByRole('checkbox', { name: 'Toggle privacy terms' });
        this.applychangesbutton = page.getByRole('button', { name: 'Apply Changes' });
        this.profileimgadmin = page.getByRole('button', { name: 'Profile' });
        this.signout = page.getByRole('menuitem', { name: 'Sign out' });
        this.contenttab = page.getByRole('link', { name: 'Content' });

       
    }

    async getSettingsTab() {
      await expect(this.settingstab).toBeVisible();
      await this.settingstab.click();

    }

    async getPrivacyToggle(){
        await expect(this.privacytoggle).toBeVisible();
        await this.privacytoggle.click();
    
    }

    async getApplyChangesButton(){
        await expect(this.applychangesbutton).toBeVisible();
        await this.applychangesbutton.click();

    }
    async getContentTab(){
        await expect(this.contenttab).toBeVisible();
        await this.contenttab.click();

    }

    async profileImageAdmin(){
        await expect(this.profileimgadmin).toBeVisible();
        await this.profileimgadmin.click();

    }
    async signOut(){
        await expect(this.signout).toBeVisible();
        await this.signout.click();
    }
}