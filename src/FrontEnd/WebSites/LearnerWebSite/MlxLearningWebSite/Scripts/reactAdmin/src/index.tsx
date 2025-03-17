import React from 'react';
import { createRoot } from 'react-dom/client';
import { initializeLocalizedPackage } from '../utils/TranslationHelper';
import App from './App';

// TODO: need to do git cmd -npx husky add .husky/pre-commit "npm run lint-staged"

// Initialize translations function
initializeLocalizedPackage()
  .then(() => console.log('initilized localization'))
  .catch(e => console.log(`error at initialized localization -> ${e}`));

const root = createRoot(document.getElementById('app-root') as HTMLElement);
root.render(
  <App />
);
