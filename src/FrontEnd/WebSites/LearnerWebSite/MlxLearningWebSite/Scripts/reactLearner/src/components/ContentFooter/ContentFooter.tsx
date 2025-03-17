import * as React from 'react';
import DOMPurify from 'dompurify';
import {
  ContentFooterSpan,
  ContentFooterText,
  ContentFooterDiv,
  ContentFooterContainerDiv,
  ContentFooterLinkText,
  FooterLinkDivider
} from './styles';
import { Translation } from 'react-i18next';
import { AppConfig } from '../../config/appConfig';

interface IProps {
  organisation: string;
  privacy: string;
  privacyLink: string;
  hideAll: boolean;
  hideBranding: boolean;
  className?: string;
}

const ContentFooter: React.SFC<IProps> = (props: IProps) => (
  <React.Fragment>
   {!props.hideAll && 
      <ContentFooterContainerDiv className={props.className}>     
        {!props.hideBranding && 
          <ContentFooterSpan data-automation-id="copyright-message-text">
            <ContentFooterText>{DOMPurify.sanitize(props.organisation)}</ContentFooterText>
          </ContentFooterSpan>
        }
        <ContentFooterDiv data-automation-id="privacy-text">
          <ContentFooterLinkText href={DOMPurify.sanitize(props.privacyLink)} target="blank">
            {DOMPurify.sanitize(props.privacy)}
          </ContentFooterLinkText>
          <FooterLinkDivider/>
          <Translation>
            {(translate) => (
              <ContentFooterLinkText href={DOMPurify.sanitize(AppConfig.HealthPrivacyLink)} target="blank">
                {DOMPurify.sanitize(translate('HealthPrivacy') as string)}
              </ContentFooterLinkText>
            )}
          </Translation>
        </ContentFooterDiv>
      </ContentFooterContainerDiv>
  }
  </React.Fragment>
);

export default ContentFooter;