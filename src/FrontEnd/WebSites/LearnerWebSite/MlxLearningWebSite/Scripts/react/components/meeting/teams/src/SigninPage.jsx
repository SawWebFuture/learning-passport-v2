import React, { useContext } from "react";
import { Stack, Text, FontWeights, PrimaryButton } from "@fluentui/react";
import { OPEN_SIGNIN_DIALOG_COMMAND } from "./auth/actions";
import signInImage from "../../../../assets/signin.svg";
import microsoftLogo from "../../../../assets/microsoftLogo.svg";
import { AuthContext } from "./auth/AuthStore/AuthState.js";
import "./Meeting.css";

const boldStyle = { root: { fontWeight: FontWeights.semibold } };

const onSignInClick = (dispatch) => {
  dispatch({
    type: OPEN_SIGNIN_DIALOG_COMMAND,
  });
};

function SigninPageComponent(props) {
  const [state, dispatch] = useContext(AuthContext);
  const onSignIn = onSignInClick ?? (() => {});

  return (
    <>
      <div className="microsoftLogo">
        <img
          src={microsoftLogo}
          alt={props.translate("ImageLogo")}
        />
      </div>

      <Stack
        className="container"
        horizontalAlign="center"
        verticalAlign="center"
        verticalFill
        tokens={{
          childrenGap: 35,
        }}
      >
        <img
          className="splashImage"
          src={signInImage}
          alt={props.translate("SignInLogo")}
        />
        <Text
          variant="xLargePlus"
          styles={boldStyle}
          className="signinHeader uTextCenter"
        >
          {props.translate("SignInHeader")}
        </Text>
        <Text variant="medium" className="signinSubHeader">
          {props.translate("SignInSubHeader")}
        </Text>
        <Text
          variant="medium"
          className="signinSubHeader uTextCenter"
        >
          {props.translate("SignInSubHeaderSignIn")}
        </Text>
        <PrimaryButton
          className="teamsButton"
          onClick={() => onSignIn(dispatch)}
          ariaLabel="Sign in"
        >
          {props.translate("SignInButton")}
        </PrimaryButton>
      </Stack>
    </>
  );
}

export default SigninPageComponent;
