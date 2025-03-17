/// <reference path="../../types.d.ts" />

import * as MultiDeviceResolutionTest from "../../utils/MultiDeviceResolution"
const multiResolutionTests = MultiDeviceResolutionTest.prepareTestsForDevices

import * as TestFilters from "../../utils/testFilter"
const test = TestFilters.IndividualTestFilter;

multiResolutionTests(() => {
  describe('My Courses Page', () => {
    let testConstants: JSON;

    before(() => {
      cy.loginByPhoneAuth();

      // Load test constants and Mock Data
      cy.fixture('Learner/MyCoursesPage/TestConstants')
        .then((constants: JSON) => {
          // store test constants for usage
          testConstants = constants;
        });
    });

    beforeEach(() => {
      // click on sign in
      cy.signIn();
      cy.contains('My courses', {timeout: 30000}).click({force: true});
    });

    test(["Role:Learner","!Browser:Firefox"],'Verify MyProfile Tab Exist on new user login', () => {
      cy.get("body", { timeout: 10000 }).then((body) => {
        if (body.find("div[class*='ms-Panel-contentInner']").length > 0) {
          cy
          .get(testConstants["FirstNameTextBox"], {timeout: 10000}).clear()
          .type(testConstants["FirstName"], {timeout: 10000});
          // Input For LastName field
          cy
          .get(testConstants["LastNameTextBox"], {timeout: 10000}).clear()
          .type(testConstants["LastName"], {timeout: 10000});
          cy
          .get(testConstants["AvatarNameSelection"], {timeout: 10000}).clear()
          .type(testConstants["AvatarName"], {timeout: 10000});
          ////Select Single Option from City radio buttons
          cy.get(testConstants["CityCheckbox"], {timeout: 10000}).click({force: true});
          cy.wait(1000);
          cy.get(testConstants["SkillSearchBox"]).click({force:true})
           .type(testConstants["LocationName"], {timeout:10000});
          cy.get(testConstants["FirstCity"]).click({force: true});
          cy.contains("Confirm", {timeout: 10000}).click({force: true}); 

          cy
          .get(testConstants["ProfileDone"], {timeout: 10000})
          .click({force: true});
        }
      });
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify url for courses library page', () => {
      cy.contains('Course Library').click({force: true});
      cy.url().should('include', 'course/course-library')
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify courses library components', () => {
      //verify courses buttons
      cy.contains('Course Library').click({force: true});
      cy
        .get(testConstants["AllCourses"]["selector"])
        .should('be.visible')
        .and('have.text', testConstants["AllCourses"]["text"]);
      cy
        .get(testConstants["CoursesButton"]["selector"])
        .should('have.length.at.least', 1);
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify Search for courses and lessons', () => {
      if(Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
      //verify course search with full course name
      cy
        .get(testConstants["SearchButton"], {timeout: 10000}).click({force: true});
      }
      cy
        .get(testConstants["SearchBox"]["selector"], {timeout: 10000}).clear({force: true})
        .type('team leadership{enter}', {force: true});
      cy
        .get(testConstants["SearchContentHeader"], {timeout: 10000})
        .should('be.visible');
      cy 
        .contains(testConstants["SearchCourseText"], {timeout: 10000})
        .should('be.visible');

      //verify course search with Partial course name
      cy
        .get(testConstants["ClearSearchBoxButton"], {timeout: 10000}).eq(0).click({force: true});
      cy
        .get(testConstants["SearchBox"]["selector"], {timeout: 10000})
        .type('Team{enter}',{force: true});
      cy
        .get(testConstants["SearchContentHeader"], {timeout: 10000})
        .should('be.visible');
      cy 
        .contains(testConstants["SearchCourseText"])
        .should('be.visible');

      //verify lesson search with Full Lesson name
      cy
        .get(testConstants["SearchBox"]["selector"], {timeout: 10000}).clear({force: true})
        .type('Tears of Steel{enter}',{force: true});
      cy
        .get(testConstants["SearchContentHeader"], {timeout: 10000})
        .should('be.visible');
      cy 
        .contains(testConstants["SearchLessonText"], {timeout: 10000})
        .should('be.visible');

      //verify lesson search with Partial Lesson name
      cy
        .get(testConstants["SearchBox"]["selector"], {timeout: 10000}).clear({force: true})
        .type('Tears{enter}',{force: true});
      cy
        .get(testConstants["SearchContentHeader"], {timeout: 10000})
        .should('be.visible');
      cy 
        .contains(testConstants["SearchLessonText"], {timeout: 10000})
        .should('be.visible');

      //verify course search with incorrect name
      cy
        .get(testConstants["SearchBox"]["selector"], {timeout: 10000}).clear({force: true})
        .type('*****{enter}',{force: true});
      cy
        .get(testConstants["NoSearchResultHeading"]["selector"], {timeout: 10000})
        .should('have.text', testConstants["NoSearchResultHeading"]["text"]);
      cy
        .get(testConstants["NoSearchResultMessage"]["selector"], {timeout: 10000})
        .should('have.text', testConstants["NoSearchResultMessage"]["text"]);
    });

    test(["Role:Learner","!Browser:Firefox"], 'Verify Navbar Elements', () => {
      // Check if logo is displayed
      cy
        .get(testConstants["LogoImageId"], {timeout: 10000})
        .should('be.visible');

      // Check if Search Box is displayed
      if(Cypress.env('Device_Width') > Cypress.env('mobile_width_threshold')){
      cy
        .get(testConstants["SearchBox"]["selector"], {timeout: 10000})
        .should('be.visible')
        .and('have.attr', 'placeholder', testConstants["SearchBox"]["placeholder"]);
      }
      // Check if Notice Board button is displayed
      cy
        .get(testConstants["NoticeBoardButton"]["selector"], {timeout: 10000})
        .should('be.visible')
        .and('have.attr', 'aria-label', testConstants["NoticeBoardButton"]["ariaLabel"]);

      // Check if Notifications button is displayed
      cy
        .get(testConstants["NotificationButton"]["selector"], {timeout: 10000})
        .should('be.visible')
        .and('have.attr', 'aria-label')
        .and("contain", testConstants["NotificationButton"]["ariaLabel"]);

      // Check if Profile Menu button is displayed
      cy
        .get(testConstants["ProfileMenuButton"]["selector"], {timeout: 10000})
        .should('be.visible')
        .and('have.attr', 'aria-label', testConstants["ProfileMenuButton"]["ariaLabel"]);
    });

    test(["Role:Learner"], 'Verify data for My Courses page', () => {
      // Check if Category Filter Navigation element is visible
      cy
        .get(testConstants["CategoryFilterNavId"], {timeout: 10000}).scrollIntoView()
        .should('be.visible');
      // Check if My Courses tab is visible
      cy
        .contains(testConstants["MyCoursesTabText"], {timeout: 10000}).click({force: true});
      // Check if the Url corresponds to My Courses page
      cy.url().should('include', 'my-courses');
      // Check if courses cards are displayed
      cy
        .get(testConstants["CourseCard"]["selector"], {timeout: 10000})
        .should('have.length.at.least', 3);
    });

    test(["Role:Learner"], 'Verify learner dashboard on my courses page', () => {
      // Check if My Progress text is visible.
      cy.contains(testConstants["MyProgressText"], {timeout: 10000});
      // Check if Courses Completed metric is visible.
      cy.contains(testConstants["CoursesCompletedText"], {timeout: 10000});
      if(Cypress.env('Device_Width') > 768){
        // Check if Courses Completed Today metric is visible.
        cy.contains(testConstants["CoursesCompletedTodayText"], {timeout: 10000});
        // Check if Certificates Received metric is visible.
        cy.contains(testConstants["CertificatesReceivedText"], {timeout: 10000});
      }
      if(Cypress.env('Device_Width') < 768){
        // Check if Courses Completed Today metric is not visible.
        cy.get(testConstants["CoursesCompletedTodayText"]).should('not.exist');
      }
	  });

    test(["Role:Learner"], 'Verify Static Footer on My Courses page', () => {
      // Check if Powered By Microsoft is displayed 
      cy.contains(testConstants["StaticFooter"]["spanText"], {timeout: 10000});
      // Check if Privacy Statement element is displayed
      cy
        .get(testConstants["StaticFooter"]["selector"], {timeout: 10000})
        .should('have.text', testConstants["StaticFooter"]["privacyLinkText"])
        .and('have.attr', 'href')
        .should('not.include', '#');
    });

    test(["Role:Learner"],'Learner should be able to see language change dropdown post login too', () => {
      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["selector"], {timeout: 10000}).click();
          cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1)
          .should('be.visible');
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click();
        }
        else{
          cy
            .get(testConstants["LanguageSelectDropdown"], {timeout: 10000})
            .should('be.visible');
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click({force:true});
        }
      cy
        .get(testConstants["LangaugeSelectDropdownList"], {timeout: 10000})
        .should('be.visible');
    });

    test(["Role:Learner"],'Verify If learner has selected the Hindi and Hindi course is available, it should appear on My course page and Course library.', () => {
      
      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["selector"], {timeout: 10000}).click();
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click();
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click({force: true});
        }
      cy
        .get(testConstants["SelectLangauge"]["Hindi"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"]).click();
      cy.get(testConstants["CourseLibraryButton"]["InHindi"], {timeout: 10000}).click({force: true});
      cy 
        .contains(testConstants["BpoCategory"], {timeout: 10000}).scrollIntoView().click({force: true});
      //Verify Hindi Course displayed 
      cy 
        .get(testConstants["ContentLocalizationCourse"]["CourseInHindi"]).scrollIntoView()
        .should('be.visible');
      cy
        .get(testConstants["CourseLibraryButton"]["InHindi"], {timeout: 10000}).click({force: true});
      cy 
        .contains(testConstants["BpoCategory"]).click({force: true});
      cy 
        .get(testConstants["ContentLocalizationCourse"]["CourseInHindi"]).scrollIntoView()
        .should('be.visible')
        .click({force: true});
    });

    test(["Role:Learner"],'Verify If selected language course version is not available then learner should see parent course regardless of language of the course.', () => {
      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["selector"]).click();
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click();
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click({force: true});
        };
      cy
        .get(testConstants["SelectLangauge"]["Telugu"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"]).click();
      cy
        .get(testConstants["CourseLibraryButton"]["InTelugu"], {timeout: 10000}).click({force: true});
      cy 
        .contains(testConstants["BpoCategory"]).click({force: true});
      cy 
        .get(testConstants["ContentLocalizationCourse"]["ParentCourse"])
        .should('be.visible')
    });

    test(["Role:Learner"],'Verify On clicking of the course correct content should be rendered, content should not be from the parent course or any of the other child course', () => {
      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["selector"]).click({force: true});
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click({force: true});
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click({force: true});
        }
      cy
        .get(testConstants["SelectLangauge"]["Arabic"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"]).click({force: true});
      cy
        .get(testConstants["CourseLibraryButton"]["InArabic"], {timeout: 10000}).click({force: true});
      cy 
        .contains(testConstants["BpoCategory"],{timeout: 10000}).click({force: true});
      cy 
        .get(testConstants["ContentLocalizationCourse"]["CourseInArabic"])
        .should('be.visible');
      cy
        .get(testConstants["ContentLocalizationCourse"]["CourseInHindi"],{ timeout: 0 }).should('not.exist');
      cy 
        .get(testConstants["ContentLocalizationCourse"]["ParentCourse"],{ timeout: 0 }).should('not.exist');
    });

    test(["Role:Learner"], 'Verify Deep link with language param should also be tested.', () => {
      cy
        .visit(testConstants["HindiLanguageDeeplink"]);
      cy.reload();
      cy
        .get(testConstants["CourseLibraryButton"]["InHindi"], {timeout: 10000})
        .should('be.visible');
      cy
        .visit(testConstants["ArabicLanguageDeeplink"]);
        cy.reload();
      cy
        .get(testConstants["CourseLibraryButton"]["InArabic"], {timeout: 10000})
        .should('be.visible');
    });

    test(["Role:Learner"], 'Verify If we select a course details and change language its coresponding course should displayed', () => {
      cy 
        .visit(testConstants["ContentLocalizationCourseUrl"]);
      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["selector"]).click({force: true});
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click({force: true});
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click({force: true});
        }
      cy
        .get(testConstants["SelectLangauge"]["Hindi"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"]).click();
      cy
        .get(testConstants["CourseLibraryButton"]["InHindi"], {timeout: 10000}).click({force: true});
      cy
        .contains(testConstants["HindiCourse"]["Name"], {timeout: 10000}).scrollIntoView()
        .should('be.visible')
        .click();
      cy
        .contains(testConstants["HindiCourse"]["Lesson1"], {timeout: 10000})
        .should('be.visible');
      cy
        .contains(testConstants["HindiCourse"]["Lesson2"], {timeout: 10000})
        .should('be.visible');
    });

    test(["Role:Learner"],'Verify if user completed course in Language Arabic, then same version of the course in English should not get completed or any lesson of the course should not get completed', () => {
      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["selector"], {timeout: 10000}).click();
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click();
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click();
        }
      cy
        .get(testConstants["SelectLangauge"]["Arabic"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"], {timeout: 10000}).click();
      cy 
        .contains(testConstants["BpoCategory"],{timeout: 10000}).scrollIntoView().click({force: true});
      cy 
        .get(testConstants["ContentLocalizationCourse"]["CourseInArabic"], {timeout: 10000}).click({force: true});   
      cy
        .contains(testConstants["ArabicCourse"]["Lesson"], {timeout: 10000}).click();
      cy
        .get(testConstants["ArabicLessonCompleted"], {timeout: 10000})
        .should('be.visible');
      if(Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["ArabicSelector"], {timeout: 10000}).click();
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click();
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click();
        }
      cy
        .get(testConstants["SelectLangauge"]["Hindi"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"], {timeout: 10000}).click();
      cy.wait(1000);
      //cy
      //  .get(testConstants["CourseLibraryButton"]["InHindi"], {timeout: 10000}).scrollIntoView().click({force: true});
      cy.wait(500);
      cy
        .contains(testConstants["HindiCourse"]["Name"], {timeout: 10000}).scrollIntoView()
        .should('be.visible')
        .click();
      cy
        .get(testConstants["HindiLessonIncomplete"], {timeout: 10000})
        .should('be.visible');
    });

    test(["Role:Learner"],'Verify if language is selected on the course content page correct course items should be rendered', () => {
      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["selector"]).click();
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click();
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click();
        }
      cy
        .get(testConstants["SelectLangauge"]["Hindi"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"]).click();
      cy
        .get(testConstants["CourseLibraryButton"]["InHindi"], {timeout: 10000}).click({force: true});
      cy 
        .contains(testConstants["BpoCategory"],{timeout: 10000}).scrollIntoView().click({force: true});
      cy 
        .get(testConstants["ContentLocalizationCourse"]["CourseInHindi"]).click({force: true});   
      cy
        .contains(testConstants["HindiCourse"]["Name"], {timeout: 10000})
        .should('be.visible');
      cy
        .contains(testConstants["HindiCourse"]["Lesson1"], {timeout: 10000})
        .should('be.visible');
      cy
        .contains(testConstants["HindiCourse"]["Lesson2"], {timeout: 10000})
        .should('be.visible');
      if((Cypress.env('Device_Width')) < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["ProfileMenuButton"]["HindiSelector"]).click();
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click();
        }
        else{
          cy.get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click();
        }
      cy
        .get(testConstants["SelectLangauge"]["Arabic"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"]).click();
      cy
        .contains(testConstants["ArabicCourse"]["Name"], {timeout: 10000}).scrollIntoView()
        .should('be.visible')
        .click();
      cy
        .contains(testConstants["ArabicCourse"]["Lesson"], {timeout: 10000})
        .should('be.visible');
    });

    test(["Role:Learner"], 'Verify If user is using deep link of the parent course then correct child course version should be rendered based on learners selected language', () => {
      cy 
        .contains(testConstants["BpoCategory"], {timeout: 10000}).scrollIntoView().click({force: true});
      cy 
        .get(testConstants["ContentLocalizationCourse"]["ParentCourse"], {timeout: 10000}).click({force: true});
      cy
        .visit(testConstants["HindiLanguageDeeplink"]);
      cy.reload();
      cy
        .get(testConstants["CourseLibraryButton"]["InHindi"], {timeout: 10000})
        .should('be.visible');
    });

    test(["Role:Learner"],'Verify Enable RTL view by selecting RTL lanuage after login.', function () {
      var LogoInitCords = "";
      var LogoRtlCords = "";
      var ProfileInitCord ="";
      var ProfileRtlCord = "";
      cy
        .get(testConstants["LogoImageId"], {timeout: 10000})  
        .then($target => { let LogoInitCords = $target[0].getBoundingClientRect(); 
      cy
        .get(testConstants["ProfileMenuButton"]["selector"], {timeout: 10000})  
        .then($target => { let ProfileInitCord = $target[0].getBoundingClientRect(); 

      if(Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
      cy.get(testConstants["ProfileMenuButton"]["selector"], {timeout: 10000}).click({force: true});
      cy
        .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).eq(1).click({force: true});
      }
      else{
        cy
          .get(testConstants["LanguageSelectDropdown"], {timeout: 10000}).click({force: true});
      }
      cy
        .get(testConstants["SelectLangauge"]["Arabic"], {timeout: 10000}).click({force: true});
      cy.get(testConstants["LogoImageId"], {timeout: 10000}).click({force: true});
      cy
        .get(testConstants["LogoImageId"], {timeout: 10000})  
        .then($target => { let LogoRtlCords = $target[0].getBoundingClientRect(); 
      cy
        .get(testConstants["ProfileMenuButton"]["ArabicSelector"], {timeout: 10000})  
        .then($target => { let ProfileRtlCord = $target[0].getBoundingClientRect(); 
      
      expect(LogoInitCords).to.not.equal(LogoRtlCords);
      expect(ProfileInitCord).to.not.equal(ProfileRtlCord);
      });
      });
      });
      });
    })

    test(["Role:Learner"],'Verify Header elements on MyCoursePage are not Overlapped.', function () {
      const elementArray = [];

      //Verify Logo and SignIn Button ar
      cy
        .get(testConstants["ProfileMenuButton"]["selector"])  
        .then($target => { let temp = $target[0].getBoundingClientRect();   
          elementArray.push(temp);  
      cy
        .get(testConstants["NotificationButton"]["selector"])
        .then($target => { let temp = $target[0].getBoundingClientRect();   
          elementArray.push(temp); 
      cy
        .get(testConstants["NoticeBoardButton"]["selector"])
        .then($target => { let temp = $target[0].getBoundingClientRect();   
          elementArray.push(temp); 
      
      if(Cypress.env('Device_Width') > Cypress.env('mobile_width_threshold')){
        cy
        .get(testConstants["LanguageSelectDropdown"])
        .then($target => { let temp = $target[0].getBoundingClientRect();   
            elementArray.push(temp);
        })
      }

      if( Cypress.env('Device_Width') < Cypress.env('mobile_width_threshold')){
        cy
          .get(testConstants["SearchButton"])
          .then($target => { let temp = $target[0].getBoundingClientRect();   
          elementArray.push(temp);
          })
      }
      else{
          cy.get(testConstants["SearchBox"]["selector"])
            .then($target => { let temp = $target[0].getBoundingClientRect();   
            elementArray.push(temp);
          })
      }
      cy
        .areOverlappingList(elementArray,"RTL").then(areOverlappingList => 
          expect(areOverlappingList,"Are CoursePage Header Overlapping").to.be.false);
      })
      })
      })
    });

    test(["Role:Learner"],'Verify Course tiles are not Overlapped.', function () {
      const LPTileArray = [];
      cy.get(testConstants["CourseTitlesDiv"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            LPTileArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(LPTileArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are Course Titles Overlapping").to.be.false); 
    });
        
    test(["Role:Learner"],'Verify MyCourse Library Navigation are not Overlapped.', function () {
      cy.contains('Course Library').click({force: true});
      const CourseLibraryNavArray = [];
      cy.get(testConstants["CourseLibraryNav"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            CourseLibraryNavArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(CourseLibraryNavArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are Course Nav Overlapping").to.be.false); 
    });

    test(["Role:Learner"],'Verify MyCourse Cards are not Overlapped.', function () {
      cy.contains('Course Library').click({force: true});
      const CourseLibraryNavArray = [];
      cy.get(testConstants["CourseTitlesDiv"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            CourseLibraryNavArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(CourseLibraryNavArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are MyCourse cards Overlapping").to.be.false); 
    });

    test(["Role:Learner"],'Verify Notification Messages are not Overlapped.', function () {
      cy.get(testConstants["NotificationButton"]["selector"]).click({force: true});
      const CourseLibraryNavArray = [];
      cy.get(testConstants["NotificationsList"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            CourseLibraryNavArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(CourseLibraryNavArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are MyCourse cards Overlapping").to.be.false); 
    });

    test(["Role:Learner"],'Verify Notice board Messages are not Overlapped.', function () {
      cy.get(testConstants["NoticeBoardButton"]["selector"]).click({force: true});
      const CourseLibraryNavArray = [];
      cy.get(testConstants["NotificationsList"]).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            CourseLibraryNavArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(CourseLibraryNavArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are MyCourse cards Overlapping").to.be.false); 
    });

    test(["Role:Learner"],'Verify Learning path components are not Overlapped - Dev Bug.', function () {
      cy.get(testConstants["LearningPathCard"], {timeout: 10000}).eq(0).click();
      const CourseLibraryNavArray = [];
      cy.get(testConstants["LPcourseCardsList"], {timeout: 10000}).each(($el, index, $list) => {
          cy.wrap($el).then($target => { let temp = $target[0].getBoundingClientRect();   
            CourseLibraryNavArray.push(temp); 
          })
      })
      cy
        .areOverlappingList(CourseLibraryNavArray,"LTR").then(areOverlappingList => 
          expect(areOverlappingList,"Are MyCourse cards Overlapping").to.be.false); 
    });

    
  });
});