/// <reference path="../../types.d.ts" />

import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('Profile Page', () => {
    let testConstants: JSON;

    before(() => {
      cy.loginByPhoneAuth();

      // Load test constants and Mock Data
      cy.fixture('Learner/ProfilePage/TestConstants')
        .then((constants: JSON) => {
          // store test constants for usage
          testConstants = constants;
        });
    });

    beforeEach(() => {
      // click on sign in
      cy.signIn();
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify MyProfile field', () => {
        // Click on Profile field
        cy.get(testConstants["ProfileMenuID"], {timeout: 20000}).click();
        // Check if Profile field contains My Profile and Sign Out
        cy.contains(testConstants["MyProfileOption"], {timeout: 20000});
        cy.contains(testConstants["SignOutOption"], {timeout: 10000});
        // Click on MyProfile field
        cy.contains(testConstants["MyProfileOption"], {timeout: 10000}).click();
        // Input For FirstName field
        cy
        .get(testConstants["FirstNameTextBox"], {timeout: 10000}).clear()
        .type(testConstants["FirstName"], {timeout: 10000});
        // Input For LastName field
        cy
        .get(testConstants["LastNameTextBox"], {timeout: 10000}).clear()
        .type(testConstants["LastName"], {timeout: 10000});
        // Check if PhoneNumber/Email field is readonly
        cy
        .get(testConstants["PhoneNumberTextBox"], {timeout: 10000})
        .should('have.attr','readonly');
        //Select Single Option from Dropdown
        cy.get(testConstants["ProfileTabDropDown"], {timeout: 10000}).eq(0).click({force: true});
        cy.get(testConstants["ProfileMenuID"], {timeout: 10000}).click();
        cy.contains(testConstants["MyProfileOption"], {timeout: 10000}).click();
        //cy.get(testConstants["EducationDropdown"], {timeout: 10000}).click({force: true});
           
        //search Education in searchbox
        cy
        .get(testConstants["Avatar Name Selection"], {timeout: 10000}).clear()
        .type(testConstants["AvatarName"], {timeout: 10000});

        cy.get(testConstants["ProfileTabDropDown"], {timeout: 10000}).eq(0).click({force: true});
        cy.get(testConstants["ProfileMenuID"], {timeout: 10000}).click();
        cy.contains(testConstants["MyProfileOption"], {timeout: 10000}).click();
        
        //Select first skill
        cy.get(testConstants["SkillsCheckBox"]).click({force:true})
        cy.get(testConstants["SkillSearchBox"], {timeout: 10000}).click({force: true})
          .type(testConstants["FirstSkillName"], {timeout:10000});
        cy.get(testConstants["JavaScriptSkillCheckbox"], { timeout: 10000 }).then((body) => {
           if(body.attr("aria-checked","false")){
             cy.get(testConstants["JavaScriptSkillCheckbox"]).check({force: true});
           }
          });
        cy.contains("Confirm", {timeout: 10000}).click({force: true});  

        //Select Second skill
        cy.get(testConstants["SkillsCheckBox"]).click({force:true})
        cy.get(testConstants["SkillSearchBox"], {timeout: 10000}).click({force: true})
          .type(testConstants["SecondSkillName"], {timeout:10000});
        cy.get(testConstants["PhpSkillCheckbox"], { timeout: 10000 }).then((body) => {
           if(body.attr("aria-checked","false")){
             cy.get(testConstants["PhpSkillCheckbox"]).check({force: true});
           }
          });
        cy.contains("Confirm", {timeout: 10000}).click({force: true});

        //select third skill
        cy.get(testConstants["SkillsCheckBox"]).click({force:true})
        cy.get(testConstants["SkillSearchBox"], {timeout: 10000}).click({force: true})
          .type(testConstants["ThirdSkillName"], {timeout:10000});
        cy.get(testConstants["ReactJSSkillCheckbox"], { timeout: 10000 }).then((body) => {
           if(body.attr("aria-checked","false")){
             cy.get(testConstants["ReactJSSkillCheckbox"]).check({force: true});
           }
          });

        // Submit changes
        cy.contains("Confirm", {timeout: 10000}).click({force: true});

        ////Select Single Option from City radio buttons

        cy.get(testConstants["CityCheckbox"], {timeout: 10000}).click({force: true});
        cy.wait(1000);
        cy.get(testConstants["SkillSearchBox"]).click({force:true})
        .type(testConstants["LocationName"], {timeout:10000});
       
        cy.get(testConstants["FirstCity"]).click({force: true});
          
        cy.contains("Confirm", {timeout: 10000}).click({force: true});  

    });
    
    test(["Role:Learner","!Browser:Firefox"],'Verify Profile options are not Overlapped.', function () {
      cy.get(testConstants["ProfileMenuID"], {timeout: 20000}).click();
      const ProfileOptionsArray = [];
      cy.get(testConstants["ProfileOptionsList"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            ProfileOptionsArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(ProfileOptionsArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are Profile options Overlapping").to.be.false); 
    });
    
  });
});