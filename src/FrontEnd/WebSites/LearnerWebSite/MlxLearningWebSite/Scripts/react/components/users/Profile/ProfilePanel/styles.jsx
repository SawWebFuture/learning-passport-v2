import styled from "styled-components";
import { getTheme } from "office-ui-fabric-react/lib/Styling";

const { palette, fonts } = getTheme();

export const ProfilePanelStyle = {
  root: {
    selectors: {
      "@media screen and (min-device-width: 1280px)": {
      },
    },
  },
  main: {
    height: "auto",
  },
  content: {
    paddingLeft: 24,
    paddingRight: 24,
    selectors: {
      "@media screen and (min-width: 1366px)": {
        paddingLeft: 24,
        paddingRight: 24,
      },
      "@media screen and (min-width: 768px)": {
        paddingLeft: 16,
        paddingRight: 16,
      },
    },
  },
  scrollableContent: {
    height: "calc(var(--vh, 1vh) * 100)",
  },
  footerInner: {
    selectors: {
      "@media screen and (max-device-width: 425px)": {
        padding: 0,
      },
      "@media screen and (min-width: 1366px)": {
        padding: "8px 16px",
      },
    },
  },
};

export const ButtonWrapperDiv = styled.div`
  margin: 1%;
`;

export const ProfilePrimaryButton = {
  root: {
    selectors: {
      "@media screen and (max-width: 425px)": {
        width: "100%",
        height: 40,
        position: "sticky",
      },
    },
  },
};

export const PanelCaption = styled.h2`
  margin: 10px;
  padding: 10px;
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
`;

export const PhotoContainerDiv = styled.div`
  height: 86px;
  width: 86px;
  display: -webkit-flex;
  display: flex;
  position: relative;
  margin: 10px;

  &:hover > .tint {
    background: ${palette.themePrimary};
    opacity: 0.7;
  }
`;

export const ProfilePicImg = styled.img`
  position: absolute;
  left: 50%;
  top: 50%;
  height: 100%;
  width: 100%;
  border-radius: 50%;
  object-fit: cover;
  transform: translate(-50%, -50%);
  object-position: center;
  border: 3px solid #dedede;
  cursor: initial;
`;

export const FormWrapperDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
`;

export const TermsAndConditions = styled.p`
  display: flex;
  display: -webkit-flex;
  flex: 1;
  font-size: ${fonts.small.fontSize};

  @media (max-width: 480px) {
    margin: 8px 8px;
  }
`;

export const WarningString = styled.p`
  display: flex;
  display: -webkit-flex;
  flex: 1;
  font-size: ${fonts.small.fontSize};
  overflow-wrap: break-word;
  margin: 1%;

  @media (max-width: 480px) {
    margin: 8px 8px;
  }
`;

export const FooterWrapperDiv = styled.div`
  @media screen and (max-width: 425px) {
    display: block;
  }
  @media screen and (min-width: 425px) {
    display: -webkit-flex;
    display: flex;
    flex-direction: row;
    align-items: center;
    justify-content: flex-end;
  }
`;

export const PanelContainer = styled.div`
  flex-direction: column;
  flex: 1;
  padding-top: 12px;
  padding-bottom: 16px;
  justify-content: center;

  & .notification-empty {
    vertical-align: middle;
    font-weight: 900;
    padding-bottom: 8px;
    opacity: 0.8;
  }

  & .notification-message {
    align-content: center;
  }
`;

export const ShimmerWrapper = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  background: transparent;
`;

export const IconButtonChromeClose = {
  icon: {
    fontSize: fonts.smallPlus.fontSize,
    fontWeight: fonts.smallPlus.fontWeight,
    color: palette.neutralDark,
    alignSelf: "flex-start",
  },
  flexContainer: {
    height: "auto",
  },
};

export const SpinnerStyles = {
  root: {
    position: "absolute",
    left: "50%",
    top: "50%",
    transform: "translate(-50%, -50%)",
  },
};

export const PanelHeader = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  padding: 12px 16px;
  align-items: center;
  border-bottom: 1px solid #dedede;
  background: #49366c;
`;

export const PanelLabelContainer = styled.div`
  margin: 2%;
  color: #ffffff;
  text-align: left;
  width: 70%;

  & span {
    margin-left: 2px;
  }
`;
