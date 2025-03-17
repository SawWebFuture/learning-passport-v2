// ***********************************************************************
// <copyright file="commands.ts" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

import 'cypress-file-upload';
import 'cypress-wait-until';
import QuizContentCheckCommand from './DataCheckCommands/quizContentCommand';
import LessonContentCheckCommand from './DataCheckCommands/lessonContentCommand';
import ExamContentCheckCommand from './DataCheckCommands/examContentCheckCommand';

Cypress.on('uncaught:exception', (err, runnable) => {
  // returning false here prevents Cypress from
  // failing the test
  return false
});

// Utility commands used for authentication in Microsoft Community Training
Cypress.Commands.add("loginByToken", (requestVerificationToken: string, returnUrlFromLoginAPI: string) => {
  cy.request({
    method: "POST",
    failOnStatusCode: true,
    url: Cypress.env('Phone_Auth_OTP_API'),
    headers: {
      'Content-Type': 'application/json',
      'RequestVerificationToken': requestVerificationToken
    },
    body: {
      CountryCode: Cypress.env('Country_Code'),
      MobileNumber: Cypress.env('Login_Phone_Number'),
      ReturnUrl: returnUrlFromLoginAPI
    }
  })
})

Cypress.Commands.add("validateAccount", (requestVerificationToken: string, returnUrlFromLoginAPI: string) => {
  cy.request({
    method: "POST",
    url: Cypress.env('Phone_Auth_Account_Validate'),
    form: true, // indicates the body should be form urlencoded and sets Content-Type: application/x-www-form-urlencoded headers
    body: {
      PhoneNumber: Cypress.env('Country_Code') + ' ' + Cypress.env('Login_Phone_Number'),
      ReturnUrl: returnUrlFromLoginAPI,
      __RequestVerificationToken: requestVerificationToken,
      OTP: Cypress.env('Login_OTP')
    }
  })
})

Cypress.Commands.add("loginByPhoneAuth", () => {

  // clear all cookies before logging in
  cy.clearCookies()

  // clear local storage
  cy.clearLocalStorage()

  // calling default signin phone auth API
  cy.request({
    url: Cypress.env('Phone_Auth_API'),
    followRedirect: false
  }).then((response) => {

    // break out in case response is 200 -- this means user is already logged in
    if (response.status === 200) return

    // verifying redirect status code is 302
    expect(response.status).to.eq(302)

    // verifying return url to contain a specific string
    const returnUrlFromPhoneAuthAPI = response.redirectedToUrl
    expect(returnUrlFromPhoneAuthAPI).to.contains('connect/authorize?')

    // make request to the login return url returned as part of phone auth API
    cy.request({
      url: returnUrlFromPhoneAuthAPI,
      followRedirect: false
    }).then((response) => {

      // break out in case response is 200 -- this means user is already logged in
      if (response.status === 200) return;

      // verifying redirect status code is 302
      expect(response.status).to.eq(302)
      
      // verifying return url to contain a specific string
      const returnUrlFromLoginAPI = response.redirectedToUrl

      // this is the case when the user is already logged in
      if (returnUrlFromLoginAPI.includes("signin-phone") && !returnUrlFromLoginAPI.includes("Account/Login?ReturnUrl")) {
        // visit the url to set the right set of cookies and return
        cy.request(returnUrlFromLoginAPI)
        cy.wait(2000)
        return
      }

      expect(returnUrlFromLoginAPI).to.contains('Account/Login?ReturnUrl')

      // visiting login API url to open view to enter login details
      cy.request({
        url: returnUrlFromLoginAPI,
        followRedirect: true
      }).then(response => {

        cy
          .writeFile('./tmp/token-page.tmp', response.body, 'utf-8')
          .then(() => {

            cy.exec('node "./node-scripts/token-page-parser.js"')
            cy.readFile('./tmp/RequestVerificationToken.tmp')
              .then((token) => {

                cy.writeFile('./tmp/url-to-parse.tmp', returnUrlFromLoginAPI, 'utf-8')
                cy.exec('node "./node-scripts/return-url-parser.js"')
                cy.readFile('./tmp/ReturnUrl.tmp')
                  .then((returnUrl) => {
                    cy
                      .loginByToken(token, returnUrl)
                      .then(() => {
                        cy.validateAccount(token, returnUrl)
                      })
                  })
              });
          })
      })
    })
  })
})

Cypress.Commands.add("userProfileCheck", () =>{
  cy.get('body').then(($body) => { 
    if ($body.find("input[data-automation-id='First Name-input']").length) {
          cy.get('input[name="First Name"]').clear().type('SANGAM');
          cy.get('input[name="Last Name"]').clear().type('SANGAM');
          cy.get("input[data-automation-id='Avatar Name-input']", {timeout: 10000}).clear()
            .type("TestAvtar", {timeout: 10000});
          cy.get("button[data-automation-id='City-select-btn']", {timeout: 10000}).click({force: true});
          cy.wait(1000);
          cy.get("input[data-automation-id='options-search-input']").click({force:true})
            .type("Hyderabad", {timeout:10000});
          cy.get("input[id='field-option-Hyderabad']").click({force: true});
          cy.contains("Confirm", {timeout: 10000}).click({force: true}); 
          cy.contains('GET STARTED').click();
      }
    if ($body.find("button[aria-label='Update to latest version']").length) {
      cy.get("button[aria-label='Update to latest version']").click();     
    }
  });
});

Cypress.Commands.add("signIn", () => {
  cy.clearCookies();
  cy.visit('');
  cy.contains("SIGN IN").click();
  cy.wait(1000);
  cy.userProfileCheck();
});

Cypress.Commands.add("checkLessonContent", LessonContentCheckCommand);

Cypress.Commands.add("checkPracticeQuizContent", QuizContentCheckCommand);

Cypress.Commands.add("checkExamContent", ExamContentCheckCommand);

Cypress.on('uncaught:exception', (err, runnable) => {
  // returning false here prevents Cypress from
  // failing the test
  return false
});

Cypress.Commands.add('dropFile', { prevSubject: false }, (fileName) => {
  Cypress.log({ name: 'dropFile', })
  return cy
      .fixture(fileName, 'base64')
      .then(Cypress.Blob.base64StringToBlob)
      .then(blob => {
          // instantiate File from `application` window, not cypress window
          return cy.window().then(win => {
              const file = new win.File([blob], fileName)
              const dataTransfer = new win.DataTransfer()
              dataTransfer.items.add(file)
              return cy.document().trigger('drop', {
                  dataTransfer,
              })
          })
      });
});

Cypress.Commands.add('areOverlappingList', (elementList:  Array<ClientRect>, ElementAlignment: "RTL") => {
   for(let i=0; i<elementList.length-1; i++){
      if (areOverlapping(elementList[i],elementList[i+1], ElementAlignment) === true) {
        console.log(elementList[i])
        console.log(elementList[i+1])
        return cy.wrap(true);
      }
   }
   return cy.wrap(false);
});

Cypress.Commands.add('areOverlappingCmd', (rectOnRight:  ClientRect, rectOnLeft: ClientRect) => {
  // if one rectangle is on the left side of the other 
  if (rectOnRight.right > rectOnLeft.left || rectOnLeft.right < rectOnRight.left || rectOnRight.bottom < rectOnLeft.top || rectOnLeft.bottom < rectOnRight.top) {
    const areOverlapping = false
    return cy.wrap(areOverlapping);
  }
  // if the rectangles is overlaping
  const areOverlapping = true
  cy.log(""+rectOnRight.right + rectOnLeft.left + rectOnLeft.right + rectOnRight.left + rectOnRight.bottom + rectOnLeft.top + rectOnLeft.bottom + rectOnRight.top)
  return cy.wrap(areOverlapping);
});

function areOverlapping(rectOnRight:  ClientRect, rectOnLeft: ClientRect, ElementAlignment: "RTL") {
  // if one rectangle is on the left side of the other 
  if (ElementAlignment === "RTL" || rectOnRight.right > rectOnLeft.left || rectOnLeft.right < rectOnRight.left || rectOnRight.bottom < rectOnLeft.top || rectOnLeft.bottom < rectOnRight.top) {
    return false;
  }
  else if(ElementAlignment === "LTR" || rectOnRight.right < rectOnLeft.left || rectOnLeft.right > rectOnRight.left || rectOnRight.bottom < rectOnLeft.top || rectOnLeft.bottom < rectOnRight.top) {
    return false;
  }

  // if the rectangles is overlaping
  cy.log("rectOnRight.right "+rectOnRight.right + "rectOnLeft.left  "+ rectOnLeft.left + "rectOnLeft.right  "+rectOnLeft.right + "rectOnRight.left   "+rectOnRight.left + "rectOnRight.bottom  "+rectOnRight.bottom + "rectOnLeft.top "+rectOnLeft.top + "rectOnLeft.bottom "+rectOnLeft.bottom +"rectOnRight.top "+ rectOnRight.top)
  return true
}

