/// <reference path="../../types.d.ts" />

import cypress = require('cypress');
import { initial } from 'cypress/types/lodash';
import {
    ILanguageLocalization
} from '../../schema';

import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
    describe('Landing Page', () => {
        let testConstants: JSON;

        before(() => {
            // Load test Constants
            cy.fixture('Learner/LandingPage/TestConstants')
                .as("testConstants")
                .then((constants: JSON) => {
                    testConstants = constants;
                });
        })

        beforeEach(() => {
            cy.visit('/')
        })

        test(["Role:Learner"], 'Checking if all the languages specified are showing up', function () {
            testConstants["Languages"].forEach((language: ILanguageLocalization) => {
                cy.contains(language.Name)
            });
        })

        test(["Role:Learner"],'Checking if all the languages are getting applied correctly', function () {
            testConstants["Languages"].forEach((language: ILanguageLocalization, index: number) => {
                cy.get(testConstants["LanguageMenuDropDownButton"]).select(language.Name)
                cy.should('have.value',language.Name)
                cy.contains(language.GetStartedLocalizedString)
                cy.get(testConstants["SignInbutton"]).contains(language.SignInLocalizedString)
            });
        })

        test(["Role:Learner"], 'Verify header logo and sign in button', function () {
            cy
                .get('header > div > div > a') 
                .should('have.length', 1)
            cy
                .get('header > div > div > a')
                .should('have.attr', 'href')
                .and('include', '/')
                .and('not.include', '#')
        })

        test(["Role:Learner"], 'Verify banner', function () {
            cy
                .get('.banner')
                .should('have.length', 1)
                .and('have.attr', 'alt')
                .and('include', testConstants["BannerImage"])
        })

        test(["Role:Learner"], 'Verify footer on landing page', function () {
            cy.contains(testConstants["PoweredBy"])
            cy.contains(testConstants["Privacy"])
            cy
                .get('footer > a')
                .should('have.attr', 'href')
                .and('include', testConstants["PrivacyStatement"])
                .and('not.include', '#')
        })

        test(["Role:Learner"], 'Verify category and course content on landing page', function () {
            cy
                .get(testConstants["CategoryWrapperClass"])
                .its('length')
                .should('be.gte', 1)
            cy
                .get(testConstants["CourseCardContainerClass"])
                .its('length')
                .should('be.gte', 8)
            cy.contains(testConstants["BasicComputerCourseName"])
            cy.contains(testConstants["ContentV2CourseName"]).click()
            cy.contains(testConstants["PDFLessonName"])
            cy.contains(testConstants["RegisterButtonText"])
            cy.contains(testConstants["CancelButtonText"]).click()
        })

        test(["Role:Learner"],'Verify Enable RTL view by selecting RTL lanuage before login.', function () {
            var InitCords = "";
            var NewCords = "";
            cy
              .get(testConstants["SignInbutton"])  
              .then($target => { let InitCords = $target[0].getBoundingClientRect(); 
            cy
              .contains((testConstants["Languages"])[2].Name).click({force:true});
            cy
              .get(testConstants["SignInbutton"])  
              .then($target => { let NewCords = $target[0].getBoundingClientRect(); 
            
            expect(InitCords).to.not.equal(NewCords)
          });
         });
        })

        test(["Role:Learner"],'Verify Elements on Landing page are not Overlapped.', function () {
            const elementArray = [];

            //Verify Logo and SignIn Button are overlapping
            cy
              .get(testConstants["SignInbutton"])  
              .then($target => { let signInCords = $target[0].getBoundingClientRect(); 
            cy
              .get(testConstants["LogoImage"])
              .then($target => { let logoCords = $target[0].getBoundingClientRect(); 
            cy
              .areOverlappingCmd(signInCords,logoCords).then(areOverlappingList =>
                expect(areOverlappingList,"Is SignIN and LogoImage Overlapping").to.be.false);
               });
            });

            //Check if landing page Langauges are overlapping 
            testConstants["Languages"].forEach((language: ILanguageLocalization, index: number) => {
                cy.contains(language.Name)
                    .then($target => { let temp = $target[0].getBoundingClientRect();   
                    elementArray.push(temp); 
                })
            })
            cy
              .areOverlappingList(elementArray,"RTL").then(areOverlappingList => 
                expect(areOverlappingList,"Are Langauge options Overlapping").to.be.false); 

            //Courses Card 
            const CourseCardArray = [];
            cy.get(testConstants["CourseCardContainers"]).each(($el, index, $list) => {
                cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
                    CourseCardArray.push(temp); 
                })
            })
            cy
              .areOverlappingList(CourseCardArray,"LTR").then(areOverlappingList => 
                expect(areOverlappingList,"Are Course cards Overlapping").to.be.false); 
            
            //Banner Heading and Get started Button
            cy
              .get(testConstants["GetStartedButton"])  
              .then($target => { let getstartedCords = $target[0].getBoundingClientRect(); 
            cy
              .get(testConstants["BannerHeading"])
              .then($target => { let getstartedCords = $target[0].getBoundingClientRect(); 
            cy
              .areOverlappingCmd(getstartedCords,getstartedCords).then(areOverlappingList =>
                expect(areOverlappingList,"Is Banner Heading and Get Started Button Overlapping").to.be.false);
               });
            });
        });


    });
});