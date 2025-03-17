import React, { useMemo } from 'react';
import {
  Link, Text, DefaultButton, Icon, DirectionalHint, TooltipHost, Dropdown, ResponsiveMode, getRTL,
} from '@fluentui/react';
import { PageHeader, ProfileButtonStyles, ActionContainer, LanguageDropdownStyles, NotificationButtonStyles, NotificationMenuStyles } from '../styles';
import { AppConfig, appLanguages, defaultLogoImage } from '../utilities/constants';
import { GetWebpUrlForImage, parseImageURL } from '../utilities/commonhelper';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';
import NotificationButton from '../notifications/NotificationButton';

const { logo, appTitle, profilePicUrl } = window;
const dropdownCalloutProps = {
  className: 'language-dropdown-list',
  directionalHintFixed: true,
  directionalHint: DirectionalHint.bottomCenter
};

const AppNavBar = ({ translate, selectedLanguage, supportedLanguages, updateLanguage }) => {
  const profileImage = useMemo(() => (
    profilePicUrl ? parseImageURL(profilePicUrl).webp : ''
  ), [profilePicUrl]);

  const handleLanguageChange = (event, item) => {
    updateLanguage(event, item);
    trackEvent({
      name: IEventNames.languageDropdownChange,
      pageName: IEventPages.appNavBar,
      eventType: IEventTypes.change,
      metadata: { language_code: item.code }
    });
  }

  const menuProps = useMemo(() => ({
    directionalHint: DirectionalHint.bottomRightEdge,
    directionalHintFixed: true,
    items: [
      {
        key: 'viewAsLearner',
        text: translate('Generic_View_Learner'),
        iconProps: { iconName: 'Switch' },
        onClick: () => {
          window.location.href = "/";
        },
        'data-automation-id': "profile-view-as-learner-item"
      },
      {
        key: 'signOut',
        text: translate('HeaderSignOut'),
        iconProps: { iconName: 'SignOut' },
        onClick: () => {
          window.location.href = AppConfig.signOutUrl;
        },
        'data-automation-id': "profile-sign-out-item"
      },
    ],
  }), [translate]);

  const getDefaultImageOnSoureError = (event) => {
    event.preventDefault();
    event.target.onError = null;
    event.target.src = (event.target.src === parseImageURL(profilePicUrl).default) ? require('../../assets/default_profile.svg').default : parseImageURL(profilePicUrl).default;
  };

  const notificationIcon = require('../../assets/notificationIcon.svg')

  return (
    <PageHeader>
      <Link href="/" className="logo-section">
        {logo ? (
          <img className="app-img" src={logo === defaultLogoImage ? logo : GetWebpUrlForImage(logo)} alt={appTitle} title={appTitle} onError={(event) => { event.target.src = event.target.src === GetWebpUrlForImage(logo) ? logo : defaultLogoImage }} />
        ) : (
          <Text>{appTitle}</Text>
        )}
      </Link>
      <ActionContainer>
        <NotificationButton
          translate={translate}
        />
        <TooltipHost
          content={appLanguages[selectedLanguage].displayNativeName}
          calloutProps={{ gapSpace: 0 }}
        >
          <Dropdown
            calloutProps={dropdownCalloutProps}
            className="language-dropdown"
            data-automation-id = "admin-lang-dropdown"
            options={supportedLanguages}
            onChange={handleLanguageChange}
            ariaLabel="Change Language"
            responsiveMode={ResponsiveMode.large}
            styles={LanguageDropdownStyles(getRTL())}
            selectedKey={selectedLanguage}
            onRenderOption = {(props , defaultRender)=> (
              <span data-automation-id={`nav-lang-${props.key}`} 
                className={defaultRender(props)?.props?.className}>{props.text}</span>
            )}
          />
          </TooltipHost>
          
        <DefaultButton
          styles={ProfileButtonStyles}
          menuProps={menuProps}
          data-automation-id="profile-img-btn"
          persistMenu
        >
          {profileImage ? (
            <img className="profile-img" src={profileImage} alt="Profile" title="Profile image" onError={getDefaultImageOnSoureError} />
          ) : (
            <Icon className="profile-icon" iconName="Contact" role="img" aria-label="Profile" />
          )}
        </DefaultButton>
      </ActionContainer>
    </PageHeader>
  );
};

export default AppNavBar;
