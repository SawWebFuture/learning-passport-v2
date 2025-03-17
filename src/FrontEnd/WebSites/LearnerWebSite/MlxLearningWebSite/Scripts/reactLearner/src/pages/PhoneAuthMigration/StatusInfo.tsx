import * as React from "react";
import {
  StatusContainer,
  StatusText,
  StatusLogoutStyles,
  TimerText,
  StatusHeading,
} from "./styles";
import { PrimaryButton } from "office-ui-fabric-react/lib/Button";
import CountTimer from "./CountTimer";
import { signOutDefaultUrl } from "../../utils/AuthIdentityNavigation";
import { Translation } from "react-i18next";
import DOMPurify from 'dompurify';

interface IProps {
  statusText: any;
  logOutWaitSeconds?: number;
  noManualLogOut?: boolean;
  heading?: string | boolean;
}

const StatusInfo: React.SFC<IProps> = (props: IProps) => {
  const { logOutWaitSeconds, statusText, noManualLogOut, heading } = props;

  const navigateToLogin = () => {
    window.location.assign(signOutDefaultUrl());
  };

  return (
    <Translation>
      {(translate) => (
        <StatusContainer>
          {heading && <StatusHeading>!! {heading} !!</StatusHeading>}
          <StatusText dangerouslySetInnerHTML={{__html: DOMPurify.sanitize(statusText)}}/>
          {!noManualLogOut && (
            <PrimaryButton
              styles={StatusLogoutStyles}
              onClick={navigateToLogin}
              text={translate("LogOut")}
            />
          )}
          {logOutWaitSeconds && (
            <TimerText>
              {`${translate("LogOutIn")} `}
              <CountTimer timerSeconds={logOutWaitSeconds} handleTimeOut={navigateToLogin}/>.
            </TimerText>
          )}
        </StatusContainer>
      )}
    </Translation>
  );
};

export default StatusInfo;
