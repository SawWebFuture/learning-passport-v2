import React, { useEffect, useState } from 'react';
import { BrowserRouter as Router, Route } from "react-router-dom";
import { withLocalize } from 'react-localize-redux';
import { renderToStaticMarkup } from "react-dom/server";
import { Spinner, SpinnerSize, setRTL, loadTheme, getTheme, getRTL, Icon } from '@fluentui/react';
import { ToastContainer, Slide } from 'react-toastify';
import MenuBar from './common/menuComponent.jsx';
import Courses from './content/courseComponent.jsx';
import LearningPaths from './content/learningPathComponent.jsx';
import Users from './users/usersComponent.jsx';
import Settings from './settings/SettingsComponent.jsx';
import Analytics from './analytics/analyticsComponent.jsx';
import Alert from 'react-s-alert';
import ErrorBoundary from './utilities/ErrorBoundary.jsx';
import { appLanguages } from './utilities/constants.jsx';
import { FilterLanguages, getTranslationData, getLanguageCookie, setLanguageCookie } from './utilities/commonhelper';
import Meeting from './meeting/teams/src/Meeting';
import AppNavBar from './common/AppNavBar';
import { SpinnerStyles } from './styles';
import TelemetryProvider from './utilities/TelemetryProvider';
import { getAppInsights } from './utilities/AppInsighthelper';
import { OrganizationProvider } from './store/organizationStore/OrganizationState.js';

const {
  SuperAdministrator, GroupAdministrator, Administrator, Instructor, LearningPathAdministrator,
  languagesEnabled, DefaultLanguage
} = window;
const { palette, fonts } = getTheme();

const Routes = ({ translate, initialize, addTranslationForLanguage, setActiveLanguage }) => {
  const [loader, setLoader] = useState(true);
  const [selectedLanguage, setSelectedLanguage] = useState(DefaultLanguage);
  const [supportedLanguages, setSupportedLanguages] = useState('');
  useEffect(() => {
    const initializeTranslations = async () => {
      try {
        const languages = FilterLanguages(languagesEnabled, selectedLanguage);
        const defaultLanguage = languages.length > 0 ? languages[0].code : selectedLanguage;
        initialize({
          languages: languages,
          translation: getTranslationData(defaultLanguage),
          options: {
            renderToStaticMarkup,
            defaultLanguage,
            onMissingTranslation: ({ defaultTranslation }) => defaultTranslation
          }
        });
        setSupportedLanguages(languagesEnabled);
        const cookieLanguage = getLanguageCookie();
        if (cookieLanguage && (languagesEnabled.indexOf(cookieLanguage) > -1)) {
          updateLangTranslations(cookieLanguage, appLanguages[cookieLanguage].enableRTL);
        } else {
          updateLangStateAndCookie(defaultLanguage, appLanguages[defaultLanguage].enableRTL);
        }
      }
      finally {
        setLoader(false);
      }
    };

    initializeTranslations();
  }, []);

  const updateLangTranslations = (language, enableRtl) => {
    const translateData = getTranslationData(language);
    addTranslationForLanguage(translateData, language);
    setActiveLanguage(language);
    updateLangStateAndCookie(language, enableRtl);
  };

  const updateLangStateAndCookie = (language, enableRtl) => {
    setSelectedLanguage(language);
    setLanguageCookie(language);
    setRTL(enableRtl);
    loadTheme({ rtl: enableRtl });
  }

  if (loader) {
    return <Spinner styles={SpinnerStyles} size={SpinnerSize.large} />;
  }

  let appInsights = null;

  return (
    <Router>
      <TelemetryProvider after={() => { appInsights = getAppInsights() }}>
        <AppNavBar
          translate={translate}
          selectedLanguage={selectedLanguage}
          supportedLanguages={FilterLanguages(supportedLanguages, selectedLanguage)}
          updateLanguage={(event, item) => updateLangTranslations(item.code, item.enableRTL)}
        />
        <section>
          <ErrorBoundary>
            <MenuBar />
          </ErrorBoundary>
          <div className="main-container">
            {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True' || LearningPathAdministrator == 'True') &&
              <ErrorBoundary>
                <Route exact={true} path="/Administration/home" component={(props) => <Courses {...props} selectedLanguage={selectedLanguage} supportedLanguages={supportedLanguages} />} />
              </ErrorBoundary>
            }
            {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True' || LearningPathAdministrator == 'True') &&
              <ErrorBoundary>
                <Route path="/category/import/:categoryId(\d+)" component={(props) => <Courses {...props} selectedLanguage={selectedLanguage} supportedLanguages={supportedLanguages} />} />
              </ErrorBoundary>
            }
            {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True' || LearningPathAdministrator == 'True') &&
              <ErrorBoundary>
                <Route path="/course/:courseId(\d+)" component={(props) => <Courses {...props} selectedLanguage={selectedLanguage} supportedLanguages={supportedLanguages} />} />
              </ErrorBoundary>
            }
            {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True' || LearningPathAdministrator == 'True') &&
              <ErrorBoundary>
                <Route exact={true} path="/learningpath/home" component={(props) => <LearningPaths {...props} selectedLanguage={selectedLanguage} />} />
              </ErrorBoundary>
            }
            {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True' || LearningPathAdministrator == 'True') &&
              <ErrorBoundary>
                <Route path="/learningpath/:learningPathId(\d+)" component={(props) => <LearningPaths {...props} selectedLanguage={selectedLanguage} />} />
              </ErrorBoundary>
            }
            {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True') &&
              <ErrorBoundary>
                <Route path="/analytics" component={Analytics} />
              </ErrorBoundary>
            }
            {(SuperAdministrator == 'True' || GroupAdministrator == 'True') &&
              <ErrorBoundary>
                <Route path="/users" component={Users} />
              </ErrorBoundary>
            }
            {(SuperAdministrator === "True" ||
              OrganizationAdministrator === "True") && (
              <OrganizationProvider>
                <ErrorBoundary>
                  <Route path="/settings" component={Settings} />
                </ErrorBoundary>
              </OrganizationProvider>
            )}
            {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True' || LearningPathAdministrator == 'True') &&
              <ErrorBoundary>
                <Route path="/meeting" render={(props) => (<Meeting {...props} translate={translate} />)} />
              </ErrorBoundary>
            }
          </div>
          <Alert stack={{ limit: 3 }} html={true} lang="en" timeout={3000} position='top-right' effect='slide' />
          <ToastContainer
            position={getRTL() ? 'top-left' : 'top-right'}
            transition={Slide}
            hideProgressBar={true}
            rtl={getRTL() ? true : false}
            draggable={false}
            autoClose={3000}
            pauseOnHover={false}
            pauseOnFocusLoss={false}
            className="application-toast"
            closeButton={
              <Icon
                styles={{
                  root: {
                    fontSize: fonts.tiny.fontSize,
                    fontWeight: fonts.tiny.fontWeight,
                    color: palette.white
                  }
                }}
                iconName="ChromeClose"
              />
            }
          />
        </section>
      </TelemetryProvider>
    </Router>
  )
};

export default withLocalize(Routes);
