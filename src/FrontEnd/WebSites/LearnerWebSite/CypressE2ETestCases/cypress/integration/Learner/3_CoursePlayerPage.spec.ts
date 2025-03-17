/// <reference path="../../types.d.ts" />

import {
  ITestData,
  ICategory,
  ICourse, ILesson
} from '../../schema';
import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('Course Player Page', () => {
    let testConstants: JSON;

    // Prepare Mock data to use for Assertions
    let basicComputerCategory: ICategory;
    let defaultAutoEnrolledCourse: ICourse;
    let contentV2Course: ICourse;
    let forceOrderingLessonCourse: ICourse;

    before(() => {
      cy.loginByPhoneAuth();

      // Load test Constants
      cy.fixture('Learner/CoursePlayerPage/TestConstants')
        .as("testConstants")
        .then((constants: JSON) => {
          testConstants = constants;
        });

      // Load Mock Data
      cy
        .fixture('/Learner/TestCasesMockData')
        .then((data: ITestData) => {
          basicComputerCategory = data.Categories.find(category =>
            category.Name === testConstants["BasicComputerCategory"]);

          defaultAutoEnrolledCourse = basicComputerCategory.Courses.find(course =>
            course.CourseName === testConstants["WordProcessingCourse"]);

          contentV2Course = basicComputerCategory.Courses.find(
            course => course.CourseName === testConstants["ContentV2Course"]);

          forceOrderingLessonCourse = basicComputerCategory.Courses.find(course =>
            course.CourseName === testConstants["ForceOrderingEnabledCourse"]);
        });

    });

    beforeEach(() => {
      // click on sign in
      cy.signIn();
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify Course Player Page UI', () => {
      //cy.contains(contentV2Course.CourseName);
      cy.visit(testConstants["CoursePlayerPageItemUrl"]);
      // Check if Course Title is displayed and has correct content
      cy
        .get(testConstants["CourseTitle"])
        .should('be.visible')
        .and('have.text', contentV2Course.CourseName);
      // Check if Course Item Title is displayed
      cy
        .get(testConstants["CourseItemTitle"])
        .should('be.visible');
      // Check if Course Item Type is displayed and has correct content
      cy
        .get(testConstants["CourseItemType"])
        .invoke('text')
        .should('be.oneOf', ['Lesson', 'Practie Quiz', 'Exam', `${contentV2Course.CourseName}`]);
      // Check if Course Items List container is displayed
      cy
        .get(testConstants["CourseItemsList"])
        .should('be.visible');
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify Locked Status of Exam and Certificate', () => {
      // Check if Exam and Certificate is locked
      ["exam", "certificate"].forEach((item) => {
        cy.visit(testConstants["CoursePlayerPageItemUrl"]);
        cy
          .get(testConstants["CourseItem"][item])
          .then(($courseItemLink) => {
            // Yield the element to chain commands
            cy.wrap($courseItemLink).click({force: true});

            // Check if Exam Locked Card content is displayed
            cy
              .get(testConstants["LockedCard"][item]["selector"])
              .within(() => {
                // Check if Card title is displayed correctly
                cy.get('p').eq(0).should('have.text', testConstants["LockedCard"][item]["titleText"]);

                // Check if Card sub heading is displayed correctly
                cy.get('p').eq(1).should('have.text', testConstants["LockedCard"][item]["subHeadingText"])

                // Check if Card image is displayed correctly
                if(Cypress.env('Device_Width') > 616){
                cy
                  .get('img')
                  .should('be.visible')
                  .and('have.attr', 'aria-label', testConstants["LockedCard"][item]["imgAttributeName"])
                  .invoke('attr', 'src')
                  .should('include', testConstants["ImgReactPath"])
                }
              });
          });
      });
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify Lessons in Course Player Page', () => {
      cy.contains(testConstants["CourseLibraryTab"]).click({force: true});
      cy.contains(defaultAutoEnrolledCourse.CourseName);
      cy.visit(testConstants["CourseLessonUrl"]);
      // Check if Course Items List container is displayed
      cy
        .get(testConstants["CourseItemsList"], {timeout: 10000})
        .should('be.visible');
      // Check if all Lessons are correctly displayed
      cy
        .get(testConstants["CourseItem"]["lesson"], {timeout: 10000})
        .each(($lesson, index, $list) => {
          const selectedLesson: ILesson = defaultAutoEnrolledCourse.Lessons[index];
          // Click current lesson if not currently active
          if (!$lesson.attr('aria-current')) {
            cy.wrap($lesson).click({force: true});
          }
          cy.wrap($lesson).within(() => {
            // Check if List indicator number is correctly displayed                            
            cy
              .get(testConstants["ListIndicator"])
              .should('be.visible');
            // Check if Course Item type image is correctly displayed
            cy
              .get('img')
              .eq(0)
              .should('be.visible')
              .should('have.attr', 'alt', selectedLesson.Name);
            // Check if lesson Name is displayed correctly
            cy
              .get('p')
              .invoke('text')
              .should('eq', selectedLesson.Name);
          });
          // Check if Lesson Content is displayed correctly
          cy
            .get(testConstants["CourseItemContent"])
            .within(() => {
              // Check the Content Wrapper element
              cy.get('div').eq(0).then(($div) => {

                // Check Lesson Content              
                cy.checkLessonContent($div.attr('id'), selectedLesson);
              });
            });
        });
    });

    test(["Role:Learner","!Browser:Firefox"],'Verify feedback form', function () {
      cy.visit(testConstants["FeedbackFormUrl"]);
      // Check if Feedback Form is visible
      cy
        .get(testConstants["FeedbackForm"])
        .should('be.visible')
      cy.visit(testConstants["CoursePlayerPageItemUrl"]);
      // Check if Feedback Form is not visible
      cy
        .get(testConstants["FeedbackForm"])
        .should('not.exist') 
    });

    test(["Role:Learner","!Browser:Firefox"],'Verify Force Ordering of Lessons', function () {
      cy.visit(testConstants["ForceOderingLessonUrl"]);
      // Check if Course Items List container is displayed
      cy
        .get(testConstants["CourseItemsList"],{timeout: 10000})
        .should('be.visible');
      // Check if all Lessons are correctly displayed
      cy.get(testConstants["CourseItem"]["lesson"],{timeout: 10000})
        .each(($lesson, $index, $list) => {
          const selectedLesson: ILesson = forceOrderingLessonCourse.Lessons[$index];
          // Check if all proceeding lessons are locked
          [...$list.slice($index + 1)].forEach((lesson, index) => {
            // Check if the list indicator shows locked
            cy.wrap(lesson)
              .click()
              .within(() => {
                cy
                  .get(testConstants["ListIndicator"])
                  .should('be.visible')
                  .children().first()
                  .should('have.attr', 'data-icon-name', 'LockSolid');
              });
            // Check if Lesson Locked Card is displayed
            cy
              .get(testConstants["LessonLockedCardId"])
              .should('be.visible')
              .within(() => {
                cy.get('p').eq(0).should('have.text', testConstants["LessonLockedMessage"]);
                cy.get('p').eq(1).should('have.text', testConstants["CompleteLessonToUnlockMessage"]);
                if(Cypress.env('Device_Width') > 616){
                cy
                  .get('img')
                  .should('be.visible')
                  .invoke('attr', 'src')
                  .should('include', testConstants["ImgReactPath"]);
                }
              });
          });
          cy.wrap($lesson).click();
          // Check if Lesson Content is displayed correctly
          cy
            .get(testConstants["CourseItemContent"])
            .within(() => {
              // Check the Content Wrapper element
              cy.get('div').eq(0).then(($div) => {
                // Check Lesson Content              
                cy.checkLessonContent($div.attr('id'), selectedLesson, '0:02');
              });
            });
        });
    });

    test(["Role:Learner","!Browser:Firefox"],'Verify Course Player Page Elements are not Overlapped.', () => {
      cy.contains(contentV2Course.CourseName);
      cy.visit(testConstants["CoursePlayerPageItemUrl"]);

      const CourseLibraryNavArray = [];
      cy.get(testConstants["LessonWrapperDiv"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            CourseLibraryNavArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(CourseLibraryNavArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are Lesson content elements Overlapping").to.be.false);
      
      const LessonListArray = [];
      cy.get(testConstants["LessonsList"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            LessonListArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(LessonListArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are Lesson content elements Overlapping").to.be.false);
    });


  });
});