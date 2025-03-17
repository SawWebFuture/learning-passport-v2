import { expect, Locator, Page } from '@playwright/test';

export class CoursePlayerPage {
    readonly page: Page;
    readonly nextButton: Locator;
    readonly exitButton: Locator;
    readonly certificate: Locator;
    

    constructor(page: Page){
        this.page = page;
        this.nextButton = page.locator("css=[class='ms-Button ms-Button--primary root-158']");
        this.exitButton = page.getByRole('link', { name: 'Close and exit' });
        this.certificate = page.getByRole('link', { name: 'Certificate', exact: true });

    }
       
        async getNextButton() {
            await expect(this.nextButton).toBeVisible();
            await this.nextButton.click();

        }

        async getExitButton(){
            await expect(this.exitButton).toBeVisible();
            await this.exitButton.click();
        }

        async getCertificate(){
            await expect(this.certificate).toBeVisible();
            await this.certificate.click();
        }
    }