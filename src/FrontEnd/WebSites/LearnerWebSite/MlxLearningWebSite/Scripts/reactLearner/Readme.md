
# Learner React UI Project 

## Requirements

For development, you will need **Visual Studio Code** and **Node.js** installed on your environment.
Download [Node.js](https://nodejs.org/en/) from this [link](https://nodejs.org/en/) if you do't have it already.
Download Visual Studio Code from this [link](https://code.visualstudio.com/).

### Node

Node is easy to install & it includes [NPM](https://npmjs.org/).
You should be able to run the following command after the installation. Please ensure the following node and npm version are installed and not the latest version.

    $ node --version
    v16.19.1

    $ npm --version
    8.19.3
---

## How to start using this project?
    
### Use VS Code or power shell to do the next steps
    $ Open the following folder in VS Code:
    '\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\Scripts\reactLearner'
    $ run npm install in Visual Studio Code terminal

### Scripts defined in package.json of project

  * **clean** : clans the dist folder
  * **build** : cleans, generated localized language files and build for production
  * **watch** : cleans, generated localized language files and build for local debugging
  * **generate-loc** : creates json localized files from resx files 
   
**Command to build for production** : npm run build
**Command to build for debugging locally** : npm run watch

## Folder Structure

* **localizedFiles** : Contains powershell script to convert resx to json as well and also contains json file for all languages
* **api** : Contains two ts files which have models and API calls
* **assets** : Contains all assets like svg images
* **config** : Contains constants, configs and themes
* **components** : Contains multiple sub folders wrt different components having tsx file, index and style file
* **redux** : Contains multiple sub folders wrt different components having action, epic, model and reducer files
* **typings** :  Contains typescript file for azure media  player and react-pdf
* **utils** : Contains all the utilities required across project

## Useful Chrome extensions for development

 - React Developer Tools
 -  [Redux DevTools](https://github.com/zalmoxisus/redux-devtools-extension)
