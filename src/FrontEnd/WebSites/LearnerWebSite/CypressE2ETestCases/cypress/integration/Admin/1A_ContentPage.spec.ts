/// <reference path="../../types.d.ts" />

import cypress = require("cypress");
import { eq } from "cypress/types/lodash";
import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('Content Page', () => {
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
    }); 

    test(["Role:CategoryAdmin", "Role:SuperAdmin"],'Cleanup', () => {
      cy.wait(500);
        //Check and Delete Categories added during automation
        cy.get(testConstants["NavigationSubMenu"], { timeout: 10000 }).then((body) => {
         cy.wait(2000);
          if (body.find(testConstants["CategoryAutoNameMoreButton"]).length > 0) {
            cy.get(testConstants["CategoryAutoNameMoreButton"]).each(($el, index, $list) => {
              cy.wrap($el).click({force: true})
              cy 
                .get(testConstants["CategoryMoreOption"]["DeleteCategoryOption"], { timeout: 10000 }).click({force: true});
               cy
                .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
                .should('be.visible');
               cy
                .get(testConstants["OkButton"]).click({force: true});
              });
          } 
        });
      });
      
      test(["Role:CourseAdmin"],'Course Cleanup', () => {
        cy.wait(500);
          //Check and Delete Categories added during automation
          cy.get(testConstants["NavigationSubMenu"], { timeout: 10000 }).then((body) => {
           cy.wait(2000);
            if (body.find(testConstants["AutoCourseMoreButton"]).length > 0) {
              cy.get(testConstants["AutoCourseMoreButton"]).each(($el, index, $list) => {
                cy.wrap($el).click({force: true})
                cy 
                  .get(testConstants["DeleteCourseMenuButton"], { timeout: 10000 }).click({force: true});
                 cy
                  .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
                  .should('be.visible');
                 cy
                  .get(testConstants["OkButton"]).click({force: true});
                });
            } 
          });
        });  

    test(["Role:SuperAdmin"], 'Verify url for Admin Content page', () => {
      cy.contains('Content').click()
      cy.url().should('include', 'Administration/home')
    });

    test(["Role:SuperAdmin"], 'Verify Content page components', () => {
      cy.contains('Content').click()
      //Verify Categories tab is displayed
      cy
        .contains('Categories')
        .should('be.visible');
      //Verify Learning path tab is displayed
      cy
        .get(testConstants["LearningPathsTabButton"])
        .should('be.visible');
      //Verify Category Course Search Text Box 
      cy
       .get(testConstants["CategoryCourseSearchTextBox"]["selector"])
       .should('be.visible')
       .and('have.attr', 'aria-label', testConstants["CategoryCourseSearchTextBox"]["aria-label"])
       .and('have.attr', 'placeholder', testConstants["CategoryCourseSearchTextBox"]["placeholder"]);     
      //Verify View Analytics Icon is displayed
      cy
       .get(testConstants["ViewAnalyticsIcon"]["selector"])
       .should('be.visible');
      //Verify Manage users Icon is displayed
      cy
       .get(testConstants["ManageUsersIcon"]["selector"])
       .should('be.visible');
      //Verify More Icon is displayed
      cy
       .get(testConstants["MoreIcon"]["selector"])
       .should('be.visible');
      //Verify New Lesson Button is displayed
      cy
       .get(testConstants["NewLessonButton"]["selector"])
       .should('be.visible'); 
      cy 
       .contains(testConstants["NewLessonButton"]["spanText"]);
      //Verify New Assesment Button is displayed 
      cy
       .get(testConstants["NewAssesmentButton"]["selector"])
       .should('be.visible')
       .and('have.attr', 'aria-label', testConstants["NewAssesmentButton"]["aria-label"]);
    });   

    test(["Role:SuperAdmin"], 'Verify clicking on COURSES Should be navigated to COURSES tab', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"]).clear()
        .type(MockData["TeamLeadershipCourseName"]+"{enter}");
        cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["TeamLeadershipCourseName"]).click();
      //Verify course contents
      cy 
        .contains(MockData["TeamLeadershipCourseContent"]["content1"])
        .should('be.visible');
      cy  
        .contains(MockData["TeamLeadershipCourseContent"]["content2"])
        .should('be.visible');
      cy  
        .contains(MockData["TeamLeadershipCourseContent"]["content2"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin"], 'Verify whether New category pop up is displaying when clicking on New Category', () => {
      cy
        .get(testConstants["NewCategoryButton"]["selector"]).click();
      cy 
        .get(testConstants["NewCategoryPopUp"]["selector"])
        .should('be.visible')
        .and('have.text',testConstants["NewCategoryPopUp"]["divText"]);
    });

    test(["Role:CourseAdmin"], 'Verify New category button should not be displayed to CourseAdmin user', () => {
      cy
        .get(testConstants["NewCategoryButton"]["selector"], { timeout: 0 }).should('not.exist');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify creating category with valid name, Should be able to create the category successfully and same is reflecting in the category panel.', () => {
      cy
        .get(testConstants["NewCategoryButton"]["selector"]).click();
      cy 
        .get(testConstants["CategoryNameTextBox"]["selector"]).clear()
        .type(MockData["ATCategoryName"]);
      cy.wait(500);
      const filepath = 'TestData/Thumbnail.jpg';      
      cy
        .get(testConstants["UploadCategoryThumbnailInput"]).attachFile(filepath); 
      cy 
        .get(testConstants["CreateCategoryButton"]["selector"]).click();
      cy 
        .contains(MockData["ATCategoryName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"],'Verify created category is available for learners, Created category shouldnt be available for learners until unless added course and lesson on it', () => {
      cy
        .get(testConstants["AdminProfileDropdown"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["ViewAsLearnerButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["LearnerSearchBox"], { timeout: 10000 }).clear()
        .type(MockData["ATCategoryName"]+"{enter}", { timeout: 10000 });
      cy
        .get(testConstants["NoSearchResultHeading"]["selector"], { timeout: 10000 })
        .should('have.text', testConstants["NoSearchResultHeading"]["text"]);
      cy
        .get(testConstants["NoSearchResultMessage"]["selector"])
        .should('have.text', testConstants["NoSearchResultMessage"]["text"]);
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify clicking on … near category name, A list of options should be displayed', () => {
      cy.wait(500);
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click({force: true});
      cy.wait(500);
      cy
        .get(testConstants["CategoryMoreMenu"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify clicking on … near category name, New Course window should be displayed and New course window should open when clicked', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["CategoryMoreOption"]["NewCourseOption"], { timeout: 10000 }).click();
      cy 
        .contains(testConstants["NewCourseText"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:CourseAdmin"], 'Verify clicking on New Course from … near category name, New Course window should be opened', () => {
      cy
        .get(testConstants["UIAutomationCategoryMoreButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["NewCourseOption"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["NewCourseOption"], { timeout: 10000 }).click();
      cy 
        .contains(testConstants["NewCourseText"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify clicking on Manage Administrators from … near category name, Manage Administrators window should be opened', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["CategoryMoreOption"]["ManageAdminOption"], { timeout: 10000 }).click();
      cy 
        .contains(testConstants["ManageAdministratorsText"], { timeout: 10000 })
        .should('be.visible');     
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"],'Verify clicking on View Analytics from … near category name, Should be navigated to overview of selected category of Analytics page', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["CategoryMoreOption"]["ViewAnalystOption"], { timeout: 10000 }).click();
      cy 
        .url().should('include', 'analytics');    
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify clicking on Edit Category from … near category name, Edit Category window should be opened with update button', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
      cy
        .get(testConstants["CategoryMoreOption"]["EditCategoryOption"], { timeout: 10000 }).click();
      cy 
        .contains(testConstants["EditCategoryText"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["EditCategoryUpdateButton"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin", "Role:CourseAdmin"],'Verify whether admin is able to select learner enrollment features', () => {
      if(Cypress.env('Role') == "CourseAdmin"){
        cy
          .get(testConstants["UIAutomationCategoryMoreButton"], { timeout: 10000 }).eq(0).click();
        cy
          .get(testConstants["NewCourseOption"], { timeout: 10000 }).click();
      }
      else{
        cy
          .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
        cy 
          .get(testConstants["CategoryMoreOption"]["NewCourseOption"], { timeout: 10000 }).click();  
      }
      //verify Auto enroll registration available
      cy 
        .get(testConstants["NewCourseLearnerRegistration"]["AutomaticEnrollRadioButton"]).click({force: true});
      //verify self enroll registration available
      cy 
        .get(testConstants["NewCourseLearnerRegistration"]["SelfEnrollRadioButton"]).click({force: true});
      //verify Admin enroll registration available
      cy 
        .get(testConstants["NewCourseLearnerRegistration"]["OnlyAdminEnrollRadioButton"]).click({force: true});
      cy 
        .get(testConstants['CancelCreateCourseButton']).click({force: true}); 
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify clicking on + sign, A New course window should be opened', () => {
      cy
        .get(testConstants["UIAutomationCategoryAddCourseButton"], { timeout: 10000 }).click();
      cy 
        .contains("New Course", { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"],{ timeout: 10000 })
        .should('be.visible');    
      cy
        .get(testConstants["CourseLaguageSelect"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants['CreateCourseButton'])
        .should('be.visible');
      cy 
        .get(testConstants['CancelCreateCourseButton']).click({force: true});
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin", "Role:CourseAdmin"], 'Verify creating course with Automatically enroll all learners Created course should be available in MY Courses tab with START COURSE label', () => {
      if(Cypress.env('Role') == "CourseAdmin"){
        cy
          .get(testConstants["UIAutomationCategoryMoreButton"], { timeout: 10000 }).eq(0).click();
        cy
          .get(testConstants["NewCourseOption"], { timeout: 10000 }).click();
      }
      else{
        cy
          .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
        cy 
          .get(testConstants["CategoryMoreOption"]["NewCourseOption"], { timeout: 10000 }).click();  
      }
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["AutoEnrollCourseName"], { timeout: 10000 });
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["AutoEnrollCourseDescription"]);
      const filepath = 'TestData/Thumbnail1.jpg';      
      cy
        .get(testConstants["UploadCourseThumbnailInput"]).attachFile(filepath); 
      cy
        .get(testConstants["CourseLaguageSelect"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["English"]).click({ force: true });
      cy 
        .get(testConstants["NewCourseLearnerRegistration"]["AutomaticEnrollRadioButton"]).click({force: true});
      cy 
        .get(testConstants['CreateCourseButton']).click({force: true});
      cy 
        .contains(MockData["AutoEnrollCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin", "Role:CourseAdmin"], 'Verify creating course with Self enroll(Allow users to enroll on their own) Created course should be available in Course Library tab and it with REGISTER button', () => {
      if(Cypress.env('Role') == "CourseAdmin"){
        cy
          .get(testConstants["UIAutomationCategoryMoreButton"], { timeout: 10000 }).eq(0).click();
        cy
          .get(testConstants["NewCourseOption"], { timeout: 10000 }).click();
      }
      else{
        cy
          .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
        cy 
          .get(testConstants["CategoryMoreOption"]["NewCourseOption"], { timeout: 10000 }).click();  
      }
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"], { timeout: 10000 });
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseDescription"]);
      const filepath = 'TestData/Thumbnail2.jpg';      
      cy
        .get(testConstants["UploadCourseThumbnailInput"]).attachFile(filepath); 
      cy
        .get(testConstants["CourseLaguageSelect"]).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["English"]).click({ force: true });
      cy 
        .get(testConstants["NewCourseLearnerRegistration"]["SelfEnrollRadioButton"]).click({force: true});
      cy 
        .get(testConstants['CreateCourseButton']).click({force: true});
      cy 
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin", "Role:CourseAdmin"], 'Verify creating course with only admin can enroll learners only Admin can able to see and assigned to particular learners', () => {
      if(Cypress.env('Role') == "CourseAdmin"){
        cy
          .get(testConstants["UIAutomationCategoryMoreButton"], { timeout: 10000 }).eq(0).click();
        cy
          .get(testConstants["NewCourseOption"], { timeout: 10000 }).click();
      }
      else{
        cy
          .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
        cy 
          .get(testConstants["CategoryMoreOption"]["NewCourseOption"], { timeout: 10000 }).click();  
      }
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"]).clear()
        .type(MockData["AdminEnrollCourseName"], { timeout: 10000 });
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"]).clear()
        .type(MockData["AdminEnrollCourseDescription"]);
      const filepath = 'TestData/Thumbnail3.jpg';      
      cy
        .get(testConstants["UploadCourseThumbnailInput"]).attachFile(filepath); 
      cy
        .get(testConstants["CourseLaguageSelect"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["English"]).click({ force: true });
      cy 
        .get(testConstants["NewCourseLearnerRegistration"]["OnlyAdminEnrollRadioButton"]).click({force: true});
      cy 
        .get(testConstants['CreateCourseButton'], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify creating Self Enroll Child Course with diffrent language option', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["AddCourseInDifferentLanguageButton"]).click({force: true});
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["HindiCourseName"], { timeout: 10000 });
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["HindiCourseDescription"], { timeout: 10000 });
      const filepath = 'TestData/Thumbnail1.jpg';      
      cy
        .get(testConstants["UploadCourseThumbnailInput"]).attachFile(filepath); 
      cy
        .get(testConstants["CourseLaguageSelect"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["Hindi"]).click({ force: true });
      cy 
        .get(testConstants['CreateCourseButton']).click({force: true});
      cy 
        .get(testConstants["HindiCourseButton"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .contains(MockData["HindiCourseName"], { timeout: 10000 })
        .should('be.visible');
    });
   
    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify creating Admin Enroll child Course with diffrent language option', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});  
      cy 
        .get(testConstants["AddCourseInDifferentLanguageButton"]).click({force: true});
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["HindiCourseName"], { timeout: 10000 });
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["HindiCourseDescription"]);
      const filepath = 'TestData/Thumbnail1.jpg';      
      cy
        .get(testConstants["UploadCourseThumbnailInput"]).attachFile(filepath); 
      cy
        .get(testConstants["CourseLaguageSelect"]).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["Hindi"]).click({ force: true });
      cy 
        .get(testConstants['CreateCourseButton']).click({force: true});
      cy 
        .get(testConstants["HindiCourseButton"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .contains(MockData["HindiCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify Only Parent courses should be visible in side navigation bar', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["HindiCourseName"],{ timeout: 0 }).should('not.exist');
      cy 
        .get(testConstants["HindiCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["HindiCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify Super Admin should able to see button to add new child courses.', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click({force: true});
        cy 
        .get(testConstants["AddCourseInDifferentLanguageButton"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin"],'When administrator clicks on any of the course, it content should appear, along with child course list on the top', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["EnglishCourseButton"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["HindiCourseButton"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["HindiCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["HindiCourseName"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify Only Parent courses should be visible in side navigation bar', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["HindiCourseName"],{ timeout: 0 }).should('not.exist');
      cy 
        .get(testConstants["HindiCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["HindiCourseName"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"], 'Administrator should be able to create new child course with lessons.', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["AddCourseInDifferentLanguageButton"]).click({force: true});
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["ArabicCourseName"]);
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["ArabicCourseDescription"]);
      const filepath = 'TestData/Thumbnail1.jpg';      
      cy
        .get(testConstants["UploadCourseThumbnailInput"]).attachFile(filepath); 
      cy
        .get(testConstants["CourseLaguageSelect"]).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["Arabic"]).click({ force: true });
      cy 
        .get(testConstants['CreateCourseButton']).click({force: true});
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .contains(MockData["ArabicCourseName"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["NewLessonButton"]["selector"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type(MockData["ArabicLessonName"],{force: true});   
      cy.wait(500);
      cy
      const filepath1 = 'TestData/ArabicLesson.docx';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath1); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});  
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["ArabicLessonName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'On selecting any of the child courses, administrator should be able to see course content of the child course.', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}");
      cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["ArabicCourseName"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["ArabicLessonName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Administrator should be able to edit the child courses.', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["MoreIcon"]["selector"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["CourseMoreOption"]["EditCourseOption"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"]).clear()
        .type(MockData["EditedArabicCourseName"]);
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"]).clear()
        .type(MockData["EditedArabicCourseDescription"]);
      cy 
        .contains("Update").click({force: true});
      cy
        .contains(MockData["EditedArabicCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Administrator should be able to edit the content of the child course', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["CourseLessonListItem"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"], { timeout: 10000 })
        .type(MockData["EditedArabicCourseName"], {force: true});   
      cy.wait(500);
      cy
        .get(testConstants["UpdateLessonButton"]).click({force: true});  
      cy
        .contains(MockData["EditedArabicCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Publishing parent course should not affect child courses', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
      cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"], { timeout: 10000 })
        .type(MockData["UrlLessonName"],{force: true});
      cy.wait(500);
      cy 
        .get(testConstants["PasteLinkTextBox"]).clear({force: true})
        .type(MockData["LessonUrl"],{force: true});
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});
      cy 
        .contains(testConstants["ConfirmDialogText"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({ force: true });
      cy 
        .get(testConstants["PublishButton"]).click({force: true});
      cy 
        .contains(testConstants["ConfirmDialogText"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({ force: true });
      cy
        .contains("Published", { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["PublishButton"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Publishing Child course should not affect Parent course', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
        cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"], { timeout: 10000 })
        .type(MockData["UrlLessonName"],{force: true});
        cy.wait(500);
      cy 
        .get(testConstants["PasteLinkTextBox"]).clear({force: true})
        .type(MockData["LessonUrl"],{force: true});
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});
      cy 
        .contains(testConstants["ConfirmDialogText"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({ force: true });
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["PublishButton"]).click({force: true});
      cy 
        .contains(testConstants["ConfirmDialogText"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({ force: true });
      cy
        .contains("Published", { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["EnglishCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["PublishButton"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Administrator should be able to edit the child course language.', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
        cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["HindiCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["MoreIcon"]["selector"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["CourseMoreOption"]["EditCourseOption"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["TeluguCourseName"]);
      cy.wait(500);
      cy
        .get(testConstants["NewCourseDescriptionTextBox"]["selector"]).clear()
        .type(MockData["TeluguCourseDescription"]);
      cy
        .get(testConstants["CourseLaguageSelect"]).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["Telugu"]).click({ force: true });
      cy 
        .contains("Update").click({force: true});
      cy
        .contains(MockData["TeluguCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify deleting any of the child course should not affect the parent course or any other child course', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});;
        cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["TeluguCourseButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["MoreIcon"]["selector"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["DeleteCourseTranslationButton"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(testConstants["ConfirmDialogText"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({ force: true });
      cy 
        .get(testConstants["EnglishCourseButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["AdminEnrollCourseHeader"], { timeout: 10000 })
        .should('be.visible');
      cy.wait(500);
      cy 
        .get(testConstants["ArabicCourseButton"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["EditedArabicCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify Deletion of the parent course should result into deletion of the all the child courses too', () => {
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AdminEnrollCourseName"]+"{enter}", { timeout: 10000 });
        cy.wait(500);
      cy
        .contains(MockData["AdminEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["MoreIcon"]["selector"]).click({force: true});
      // Delete parent Course
      cy 
        .get(testConstants["CourseMoreOption"]["DeleteCourseOption"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["AdminEnrollCourseName"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"], 'Verify uploading external Url as lesson and able to publish course.', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["SelfEnrollCourseName"]).click({force: true});
      //New Lesson button Click
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      //Enter Lesson Name
      cy 
        .get(testConstants["LessonNameTextBox"], { timeout: 10000 })
        .type(MockData["UrlLessonName"],{force: true});
      cy.wait(500);
      //Enter Lesson Url 
      cy 
        .get(testConstants["PasteLinkTextBox"]).clear({force: true})
        .type(MockData["LessonUrl"],{force: true});
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});
      cy 
        .contains(testConstants["ConfirmDialogText"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({ force: true });
      cy 
        .get(testConstants["PublishButton"]).click({force: true});
      cy 
        .contains(testConstants["ConfirmDialogText"])
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({ force: true });
      cy 
        .contains(MockData["UrlLessonName"])
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"],'Verify bulk Upload courses is performed successfully', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click({ force: true });
      cy 
        .get(testConstants["CategoryMoreOption"]["BulkUploadOption"], { timeout: 10000 }).click({ force: true });
      const filepath = 'TestData/BulkUploadCourse.zip';      
      cy
        .get(testConstants["BulkUploadBrowseInput"], { timeout: 20000 }).attachFile(filepath);
      cy 
        .get(testConstants["ClosePanelButton"], { timeout: 10000 }).click({ force: true });      
      cy 
        .contains(testConstants["UploadingFileText"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 20000 })
        .should('be.visible');   
    });

    test(["Role:SuperAdmin"], 'Verify created course name is reflecting when user SIGNIN as admin/learner', () => {
      cy
        .get(testConstants["AdminProfileDropdown"]).click();
      cy
        .contains(testConstants["ViewAsLearnerButton"]).click({force: true});
      cy
        .get(testConstants["LearnerSearchBox"]).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}");
      cy
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"],'Verify uploading and publishing .pdf/.doc/.docx/.xls/.xlsx/.ppt/.pptx/.epub/.html file with valid name, Successfully able to upload the file', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}");
        cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click();
      //Uploading Doc file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with Doc",{force: true});   
      cy.wait(500);
      cy
      var filepath = 'TestData/DocFile.doc';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});  
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with Doc', { timeout: 10000 })
        .should('be.visible');

      //Uploading Docx file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with Docx",{force: true});
      cy.wait(500);
      filepath = 'TestData/DocxFile.docx';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});   
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with Docx', { timeout: 10000 })
        .should('be.visible');

      //Uploading Ppt file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with Ppt",{force: true});
      cy.wait(500);
      filepath = 'TestData/PptFile.ppt';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true}); 
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with Ppt', { timeout: 10000 })
        .should('be.visible');

      //Uploading Pptx file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with Pptx",{force: true});
      cy.wait(500);
      filepath = 'TestData/PptxFile.pptx';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});  
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with Pptx', { timeout: 10000 })
        .should('be.visible');

      //Uploading Pdf file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with Pdf",{force: true});
      cy.wait(500);
      filepath = 'TestData/PdfFile.pdf';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});  
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with Pdf', { timeout: 10000 })
        .should('be.visible');

      //Uploading Xls file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with Xls",{force: true});
      cy.wait(500); 
      filepath = 'TestData/XlsFile.xls';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true}); 
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with Xls', { timeout: 10000 })
        .should('be.visible');

      //Uploading Xlsx file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with Xlsx",{force: true});
      cy.wait(500); 
      filepath = 'TestData/XlsxFile.xlsx';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true});    
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with Xlsx', { timeout: 10000 })
        .should('be.visible');

      //Uploading Epub file
      cy 
        .get(testConstants["NewLessonButton"]["selector"]).click({force: true});
      cy 
        .get(testConstants["LessonNameTextBox"])
        .type("Lesson with EpubFile",{force: true});
      cy.wait(500); 
      filepath = 'TestData/EpubFile.epub';      
      cy
        .get(testConstants["UploadLessonInput"]).attachFile(filepath); 
      cy
        .get(testConstants["SaveLessonButton"]).click({force: true}); 
      cy
        .contains(testConstants["UploadCompleteMessage"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains('Lesson with EpubFile', { timeout: 10000 })
        .should('be.visible');
      cy 
        .get(testConstants["PublishButton"]).click({force: true});    
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .contains(testConstants["PublishCompletedMessage"], { timeout: 10000 })
        .should('be.visible');      
    });

    it.skip('Verify clicking on View as an learner button in the course, Should open another window with all lessons', () => {
      
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}");
      //Click on course name to open course details
      cy 
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click();
      cy.url().should('include', 'course/').then((url) => {
        let courseId = url.substring(url.indexOf("rse/")).slice(4);
        
      const pop_url = "https://testsangam.azurewebsites.net/learner#/course/"+ courseId + "/item/null";
      cy.window().then( win => {
        const stub = cy.stub(win, 'open').as('windowopen')
      
      cy.get(testConstants["ViewAsLearnerIcon"]["selector"]).click()
      cy.get('@windowopen').should('be.called.with', pop_url)
      cy.window().then( win => {
        win.location.href = pop_url
      // cy  
      //   .url().should('include', '/learner');
      cy.reload();
      cy 
        .contains(MockData["UrlLessonName"])
        .should('be.visible');
       });
      });
     });
    });
   
    test(["Role:SuperAdmin"],'Verify clicking on any category, All courses should be displayed in that category, for which the user have admin access', () => {
      cy.wait(500);
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["BasicComputerCategory"]+"{enter}", { timeout: 10000 });
     
      //click on basic computer category
      cy
        .contains(MockData["BasicComputerCategory"], { timeout: 10000 }).click();
      //verify basic coumputer category courses available below
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course2"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course3"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BasicComputerCourses"]["Course6"], { timeout: 10000 })
        .should('be.visible');  
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["BPOCategory"]+"{enter}");
      //click on BPO category
      cy
        .contains(MockData["BPOCategory"], { timeout: 10000 }).click();
      //verify BPO category courses available below 
      cy
        .contains(MockData["BPOCourses"]["Course1"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["BPOCourses"]["Course2"], { timeout: 10000 })
        .should('be.visible');
    });
    
    test(["Role:SuperAdmin"], 'From the course admin page, the admin should be able to navigate to the analytics section', () => {
      //click on view analytics 
      cy
        .get(testConstants["ViewAnalyticsIcon"]["selector"], { timeout: 10000 }).click({force: true});
      cy
        .url().should('include', 'analytics/');
      cy
        .get(testConstants["AnalyticsTab"])
        .should('have.attr', 'class', 'active');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify adding category administrator for Indian users successfully with valid phone number or valid email address', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["CategoryMoreOption"]["ManageAdminOption"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["ManageAdministratorPanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["AddAdministratorButton"]).click();
      cy
        .get(testConstants["LPPhoneNumberTextbox"], { timeout: 10000 })
        .type(MockData["MCTUser"], { timeout: 10000 });
      cy
        .get(testConstants["AdminAddButton"])
        .click({force: true});
      cy
        .contains(testConstants["UserAddedSuccessfully"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["MCTUser"], { timeout: 10000 })
        .should('be.visible');   
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"],'Verify adding category administrator for non-Indian users successfully with valid phone number or valid email address', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click();
      cy 
        .get(testConstants["CategoryMoreOption"]["ManageAdminOption"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["ManageAdministratorPanel"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["AddAdministratorButton"]).click();
      cy
        .get(testConstants["SelectCountryCode"])
        .select("United States");
      cy
        .get(testConstants["LPPhoneNumberTextbox"], { timeout: 10000 })
        .type(MockData["NRIUser"], { timeout: 10000 });
      cy
        .get(testConstants["AdminAddButton"])
        .click({force: true});
      cy
        .contains(testConstants["UserAddedSuccessfully"], { timeout: 10000 })
        .should('be.visible');
      cy
        .contains(MockData["NRIUser"], { timeout: 10000 })
        .should('be.visible');   
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify updating category name, Category name should be updated in Admin/super admin/learners page', () => {
      cy
        .get(testConstants["CreatedCategoryMoreButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["CategoryMoreOption"]["EditCategoryOption"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["CategoryNameTextBox"]["selector"], { timeout: 10000 }).clear({force: true})
        .type(MockData["EditedCategoryName"], { timeout: 10000 });
        cy.wait(500);
      const filepath = 'TestData/Thumbnail1.jpg';      
      cy
        .get(testConstants["UploadCategoryThumbnailInput"]).attachFile(filepath); 
      cy 
        .get(testConstants["CreateCategoryButton"]["selector"], { timeout: 10000 }).click({force: true});
      cy 
        .contains(MockData["EditedCategoryName"], { timeout: 10000 })
        .should('be.visible');
    });

    
    test(["Role:SuperAdmin"],'Verify subtitle caption on video player, Should display caption icon with admin added languages', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["BasicComputerCourses"]["Course3"]+"{enter}");
        cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["BasicComputerCourses"]["Course3"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["SubtitleLessonName"], { timeout: 10000 }).click({force: true});
      cy
        .contains(testConstants["AddSubtitleButtonText"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["ChooseLanguageButton"], { timeout: 10000 })
        .type("French");
      cy
        .contains(testConstants["SelectSubtitleFileButton"], { timeout: 10000 }).click();
      const filepath = 'TestData/TOS-fr.vtt';      
      cy
        .get(testConstants["SubtitleAddInput"], { timeout: 10000 }).attachFile(filepath);
      cy
        .get(testConstants["LPSelectCourseDoneButton"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["FrenchSubtitleAddedMessage"], { timeout: 10000 })
        .should('be.visible');
      // cy
      //   .get(testConstants["AdminProfileDropdown"], { timeout: 10000 }).click();
      // cy
      //   .contains(testConstants["ViewAsLearnerButton"], { timeout: 10000 }).click({force: true});
      // cy
      //   .get(testConstants["LearnerSearchBox"], { timeout: 10000 }).clear()
      //   .type(MockData["BasicComputerCourses"]["Course3"]+"{enter}");
      // cy
      //   .get(testConstants["VideoPlayButton"], { timeout: 10000 }).click();
      //cy
      //   .get(testConstants["SubtitleMenuDiv"], { timeout: 10000 }).click();
      //cy
      // .get(testConstants["FrenchSubs"], { timeout: 10000 })
      // .should('be.visible');
    });

    it.skip('Verify superadmin able to delete subtitle for a video lesson', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["BasicComputerCourses"]["Course3"]+"{enter}");
        cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["BasicComputerCourses"]["Course3"], { timeout: 10000 }).click({force: true});
      cy
        .contains(MockData["SubtitleLessonName"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["AddSubtitleButtonText"], { timeout: 10000 }).click();
      cy
        .get(testConstants["ChooseLanguageButton"], { timeout: 10000 })
        .type("French");
      cy
        .contains(testConstants["SelectSubtitleFileButton"], { timeout: 10000 }).click();
     
      cy
        .get(testConstants["LPSelectCourseDoneButton"], { timeout: 10000 }).click();
      cy
        .contains(testConstants["FrenchSubtitleAddedMessage"], { timeout: 10000 })
        .should('be.visible');
      // cy
      //   .get(testConstants["AdminProfileDropdown"], { timeout: 10000 }).click();
      // cy
      //   .contains(testConstants["ViewAsLearnerButton"], { timeout: 10000 }).click({force: true});
      // cy
      //   .get(testConstants["LearnerSearchBox"], { timeout: 10000 }).clear()
      //   .type(MockData["BasicComputerCourses"]["Course3"]+"{enter}");
      // cy
      //   .get(testConstants["VideoPlayButton"], { timeout: 10000 }).click();
      //cy
      //   .get(testConstants["SubtitleMenuDiv"], { timeout: 10000 }).click();
      //cy
      // .get(testConstants["FrenchSubs"], { timeout: 10000 })
      // .should('be.visible');
    });

    test(["Role:SuperAdmin", "Role:CourseAdmin"], 'Verify super admin able to delete lesson and course from category.', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["SelfEnrollCourseName"]+"{enter}");
        cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["SelfEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["DeleteLessonButton"]).eq(0).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["UrlLessonName"],{ timeout: 0 }).should('not.exist');
      //... More button Click
      cy 
        .get(testConstants["MoreIcon"]["selector"]).click({force: true});
      // Delete Course
      cy 
        .get(testConstants["CourseMoreOption"]["DeleteCourseOption"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["SelfEnrollCourseName"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:CourseAdmin"], 'Verify Admin able to Edit Course details.', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["AutoEnrollCourseName"]+"{enter}");
        cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["AutoEnrollCourseName"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CourseOptionMoreButton"], { timeout: 10000 }).click({force: true});
      cy
        .get(testConstants["CourseMoreOption"]["EditCourseOption"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["CourseMoreOption"]["EditCourseOption"], { timeout: 10000 }).click();
      cy
        .get(testConstants["NewCourseNameTextBox"]["selector"], { timeout: 10000 }).clear()
        .type(MockData["EditedCourseName"], { timeout: 10000 });
      cy.wait(500);     
      cy
        .get(testConstants["CourseLaguageSelect"]).click();
      cy 
        .get(testConstants["SelectCourseLangauge"]["Hindi"]).click({ force: true });
      cy 
        .get(testConstants["NewCourseLearnerRegistration"]["SelfEnrollRadioButton"]).click({force: true});
      cy 
        .get(testConstants['CreateCourseButton']).click({force: true});
      cy 
        .contains(MockData["EditedCourseName"], { timeout: 10000 })
        .should('be.visible');
    });

    test(["Role:CourseAdmin"],'Verify Admin able to Delete Edited Course.', () => {
      //Search course name to navigate
      cy
        .get(testConstants["SearchCategoryCourseTextbox"], { timeout: 10000 }).clear()
        .type(MockData["EditedCourseName"]+"{enter}");
        cy.wait(500);
      //Click on course name to open course details
      cy 
        .contains(MockData["EditedCourseName"], { timeout: 10000 }).click({force: true}); 
      cy
        .get(testConstants["CourseOptionMoreButton"], { timeout: 10000 }).click({force: true});
      // Delete Course
      cy 
        .get(testConstants["DeleteCourseMenuButton"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["EditedCourseName"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:SuperAdmin", "Role:CategoryAdmin"], 'Verify super admin able to delete category successfully.', () => {
      //Click on course name to open course details
      cy 
        .get(testConstants["EditedCategoryMoreButton"], { timeout: 10000 }).click({force: true});
      cy 
        .get(testConstants["CategoryMoreOption"]["DeleteCategoryOption"]).click({force: true});
      cy
        .contains(testConstants["ConfirmDialogPopup"], { timeout: 10000 })
        .should('be.visible');
      cy
        .get(testConstants["OkButton"]).click({force: true});
      cy
        .get(MockData["EditedCategoryName"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:CategoryAdmin"], 'Verify category admin can only see elements with access.', () => {
      //category admin should not see Analytics tab
      cy
        .get(testConstants["AnalyticsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Settings tab
      cy
        .get(testConstants["SettingsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Users tab
      cy
        .get(testConstants["UsersTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see learning path tab
      cy
        .get(testConstants["LearningPathsTabButton"],{ timeout: 0 }).should('not.exist');
      //category admin should not see other Category
      cy
        .contains(MockData["BasicComputerCategory"],{ timeout: 0 }).should('not.exist');
      //category admin should not see other Course
      cy
        .contains(MockData["BasicComputerCourses"]["Course1"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:LearningPathAdmin"], 'Verify course admin can only see elements with access.', () => {
      //category admin should not see Analytics tab
      cy
        .get(testConstants["AnalyticsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Settings tab
      cy
        .get(testConstants["SettingsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Users tab
      cy
        .get(testConstants["UsersTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Category tab
      cy
        .get(testConstants["CategoriesTabButton"],{ timeout: 0 }).should('not.exist');
      //category admin should not see other Learning path
      cy
        .contains(MockData["LPWithOrderRestrictName"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:CourseAdmin"], 'Verify course admin can only see elements with access.', () => {
      //category admin should not see Analytics tab
      cy
        .get(testConstants["AnalyticsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Settings tab
      cy
        .get(testConstants["SettingsTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see Users tab
      cy
        .get(testConstants["UsersTab"],{ timeout: 0 }).should('not.exist');
      //category admin should not see learning path tab
      cy
        .get(testConstants["LearningPathsTabButton"],{ timeout: 0 }).should('not.exist');
      //category admin should not see other Category
      cy
        .contains(MockData["BasicComputerCategory"],{ timeout: 0 }).should('not.exist');
      //category admin should not see other Course
      cy
        .contains(MockData["ForceOrderEnabledCourseName"],{ timeout: 0 }).should('not.exist');
    });

  });
});