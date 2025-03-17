/// <reference path="../../types.d.ts" />

import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('Users Page', () => {
    let testConstants: JSON;
    let MockData: JSON;

    before(() => {
      cy.loginByPhoneAuth();

      // Load test constants and Mock Data
      cy.fixture('Admin/UsersPage/TestConstants')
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
        .get(testConstants["ProfileOption"]["selector"]).click()
      cy
        .contains(testConstants["ViewAsAdministratorOption"]).click()
      cy.contains(testConstants["UserOption"], { timeout: 10000 }).click({force: true})
      cy.wait(1000);
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"],'Cleanup', () => {
      cy.wait(1000);   
        cy.get(testConstants["NavSubSideBarDiv"]).then((body) => {
          cy.wait(500);
          if (body.find(testConstants["UserATGroupLink"]).length > 0) {
            cy.wait(500);
            cy.get(testConstants["UserATGroupLink"]).each(($el, index, $list) => {
              cy.wrap($el).click();
              cy.wait(500);
              cy.get(testConstants["StickyTabDiv"]).then((Inbody) => {
              if(Inbody.find(testConstants["UserRowsDetails"]).length > 0){
                cy 
                  .get(testConstants["SelectAllUserCheckBox"], { timeout: 10000 }).click({force: true});
                  cy.wait(500);
                cy 
                  .get(testConstants["RemoveUserFromGroupButton"], { timeout: 10000 }).eq(0).click({force: true});
                cy.wait(500);
                cy
                  .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
                  .should('be.visible');
                cy
                  .get(testConstants["OkButton"]).click({force: true});
              }});
              cy 
                .get(testConstants["GroupMoreButton"], { timeout: 10000 }).click();
              cy 
                .get(testConstants["GroupMoreOptions"]["DeleteGroup"], { timeout: 10000 }).click();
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

    test(["Role:SuperAdmin"], 'Verify url for Admin Users page', () => {
      //verify url contains users
      cy
        .url().should('include', 'users/allusers')
    });

    test(["Role:SuperAdmin"], 'Verify clicking on USERS, Should be navigated to USERS tab', () => {
      //verify user tab is active when selected
      cy 
        .get(testConstants["UsersTab"])
        .should('be.visible')
        .and('have.attr', 'class', "active");
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"],'Verify adding single user', () => {
      cy
        .get(testConstants["AddUserButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["AddSingleUserButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["PhoneNumberTextbox"], { timeout: 10000 })
        .type(MockData["NewUserPhone"], { timeout: 10000 });
      cy.wait(500);
      cy
        .get(testConstants["AddButton"])
        .click({force: true});
      cy
        .contains(testConstants["UserAddedSuccessfully"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"],'Verify admin able to Add Group with Manually Adding single users', () => {
      cy
        .get(testConstants["NewGroupButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["GroupNameTextbox"], { timeout: 10000 }).clear()
        .type(MockData["ATManualGroupName"], { timeout: 10000 });
        cy.wait(500);
      cy
        .get(testConstants["GroupAdminPhoneTextbox"], { timeout: 10000 })
        .type(MockData["NewUserPhone"], { timeout: 10000 });
        cy.wait(500);
      cy
        .get(testConstants["AddNewGroupButton"])
        .click({force: true});
      cy
        .contains(testConstants["AddUsersText"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["ManuallyAddUsersButton"]).click({force: true});
      cy
        .get(testConstants["AddSingleUserGroupButton"]).click({force: true});
      cy
        .get(testConstants["PhoneNumberTextbox"], { timeout: 10000 })
        .type(MockData["NewUserPhone"], { timeout: 10000 });
      cy
        .get(testConstants["AddButton"])
        .click({force: true});
      cy
        .contains(testConstants["UserAddedSuccessfully"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["ATManualGroupName"], { timeout: 10000 }).scrollIntoView()
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"], 'Verify super admin able to Add Group with Manually Adding Bulk Users', () => {
      cy
        .get(testConstants["NewGroupButton"]).click({force: true});
      cy
        .get(testConstants["GroupNameTextbox"], { timeout: 10000 }).clear()
        .type(MockData["ATManualBulkGroupName"], { timeout: 10000 });
        cy.wait(500);
      cy
        .get(testConstants["GroupAdminPhoneTextbox"], { timeout: 10000 })
        .type(MockData["NewUserPhone"], { timeout: 10000 });
      cy
        .get(testConstants["AddNewGroupButton"], { timeout: 10000 })
        .click({force: true});
      cy
        .contains(testConstants["AddUsersText"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["ManuallyAddUsersButton"]).click({force: true});
      cy
        .get(testConstants["OpenBulkUploadUsersButton"]).click({force: true});
      const fileName = 'UsersBulkUpload.csv';    
      cy.readFile('cypress/fixtures/TestData/UsersBulkUpload.csv').then(function (fileContent) {
      cy.get(testConstants["BulkUploadUserInput"]).attachFile({ fileContent, fileName, mimeType:'application/csv' }, { subjectType: 'input' });
      });
      cy
       .get(testConstants["UploadButton"], { timeout: 10000 }).click({force: true});        
      cy
        .contains(testConstants["UserAdditionSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["ClosePanelButton"]).click({force: true});
      cy
        .contains(MockData["ATManualBulkGroupName"], { timeout: 10000 }).scrollIntoView()
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"], 'Verify adding bulk upload users', () => {
      cy
        .contains(MockData["ATManualBulkGroupName"], { timeout: 10000 }).scrollIntoView()
        .click({force: true});
      cy
        .get(testConstants["AddUserButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["BulkUploadUserButton"], { timeout: 10000 }).click({force: true});
      const fileName = 'UsersBulkUpload.csv';    
      cy.readFile('cypress/fixtures/TestData/UsersBulkUpload.csv').then(function (fileContent) {
      cy.get(testConstants["BulkUploadUserInput"]).attachFile({ fileContent, fileName, mimeType:'application/csv' }, { subjectType: 'input' });
      });
      cy
       .get(testConstants["UploadButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["UserAdditionSuccessMessage"], { timeout: 20000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify super admin able to Add Group with Automatic Add Users', () => {
      cy
        .get(testConstants["NewGroupButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["GroupNameTextbox"], { timeout: 10000 }).clear()
        .type(MockData["ATRuleGroupName"], { timeout: 10000 });
        cy.wait(500);
      cy
        .get(testConstants["GroupAdminPhoneTextbox"], { timeout: 10000 })
        .type(MockData["NewUserPhone"]);
      cy
        .get(testConstants["AddNewGroupButton"], { timeout: 10000 })
        .click({force: true});
      cy
        .contains(testConstants["AddUsersText"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["AutomaticAddUsersButton"]).click({force: true});
      cy
        .get(testConstants["GroupOptionsDropdownDiv"]).click({force: true});
      cy
        .get(testConstants["GroupDropdownOptions"]["Skills"]).click({force: true});
      cy
        .get(testConstants["TagPickerInput"]).click({force: true});
      cy
        .get(testConstants["GroupTagValues"]["JavaScript"]).click({force: true});        
      cy
        .get(testConstants["DoneRulesButton"],{ timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["GroupUserRulesSuccessMessage"], { timeout: 20000 })
        .should('be.visible');
      cy
        .contains(MockData["ATRuleGroupName"], { timeout: 10000 }).scrollIntoView()
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"], 'Verify super admin able to Edit Created Group successfully.', () => {
      cy 
        .contains(MockData["ATManualGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["GroupMoreButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["GroupMoreOptions"]["EditGroupDetails"]).click();
      cy
        .contains(testConstants["EditGroupText"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["GroupNameTextbox"], { timeout: 10000 }).clear()
        .type(MockData["EditedGroupName"], { timeout: 10000 });
        cy.wait(500);
      cy
        .get(testConstants["UpdateGroupButton"]).click({force: true});
      cy
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).scrollIntoView()
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"], 'Verify Group owner able to Send Announcement successfully.', () => {
      cy 
        .contains(MockData["EditedGroupName"]).click();
      cy 
        .get(testConstants["SendAnnouncementButton"]).click();
      cy 
        .contains(testConstants["AddMessagePanelMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["AnnouncementMessageTextArea"], { timeout: 10000 }).clear()
        .type(MockData["GroupAnnounementMessage"], { timeout: 10000 });
      cy
        .get(testConstants["SendButton"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .contains(testConstants["AnnouncementSentMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Click assign courses: Course assignment panel should appear with LearningPath and Course Tab, by default learning path tab will be selected.', () => {
      cy 
        .contains(MockData["EditedGroupName"]).click();
      cy 
        .get(testConstants["ContentButton"]).click();
      cy
        .contains(testConstants["LearningPathsText"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains("Courses", { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["AssignContentButton"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      // cy
      //   .get(testConstants["AssignContentPanel"], { timeout: 10000 })
      //   .should('be.visible');
      cy
        .contains(testConstants["ContentTabHeader"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LearningPathsButton"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 })
        .should('be.visible'); 
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"],'Click on courses tab: Course should appear group by category.', () => {
      cy 
        .contains(MockData["EditedGroupName"]).click();
      cy 
        .get(testConstants["ContentButton"]).click();
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      // cy
      //   .get(testConstants["AssignContentPanel"], { timeout: 10000 })
      //   .should('be.visible');
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 }).click();
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"])
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course2"])
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course6"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"], 'Administrator should be able to Assign course and select priority', () => {
      cy 
        .contains(MockData["EditedGroupName"]).click();
      cy 
        .get(testConstants["ContentButton"]).click();
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      // cy
      //   .get(testConstants["AssignContentPanel"], { timeout: 10000 })
      //   .should('be.visible');
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 }).click();
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      //Assign Basic computer course  
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course1"], { timeout: 10000 })
        .scrollIntoView().focus()
        .click({force: true});
      //Set priority to the course
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(1).click({force: true});
      cy
        .get(testConstants["Priority"]["Optional"], { timeout: 10000 }).click({force: true}); 
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course2"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(2).click({force: true});
      cy
        .get(testConstants["Priority"]["Recommended"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course6"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(4).click({force: true});
      cy
        .get(testConstants["Priority"]["Required"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["DoneButton"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .contains(testConstants["CourseAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"],'Change the priority of the course: Administrator should be able to change the priority of the course.', () => {
      cy 
        .contains(MockData["EditedGroupName"]).click();
      cy 
        .get(testConstants["ContentButton"]).click();
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      // cy
      //   .get(testConstants["AssignContentPanel"], { timeout: 10000 })
      //   .should('be.visible');
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 }).click();
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      //change priority of the course
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 })
        .eq(1).scrollIntoView().click({force: true});
      cy
        .get(testConstants["Priority"]["Recommended"], { timeout: 10000 }).click({force: true}); 
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(2).click({force: true});
      cy
        .get(testConstants["Priority"]["Optional"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(4).click({force: true});
      cy
        .get(testConstants["Priority"]["Default"], { timeout: 10000 }).click({force: true});    
      cy
        .get(testConstants["DoneButton"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .contains(testConstants["CourseAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"],'Click on Users -> Select a Group -> Courses tab, the "Courses" section will be by default expanded and it will show the courses and that courses priority.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click();
      cy
        .contains("Courses", { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["ExpandedCourseIcon"], { timeout: 10000 })
        .should('be.visible');
      //Verify changed course and priority is visible
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"])
        .should('be.visible');
      cy
        .contains(MockData["PriorityType"]["Default"])
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course2"])
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course6"])
        .should('be.visible');
      cy
        .contains(MockData["PriorityType"]["Recommended"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"], 'De-select the selected course and hit Done (delete course): De-selected course should be remove from the course list.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      // cy
      //   .get(testConstants["AssignContentPanel"], { timeout: 10000 })
      //   .should('be.visible');
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 }).click();
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      //De-Select assigned Basic computer course  
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course1"]).scrollIntoView()
        .focus()
        .click({force: true});
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course2"]).click({force: true});
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course6"]).click({force: true});
      cy
        .get(testConstants["DoneButton"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .contains(testConstants["CourseAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
      cy.wait(500);
      //Verify selected course and priority is visible
      cy
        .get(testConstants["BasicComputersButton"],{ timeout: 0 }).should('not.exist');
      cy
        .get(testConstants["CourseContentDataList0"],{ timeout: 0 }).should('not.exist');
      cy
        .get(testConstants["CourseContentDataList1"],{ timeout: 0 }).should('not.exist');
      cy
        .get(testConstants["CourseContentDataList2"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"], 'All the changes like adding or removing or changing the priority of the course: All the changes mentioned in action should reflect on Courses tab of the Usergroup.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click();
        cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      // cy
      //   .get(testConstants["AssignContentPanel"], { timeout: 10000 })
      //   .should('be.visible');
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 }).click();
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      //Assign Basic computer course  
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course1"], { timeout: 10000 }).scrollIntoView().click({force: true});
      //Set priority to the course
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(2).click({force: true});
      cy
        .get(testConstants["Priority"]["Required"], { timeout: 10000 }).click({force: true}); 
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course2"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(3).click({force: true});
      cy
        .get(testConstants["Priority"]["Recommended"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course6"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(4).click({force: true});
      cy
        .get(testConstants["Priority"]["Default"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["DoneButton"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["CourseAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
      //Verify selected course and priority is visible
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"])
        .should('be.visible');
      cy
        .contains(MockData["PriorityType"]["Default"])
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course2"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course6"])
        .should('be.visible');
      cy
        .contains(MockData["PriorityType"]["Required"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin"],'Verify if there is any learning path assigned to the group, it will be shown in a collapsed section along with its courses, grouped by categories along with the courses priorities.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      // cy
      //   .get(testConstants["AssignContentPanel"], { timeout: 10000 })
      //   .should('be.visible');
      cy
        .get(testConstants["LearningPathsButton"], { timeout: 10000 }).click();
      //select learning path with course selected
      cy
        .get(testConstants["LPwithOrderRestrictCheckbox"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["DoneButton"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .contains(testConstants["LPAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
      //Verify selected course and priority is visible
      cy
        .contains(MockData["LPWithOrderRestrictName"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCategory"])
        .should('be.visible');
      cy
        .contains(MockData["PriorityType"]["Default"])
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'In the Assign Courses tab, selecting and deselecting learning path should reflect in the course tab, learning path section after saving the change in the panel.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["LearningPathsButton"], { timeout: 10000 }).click();
      //unselect learning path with course selected
      cy
        .get(testConstants["LPwithOrderRestrictCheckbox"])
        .click({force: true});
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click();
      cy
        .contains(testConstants["LPAssignmentSuccessMessage"])
        .should('be.visible');
      cy.wait(1000);
      //verify learning path should reflect in the course tab
      cy
        .get(testConstants["LPwithOrderRestrictSpan"], { timeout: 0 }).should('not.exist');
      //Select learning path with course selected
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["LPwithOrderRestrictCheckbox"], { timeout: 10000 })
        .check({force: true});
      cy
        .get(testConstants["DoneButton"], { timeout: 10000 }).click({force: true});
      cy
       .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
       .should('be.visible');
      cy
        .get(testConstants["OkButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["LPAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["LPwithOrderRestrictSpan"], { timeout: 10000 })
        .should('be.visible');
      //Verify selected course and priority is visible
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["PriorityType"]["Default"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'If any learning path is assigned to a group, all courses of that LP at that point of time, will be assigned to the group.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click({force: true});
      //select learning path with course selected
      cy
        .get(testConstants["LPwithOrderRestrictCheckbox"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["DoneButton"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .contains(testConstants["LPAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
      //Verify selected course and priority is visible
      cy
        .contains(MockData["LPWithOrderRestrictName"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'De-select the selected course and try opening LearningPath tab: Confirm dialog for the unsaved changes should appear.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      //Select Learning path with restrict order
      cy
        .get(testConstants["LearningPathsButton"], { timeout: 10000 }).click();
      cy
      .get(testConstants["LPwithOrderRestrictCheckbox"])
      .click({force: true});
      cy
        .get(testConstants["CoursesButton"]).click();
      cy
        .contains(testConstants["UnsavedCategoryChangesMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click();
      cy
        .contains(testConstants["LPAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'De-select the selected LP and try opening Courses tab: Confirm dialog for the unsaved changes should appear.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["ContentButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["AssignContentButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["CoursesButton"], { timeout: 10000 }).click();
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      //Assign Basic computer course  
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course1"]).click({force: true});
      //Set priority to the course
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(0).click({force: true});
      cy
        .get(testConstants["Priority"]["Optional"], { timeout: 10000 }).click({force: true}); 
      cy
        .get(testConstants["AssignBasicComputerCourses"]["Course2"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CoursePriorityDropdown"], { timeout: 10000 }).eq(1).click({force: true});
      cy
        .get(testConstants["Priority"]["Recommended"], { timeout: 10000 }).click({force: true});   
      cy
        .get(testConstants["LearningPathsButton"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["UnsavedLPChangesMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click();
      cy
        .contains(testConstants["CourseAssignmentSuccessMessage"], { timeout: 10000 })
        .should('be.visible');
      //Verify selected course and priority is visible UnsavedChangesMessage
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"])
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course2"])
        .should('be.visible');
      cy
        .contains(MockData["PriorityType"]["Default"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin","Role:GroupAdmin"],'Verify super admin able to Remove user from Group successfully.', () => {
      cy 
        .contains(MockData["EditedGroupName"], { timeout: 10000 }).click(); 
      cy.wait(500);
      cy 
        .contains(MockData["NewUserPhone"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["RemoveUserFromGroupButton"], { timeout: 10000 }).eq(0).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
    });

    test(["Role:SuperAdmin"], 'Verify super admin able to Delete Created Group successfully.', () => {
      //Delete Group
      cy 
        .contains(MockData["ATManualBulkGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["GroupMoreButton"]).click();
      cy 
        .get(testConstants["GroupMoreOptions"]["DeleteGroup"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["ATManualBulkGroupName"],{ timeout: 0 }).should('not.exist');
      //Delete group ATRuleGroupName
      cy 
        .contains(MockData["ATRuleGroupName"]).click();
      cy 
        .get(testConstants["GroupMoreButton"]).click();
      cy 
        .get(testConstants["GroupMoreOptions"]["DeleteGroup"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["ATRuleGroupName"],{ timeout: 0 }).should('not.exist');
      //Delete EditedGroup
      cy 
        .contains(MockData["EditedGroupName"]).click();
      cy 
        .get(testConstants["GroupMoreButton"]).click();
      cy 
        .get(testConstants["GroupMoreOptions"]["DeleteGroup"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["EditedGroupName"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:GroupAdmin"], 'Verify admin able to Delete Created Group successfully.', () => {
      //Delete Group
      cy 
        .contains(MockData["ATManualBulkGroupName"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["GroupMoreButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["GroupMoreOptions"]["DeleteGroup"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["ATManualBulkGroupName"],{ timeout: 0 }).should('not.exist');
      //Delete EditedGroup
      cy 
        .contains(MockData["EditedGroupName"]).click();
      cy 
        .get(testConstants["GroupMoreButton"]).click();
      cy 
        .get(testConstants["GroupMoreOptions"]["DeleteGroup"]).click();
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["EditedGroupName"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:GroupAdmin"], 'Verify Group admin can only see elements with access.', () => {
      //category admin should not see Analytics tab
      cy
        .get(testConstants["AnalyticsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Settings tab
      cy
        .get(testConstants["SettingsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Content tab
      cy
        .get(testConstants["ContentTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see learning path tab
      cy
        .get(testConstants["LearningPathsTabButton"],{ timeout: 0 }).should('not.exist');
      //category admin should not see other Groups
      cy
        .contains(MockData["LearningGroupName"],{ timeout: 0 }).should('not.exist');
      //category admin should not see All users
      cy
        .contains(MockData["AllUsersGroup"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Global Administrator
      cy
        .contains(MockData["GlobalAdministratorsGroup"],{ timeout: 0 }).should('not.exist');
      //category admin should see Add User button
      cy
        .get(testConstants["AddUserButton"],{ timeout: 10000 })
        .should('be.visible');
    });

  });
});