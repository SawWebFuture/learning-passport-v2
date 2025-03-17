import * as React from 'react';
import DOMPurify from 'dompurify';
import { Translation } from 'react-i18next';
import {
  NotificationContainer,
  NotificationContent,
  NotificationTitle,
  NotificationBody,
  NotificationContentWrapper,
  NotificationImage
} from './styles';

export enum INotificationType {
  generic = 'generic',
  error = 'error',
  withImage = 'withImage'
}

interface IProps {
  title: string;
  body: string;
  type: INotificationType;
  message?: string;
  paramBody?: string;
  image?: string;
}

const AppNotification: React.FunctionComponent<IProps> = (props: IProps) => (
  <Translation>
    {(translate) => (
      <NotificationContainer type={props.type}>
        <NotificationContentWrapper>
          {props.image!.length !== 0 && <NotificationImage image={props.image!} />}
          <NotificationContent>
            {(props.title!.length !== 0) ? (
              <NotificationTitle type={props.type}>
                {DOMPurify.sanitize(translate(props.title!) as string)}
              </NotificationTitle>
            ) : (
              <NotificationTitle type={props.type}>
                {props.type === INotificationType.error ?
                  translate('Update_Failed') as string :
                  translate('Update_Success') as string
                }
              </NotificationTitle>
            )}
            {props.message!.length !== 0 ? (
              <React.Fragment>
                <NotificationBody>
                  {props.body!.length !== 0 ?
                    props.paramBody!.length !== 0 ?
                    DOMPurify.sanitize(translate(props.body, { 0: props.paramBody }) as string) :
                    DOMPurify.sanitize(translate(props.body) as string) :
                    props.type === INotificationType.error ?
                      translate('UnexpectedErrorHeading') as string :
                      translate('UpdatesSaved') as string
                  }
                </NotificationBody>
                <NotificationBody>{props.message}</NotificationBody>
              </React.Fragment>
            ) : (
              <NotificationBody>
                {props.body!.length !== 0 ?
                  props.paramBody!.length !== 0 ?
                  DOMPurify.sanitize(translate(props.body, { 0: props.paramBody }) as string) :
                  DOMPurify.sanitize(translate(props.body) as string) :
                  props.type === INotificationType.error ?
                    translate('UnexpectedErrorHeading') as string :
                    translate('UpdatesSaved') as string
                }
              </NotificationBody>
            )}
          </NotificationContent>
        </NotificationContentWrapper>
      </NotificationContainer>
    )}
  </Translation>
);

export default AppNotification;