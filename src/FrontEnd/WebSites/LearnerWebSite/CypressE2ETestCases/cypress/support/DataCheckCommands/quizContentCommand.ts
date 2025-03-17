import {
  IQuiz
} from '../../schema';

const QuizContentCheckCommand = (quiz: IQuiz) => {

  const questionCount = quiz.Questions.length;

  // Check if KC Name is correctly displayed
  cy.contains(quiz.Name);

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
  quiz.Questions.forEach((question, index) => {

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

    // Check if Option Radio Buttons are displayed
    cy
      .get("div[id='question-card-choices'] > div > div").as('optionContainer')
      .should('be.visible')
      .children().should('have.length', 4);

    // Click on the Radio Button containing correct Answer
    cy.contains(question.CorrectAnswer).click();


    // Click Next button until last question
    if (index < questionCount - 1) {
      cy.get('@nextBtn').click();
    }
  });

  // Check if Submit button is displayed and click
  cy.get("button[name='Submit']").eq(0).should('be.visible').click();

  // Check if Assessment Content container is correctly displayed
  cy
    .get('#assessment-content')
    .should('be.visible')
    .within(() => {

      // Check if Assessment header is displayed
      cy
        .get('h4')
        .invoke('text')
        .should('be.oneOf', ['Seems like your concepts aren’t clear', 'You can do better', 'Well done!']);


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
        .and('have.attr', 'alt', 'Practice')
        .invoke('attr', 'src')
        .should('include', '/Scripts/reactLearner/dist/');

      // Check if Assessment tabs are displayed and click
      cy
        .get("div[role='toolbar'] > div")
        .children()
        .should('have.length.at.least', 1)
        .each(($child) => {
          cy.wrap($child).should('be.visible').click();
        });
    });

  // Check if Done button is displayed and click
  cy.get("button[name='Back to the course']").click();

  // Check if Url is pointing to Course Player Page
  cy.url().should('include', '#/course');
}

export default QuizContentCheckCommand;