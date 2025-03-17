import cypress = require("cypress");

/*Sample code:
            
    import * as TestFilters from "../../utils/testFilter"
    const tt = TestFilters.IndividualTestFilter;
        
    Now, you can use tt(), instead of the default method it() and can pass the tags inside like below

        tt(["Tag1", "Tag2"], 'TestName', function () {
            ...
        })
*/
export const IndividualTestFilter = (definedTags: string[], testName: string, testFunction: any) => {
    const envTags = Cypress.env('TEST_TAGS') ? Cypress.env('TEST_TAGS').split(',') : [];
    const userRole = Cypress.env('Role');
    const testBrowser = Cypress.env('Browser');

    // Check for user role
    let roleTags = [];
    let browserIncludeTags = [];
    let browserExcludeTags = [];
    let remainingTags = [];
    for( var i = 0; i < definedTags.length; i++) { 
        if(definedTags[i].toLowerCase().startsWith("role:")){
            roleTags.push(definedTags[i].substr(5));
        }
        else if(definedTags[i].toLowerCase().startsWith("browser:")){
            browserIncludeTags.push(definedTags[i].substr(8));
        }
        else if(definedTags[i].toLowerCase().startsWith("!browser:")){
            browserExcludeTags.push(definedTags[i].substr(9));
        }
        else {
            remainingTags.push(definedTags[i]);
        }
    }      
    
    const isRoleMatched = roleTags.some(roleTag => userRole.toLowerCase() === roleTag.toLowerCase());
    let isBrowserMatched = true;
    if(browserIncludeTags.length != 0){
        isBrowserMatched = browserIncludeTags.some(browserIncludeTag => testBrowser.toLowerCase() === browserIncludeTag.toLowerCase());
    }
    else if(browserExcludeTags.length != 0){
        isBrowserMatched = !browserExcludeTags.some(browserExcludeTag => testBrowser.toLowerCase() === browserExcludeTag.toLowerCase());
    }
    
    // Match leftover generic tags if there's any
    let genericTagMatched = ((remainingTags.length == 0 && envTags.length == 0) || 
                            !remainingTags.some(remainingTag => !envTags.includes(remainingTag)));
    
    if (isRoleMatched && isBrowserMatched && genericTagMatched) {
        it(testName, testFunction);
    }
};

/*Sample code:
    
    import * as TestFilters from "../../utils/testFilter"
    const groupedTest = TestFilters.TestGroupFilter;
        
    Now, you can wrap the describe statement with "groupedTest" and pass the tags    
    
        groupedTest(["Tag1"], () => {
            describe('Landing page scenarios', function () {
                ...
            })
        })
*/
export const TestGroupFilter = (definedTags: string[], runTest: any) => {
    if (Cypress.env('TEST_TAGS')) {
      const tags = Cypress.env('TEST_TAGS').split(',');
      const isFound = definedTags.some(definedTag => tags.includes(definedTag));
  
      if (isFound) {
        runTest();
      }
    }
};
