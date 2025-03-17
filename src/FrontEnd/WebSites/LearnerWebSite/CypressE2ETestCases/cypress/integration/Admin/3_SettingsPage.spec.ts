/// <reference path="../../types.d.ts" />

import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('Settings Page', () => {
    let testConstants: JSON;
    let MockData: JSON;

    before(() => {
      cy.loginByPhoneAuth();

      // Load test constants and Mock Data
      cy.fixture('Admin/SettingsPage/TestConstants')
        .then((constants: JSON) => {
          // store test constants for usage
          testConstants = constants;
        });
      cy.fixture('Admin/TestCaseMockData')
      .then((constants: JSON) => {
        // store test constants for usage
        MockData = constants;
      });
    });

    beforeEach(() => {
      // Click on sign in
      cy.signIn();
      cy
        .get(testConstants["ProfileOption"]["selector"]).click();
      cy
        .contains('View as an administrator').click();
      cy.contains(testConstants["SettingsText"]).click();
    });

    test(["Role:SuperAdmin"], 'Verify url for Admin Settings page', () => {
      //verify url contains users
      cy
        .url().should('include', '/settings')
    });

    test(["Role:SuperAdmin"], 'Verify clicking on Settings, Should be navigated to Settings tab', () => {
      //verify user tab is active when selected
      cy 
        .get(testConstants["SettingsTab"])
        .should('be.visible')
        .and('have.attr', 'class', "active");
    });
    
    test(["Role:SuperAdmin"], 'Verify clicking on Apply changes button in the branding, Changes should be save successfully', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["Branding"]).click();
      cy
        .contains(testConstants["CustomizeBrandingTitle"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["BannerTitleTextBox"]).clear()
        .type(MockData["WelcomeText"]);
      cy
        .get(testConstants["FooterTitleTextBox"]).clear()
        .type(MockData["FooterTitle"]);
      cy
        .get(testConstants["FooterTextArea"]).clear()
        .type(MockData["FooterMessage"]);
      cy
        .get(testConstants["ApplyChangesButton"]).click({force: true});
      cy
        .contains(testConstants["SettingsUpdatedMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify clicking on Apply changes button after picking default color, As an learner able to see the selected color', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["Branding"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["CustomizeBrandingTitle"], { timeout: 10000 }).scrollIntoView()
        .should('be.visible');
      //Change Brand color to Red
      cy
        .get(testConstants["BrandColors"]["Red"], { timeout: 10000 })
        .click();
      cy
        .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
        .should('be.visible')
        .and('have.attr', 'style', testConstants["DefaultColorRGB"]["RedRGB"]);
      //Change Brand color to Green
      cy
        .get(testConstants["BrandColors"]["Green"], { timeout: 10000 }).click();
      cy
        .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
        .should('be.visible')
        .and('have.attr', 'style', testConstants["DefaultColorRGB"]["GreenRGB"]);
      //Change Brand color to Blue
      cy
        .get(testConstants["BrandColors"]["Blue"], { timeout: 10000 }).click();
      cy
        .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
        .should('be.visible')
        .and('have.attr', 'style', testConstants["DefaultColorRGB"]["BlueRGB"]);
      //Change Brand color to Organe
      cy
        .get(testConstants["BrandColors"]["Orange"], { timeout: 10000 }).click();
      cy
        .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
        .should('be.visible')
        .and('have.attr', 'style', testConstants["DefaultColorRGB"]["OrangeRGB"]);
      cy
        .get(testConstants["ApplyChangesButton"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["SettingsUpdatedMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify clicking on "+colors" button, should be open color picker table', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["Branding"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["CustomizeBrandingTitle"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["MoreColorButton"]).click({force: true});
      cy
        .get(testConstants["ColorPickerPanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["HexInput"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["RedTextbox"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["GreenTextbox"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["BlueTextbox"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify validating the Text Box, Single Choice and Multiple choice options are visible', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["AdditionalProfileFields"]).click();
      cy
        .get(testConstants["TextFieldButton"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["SingleChoiceButton"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["MultipleChoiceButton"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify adding options in the same multiple choice fields', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["AdditionalProfileFields"]).click();
      //Add new single option
      cy 
        .get(testConstants["SingleChoiceProfileFieldImg"]).click();
      cy
        .contains(testConstants["AddOptionButton"]).click();
      cy
        .get(testConstants["NewOptionInput"]).clear()
        .type(MockData["NewEducationOption"]);
      cy 
        .get(testConstants["SingleChoiceProfileFieldImg"]).click();
      //Add new multiple option
      cy 
        .get(testConstants["MultipleChoiceProfileFieldImg"]).eq(0).click();
      cy
        .contains(testConstants["AddOptionButton"]).click();
      cy
        .get(testConstants["NewOptionInput"]).clear()
        .type(MockData["NewSkillsOption"]); 
      cy 
        .get(testConstants["PublishButton"]).click();
      cy
        .get(testConstants["PublishChangesInput"]).clear()
        .type("Publish");
      cy 
        .get(testConstants["PopupPublishButton"]).click();
      cy
        .contains(testConstants["ProfileFieldUpdateMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"],'Verify Deleting options in the same multiple choice fields', () => {
      cy.contains(testConstants["SettingsText"], { timeout: 10000 }).click();
      cy 
        .contains(testConstants["SettingsSubTabs"]["AdditionalProfileFields"]).click();
      //Delete new single option
      cy 
        .get(testConstants["SingleChoiceProfileFieldImg"]).click();
      cy 
        .get(testConstants["DeleteNewOption"]).eq(4).click();
      cy 
        .get(testConstants["SingleChoiceProfileFieldImg"]).click();
      //Delete new Multiple option
      cy 
        .get(testConstants["MultipleChoiceProfileFieldImg"]).click();
      cy 
        .get(testConstants["DeleteNewOption"]).eq(4).click();
      cy 
        .get(testConstants["MultipleChoiceProfileFieldImg"]).click();
      cy 
        .get(testConstants["PublishButton"]).click();
      cy
        .get(testConstants["PublishChangesInput"]).clear()
        .type("Publish");
      cy 
        .get(testConstants["PopupPublishButton"]).click();
      cy
        .contains(testConstants["ProfileFieldUpdateMessage"], { timeout: 10000 })
        .should('be.visible');  
    });

    test(["Role:SuperAdmin"],'Verify Clicking on "New Template" New Template form should get displayed', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["CertificateTemplates"]).click();
      cy
        .url().should('include', '/settings/templates');
      cy 
        .get(testConstants["NewTemplateButton"]["selector"]).click();
      cy
        .get(testConstants["NewTemplatePanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["UploadCustomTemplateButton"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["DownloadPowerpointButton"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"],'Verify entering Certificate name in Enter Certificate Name field', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["CertificateTemplates"]).click();
      cy
        .url().should('include', '/settings/templates');
      cy 
        .get(testConstants["NewTemplateButton"]["selector"]).click();
      cy
        .get(testConstants["NewTemplatePanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["EnterCertificateNameTextbox"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["EnterCertificateNameTextbox"], { timeout: 10000 })
        .click()
        .type(MockData["CertificateName"]); 
      cy
      .get(testConstants["EnterCertificateNameTextbox"], { timeout: 10000 })
      .should('have.attr', 'value', MockData["CertificateName"]);
    });

    test(["Role:SuperAdmin"], 'Verify whether we can select the languages available in the Selected languages check box and are refelcting in the Landing page', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["General"], { timeout: 10000 }).click();
      cy
        .get(testConstants["DefaultLanguagesInput"]["Bangla"]).then(($lang) => {
          if (!$lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });
      cy
        .get(testConstants["DefaultLanguagesInput"]["Hindi"]).then(($lang) => {
          if (!$lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });
      cy
        .get(testConstants["DefaultLanguagesInput"]["Telugu"]).then(($lang) => {
          if (!$lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });
      cy
        .get(testConstants["DefaultLanguagesInput"]["French"]).then(($lang) => {
          if (!$lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });
      cy
        .get(testConstants["DefaultLanguagesInput"]["Spanish"]).then(($lang) => {
          if (!$lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });  
      cy 
        .get(testConstants["language_appy_button"]).click({force: true});
      cy 
        .get(testConstants["AdminProfileDropdown"]).click();
      cy 
        .contains(testConstants["SignOutButton"], { timeout: 10000 }).click();  
      cy
        .get(testConstants["LanguageDropdown"], { timeout: 10000 }).select(testConstants["DefaultLanguagesDropdown"]["Hindi"])
        .should('be.visible');        
      cy
        .get(testConstants["LanguageDropdown"], { timeout: 10000 }).select(testConstants["DefaultLanguagesDropdown"]["Bangla"])
        .should('be.visible');
      cy
        .get(testConstants["LanguageDropdown"], { timeout: 10000 }).select(testConstants["DefaultLanguagesDropdown"]["Spanish"])
        .should('be.visible');
      cy
        .get(testConstants["LanguageDropdown"], { timeout: 10000 }).select(testConstants["DefaultLanguagesDropdown"]["French"])
        .should('be.visible');
      cy
        .get(testConstants["LanguageDropdown"], { timeout: 10000 }).select(testConstants["DefaultLanguagesDropdown"]["Telugu"])
        .should('be.visible');
      cy
        .get(testConstants["LanguageDropdown"], { timeout: 10000 }).select(testConstants["DefaultLanguagesDropdown"]["English"])
        .should('be.visible');
      cy.loginByPhoneAuth();
    });

    test(["Role:SuperAdmin"],'Verify whether we can select the languages available in the unchecking the  Selected languages check box and are refelcting in the Landing page', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["General"], { timeout: 10000 }).click();
      cy
        .get(testConstants["DefaultLanguagesInput"]["Bangla"]).then(($lang) => {
          if ($lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });
      cy
        .get(testConstants["DefaultLanguagesInput"]["French"]).then(($lang) => {
          if ($lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });
      cy
        .get(testConstants["DefaultLanguagesInput"]["Spanish"]).then(($lang) => {
          if ($lang.attr('checked')) {
            cy.wrap($lang).click({force: true});  
           }
          });  
      cy 
        .get(testConstants["ApplyButton"]).click();
      cy 
        .get(testConstants["AdminProfileDropdown"]).click();
      cy 
        .contains(testConstants["SignOutButton"]).click();         
      cy
        .get(testConstants["DefaultLanguagesDropdown"]["Bangla"], { timeout: 0 }).should('not.exist');
      cy
        .get(testConstants["DefaultLanguagesDropdown"]["Spanish"], { timeout: 0 }).should('not.exist');
      cy
        .get(testConstants["DefaultLanguagesDropdown"]["French"], { timeout: 0 }).should('not.exist');
      cy.loginByPhoneAuth();
    });

    it.skip('Verify whether by selecting any first language from the list is shown as default language', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["General"], { timeout: 10000 }).click();
        cy.get("div[class='languages-wrapper']").then((body) => {
          if (body.find(testConstants["CheckedLangaugeDiv"]).length > 0) {
            cy.get(testConstants["CheckedLangaugeDiv"]).each(($el, index, $list) => {
              cy.wrap($el).click();
          })
        }});
      cy
        .get(testConstants["DefaultLanguagesInput"]["English"]).click({force: true}); 
      cy
        .get(testConstants["DefaultLanguagesInput"]["English"], { timeout: 10000 })
        .should('be.visible')
        .and('have.attr','checked')
      cy
        .get(testConstants["DefaultLanguage"], { timeout: 10000 })
        .should('be.visible');      
    });

    test(["Role:SuperAdmin"], 'Verify by default disabled Restricted User Access', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["General"], { timeout: 10000 }).click();
      cy
        .get(testConstants["RestrictedUserAccessHeader"], { timeout: 10000 })
        .should('be.visible'); 
      cy
       .get(testConstants["RestrictedAccessSpan"]).eq(0)
       .should('be.visible') 
       .and('have.text', 'Disabled');
    });

    test(["Role:SuperAdmin"], 'Verify by default Course Assignment Access', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["General"], { timeout: 10000 }).click();
      cy
        .get(testConstants["RestrictedCourseAssignmentAccessHeader"], { timeout: 10000 })
        .should('be.visible'); 
      cy
       .get(testConstants["RestrictedAccessSpan"]).eq(1)
       .should('be.visible') 
       .and('have.text', 'Disabled');
    });

    test(["Role:SuperAdmin"], 'Verify clicking on settings tab, Should be navigated to settings page with by default General Should be highlighted', () => {
      cy
        .url().should('include', '/settings'); 
      cy
       .get(testConstants["SettingsSubTabs"]["GeneralSelector"], { timeout: 10000 })
       .should('be.visible') 
       .and('have.attr', 'aria-current');
    });

    test(["Role:SuperAdmin"], 'Verify clicking on ANALYTICS, Should be navigated to ANALYTICS tab', () => {
      cy.get(testConstants["AnalyticsTab"], { timeout: 10000 }).click();
      cy
        .url().should('include', '/analytics'); 
      cy 
        .get(testConstants["AnalyticsTab"])
        .should('be.visible')
        .and('have.attr', 'class', "active");
    });

    test(["Role:SuperAdmin"], 'Verify clicking on Analytics tab, Overview should be displayed', () => {
      cy.get(testConstants["AnalyticsTab"], { timeout: 10000 }).click();
      cy
        .url().should('include', '/analytics'); 
      cy 
        .contains("Overview")
        .should('be.visible'); 
      cy 
        .contains(testConstants["TotalUsersText"]) 
        .should('be.visible');
      cy 
        .get(testConstants["AnalysisChart"])
        .should('be.visible');
      cy 
        .contains(testConstants["CourseCompletionsText"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify super admin able to change Logo and Banner and Apply changes successfully', () => {
      cy 
        .contains(testConstants["SettingsSubTabs"]["Branding"]).click();
      cy
        .contains(testConstants["CustomizeBrandingTitle"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["BannerTitleTextBox"]).clear()
        .type(MockData["WelcomeText"]);
      const Logofilepath = 'TestData/Logo.jpg';      
      cy
        .get(testConstants["ReplaceImageInput"]).eq(0).attachFile(Logofilepath);
      const Bannerfilepath = 'TestData/Banner.jpg';      
      cy
        .get(testConstants["ReplaceImageInput"]).eq(1).attachFile(Bannerfilepath);
      cy
        .get(testConstants["ApplyChangesButton"]).click({force: true});
      cy
        .contains(testConstants["SettingsUpdatedMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify url for Certificate Templates page', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click();
      cy.url().should('include', 'settings/templates')
    });

    test(["Role:SuperAdmin"], 'Verify Certificate Templates page components', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click();
      //Verify Certificate Templates tab is displayed
      cy
        .get(testConstants["CertificateTemplatesCaption"]["selector"])
        .should('have.text', testConstants["CertificateTemplatesCaption"]["headingText"]);
      //Verify New Template button is displayed
      cy
        .get(testConstants["NewTemplateButton"]["selector"])
        .should("be.visible");
    });

    test(["Role:SuperAdmin"], 'Verify whether New Template card is displaying when clicking on New Template button', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["NewTemplateButton"]["selector"]).click();
      cy
        .get(testConstants["CertificateNameTextbox"]["selector"])
        .should('have.value', '');
    });

    test(["Role:SuperAdmin"], 'Verify creating certificate template with valid name, Should be able to create the certificate template successfully and same is reflecting in the certificate templates tab.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["NewTemplateButton"]["selector"], { timeout: 10000 })
        .click();
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"])
        .should("be.disabled");
      cy
        .get(testConstants["CertificateNameTextbox"]["selector"], { timeout: 10000 })
        .focus()
        .type(MockData["ATCertificateTemplateName"], { timeout: 10000 });
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"])
        .should("be.disabled");
      const filepath = 'TestData/CertificateTemplatePdfFile.pdf';
      cy
        .get(testConstants["CertificateLanguageDropdown"]["selector"], { timeout: 10000 })
        .click();
      cy
        .get(testConstants["CertificateLanguageEnglishButton"]["selector"], { timeout: 10000 })
        .click();
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .should("be.disabled");
      cy
        .get(testConstants["UploadCertificateTemplatePdf"], { timeout: 10000 })
        .attachFile(filepath);
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .click();
      cy
        .get(testConstants["ConfirmButton"]["selector"], { timeout: 10000 })
        .contains(testConstants["ConfirmButton"]["buttonText"])
        .click();
      cy
        .contains(MockData["ATCertificateTemplateName"], { timeout: 10000 })
        .should("be.visible");
    });

    test(["Role:SuperAdmin"], 'Verify custom text textfield is visible when custom text toggle is enabled, and hidden when disabled.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["ATCertificateTemplateName"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .should("not.be.visible");
      cy
        .get(testConstants["CertificateTemplateCustomTextToggle"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .should("be.visible");
    });

    test(["Role:SuperAdmin"], 'Verify save button disabled when custom text is empty.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["ATCertificateTemplateName"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextToggle"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .focus()
        .clear({force: true});
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .should("be.disabled");
    });

    test(["Role:SuperAdmin"], 'Verify error message on trying to save an invalid template string.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["NewTemplateButton"]["selector"], { timeout: 10000 })
        .click();
      cy
        .get(testConstants["CertificateTemplateCustomTextToggle"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .focus()
        .clear({force: true})
        .type(MockData["ATCertificateTemplateInvalidTemplateString"], { timeout: 10000 });
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .should("be.disabled");
    });

    test(["Role:SuperAdmin"], 'Verify certificate template can be saved when custom text toggle is enabled and custom text contains valid template string.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["ATCertificateTemplateName"])
        .click({force: true});
      // cy
      //   .get(testConstants["CertificateTemplateCustomTextToggle"]["selector"], { timeout: 10000 })
      //   .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .focus()
        .clear()
        .type(MockData["ATCertificateTemplateValidTemplateString"], { timeout: 10000 });
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["ConfirmButton"]["selector"], { timeout: 10000 })
        .contains(testConstants["ConfirmButton"]["buttonText"])
        .click({force: true});
      cy
        .contains(testConstants["CertificateTemplateSaveSuccess"]["message"],  { timeout: 10000 })
        .should("be.visible");
    });

    test(["Role:SuperAdmin"], 'Verify language can be changed when custom text is being used.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["ATCertificateTemplateName"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .should("be.visible");
      cy
        .get(testConstants["CertificateLanguageDropdown"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateLanguageHindiButton"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["ConfirmButton"]["selector"], { timeout: 10000 })
        .contains(testConstants["ConfirmButton"]["buttonText"])
        .click({force: true});
      cy
        .contains(testConstants["CertificateTemplateSaveSuccess"]["message"], { timeout: 10000 })
        .should("be.visible");
    });

    test(["Role:SuperAdmin"], 'Verify language can be changed when custom text is NOT empty and is NOT being USED.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["ATCertificateTemplateName"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .should("be.visible");
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .should("not.be.empty");
      cy
        .get(testConstants["CertificateTemplateCustomTextToggle"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateLanguageDropdown"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateLanguageHindiButton"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["ConfirmButton"]["selector"], { timeout: 10000 })
        .contains(testConstants["ConfirmButton"]["buttonText"], { timeout: 10000 })
        .click({force: true});
      cy
        .contains(testConstants["CertificateTemplateSaveSuccess"]["message"], { timeout: 10000 })
        .should("be.visible");
    });

    test(["Role:SuperAdmin"], 'Verify language can be changed when custom text IS empty and is NOT being USED.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["ATCertificateTemplateName"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextToggle"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .focus()
        .clear({force: true})
      cy
        .get(testConstants["CertificateTemplateCustomTextToggle"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateCustomTextInput"]["selector"], { timeout: 10000 })
        .should("not.be.visible");
      cy
        .get(testConstants["CertificateLanguageDropdown"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateLanguageEnglishButton"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["CertificateTemplateSaveButton"]["selector"], { timeout: 10000 })
        .click({force: true});
      cy
        .get(testConstants["ConfirmButton"]["selector"], { timeout: 10000 })
        .contains(testConstants["ConfirmButton"]["buttonText"])
        .click({force: true})
      cy
        .contains(testConstants["CertificateTemplateSaveSuccess"]["message"], { timeout: 10000 })
        .should("be.visible");
    });

    test(["Role:SuperAdmin"], 'Verify deleting certificate template successfully and same is reflecting in the certificate templates tab.', () => {
      cy.contains(testConstants["CertificateTemplatesButton"]).click({force: true});
      cy
        .get(testConstants["DeleteCertificateTemplateButton"]["selector"], { timeout: 10000 })
        .last()
        .click({force: true});
      cy
        .get(testConstants["ConfirmButton"]["selector"], { timeout: 10000 })
        .contains(testConstants["ConfirmButton"]["buttonText"])
        .click({force: true});
      cy
        .contains(MockData["ATCertificateTemplateName"], { timeout: 10000 })
        .should('not.exist');
    });

    test(["Role:SuperAdmin"], 'Verify url for Admin Mobile App settings page', () => {
      //verify url contains mobileAppConfig
        cy.contains('Mobile Application', { timeout: 10000 }).click()
        cy.url().should('include', '/settings/mobileAppConfig')
    });

    test(["Role:SuperAdmin"],'Verify clicking on Mobile Application, Should be navigated to Mobile Application tab', () => {
      //verify mobile application tab is active when selected 
      cy.get(testConstants["MobileApplication"],{ timeout: 10000 }).click();
      cy.get(testConstants["MobileApplication"],{ timeout: 10000 }).invoke('attr', 'class').should('contain', 'active')   
    });

    test(["Role:SuperAdmin"], 'Verify Mobile Application Short Name field', () => {
      //verify Mobile Application Shortname field has value
      cy.contains('Mobile Application', { timeout: 10000 }).click() 
      cy.get(testConstants['MobileAppShortNameTextbox'], { timeout: 10000 })
        .should('have.attr','value',testConstants['MobileAppShortNameTextboxValue'] )
        .and('be.visible')
    });

    test(["Role:SuperAdmin"], 'Verify Mobile Application Name field', () => {
        //verify Mobile Application Name field value 
        cy.contains('Mobile Application', { timeout: 10000 }).click()
        cy.get(testConstants['MobileAppNameTextbox'], { timeout: 10000 })
          .should('have.attr','value',testConstants['MobileAppNameTextboxValue'] ) 
          .and('be.visible')
      });

    test(["Role:SuperAdmin"], 'Verify clicking on "+More Colors" button, should be open color picker table', () => {
        cy.contains('Mobile Application', { timeout: 10000 }).click()
        cy
          .get(testConstants["MoreColorButton"],{ timeout: 10000 }).click({force: true});
        cy
          .get(testConstants["ColorPickerPanel"], { timeout: 10000 })
          .should('be.visible');
        cy
          .get(testConstants["HexInput"], { timeout: 10000 })
          .should('be.visible');
        cy
          .get(testConstants["RedTextbox"], { timeout: 10000 })
          .should('be.visible');
        cy
          .get(testConstants["GreenTextbox"], { timeout: 10000 })
          .should('be.visible');
        cy
          .get(testConstants["BlueTextbox"], { timeout: 10000 })
          .should('be.visible');
        cy
          .get(testConstants["AlphaTextbox"], { timeout: 10000 })
          .should('be.visible');
      });

      test(["Role:SuperAdmin"], 'Verify clicking on Apply changes button after picking default color', () => {
     
        //Change Brand color to Red
        cy.contains('Mobile Application', { timeout: 10000 }).click({force: true})
        cy
          .get(testConstants["BrandColors"]["Red"], { timeout: 10000 })
          .click();
        cy
          .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
          .should('be.visible')
          .and('have.attr', 'style', testConstants["DefaultColorRGB"]["RedRGB"]);
        //Change Brand color to Green
        cy
          .get(testConstants["BrandColors"]["Green"], { timeout: 10000 })
          .click();
        cy
          .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
          .should('be.visible')
          .and('have.attr', 'style', testConstants["DefaultColorRGB"]["GreenRGB"]);
        //Change Brand color to Blue
        cy
          .get(testConstants["BrandColors"]["Blue"], { timeout: 10000 })
          .click();
        cy
          .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
          .should('be.visible')
          .and('have.attr', 'style', testConstants["DefaultColorRGB"]["BlueRGB"]);
        //Change Brand color to Organe
        cy
          .get(testConstants["BrandColors"]["Orange"], { timeout: 10000 })
          .click();
        cy
          .get(testConstants["SelectedColorDiv"], { timeout: 10000 })
          .should('be.visible')
          .and('have.attr', 'style', testConstants["DefaultColorRGB"]["OrangeRGB"]);
        cy
          .get(testConstants["ApplyChangesButton"], { timeout: 10000 }).click({force: true});
        cy
          .contains(testConstants["SettingsUpdatedMessage"], { timeout: 10000 })
          .should('be.visible');
      });

      //Verify the logo can be updated with the new image by clicking replace button
      test(["Role:SuperAdmin"], 'Verify replace button', () => {      
        cy
          .contains('Mobile Application', { timeout: 10000 })
          .click({force: true})
        const filepath = 'TestData/logopwa.png';      
        cy
          .get(testConstants["ReplaceLogoInput"]).attachFile(filepath); 
        cy
          .get(testConstants["UploadImageButton"], { timeout: 10000 })
          .should('be.visible')
        cy
          .get(testConstants["UploadImageButton"], { timeout: 10000 }).focus().click();
        cy
          .get(testConstants["ApplyChangesButton"], { timeout: 10000 }).click();
        cy
          .contains(testConstants["SettingsUpdatedMessage"], { timeout: 20000 })
          .should('be.visible');
      });
  });
});