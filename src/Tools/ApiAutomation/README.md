# API Test Automation

This project leverages Postman collections and environments for writing API tests. API tests include both positive and negative test cases for most of the APIs, and are part of the daily CI/CD pipeline. 

# Running Tests
### 1) Using Postman
  - Install Postman
  - Import collection and environment files into Postman
  - Run Tests
### 2) Using Newman (CLI for CI/CD)
  - Install newman
  ```npm install -g newman```
  - Install new reporter
  ```npm install -g newman-reporter-html```
  - Add environment json files
  ```newman run Sangam.postman_collection.json -e local.postman_environment.json --export-environment local.postman_environment.json -k --ignore-redirects```
  - Add a html command to see the report
  ```newman run Sangam.postman_collection.json -e local.postman_environment.json --export-environment local.postman_environment.json -k --ignore-redirects -r html```
   - Run newman reporter by adding data json file with junit report
   ```newman run Sangam.postman_collection.json -e local.postman_environment.json -d TestCasesJsonFormat.json --export-environment local.postman_environment.json -k --ignore-redirects --reporters junit --reporter-junit-export "./newman/myreport.xml"```