# Admin React UI Project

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

    $ Open the following folder in VS Code: '\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\Scripts\react'
    $ run npm install in Visual Studio Code terminal

### Scripts defined in package.json of project

*  **webpack** : creates bundle.js.gz and bundle.js.map file as part of the build

**Command to build for production** : npm run webpack

**Command to build for debugging locally** : update the mode in the command webpack from production to development and run this command : npm run watch

## Update sources
To update any package version, you need to run `npm install` command.
A common way to update is by doing

    $ npm install --save-dev

## Folder Structure

*  **components** : Contains multiple sub folders wrt different components having jsx file for every component
*  **css** : Contains the css file for complete admin portal
*  **dist** : Contains the output of build. bundle.js and bundle.js.map file

## Useful Chrome extensions for development

- React Developer Tools
-  [Redux DevTools](https://github.com/zalmoxisus/redux-devtools-extension)