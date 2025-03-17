import React from 'react';
import { Workbox } from 'workbox-window';
import { toast } from 'react-toastify';
import {
  PrimaryButton,
  Stack,
  StackItem
} from '@fluentui/react';
import { Translation } from 'react-i18next';
import { NotificationContainer, NotificationBody } from '../components/AppNotification/styles';
import { INotificationType } from '../components/AppNotification/AppNotification';
import { translateNameSpaces, engTranslateOption } from './TranslationsHelper';

interface IProps {
  registration: Workbox
}

const UpdateNotification: React.FunctionComponent<IProps> = (props: IProps) => {
  const onAccept = () => {
    props.registration.addEventListener('controlling', () => {
      window.location.reload();
    });

    props.registration.messageSkipWaiting();
  };

  return (
    <Translation ns={translateNameSpaces}>
      {(translate) => (
        <NotificationContainer type={INotificationType.generic}>
          <Stack
            horizontal
            verticalAlign='center'
            horizontalAlign='start'
            tokens={{
              childrenGap: 20,
              padding: 10
            }}
          >
            <StackItem >
              <NotificationBody>
                {translate("AppUpdateAvailable") as string}
              </NotificationBody>
            </StackItem>
            <StackItem>
              <PrimaryButton
                text={translate("Update") as string}
                name={translate("Update") as string}
                ariaLabel={translate("Update", engTranslateOption)}
                onClick={onAccept}
              />
            </StackItem>
          </Stack>
        </NotificationContainer>
      )}
    </Translation>
  )
};

/**
 * method to register the service worker
 * and add event listeners to notify user of update
 */
export const registerServiceWorker = () => {
  if ('serviceWorker' in navigator) {
    const swRegistration = new Workbox('./service-worker.js.gz');
    swRegistration.addEventListener('waiting', () => {
      toast(
        <UpdateNotification
          registration={swRegistration}
        />,
        {
          autoClose: false
        }
      )
    });

    swRegistration.register();
  }
};

/**
 * returns whether device is IOS or Not
 */
export const isAppleDevice = () => {
  return (/(Mac|iPhone|iPod|iPad)/i.test(navigator.userAgent));
}
