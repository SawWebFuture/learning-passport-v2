import styled from "styled-components";
import { getTheme } from "@fluentui/react";

const { palette, fonts } = getTheme();

export const PanelBoby = styled.div`
  display: flex;
  flex-direction: column;

  & .container {
    padding: 20px;
  }

  & .field-group {
    padding: 8px 0;

    & .field-label {
      font-weight: 600;
    }
  }

  & .text-field-group {
    position: relative;
    color: ${palette.neutralSecondary};

    & .ms-TextField-wrapper .ms-Label {
      width: 90%;
      color: inherit;
    }

    & .helper-text {
      font-style: italic;
    }

    & .label-helper {
      margin-bottom : 5px;
    }
  }
`;

export const OptionsWrapper = styled.div`
  padding: 20px;
  background-color: #F5F5F5;
  & h6 {
    color: ${palette.neutralSecondary};
  } 
`;

export const ValidationOptions = styled.div`
  display: flex;
  justify-content: space-between;
  width: 100%;

  & .option {
    width: 31%;
    border: 1px solid #C6C6C6;
    text-align: center;
    background-color: #F0F0F0;
    color: ${palette.neutralSecondary};
    font-size: ${fonts.smallPlus};
    text-transform: capitalize;

    & .ms-Button-label {
      font-weight: normal;
    }

    &.active {
      background-color: rgba(76, 10, 81, 0.2);
      color: ${palette.black};
    }
  }
`;

export const DefaultLanguageWrapper = styled.div`
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 25px 20px;
  background-color: #DAD1E2;
`;

export const ConfirmationWrapper = styled.div`
  position: absolute;
  height: 100%;
  width: 100%;
  z-index: 9;
  background: rgba(255, 255, 255, 0.2);
  backdrop-filter: blur(8px);
  display: flex;
  align-items: center;
  justify-content: center;

  & .confirmation-container {
    background: #FFFFFF;
    box-shadow: 0px 12.8px 28.8px rgb(0 0 0 / 22%), 0px 2.4px 7.2px rgb(0 0 0 / 18%);
    border-radius: 4px;
    display: flex;
    flex-direction: column;
    padding: 20px;
    max-width: 70%;
    text-align: center;
    animation-name: css-0, css-12;
    animation-duration: 0.367s;
    animation-timing-function: cubic-bezier(0.1, 0.9, 0.2, 1);
    animation-fill-mode: both;

    & .confirm-icon {
      color: #4B2177;
      font-size: 36px;
      margin-bottom:5px;
    }

    & .describe-text {
      color: #666;
    }

    & .confirmation-footer {
      display: flex;
      flex-direction: row;
      justify-content: space-between;
      align-item: center;
      margin-top: 10px;

      & .yes-btn {
        background-color: #4C0A51;
        border-color: #4C0A51;
      }
      & .no-btn, .cancel-btn {
        background-color: #F0F0F0;
        border-color: #F0F0F0;
      }
    }
  }
`;

export const HelperTextCss = { root: { fontStyle: 'italic' } };

export const HelperLinkCss = {
  root: {
    textDecoration: 'none',
    color: '#49366c',
    ':hover': {
      textDecoration: 'none',
      color: '#49366c'
    }
  }
};

export const validationBtnStyles = {
  root: {
    height: '100%',
    background: '#DAD1E2',
    color: '#4B2177',
    marginLeft: '144px'
  },
  icon: {
    color: 'inherit'
  }
};

export const languagePanelStyles = {
  textField: {
    root: {
      flex: 1,
      paddingRight: '20px',

      '.input-label': {
        display: 'flex',
        alignItems: 'center',

        '.delete-button': {
          color: palette.redDark,
          margin: '0 10px',
          background: 'transparent',
          border: 'none'
        }
      }
    }
  },
  dropdown: {
    root: {
      width: '145px',
      marginTop: '30px'
    }
  },
  addButton: {
    root: {
      height: '100%',
      color: '#4B2177',
      padding: 0,
    },
    icon: {
      color: 'inherit'
    }
  }
};

export const EditBtnCSS = {
  root: {
    '&.is-disabled': {
      backgroundColor: 'transparent'
    }
  }
};

export const ValidationPanelStyles = {
  contentInner: {
    position: 'relative',
    height: '100%',
  }
};

export const AddDependencyWrapper = styled.div`
  background: #F0F0F0;
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 5px 1px;
  margin-top: 15px;

  & .ms-Checkbox-label {
    margin-bottom: 0;
  }
`;

export const AssociateOptionsWrapper = styled.div`
  width: 85%;
  margin-left: auto;
`;
