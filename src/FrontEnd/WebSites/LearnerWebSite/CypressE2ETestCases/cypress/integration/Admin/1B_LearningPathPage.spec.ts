/// <reference path="../../types.d.ts" />

import { eq } from "cypress/types/lodash";
import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('LearningPath Page', () => {
    let testConstants: JSON;
    let MockData: JSON;

    before(() => {
      cy.loginByPhoneAuth();

      // Load test constants and Mock Data
      cy.fixture('Admin/ContentPage/TestConstants')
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
        .contains(testConstants["ViewAsAdministratorButton"]).click();
      cy.contains('Content', { timeout: 10000 }).click({force: true});
      cy.contains('Categories', { timeout: 10000 }).click();
      cy.get(testConstants["LearningPathsTabButton"], { timeout: 10000 }).click();
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"],'Cleanup', () => {
      cy.wait(500);
            cy.get(testConstants["NavigationSubMenu"], { timeout: 10000 }).then((body) => {
              cy.wait(500);
              if (body.find(testConstants["LPAutoNameMoreButton"]).length > 0) {
              cy.get(testConstants["LPAutoNameMoreButton"]).each(($el, index, $list) => {
                cy.wrap($el).click()
                cy 
                  .get(testConstants["LPMoreOption"]["DeleteLPOption"], { timeout: 10000 }).click({force: true});
                 cy
                  .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
                  .should('be.visible');
                 cy
                  .get(testConstants["OkButton"]).click({force: true});
                });
            }    
            else {
              return false
            }
        });
  
      });

    test(["Role:SuperAdmin"], 'Verify url for Admin Content page', () => {
      cy.url().should('include', 'learningpath/home')
    });
 
    test(["Role:SuperAdmin", "Role:LearningPathAdmin"], 'Once the Admin clicks on "New learning Path" button, it should open a modal asking Learning path name, description, thumbnail, flag for restricting', () => {  
      //click on New learning path button
      cy
        .get(testConstants["NewLearningPathButton"], { timeout: 10000 }).click();
      //verify popup asking Learning path name, description, thumbnail, flag for restricting
      cy
        .get(testConstants["NewLearningPathHeading"]["selector"], { timeout: 10000 })
        .should('have.text', testConstants["NewLearningPathHeading"]["divText"]);
      cy
        .get(testConstants["NewLearningPathNameTextbox"])
        .should('be.visible')
        .type("New LP");
        cy.wait(500);
      cy
        .get(testConstants["NewLearningPathDescriptionTextbox"])
        .should('be.visible');
      cy
        .contains(testConstants["NewLearningPathSettingsLabel"])
        .should('be.visible');
      cy
        .get(testConstants["NewLearningPathCreateButton"])
        .should('be.visible');
      cy
        .get(testConstants["CancelNewLearningPathButton"]).click();
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"],'Verify Admin able to create Learning Path with order restriction', () => {
      //click on New learning path button
      cy
        .get(testConstants["NewLearningPathButton"], { timeout: 10000 }).click();
      //verify popup asking Learning path name, description, thumbnail, flag for restricting 
      cy
        .get(testConstants["NewLearningPathHeading"]["selector"], { timeout: 10000 })
        .should('have.text', testConstants["NewLearningPathHeading"]["divText"]);
      cy.wait(500);
      cy
        .get(testConstants["NewLearningPathNameTextbox"], { timeout: 10000 }).clear()
        .type(MockData["LPWithOrderRestrictionName"], { timeout: 10000 });
      cy.wait(1000);
      cy
        .get(testConstants["NewLearningPathDescriptionTextbox"], { timeout: 10000 }).clear()
        .type(MockData["LPWithOrderRestrictionDescription"], { timeout: 10000 });
      const filepath = 'TestData/Thumbnail.jpg';      
      cy
        .get(testConstants["UploadLearningPathThumbnailInput"]).attachFile(filepath);
      cy
        .get(testConstants["LPRestrictOderingCheckBox"]).click({force: true});
      cy
        .get(testConstants["NewLearningPathCreateButton"]).click();
      cy
        .contains(testConstants["LPCreatedMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["LPWithOrderRestrictionName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"], 'Verify Admin able to create Learning Path without order restriction', () => {
      //click on New learning path button
      cy
        .get(testConstants["NewLearningPathButton"], { timeout: 10000 }).click();
      //verify popup asking Learning path name, description, thumbnail, flag for restricting 
      cy
        .get(testConstants["NewLearningPathHeading"]["selector"], { timeout: 10000 })
        .should('have.text', testConstants["NewLearningPathHeading"]["divText"]);
        cy.wait(500);
      cy
        .get(testConstants["NewLearningPathNameTextbox"], { timeout: 10000 }).clear()
        .type(MockData["LPWithoutOrderRestrictionName"], { timeout: 10000 });
        cy.wait(1000);
      cy
        .get(testConstants["NewLearningPathDescriptionTextbox"], { timeout: 10000 }).clear()
        .type(MockData["LPWithoutOrderRestrictionDescription"], { timeout: 10000 });
      const filepath = 'TestData/Thumbnail1.jpg';      
      cy
        .get(testConstants["UploadLearningPathThumbnailInput"]).attachFile(filepath);
      cy
        .get(testConstants["NewLearningPathCreateButton"]).click();
      cy
        .contains(testConstants["LPCreatedMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["LPWithoutOrderRestrictionName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"],'Verify Admin able to add category Course to Learning Path without order restriction', () => {
      //click on New learning path button
      cy
        .contains(MockData["LPWithoutOrderRestrictionName"], { timeout: 10000 }).click();
      //Add categories to Learning path  LPCourseDiv
      cy
        .get(testConstants["LPAddCategoriesButton"]).click();
      cy
        .contains(testConstants["LPSelectCoursePanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LPContentV2Checkbox"]).click({force: true});
      cy
        .get(testConstants["LPTeamLeadershipCourseCheckbox"]).click({force: true});
      cy
        .get(testConstants["LPCustomerInteractionCourseCheckbox"]).eq(0).click({force: true});
      cy
        .get(testConstants["LPCourseWithSubtitlesCheckbox"]).click({force: true});
      cy
        .get(testConstants["LPSelectCourseDoneButton"]).click({force: true});
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BPOCategory"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["BPOCourses"]["Course1"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BPOCourses"]["Course2"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LPPublishButton"]).click();
    });

    test(["Role:SuperAdmin"], 'Verify Super Admin able to add category Course to Learning Path with order restriction', () => {
      //click on New learning path button
      cy
        .contains(MockData["LPWithOrderRestrictionName"], { timeout: 10000 }).click();
      //Add categories to Learning path  LPCourseDiv
      cy
        .get(testConstants["LPAddCategoriesButton"]).click();
      cy
        .contains(testConstants["LPSelectCoursePanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LPContentV2Checkbox"]).click({force: true});
      cy
        .get(testConstants["LPTeamLeadershipCourseCheckbox"]).click({force: true});
      cy
        .get(testConstants["LPCustomerInteractionCourseCheckbox"]).eq(0).click({force: true});
      cy
        .get(testConstants["LPCourseWithSubtitlesCheckbox"]).click({force: true});
      cy
        .get(testConstants["LPSelectCourseDoneButton"]).click();
      cy
        .get(testConstants["LPPublishButton"]).click();
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"], 'The Admin should be able to add single admin(existing user) to a Learning path', () => {
      //click on New learning path button
      cy
        .contains(MockData["LPWithOrderRestrictionName"], { timeout: 10000 }).click();
      //Add user to Learning path  
      cy
        .get(testConstants["ManageUsersIcon"]["selector"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["LPManageUserPanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LPAddUserButton"]).click();
      cy
        .get(testConstants["LPPhoneNumberTextbox"])
        .type(MockData["SangamUserPhone"]);
      cy.wait(500);
      cy
        .get(testConstants["LPAddButton"])
        .click({force: true});
      cy
        .contains(testConstants["UserAddedSuccessfully"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["SangamUserName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"], 'The Admin should be able to add single existing user to a Learning path', () => {
      //click on New learning path button
      cy
        .contains(MockData["LPWithoutOrderRestrictionName"], { timeout: 10000 }).click();
      //Add user to Learning path 
      cy
        .get(testConstants["ManageUsersIcon"]["selector"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["LPManageUserPanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LPAddUserButton"]).click();
      cy
        .get(testConstants["LPPhoneNumberTextbox"])
        .type(MockData["MCTUser"]);
      cy.wait(500);
      cy
        .get(testConstants["LPAddButton"])
        .click({force: true});
      cy
        .contains(testConstants["UserAddedSuccessfully"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["MCTUserName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"], 'The Admin should be able to edit a learning paths attributes except organization', () => {
      //click on New learning path button
      cy
        .get(testConstants["LPwithOrderRestrictionMoreButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["LPMoreOption"]["EditLPOption"]).click({force: true});
      cy
        .get(testConstants["EditLearningPathHeading"]["selector"], { timeout: 10000 })
        .should('have.text', testConstants["EditLearningPathHeading"]["divText"]);
      cy
        .get(testConstants["NewLearningPathNameTextbox"], { timeout: 10000 }).clear({force: true})
        .type(MockData["EditLPName"],{force: true});
      cy.wait(1000);
      cy
        .get(testConstants["NewLearningPathDescriptionTextbox"]).clear({force: true})
        .type(MockData["EditLPDescription"],{force: true});
      const filepath = 'TestData/Thumbnail2.jpg';      
      cy
        .get(testConstants["UploadLearningPathThumbnailInput"]).attachFile(filepath);
      cy
        .get(testConstants["LPRestrictOderingCheckBox"]).click({force: true});
      cy
        .get(testConstants["NewLearningPathCreateButton"]).click({force: true});
      cy
        .contains(testConstants["LPUpdatededMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["EditLPName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"], 'The Admin should be able to Delete user to a Learning path', () => {
      //click on New learning path button
      cy
        .contains(MockData["LPWithoutOrderRestrictionName"]).click({force: true});
      //delete user of Learning path  
      cy
        .get(testConstants["ManageUsersIcon"]["selector"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["LPManageUserPanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LPDeleteUserButton"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
    });
   
    test(["Role:SuperAdmin"], 'The Admin should be able to Delete Lesson and category from Learning path', () => {
      //Click on New learning path button
      cy
        .contains(MockData["LPWithoutOrderRestrictionName"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 }).click({force: true});
      //Delete all Lessons of Learning path  
      cy
        .get(testConstants["LPLessonDeleteButton"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"], { timeout: 10000 }).click({force: true});
      //Delete category from learning path
      cy
        .get(testConstants["LPCategoryDeleteButton"], { timeout: 10000 }).eq(0).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(MockData["BasicComputerCategory"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:SuperAdmin", "Role:LearningPathAdmin"],'Verify Deleting Learning path should delete LP from LP Tab', () => {
      cy
        .get(testConstants["LPwithoutOrderRestrictionMoreButton"], { timeout: 10000 }).eq(0).click({force: true});
      cy 
        .get(testConstants["LPMoreOption"]["DeleteLPOption"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["LPWithoutOrderRestrictionName"],{ timeout: 0 }).should('not.exist');
    });
    
  });
});