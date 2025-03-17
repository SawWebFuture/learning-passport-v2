import React, { useContext } from "react";
import { Text, FontWeights, IconButton } from "@fluentui/react";
import { SIGNOUT_COMMAND } from "../auth/actions";
import { AuthContext } from "../auth/AuthStore/AuthState.js";
import teamsLogo from "../../../../../assets/teamsLogo.svg";
import "../Meeting.css";

const boldStyle = { root: { fontWeight: FontWeights.bold } };

const onSignOutClick = (dispatch) => {
  dispatch({
    type: SIGNOUT_COMMAND,
  });
};

function HeaderComponent(props) {
  const [state, dispatch] = useContext(AuthContext);
  const onSignOut = onSignOutClick ?? (() => {});

  return (
    <div className="header">
      <div className="headerLogo">
        <img
            src={teamsLogo}
            alt={props.translate("ImageLogo")}
          />
      </div>

      <div>
        <Text variant="xLarge" styles={boldStyle}>
          Microsoft Teams
        </Text>
      </div>

      <div className="headerIcon">
        <IconButton
          onClick={() => onSignOut(dispatch)}
          iconProps={{ iconName: "Leave" }}
          title={props.translate("HeaderSignOut")}
          ariaLabel="Sign out"
        />
      </div>
    </div>
  );
}

export const Header = HeaderComponent;
