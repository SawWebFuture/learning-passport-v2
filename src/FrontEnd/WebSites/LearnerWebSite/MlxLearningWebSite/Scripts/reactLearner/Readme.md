
# Learner React UI Project 

## Requirements

For development, you will need **Visual Studio Code** and **Node.js** installed on your environment.
Download [Node.js](https://nodejs.org/en/) from this [link](https://nodejs.org/en/) if you do't have it already.
Download Visual Studio Code from this [link](https://code.visualstudio.com/).

### Node

Node is easy to install & it includes [NPM](https://npmjs.org/).
You should be able to run the following command after the installation.

    $ node --version
    v0.10.24

    $ npm --version
    1.3.21
---

## How to start using this project?

### Clone the repository on local and checkout dev branch  
    $ git clone https://msazure.visualstudio.com/DefaultCollection/One/_git/DI-ProjectSangam
    $ git checkout dev
    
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

## Update sources

### Update shaka-player library
We are using a patched version of shaka player
That means, to update shaka-player you must modify/create certain files in the node_modules and create a new patch.
We are using patch-package library to do so.

Steps:
- Install your desired shaka-player version

- Create the files:
    - new file:
        - /node_modules/shaka-player/index.d.ts
    - with the content:
        - ` /// <reference path="./dist/shaka-player.compiled.d.ts" /> `
        - ` /// <reference path="./dist/shaka-player.ui.d.ts" /> `

    - new file:
       - /node_modules/shaka-player/ui.d.ts
    - with the content:
        - ` import shaka from 'shaka-player/dist/shaka-player.ui' `
        - ` export * from 'shaka-player/dist/shaka-player.ui' `
        - ` export default shaka; `

- Modify the files:
    - modify:
        - ` /node_modules/shaka-player/dist/shaka-player.compiled.d.ts `
    - go to the bottom and add:
        - ` export default shaka; ` 
    - modify:
        - ` /node_modules/shaka-player/dist/shaka-player.ui.d.ts `
        - ` /node_modules/shaka-player/dist/shaka-player.ui.debug.d.ts`
    - go to the bottom and add:
        - ` export default shaka; `
- Delete any previous patch located in /patches folder
- Generate a new patch for shaka-player:
    - ` $ npx patch-package shaka-player `
- Now everytime a ` npm i ` is executed the patch will be applied. Or you can manually trigger it with ` npm run postinstall `

To update any package version, you need to run `npm install` command.
A common way to update is by doing

    $ npm install --save-dev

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
