
## TestSangam Automation Project

Playwright tool is used to automate the TestSangam project.

This is Playwright Automation Framework using Typescript.

Playwright Test was created specifically to accommodate the needs of end-to-end testing.

Playwright is a Node.js library to automate Chromium, WebKit, and Firefox. 

Here, TestSangam staging is used for end to end UI testing through automation.

## Typescript

Playwright Test supports TypeScript out of the box. 

You just write tests in TypeScript and Playwright Test will read them, transform to JavaScript and run.

## Setup

Pre-requirements:

->Node JS
->VS Code Editor 
->npm

Command prompt:
npm --version
node --version

## Reference

https://Playwright.dev/
https://github.com/microsoft/Playwright

## Installation

Get started by installing Playwright using npm.

Create a new folder in any drive and opened it in VS code
Ex:TestSangam_Automation

Open the terminal(Ctrl+J) and run command

npm init playwright@latest

This command will install all the dependencies to create and configure playwright project.

Note: Provide node.js path in system variable.

Playwright will download the browsers needed as well as create the following files.

playwright.config.ts
package.json
package-lock.json
tests/TestSangam.spec.ts

ts is the extension for typescript.

playwright.config.js :
The playwright.config is where you can add configurations for Playwright including modifying reportering mechanism, browser settings, device settings etc.

tests folder:
The tests folder contains a basic example test to help you get started with scripting.(TestSangam.spec.ts).


package.json:
It is default file which get created for every node project where you can find information about playwright dependencies.

node_modules:
All playwright related jars are installed in node_modules.

    
## How to Run Test 

By default tests will be run on all 3 browsers, chromium, firefox and webkit using 3 workers. If you need to run in a single browser then comment out the rest two browsers in the playwright.config file.

Run the below command to execute the test.

npx playwright test

Tests are run in headless mode by default i.e no browser will open up when running the tests.If you want in headed mode you that can be configured in the playwright.config file or run the below command in the terminal.

npx playwright test --headed

Results of the tests and test logs will be shown in the terminal.

-> To run specific test file

 npx playwright TestSangam.spec.ts

## Reports

Playwright Test comes with a few built-in reporters for different needs and ability to provide custom reporters. 

The easiest way get report is to pass following command

npx playwright show-report

You can use multiple reporters at the same time.
For that you can simply add the following report formats in the configuration file.

reporter: "html","junit","json"

=> Ex: For html:
import { defineConfig } from '@playwright/test';

export default defineConfig({
  reporter: [['html', { outputFolder: 'my-report' }]],
});

You can view report in my-report folder

=> For junit:
import { defineConfig } from '@playwright/test';

export default defineConfig({
  reporter: [['junit', { outputFile: 'results.xml' }]],
});

You can view the report in results.xml file

=> For json:
import { defineConfig } from '@playwright/test';

export default defineConfig({
  reporter: [['json', { outputFile: 'results.json' }]],
});

 You can view the report in results.json file




