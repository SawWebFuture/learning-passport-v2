import * as React from 'react';
import { Translation, Trans as Translate } from 'react-i18next';
import {
  ModalHeading,
  DialogStyles,
  StepsList,
  StepsListItem,
  StepsListItemImage,
  StepsListItemBold,
  ModalImg
} from './styles';
import { Modal } from 'office-ui-fabric-react/lib/Modal';
import { AppConfig } from '../../config/appConfig';

interface IProps {}

const active = (navigator.userAgent.indexOf('Opera Mini') > -1);
const { bannerTitle } = AppConfig;

const BrowserCompatibilityModal: React.SFC<IProps> = (props: IProps) => (
  <Modal styles={DialogStyles} isOpen={active} isBlocking={true}>
    <Translation>
    {(translate) =>
    <React.Fragment>
      <ModalHeading>
      <img src={AppConfig.logo} alt={AppConfig.deploymentName}/><br/>
      { bannerTitle }</ModalHeading>
      <StepsList>
            <StepsListItem>
              <Translate i18nKey="OperaMiniIcon" /> <StepsListItemImage src={require('../../assets/opera_mini_icon.png')} alt={translate('OperaMiniIcon') as string}/>.
            </StepsListItem>
            <StepsListItem>
              Click on <StepsListItemBold>Data Savings</StepsListItemBold>.
            </StepsListItem>
            <StepsListItem>
              Click on the word <StepsListItemBold>Extreme</StepsListItemBold>.
            </StepsListItem>
            <StepsListItem>
            Click on the word <StepsListItemBold>High</StepsListItemBold>.
            <ModalImg src={require('../../assets/opera_mini_data_mode.svg')} alt={translate('DataSavemode') as string}/>
            </StepsListItem>
            <StepsListItem>
            <Translate i18nKey="RefreshPage" />  <StepsListItemImage src={require('../../assets/opera_mini_refresh_icon.png')} alt={translate('RefreshPage') as string}/>
            </StepsListItem>
      </StepsList>
    </React.Fragment>
    }
    </Translation>
  </Modal>
);

export default BrowserCompatibilityModal;