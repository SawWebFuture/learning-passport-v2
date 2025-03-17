/// <reference path="../../types.d.ts" />

import {
  ITestData,
  ICategory,
  ICourse,
  ILesson, IQuiz, IExam
} from '../../schema';

import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('Course Player Page- Assessment Tests', () => {
    let testConstants: JSON;

    // Prepare Mock data to use for Assertions
    let basicComputerCategory: ICategory;
    let contentV2UnshuffledCourse: ICourse;
    let MultiExamCourse: ICourse;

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
        .fixture('Learner/TestCasesMockData')
        .then((data: ITestData) => {
          basicComputerCategory = data.Categories.find(category =>
            category.Name === testConstants["BasicComputerCategory"]);

          contentV2UnshuffledCourse = basicComputerCategory.Courses.find(course =>
            course.CourseName === testConstants["contentV2UnshuffledCourse"]);
          
          MultiExamCourse = basicComputerCategory.Courses.find(course =>
            course.CourseName === testConstants["MultiExamCourse"]);
        });
      });

    beforeEach(() => {
      // click on sign in
      cy.signIn();
    });
  
    test(["Role:Learner","!Browser:Firefox"], 'Verify Practice Quiz', () => {
      cy.visit(testConstants["QuizCourseItemUrl"]);
      // Check if Course Items List container is displayed
      cy
        .get(testConstants["CourseItemsList"])
        .should('be.visible');
      cy
        .get(testConstants["CourseItem"]["quiz"])
        .each(($quiz, index, $list) => {
          const selectedQuiz: IQuiz = contentV2UnshuffledCourse.Quizzes[index];
          // Click current lesson if not currently active
          if (!$quiz.attr('aria-current')) {
            cy.wrap($quiz).click({force: true});
          }
          cy.wrap($quiz).within(() => {
            // Check if List indicator number is correctly displayed                            
            cy
              .get(testConstants["ListIndicator"]).scrollIntoView()
              .should('be.visible');
            // Check if Course Item type image is correctly displayed
            cy
              .get('img')
              .eq(0)
              .should('be.visible')
              .should('have.attr', 'alt', selectedQuiz.Name);
            // Check if lesson Name is displayed correctly
            cy
              .get('p')
              .should('be.visible')
              .invoke('text')
              .should('eq', selectedQuiz.Name);
            // Check if Quiz type is displayed correctly
            cy
              .get(testConstants["QuizLabelId"])
              .should('be.visible')
              .invoke('text')
              .should('eq', testConstants["PracticeQuizText"]);
          });
          if (Cypress.env('Device_Width') > 776) {
            cy
              .get(testConstants["StartTestCardId"])
              .within(($card) => {
                cy.wrap($card).should('be.visible');
                cy
                  .get('img')
                  .should('be.visible')
                  .should('have.attr', 'alt', testConstants["RedyForPracticeQuiz"]);
              })
          };    
          cy
            .get(testConstants["ExamStartHeadingId"])
            .should('be.visible')
            .invoke('text')
            .should('eq', testConstants["RedyForPracticeQuiz"]);
          cy
            .get(testConstants["PracticeQuizSubHeadingID"])
            .should('be.visible')
            .invoke('text').should('eq', testConstants["RefreshKnowledgeMessage"]);
          cy
            .get(testConstants["PracticeQuizStartCard"])
            .should('be.visible')
            .invoke('attr', 'href')
            .should('include', '#/quiz');
          cy.get(testConstants["PracticeQuizStartCard"]).click({force: true});
          // Check if the Url corresponds to Quiz Page
          cy.url().should('include', '#/quiz');
          // Wait for chunk fetch
          cy.wait(5000);

          cy.checkPracticeQuizContent(selectedQuiz);
        });
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify Exam', () => {
      cy.visit(testConstants["QuizCourseItemUrl"]);
      // Check if Course Items List container is displayed
      cy
        .get(testConstants["CourseItemsList"], {timeout: 10000})
        .should('be.visible');
      cy
        .get(testConstants["CourseItem"]["lesson"])
        .each(($lesson, index, $list) => {
          const selectedLesson: ILesson = contentV2UnshuffledCourse.Lessons[index];
          // Click current lesson if not currently active
          if (!$lesson.attr('aria-current')) {
            cy.wrap($lesson).click({force: true});
          }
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
      cy
        .get(testConstants["CourseItem"]["exam"])
        .then(($exam) => {
          const selectedExam: IExam = contentV2UnshuffledCourse.Exam;
          // Click current lesson if not currently active
          if (!$exam.attr('aria-current')) {
            cy.wrap($exam).click({force: true});
          }
          cy.wrap($exam).within(() => {
            // Check if List indicator number is correctly displayed                            
            cy
              .get(testConstants["ListIndicator"]).scrollIntoView()
              .should('be.visible');
            // Check if Course Item type image is correctly displayed
            cy
              .get('img')
              .eq(0)
              .should('be.visible')
              .should('have.attr', 'alt', selectedExam.Name);
            // Check if lesson Name is displayed correctly
            cy
              .get('p')
              .should('be.visible')
              .invoke('text')
              .should('eq', selectedExam.Name);
            // Check if Quiz type is displayed correctly
            cy
              .get(testConstants["ExamLabelId"])
              .should('be.visible')
              .invoke('text')
              .should('eq', testConstants["ExamText"]);
          });
          if (Cypress.env('Device_Width') > 777) {
            cy
              .get(testConstants["StartTestCardId"])
              .within(($card) => {
                cy.wrap($card).should('be.visible');
                cy
                  .get('img')
                  .should('be.visible')
                  .should('have.attr', 'alt', testConstants["ReadyForExamMessage"]);
              });
          }
          cy
            .get(testConstants["ExamStartHeadingId"])
            .should('be.visible')
            .invoke('text')
            .should('eq', testConstants["ReadyForExamMessage"]);
          cy
            .get(testConstants["ExamStartQuestionCountId"])
            .should('be.visible')
            .invoke('text').should('eq', `${selectedExam.Questions.length} Questions`);
          cy
            .get(testConstants["ExamStartRulesListId"])
            .should('be.visible')
            .within(() => {
              cy
                .get('p')
                .eq(0).should('contain', testConstants["ExamWillTestOverallLearningMessage"]);
              cy
                .get('li')
                .eq(1)
                .invoke('text')
                .should('be.oneOf', [testConstants["CourseCompletionCertificateMessage"] + `${selectedExam.PassingPercentage}` + testConstants["OrAbove"], testConstants["PassExamBySecuringMessage"] + `${selectedExam.PassingPercentage}`+ testConstants["OrAbove"]]);
            });
          cy
            .get(testConstants["ExamStartCardDuringExam"])
            .should('be.visible')
          cy
            .get(testConstants["ExamStartCardActions"])
            .should('be.visible')
            .invoke('attr', 'href')
            .should('include', testConstants["QuizUrl"]);
          cy.get(testConstants["ExamStartCardActions"]).click({force: true});
          // Check if the Url corresponds to Quiz Page
          cy.url().should('include', testConstants["QuizUrl"]);
          // Wait for chunk fetch
          cy.wait(5000);
          cy.checkExamContent(selectedExam);
        });
    });

    test(["Role:Learner","!Browser:Firefox"],'Verify Practice Quiz Page Elements are not Overlapping', () => {
      cy.visit(testConstants["QuizCourseItemUrl"]);
      cy
        .get(testConstants["CourseItemsList"])
        .should('be.visible');
      cy
        .get(testConstants["CourseItem"]["quiz"]).click({ multiple: true });
      cy
        .get(testConstants["StartTestButton"]).click();

      const MultiOptionArray = [];
      cy.get(testConstants["MultipleChoiceList"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            MultiOptionArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(MultiOptionArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are Quiz Multichoice options Overlapping").to.be.false);

      const QuizButtons = [];
      cy.get(testConstants["QuizButtons"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            QuizButtons.push(temp); 
          })
      })
      cy
        .areOverlappingList(QuizButtons,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are Quiz Buttons Overlapping").to.be.false);
    });

    test(["Role:Learner","!Browser:Firefox"],'Verify multiple Exam and multiple choice answers', () => {
      cy.visit(testConstants["MultiExamCourseUrl"]);
      // Check if Course Items List container is displayed
      cy
        .get(testConstants["CourseItemsList"], {timeout: 10000})
        .should('be.visible');

      cy.get(testConstants["CourseItem"]["exam"])
        .then($exams => {
      for (let i=0; i<$exams.length; i++)
      {
        cy.get(testConstants["CourseItem"]["exam"]).eq(i)
          .each(($exam, index, $list) => {
          const selectedExam: IExam = MultiExamCourse.Exam[i];

          // Click current exam 
          if (!$exam.attr('aria-current')) {
            cy
              .get(testConstants["CourseItem"]["exam"]);           
              cy.wrap($exam).click({force: true});
              cy.wait(4000);
          }
          
          cy.wrap($exam).within(() => {
            // Check if List indicator number is correctly displayed 
                                       
            cy
              .get(testConstants["ListIndicator"]).scrollIntoView()
              .should('be.visible');
            // Check if exam  type image is correctly displayed
            cy
              .get('img')
              .eq(0)
              .should('be.visible')
              .should('have.attr', 'alt', selectedExam.Name);
            // Check if Exam Name is displayed correctly
            cy
              .get('p')
              .should('be.visible')
              .invoke('text')
              .should('eq', selectedExam.Name);
            // Check if Exam label is displayed correctly
            cy
              .get(testConstants["ExamLabelId"])
              .should('be.visible')
              .invoke('text')
              .should('eq', testConstants["ExamText"]);
          });
          if (Cypress.env('Device_Width') > 777) {
            cy
              .get(testConstants["StartTestCardId"])
              .within(($card) => {
                cy.wrap($card).should('be.visible');
                cy
                  .get('img')
                  .should('be.visible')
                  .should('have.attr', 'alt', testConstants["ReadyForExamMessage"]);
              });
          }
          cy
            .get(testConstants["ExamStartHeadingId"])
            .should('be.visible')
            .invoke('text')
            .should('eq', testConstants["ReadyForExamMessage"]);
          cy
            .get(testConstants["ExamStartQuestionCountId"])
            .should('be.visible')
            .invoke('text').should('eq', `${selectedExam.Questions.length} Questions`);
          cy
            .get(testConstants["ExamStartRulesListId"])
            .should('be.visible')
            .within(() => {
              cy
                .get('p')
                .eq(0).should('contain', testConstants["ExamWillTestOverallLearningMessage"]);
              cy
                .get('li')
                .eq(1)
                .invoke('text')
                .should('be.oneOf', [testConstants["CourseCompletionCertificateMessage"] + `${selectedExam.PassingPercentage}` + testConstants["OrAbove"], testConstants["PassExamBySecuringMessage"] + `${selectedExam.PassingPercentage}`+ testConstants["OrAbove"]]);
            });
          cy
            .get(testConstants["ExamStartCardDuringExam"])
            .should('be.visible')
          cy
            .get(testConstants["ExamStartCardActions"])
            .should('be.visible')
            .invoke('attr', 'href')
            .should('include', testConstants["QuizUrl"]);
          cy.get(testConstants["ExamStartCardActions"]).click({force: true});
          // Check if the Url corresponds to Quiz Page
          cy.url().should('include', testConstants["QuizUrl"]);
          // Wait for chunk fetch
          cy.wait(1000);
          cy.checkExamContent(selectedExam);
       });
     }
    });
    });
  }); 
});