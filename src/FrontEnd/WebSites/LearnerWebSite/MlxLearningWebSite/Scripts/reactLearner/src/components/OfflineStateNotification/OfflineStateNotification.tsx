import React from 'react';
import { PrimaryButton, Stack, StackItem } from '@fluentui/react';
import { Translation } from 'react-i18next';
import {
  OfflineSubHeading,
  OfflineStateImage,
  OfflineHeading,
  TroubleshootList,
  TroubleshootItem,
  TroubleshootItemText
} from './styles';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

const offlineImage = require('../../assets/no_internet.png');

const OfflineStateNotification: React.FunctionComponent<{}> = () => {

  const pageReload = () => {
    window.location.reload();
  }

  return (
    <Translation ns={translateNameSpaces}>
      {(translate) => (
        <Stack
          horizontalAlign='center'
          verticalAlign='center'
          tokens={{
            padding: 16
          }}
          style={{
            height: "100%"
          }}
        >
          <OfflineStateImage
            src={offlineImage}
            alt={translate("NoInternet") as string}
            aria-label={translate('NoInternet', engTranslateOption)}
          />
          <OfflineHeading>
            {translate("NoInternet") as string}
          </OfflineHeading>
          <OfflineSubHeading>
            {translate("NoInternetSubText") as string}
          </OfflineSubHeading>
          <Stack
            horizontalAlign='start'
            verticalAlign='start'
          >
            <OfflineSubHeading>
              {translate("NoInternetTry") as string}
            </OfflineSubHeading>
            <TroubleshootList aria-label={translate('NetworkConnectivityList', engTranslateOption)}>
              <TroubleshootItem aria-labelledby="troubleshoot-item-1">
                <TroubleshootItemText id="troubleshoot-item-1">
                  {translate("NoInternetTroubleshoot1") as string}
                </TroubleshootItemText>
              </TroubleshootItem>
              <TroubleshootItem aria-labelledby="troubleshoot-item-2">
                <TroubleshootItemText id="troubleshoot-item-2">
                  {translate("NoInternetTroubleshoot2") as string}
                </TroubleshootItemText>
              </TroubleshootItem>
            </TroubleshootList>
          </Stack>
          <StackItem
            tokens={{
              padding: 16
            }}
          >
            <PrimaryButton
              text={translate("Refresh") as string}
              name={translate("Refresh") as string}
              ariaLabel={translate('Refresh', engTranslateOption)}
              onClick={pageReload}
            />
          </StackItem>
        </Stack>
      )}
    </Translation>
  );
}

export default OfflineStateNotification;