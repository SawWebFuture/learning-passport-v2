import * as React from "react";
import { Modal } from "office-ui-fabric-react/lib/Modal";
import {
  MobileContainer,
  DialogStyles,
  ProfilePicImg,
  UserInfoDiv,
  UserTextDiv,
  UserNameText,
  UserEmailAddressText,
  ActionInfoDiv,
  MobileNumInfoText,
  SubmitButtonStyles,
  NewUserInfoText,
  SpinnerStyles,
  LogoImg,
  childDialogStyles,
  Okbtn,
} from "./styles";
import { PrimaryButton } from "office-ui-fabric-react/lib/Button";
import GetWebpUrlForImage from "../../utils/GetWebpUrlForImage";
import { TooltipHost, DirectionalHint } from "office-ui-fabric-react";
import { Spinner, SpinnerSize } from "office-ui-fabric-react/lib/Spinner";
import StatusInfo from "./StatusInfo";
import PhoneNumberInput from "./PhoneNumberInput";
import OTPInput from "./OTPInput";
import { Link } from "react-router-dom";
import { DoesPhoneNumberMatched, sendMigrationRequest } from "../../api/index";
import { AppConfig } from "../../config/appConfig";
import { useSelector } from "react-redux";
import { IAppState } from "../../redux/models";
import { isValidPhoneNumber } from "react-phone-number-input";
import { WithTranslation } from "react-i18next";
import DOMPurify from "dompurify";

const { logo, defaultLogoIcon, deploymentName } = AppConfig;

interface IProps {
  translate : WithTranslation["t"],
  userMigrationStatus: number;
}

const _mqMobile = window.matchMedia("screen and (max-width: 480px)");
const PhoneAuthMigrationModal: React.SFC<IProps> = (props: IProps) => {
  const [isMobile, setIsMobile] = React.useState(_mqMobile.matches);
  const [isExistingPhNumber, setIsExistingPhNumber] = React.useState(false);
  const [enteredPhNumber, setEnteredPhNumber] = React.useState("");
  const [invalidPhNumber, setInvalidPhNumber] = React.useState(false);
  const [isPhNumberChecked, setIsPhNumberChecked] = React.useState(false);
  const [verificationStatus, setVerificationStatus] = React.useState("");
  const [showLoader, setShowLoader] = React.useState(false);
  const [showNonExistingMsg, setShowNonExistingMsg] = React.useState(false);
  const userDetails = useSelector((state: IAppState) => state.user.userDetails);

  const handleMediaQuery = () => {
    setIsMobile(_mqMobile.matches);
  };

  const isMigrationFailedStatus = () => {
    if (props.userMigrationStatus == 2) {
      setVerificationStatus('REQUEST_FAILED')
    }
  };

  React.useEffect(() => {
    isMigrationFailedStatus();
    window.addEventListener("resize", handleMediaQuery);
    return () => {
      window.removeEventListener("resize", handleMediaQuery);
    };
  }, []);

  const GetDefaultImageOnSourceError = (
    event: React.ChangeEvent<HTMLImageElement>
  ) => {
    event.preventDefault();
    event.target.src =
      event.target.src === GetWebpUrlForImage(userDetails.ProfilePicUrl)
        ? userDetails.ProfilePicUrl
        : require("../../assets/default_profile.svg");
  };

  const renderUserInfo = (userDetails: any) => (
    <UserInfoDiv>
      <ProfilePicImg
        src={GetWebpUrlForImage(userDetails.ProfilePicUrl)}
        onError={GetDefaultImageOnSourceError}
        aria-label={userDetails.FirstName + " " + userDetails.LastName}
        alt={userDetails.FirstName + " " + userDetails.LastName}
      />
      <UserTextDiv>
        <TooltipHost
          directionalHint={DirectionalHint.bottomLeftEdge}
          hostClassName={"sangam-tootltip-base"}
          content={userDetails.FirstName + " " + userDetails.LastName}
        >
          <UserNameText role="heading">
            {`${userDetails.FirstName} ${userDetails.LastName}`}
          </UserNameText>
        </TooltipHost>
        {userDetails.EmailAddress ? (
          <TooltipHost
            calloutProps={{ gapSpace: 0 }}
            directionalHint={DirectionalHint.bottomLeftEdge}
            content={userDetails.EmailAddress}
          >
            <UserEmailAddressText>
              {userDetails.EmailAddress}
            </UserEmailAddressText>
          </TooltipHost>
        ) : undefined}
      </UserTextDiv>
    </UserInfoDiv>
  );

  const handleChangePhNumber = () => {
    setIsExistingPhNumber(false);
    setIsPhNumberChecked(false);
    setEnteredPhNumber("");
  };

  const sendMappingRequest = async () => {
    const userInfo = GetUserInfo();
    const payload = {
      OldContact: enteredPhNumber,
      NewContact: userInfo.EmailAddress,
    };
    const res = await sendMigrationRequest(payload);
    if (res.status == 200) {
      setVerificationStatus("REQUEST_SUBMITTED");
    } else {
      setVerificationStatus("REQUEST_FAILED");
    }
  };

  const renderOTPStep = () => {
    const { translate } = props;
    return (
      <OTPInput
        translate={translate}
        handleChangePhNumber={handleChangePhNumber}
        phoneNumber={enteredPhNumber}
        handleValidOTP={() => sendMappingRequest()}
      />
    );
  };

  const renderPhoneNumberInput = () => {
    const { translate } = props;
    return (
      <form style={{width : '100%'}} onSubmit={getPhNumberValidation}>
        <PhoneNumberInput
          onValidPhoneNumber={(phoneNumber: string) => {
            invalidPhNumber && setInvalidPhNumber(false);
            setEnteredPhNumber(phoneNumber);
          }}
          invalidErrorMsg={
            invalidPhNumber ? translate("IncorrectNumber") : ""
          }
        />
      </form>
    );
  };

  const isNonExistingNumber = () => isPhNumberChecked && !isExistingPhNumber;

  const getInfoTextWeb = (): any => {
    const { translate } = props;
    if (isNonExistingNumber()) {
      return(
        `${translate("EnteredNumber")} <span style="color:#B80000">${translate("NoMatchRecord")}</span><br/>${translate("EnterExistingNumber")}`
      );
    } else {
      return translate("EnterPreviousNumber");
    }
  };

  const getPhNumberValidation = async (event?: any) => {
    event?.preventDefault();
    const number = enteredPhNumber;
    if (number && !isValidPhoneNumber(number)) {
      setInvalidPhNumber(true);
    } else {
      setShowLoader(true);
      const response = await DoesPhoneNumberMatched(number);
      setShowLoader(false);
      if (response.status !== 200) {
        isMobile && setShowNonExistingMsg(true);
        setIsExistingPhNumber(false);
      } else {
        setIsExistingPhNumber(true);
      }
      setIsPhNumberChecked(true);
    }
  };

  const isSubmitBtnDisabled = () => {
    const mobileNumber =
      (document.getElementById("phoneInput") as HTMLInputElement)?.value || "";
    return mobileNumber.length === 0;
  };

  const handleNewUser = async () => {
    const { EmailAddress } = GetUserInfo();
    const payload = {
      OldContact : EmailAddress,
      NewContact : EmailAddress
    }
    const res = await sendMigrationRequest(payload);
    if (res.status == 200 ) {
      window.location.reload();
    }
  }

  const renderPhoneNumberStep = () => {
    const { translate } = props;
    return (
      <>
        <MobileNumInfoText
          dangerouslySetInnerHTML={{
            __html: isMobile ? DOMPurify.sanitize(translate("EnterPreviousNumber")) : DOMPurify.sanitize(getInfoTextWeb())
          }}
        />
        {renderPhoneNumberInput()}
        <PrimaryButton
          styles={SubmitButtonStyles}
          onClick={() => getPhNumberValidation()}
          disabled={isSubmitBtnDisabled()}
          text={translate("Submit")}
        />
        <NewUserInfoText>
          {translate("PortalNewUser")}{' '}
          <Link to="" onClick={handleNewUser}>
            {translate("HERE")}.
          </Link>
        </NewUserInfoText>
      </>
    ) 
  };

  const renderSpinner = () => (
    <Spinner size={SpinnerSize.large} styles={SpinnerStyles} />
  );

  const getStatusInfo = (verificationInfo: string) => {
    const { translate } = props;
    switch (verificationInfo) {
      case "REQUEST_SUBMITTED":
        return (
          <StatusInfo
            heading={translate('ThankU')}
            statusText={translate("SuccessMigrationMsg")}
            logOutWaitSeconds={45}
          />
        );
      case "REQUEST_FAILED":
        return (
          <StatusInfo
            heading={translate("Generic_Important")}
            statusText={translate("FailureMigrationMsg")}
          />
        );
      default:
        return "";
    }
  };

  const renderLogo = () => {
    const isDefaultLogo =
      !logo || (logo.indexOf("http") === -1 && logo.indexOf("://") === -1);
    const logoPicture = (
      <LogoImg
        data-automation-id="migration-logo-img"
        src={isDefaultLogo ? defaultLogoIcon : GetWebpUrlForImage(logo)}
        onError={(event: React.ChangeEvent<HTMLImageElement>) => {
          event.preventDefault();
          event.target.src =
            event.target.src === GetWebpUrlForImage(logo) ? logo : "";
        }}
        alt={deploymentName}
        aria-label={deploymentName}
      />
    );
    return logoPicture;
  };

  const getNotExistNumberModal = () => {
    const { translate } = props;
    return (
      <Modal styles={childDialogStyles} isOpen={showNonExistingMsg}>
        <StatusInfo
          heading={isMobile && translate("IMPORTANT")}
          noManualLogOut={true}
          statusText={
            `${translate("EnteredNumber")} ${translate("NoMatchRecord")} <br /> ${translate("EnterExistingNumber")}`
          }
        />
        <Okbtn onClick={() => setShowNonExistingMsg(false)}>{translate("OK")}</Okbtn>
      </Modal>
  ) };

  return (
    <>
      {verificationStatus ? (
        <Modal styles={childDialogStyles} isOpen={true}>
          {getStatusInfo(verificationStatus)}
        </Modal>
      ) : (
        <>
          {isMobile ? (
            <MobileContainer>
              {renderLogo()}
              <ActionInfoDiv>
                {isExistingPhNumber ? renderOTPStep() : renderPhoneNumberStep()}
              </ActionInfoDiv>
              {getNotExistNumberModal()}
            </MobileContainer>
          ) : (
            <Modal styles={DialogStyles} isOpen={true}>
              {renderUserInfo(userDetails)}
              <ActionInfoDiv>
                {isExistingPhNumber ? renderOTPStep() : renderPhoneNumberStep()}
              </ActionInfoDiv>
            </Modal>
          )}
          {showLoader && renderSpinner()}
        </>
      )}
    </>
  ); };

export default PhoneAuthMigrationModal;
