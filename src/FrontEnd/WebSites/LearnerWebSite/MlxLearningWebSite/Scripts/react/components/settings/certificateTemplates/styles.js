export const buttonStyles = {
  root: {
    background: "#49366C",
    border: "none"
  },
  rootHovered: {
    background: "#49366C",
    border: "none"
  }
};

export const closeButtonStyles = {
  root: {
    position: "absolute",
    top: 0,
    right: 0,
    color: "#767676"
  }
}

export const actionButtonStyles = {
  root: {
    background: "rgba(247, 182, 59, 0.9)",
    border: "none",
    alignSelf: "flex-end",
    color: "#000"
  },
  rootHovered: {
    background: "rgba(247, 182, 59, 0.9)",
    border: "none",
    color: "#000"
  }
};

export const tranparentActionButtonStyles = {
  root: {
    background: "#fff",
    color: "#5A3276",
    border: "1px solid #5A3276",
    ':focus::after': {
      outlineColor: '#5A3276 !important'
    }
  },
  rootHovered: {
    background: "#5A3276",
    color: "#fff",    
  }
};

export const uploadFileTextStyles = {
  root: {
    marginLeft: "30px",
    width: "200px"
  }
};

export const iconStyles = { zIndex: 10, icon: { color: 'rgb(51, 51, 51)' } };

export const certificateTemplateTextFieldStyles = { fieldGroup: { width: 640 } };
