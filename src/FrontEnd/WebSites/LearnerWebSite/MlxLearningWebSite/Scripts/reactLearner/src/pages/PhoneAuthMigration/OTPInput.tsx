import * as React from "react";
import {
  CheckSMSText,
  SMSInfoText,
  OTPInputContainer,
  OTPTimerText,
  ChangeNumberText,
  SubmitButtonStyles,
  OTPContainer,
  ResendOTPContainer,
  SquareShape,
  DefaultButtonStyles,
  NoOTPtext,
  childDialogStyles,
  TextFieldStyles,
  MobileNum
} from "./styles";
import { TextField } from "office-ui-fabric-react/lib/TextField";
import {
  PrimaryButton,
  DefaultButton,
} from "office-ui-fabric-react/lib/Button";
import StatusInfo from "./StatusInfo";
import { Modal } from "office-ui-fabric-react/lib/Modal";
import { requestOTP, validateOTP } from "../../api/index";
import { WithTranslation } from "react-i18next";

interface IProps {
  phoneNumber: string;
  handleChangePhNumber: () => void;
  handleValidOTP: () => void;
  translate: WithTranslation["t"];
}

enum ResendOTPstatus {
  NO_INITIAL_OTP,
  OTP_RESENT_DONE,
  MAX_OTP_RESENDS,
}

let OTPtimerFn: ReturnType<typeof setTimeout>;
let resendOTPtimerFn: ReturnType<typeof setTimeout>;
const OTPInput: React.SFC<IProps> = (props: IProps) => {
  const [enteredOTP, setEnteredOTP] = React.useState<string | undefined>("");
  const [invalidOTPcount, setInvalidOTPcount] = React.useState(0);
  const [invalidOTPerror, setInvalidOTPerror] = React.useState(false);
  const INCORRECT_OTP_TRAILS = 2;
  const [showResendOTP, setShowResendOTP] = React.useState(false);
  const [resendRequestCount, setResendRequestCount] = React.useState(0);
  const [resendRequestStatus, setResendRequestStatus] = React.useState(
    ResendOTPstatus.NO_INITIAL_OTP
  );
  const OTP_RESEND_COUNT = 2;
  const [isFailureLogout, setIsFailureLogout] = React.useState(false);
  const OTP_TIME = 300;
  const [otpTimer, setOTPtimer] = React.useState(OTP_TIME);
  const [resendOtpTimer, setResendOtpTimer] = React.useState(0);

  React.useEffect(() => {
    sendOtpRequest();
  }, []);

  React.useEffect(() => {
    if (otpTimer == OTP_TIME - 30) {
      setShowResendOTP(true);
    }
    if (otpTimer > 0) {
      OTPtimerFn = setInterval(() => setOTPtimer(otpTimer - 1), 1000);
    } else {
      setIsFailureLogout(true);
    }

    return () => {
      clearInterval(OTPtimerFn);
    };
  }, [otpTimer]);

  React.useEffect(() => {
    if (resendOtpTimer > 0) {
      resendOTPtimerFn = setTimeout(
        () => setResendOtpTimer(resendOtpTimer - 1),
        1000
      );
    } else {
      clearTimeout(resendOTPtimerFn);
    }
  }, [resendOtpTimer]);

  const sendOtpRequest = async () => {
    const phArr = props.phoneNumber.split(' ');
    const payload = {
      CountryCode : phArr[0],
      MobileNumber: phArr[1]
    };
    const res = await requestOTP(payload);
    if (res.status !== 200) {
      return false;
    } else {
      return true;
    }
  };

  const handleOTPChange = (
    event: React.FormEvent<HTMLInputElement | HTMLTextAreaElement>,
    otp?: string
  ) => {
    const inputEve = event.target as HTMLInputElement | HTMLTextAreaElement;
    if (otp) {
      if (otp.length < inputEve.maxLength) {
        setEnteredOTP(otp);
      } else {
        setEnteredOTP(otp.slice(0, inputEve.maxLength));
      }
    } else {
      setEnteredOTP("");
    }
  };

  const handleResendOTP = async () => {
    let currentCount = resendRequestCount;
    if (currentCount == OTP_RESEND_COUNT) {
      setResendRequestStatus(ResendOTPstatus.MAX_OTP_RESENDS);
    } else {
      const isOTPsent = await sendOtpRequest();
      if(isOTPsent) {
        currentCount += 1;
        setResendOtpTimer(30);
        setResendRequestStatus(ResendOTPstatus.OTP_RESENT_DONE);
        setResendRequestCount(currentCount);
      }
    }
  };

  const getResendInfoText = () => {
    const { translate } = {...props}
    switch (resendRequestStatus) {
      case ResendOTPstatus.OTP_RESENT_DONE:
        return translate('NewCodeSent');
      case ResendOTPstatus.MAX_OTP_RESENDS:
        return translate("ContactAdmin");
      default:
        return translate("NoCode");
    }
  };

  const renderOTPInput = () => {
    const { translate } = {...props}
    return (
      <form onSubmit={handleOTPsubmit}>
        <OTPContainer>
          <TextField
            styles={TextFieldStyles}
            validateOnFocusOut
            type="number"
            underlined
            value={enteredOTP}
            maxLength={6}
            errorMessage={
              invalidOTPerror ? translate('IncorrectOtp') : ""
            }
            onChange={handleOTPChange}
            autoFocus={true}
            placeholder= {translate("EnterOtp")}
          />
          <ResendOTPContainer isResendOTP={showResendOTP}>
            <SquareShape />
            <NoOTPtext>{getResendInfoText()}</NoOTPtext>
            {resendRequestStatus !== ResendOTPstatus.MAX_OTP_RESENDS && (
              <DefaultButton
                styles={DefaultButtonStyles}
                disabled={Boolean(resendOtpTimer)}
                text ={(resendOtpTimer) ? translate("ResendTimer", { 0: resendOtpTimer }) : translate("Resend")}
                onClick={handleResendOTP}
              />
            )}
          </ResendOTPContainer>
        </OTPContainer>
        <ChangeNumberText>
          <span
            role="button"
            tabIndex={-1}
            onClick={() => props.handleChangePhNumber()}
            onKeyDown={() => props.handleChangePhNumber()}
          >
            {translate("ClickHere")}
          </span>
          {' '}{translate("ChangeNumber")}
        </ChangeNumberText>
      </form>
    );
  };

  const renderOTPInfo = () => {
    const { translate } = {...props}
    return (
      <>
        <CheckSMSText>{translate('CheckSms')}</CheckSMSText>
        <SMSInfoText>{translate('SmsSentInfo')}</SMSInfoText>
        <MobileNum>{props.phoneNumber}</MobileNum>
        <OTPTimerText>
          <img src="/Content/images/shield_error.svg" alt="Alert Shield Logo" />
          <p>{translate('OtpTimerInfo', {0: otpTimer})}</p>
        </OTPTimerText>
      </>
    );
  };

  const handleOTPsubmit = async (event?: any) => {
    event?.preventDefault();
    const res = await validateOTP({
        PhoneNumber: props.phoneNumber, 
        OTP: enteredOTP
    });
    if (res.status == 200) {
      props.handleValidOTP();
    } else {
      if (invalidOTPcount === INCORRECT_OTP_TRAILS) {
        setIsFailureLogout(true);
      } else {
        let invalidAttempt = invalidOTPcount;
        invalidAttempt += 1;
        setInvalidOTPcount(invalidAttempt);
        setInvalidOTPerror(true);
        setEnteredOTP("");
      }
    }
  };

  const getFailureStatus = () => {
    const { translate } = {...props}
    if (invalidOTPcount == INCORRECT_OTP_TRAILS) {
      return translate("MaximumOtp");
    } else {
      return translate("NoInTimeOtp");
    }
  };

  return (
    <OTPInputContainer>
      {renderOTPInfo()}
      {renderOTPInput()}
      <PrimaryButton
        styles={SubmitButtonStyles}
        onClick={() => handleOTPsubmit()}
        disabled={enteredOTP ? enteredOTP.length < 6 : true}
        text={props.translate("Submit")}
      />
      <Modal styles={childDialogStyles} isOpen={isFailureLogout}>
        <StatusInfo
          statusText={getFailureStatus()}
          noManualLogOut={true}
          logOutWaitSeconds={10}
        />
      </Modal>
    </OTPInputContainer>
  );
};

export default OTPInput;
