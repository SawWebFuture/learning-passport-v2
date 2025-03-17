
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
const { fonts, palette } = getTheme();

export const NotificationButtonImg = {
  width: "20px",
  height: "20px",
  fill: "white",
  transition: "transform 0.2s ease-in-out",
  cursor: "pointer",
  ":hover": {
    transform: "scale(1.2)",
  },
};

export const NotificationButtonDiv = {
  root: {
    border: "none",
    backgroundColor: "transparent",
    height: "100%",
  },
  rootHovered: {
    backgroundColor: "transparent",
  },
  rootFocused: {
    backgroundColor: "transparent",
    "&::after": {
      outline: "#fff solid 1px !important",
    },
  },
  rootPressed: {
    backgroundColor: "transparent",
  },
  rootExpanded: {
    backgroundColor: "transparent",
  },
  menuIcon: {
    display: "none",
  },
  cursor: "pointer",
};

export const notificationDropdownStyles = {
  position: "absolute",
  width: "475px",
  height: "707px",
  top: "100%",
  right: "0",
  transform: "translateY(10px)",
  background: "#FFFFFF",
  boxShadow: "0px 4px 4px rgba(0, 0, 0, 0.25)",
  borderRadius: "2px",
  zIndex: 1,
  border: "1px solid #e0e0e0",
  borderTop: "none",
  paddingBottom: "10px",
  borderBottom: "1px solid #e0e0e0",
  overflow: "auto",
  maxHeight: "500px",
};

export const notificationHeaderStyles = {
  display: "flex",
  justifyContent: "space-between",
  width: "100%",
  borderBottom: "1px solid #e0e0e0",
  position: "sticky",
  top: 0,
  zIndex: 10,
  backgroundColor: "#FFFFFF",
};

export const notificationsTitleStyles = {
  fontStyle: "normal",
  fontWeight: 600,
  fontSize: "14px",
  lineHeight: "20px",
  color: "#404040",
  padding: "10px",
};

export const notificationCardStyles = {
  position: "relative",
  width: "427px",
  height: "86px",
  left: "50%",
  marginTop: "15px", // Add margin-top to create space between the
  transform: "translate(-50%, 0)",
  background: "#FFFFFF",
  boxShadow: "0px 1px 10px rgba(0, 0, 0, 0.13)",
  borderRadius: "2px",
  borderLeft: "3px solid #800080",
};

export const dateTimeStyles = {
  fontStyle: "normal",
  fontWeight: 400,
  fontSize: "12px",
  lineHeight: "16px",
  color: "#605E5C",
  top: "calc(50% - 16px/2 - 120.59px)",
  paddingLeft: "10px",
  paddingTop: "4px",
};

export const notificationStatusStyles = (statusColor) => {
  return {
    color: statusColor, 
    marginLeft: "3px"
  }
}

export const messageStyles = {
  fontStyle: "normal",
  fontWeight: 400,
  fontSize: "14px",
  lineHeight: "20px",
  display: "flex",
  alignItems: "center",
  color: "#323130",
  paddingLeft: "10px", 
  paddingTop: "4px",
};

export const statusStyles = {
  fontStyle: "normal",
  fontWeight: 400,
  fontSize: "12px",
  lineHeight: "16px",
  color: "#323130", // black color by default,
  top: "calc(50% - 16px/2 + 69.41px)",
  paddingLeft: "10px", 
  paddingTop: "4px",
};

export const statusColorMap = {
  InProgress: "#00718A", // blue
  Success: "#079653", // green
  Failed: "#ff0000", // red
};

export const progressBarContainerStyles = {
  width: "52px",
  height: "6px",
  left: "925px",
  top: "225px",
  background: "#D9D9D9",
};

export const SpinnerStyles = {
  root: {
    position: 'absolute',
    left: '50%',
    top: '50%',
    transform: 'translate(-50%, -50%)'
  }
};

export const IconButtonChromeClose = {
  icon: {
    fontSize: fonts.smallPlus.fontSize,
    fontWeight: fonts.smallPlus.fontWeight,
    color: palette.neutralDark,
    alignSelf: 'flex-start'
  },
  flexContainer: {
    height: 'auto'
  }
};

export const progressBarStyles = {
  backgroundColor: "#00718A",
  height: "100%",
  borderRadius: 5,
};