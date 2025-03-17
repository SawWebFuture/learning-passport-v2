import { each } from 'cypress/types/bluebird';
import { forEach } from 'cypress/types/lodash';
import {
  IExam
} from '../../schema';
let testConstants: JSON;
before(() => {
    
  // Load test Constants
  cy.fixture('Learner/CoursePlayerPage/TestConstants')
    .as("testConstants")
    .then((constants: JSON) => {
      testConstants = constants;
    });

  });


const ExamContentCheckCommand = (exam: IExam) => {

  const questionCount = exam.Questions.length;
  // Check if KC Name is correctly displayed
  cy.contains(exam.Name);

  // Check if quiz actions are correctly displayed
  if (questionCount > 1) {

    // Check if Quiz Action container is displayed
    cy
      .get('#content-quiz-actions').as('quizActions')
      .should('be.visible')
      .children().should('have.length', 2);

    // Check if Previous button is displayed
    cy
      .get('@quizActions')
      .children().eq(0)
      .should('be.visible')
      .should('have.attr', 'disabled',);

    // Check if Next Button is displayed
    cy
      .get('@quizActions')
      .children().eq(1).as('nextBtn')
      .should('be.visible')
      .should('have.attr', 'name', 'Next');
  }

  // Verify if each question is correctly displayed
  exam.Questions.forEach((question, index) => {

    // Check if Question Content Panel is displayed
    if (Cypress.env('Device_Width') > 776) {
      cy
        .get('#quiz-question-content-panel')
        .should('be.visible');
    }
    // Check if Question Index is displayed
    cy
      .get('#question-index')
      .should('be.visible')
      .should('have.text', `Question ${index + 1} of ${questionCount}`);

    // Check if Question Container is displayed
    cy
      .get('#question-container')
      .should('be.visible')
      .should('contain.html', question.QuestionName);

    // Check if Answer Content wrapper is displayed

    if (Cypress.env('Device_Width') > 776) {
      cy
        .get('#answer-content-wrapper')
        .should('be.visible');
    }

    cy.get("body", { timeout: 10000 }).then((body) => {
      if (body.find(testConstants["CheckboxButton"]).length > 0) {
        // Check if checkbox Buttons are displayed
       cy
        .get(testConstants["CheckboxActions"])
        .should('be.visible')
        .children().should('have.length.at.least', testConstants["CheckboxFieldCount"]);
      }
      else{
        // Check if Option Radio Buttons are displayed
        cy
          .get(testConstants["RadioButtonClass"])
          .should('be.visible')
          .children().should('have.length.at.least',testConstants["CheckboxFieldCount"]);
      }
    });
    

    // Click on the Radio Button containing correct Answer
    if(question.CorrectAnswer.includes(",")){ 
        let AnswerList = question.CorrectAnswer.split(",") 
         for(let i=0; i<AnswerList.length; i++)
         {
          cy.contains(AnswerList[i]).click();
         }  
    }
    else{
      cy.contains(question.CorrectAnswer).click();
    }
  

    // Click Next button until last question
    if (index < questionCount - 1) {
      cy.get('@nextBtn').click();
    }
  });

  // Check if Submit button is displayed and click
  cy.get("button[name='Submit']").eq(0).should('be.visible').click();

  // Wait for Content API to complete

  // Check if Assessment Content container is correctly displayed
  cy
    .get('#assessment-content')
    .should('be.visible')
    .within(() => {

      // Check if Assessment header is displayed
      cy
        .get('h4')
        .invoke('text')
        .should('be.oneOf', ['Seems like your concepts aren’t clear', 'You can do better', "Sorry, you haven't passed the graded assessment.", 'Well done, you have passed the graded assessment']);

      // Check if Assessment score is displayed
      cy
        .get('p')
        .should('be.visible')
        .invoke('text')
        .should('include', `You have scored`);

      // Check if Assessment image is displayed
      cy
        .get('img')
        .should('be.visible')
        .and('have.attr', 'alt', 'Graded Assessment')
        .invoke('attr', 'src')
        .should('include', '/Scripts/reactLearner/dist/');
    });

  // Check if Done button is displayed and click
  cy.get("button[name='Back to the course']").click({force: true});

  // Check if Url is pointing to Course Player Page 
  cy.url().should('include', '#/course');
}

export default ExamContentCheckCommand;