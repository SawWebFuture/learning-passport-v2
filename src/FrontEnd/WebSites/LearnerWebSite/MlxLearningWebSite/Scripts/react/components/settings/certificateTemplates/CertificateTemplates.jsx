import React, { useEffect, useContext } from 'react';
import { CommandBar } from '@fluentui/react/lib/CommandBar';
import { Text } from '@fluentui/react/lib/Text';
import { withLocalize } from 'react-localize-redux';
import CertificateTemplateCard from './CertificateTemplateCard';
import { CertificateContext } from '../../store/certificateStore/CertificateState';
import { fetchAllTemplates } from '../../utilities/CertificateHelper';
import { styles } from '../../utilities/styles';
import { defaultCertificateTemplateString } from '../../utilities/constants';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../../utilities/AppInsighthelper';

const emptyTemplate = {
  templateId: -1,
  name: "",
  templateUrl: "",
  language: "",
  templateString: defaultCertificateTemplateString,
  useTemplateString: false,
  editMode: true
};

const LearnerCertificates = ({ translate }) => {
  const [state, dispatch] = useContext(CertificateContext);

  const languageOptions = [];
  state.languagesSupported && Object.keys(state.languagesSupported).forEach(language => {
    languageOptions.push({ key: language, text: state.languagesSupported[language] });
  });

  const commandBarControls = [
    {
      key: "newTemplate",
      name: translate('NewTemplate'),
      iconProps: {
        iconName: "CircleAddition"
      },
      title: translate('NewTemplate'),
      onClick: () => {
        trackEvent({
          name: IEventNames.showAddNewCertificateClick, 
          eventType: IEventTypes.click,
          pageName: IEventPages.certificateSettings,
        });
        dispatch({ type: 'SHOW_ADD_CARD' });
      },
      'data-automation-id': 'new-template-btn'
    }
  ]

  useEffect(() => {
    dispatch({ type: 'HIDE_ADD_CARD' });
    // fetch the templates from service
    fetchAllTemplates((response) => {
      dispatch({
        type: 'FETCH_TEMPLATES',
        payload: response
      });
    });
  }, [dispatch]);

  return (
    <div className="main-wrapper ms-bgColor-white">
      <div className="main-top-head-sticky">
        <div className="head-title-top ms-fontColor-white" style={{ background: styles.background }}>
          <div className="ms-container ms-clearfix">
            <div className="pull-left">
              <div className="captionTitle">
                <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate">
                  {translate('CertificateTemplatesString')}
                </h4>
              </div>
            </div>
          </div>
        </div>
        <div className="head-commandbar">
          <div className="ms-container">
            <CommandBar
              isSearchBoxVisible={false}
              items={commandBarControls}
            />
          </div>
        </div>
      </div>
      <div className="main-body-content">
        <div className="ms-container">
          {state.templates.length > 0 &&
            state.templates.map((template, index) => (
              <CertificateTemplateCard
                template={template}
                key={index}
                index={index}
                languages={languageOptions}
                translate={translate}
              />
            ))
          }
          {state.showAddCard &&
            <CertificateTemplateCard
              template={emptyTemplate}
              key={state.templates.length}
              index={state.templates.length}
              languages={languageOptions}
              translate={translate}
            />
          }
        </div>
      </div>
      {!state.templates.length > 0 && !state.showAddCard &&
        <div className="flex-container">
          <Text>{translate('CertificateTemplatesEmptyState')}</Text>
        </div>
      }
    </div>
  );
}

export default withLocalize(LearnerCertificates);
