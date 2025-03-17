import React from 'react';
import ReactDOM from 'react-dom';
import "ie-array-find-polyfill";
import { Fabric } from 'office-ui-fabric-react/lib/Fabric';
import { initializeIcons } from '@uifabric/icons';
import { LocalizeProvider } from 'react-localize-redux';
import registerCustomIcons from './components/utilities/registerCustomIcons.jsx';
import Routes from './components/routes.jsx';
import './css/admin.css';
import './css/phone-input-style.css';
import { injectStyle } from "react-toastify/dist/inject-style";
import { MeetingProvider } from './components/meeting/teams/src/meetingStore/MeetingState';
import { PublicClientApplication } from "@azure/msal-browser";
import { MsalProvider } from "@azure/msal-react";
import { msalConfig } from './components/meeting/teams/src/auth/msalApp.js';

const msalInstance = new PublicClientApplication(msalConfig);

// App starting

initializeIcons(window.location.origin + '/Content/OfflineAssets/fonts/');

registerCustomIcons();

if (typeof window !== "undefined") {
  // import react toast css into current app
  injectStyle();
}

class App extends React.Component {
  render() {
    return (
      <MsalProvider instance={msalInstance}>
        <MeetingProvider>
          <LocalizeProvider>
            <Fabric>
              <Routes />
            </Fabric>
          </LocalizeProvider>
        </MeetingProvider>
      </MsalProvider>
    )
  }
}
if (window.isHubDevice) {
  const pageLoadTimeout = 5000;
  setTimeout(() => {
    ReactDOM.render(<App />, document.getElementById('root'));
  }, pageLoadTimeout);
}
else {
  ReactDOM.render(<App />, document.getElementById('root'));
}

