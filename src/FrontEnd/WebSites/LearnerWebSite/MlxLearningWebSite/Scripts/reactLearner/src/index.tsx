import React, { useEffect } from 'react';
import ReactDOM from 'react-dom';
import { ThemeProvider } from './config/styled-components';
import Routes from './routes';
import { Provider } from 'react-redux';
import { configureStore } from './redux';
import { Fabric } from 'office-ui-fabric-react/lib/components/Fabric';
import { initializeIcons } from './icons';
import { LoadFabricTheme, GetThemeObject } from './config/theme';
import { AppConfig } from './config/appConfig';
import { initializeVH } from './utils/vhStyleHelper';
import { registerServiceWorker, isAppleDevice } from './utils/RegisterServiceWorker';
import './assets/css-reset.css';
import './assets/notifications.css';
import './assets/global-styles.css';
import {
  trackEvent,
  ITrackEventNames,
  IEventType
} from './utils/AppInsightHelper';
import { initializeLocalizedPackage } from './utils/TranslationsHelper';
import { setTrustedWebActivityLaunchMode } from './utils/AppRuntimeContextHelper';

export const store = configureStore();

initializeLocalizedPackage();
initializeIcons('/Content/OfflineAssets/fonts/');
initializeVH();
LoadFabricTheme(AppConfig.colorTheme);

const App = () => {
  useEffect(() => {

    trackEvent(ITrackEventNames.SignInWebsite, {
      type: IEventType.click,
    });
        
    setTrustedWebActivityLaunchMode();

  }, []);

  return (
    <Provider store={store}>
      <ThemeProvider theme={{ ...GetThemeObject(AppConfig.colorTheme) }}>
        <Fabric>

          <Routes />
        </Fabric>
      </ThemeProvider>
    </Provider>
  )
};

ReactDOM.render(
  <App />,
  document.getElementById('root') as HTMLElement
);

!isAppleDevice() && registerServiceWorker();