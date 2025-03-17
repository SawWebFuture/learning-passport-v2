import { IModalStyles } from 'office-ui-fabric-react/lib/Modal';
import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IButtonStyles } from 'office-ui-fabric-react/lib/Button';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import { ISpinnerStyleProps, ISpinnerStyles } from 'office-ui-fabric-react/lib/Spinner';
import { ITextFieldStyleProps, ITextFieldStyles } from 'office-ui-fabric-react/lib/TextField';

const { fonts } = getTheme();

export const MobileContainer = styled.div`
  position: absolute;
  height: 100vh;
  width : 100vw;
  z-index : 2;
  background : #FFF;

  b {
    font-weight : bold !important;
  }
`;

export const DialogStyles: Partial<IModalStyles> = {
  main: {
    position: 'absolute',
    width : '530px',

    'b' :  {
      fontWeight : 'bold !important'
    }
  },
  scrollableContent : {
    overflow: 'initial',
    minHeight: 'inherit'
  }
};

export const UserInfoDiv = styled.div`
  display: flex;
  flex-direction: row;
  align-items: center;
  background: #0078D4;
  padding: 7px 15px 15px;
`;

export const ProfilePicImg = styled.img`
  height: 32px;
  width: 32px;
  border-radius: 50%;
  object-fit: cover;
`;

export const UserTextDiv = styled.div`
  display: block;
  margin-left : 10px;
  cursor: default;
  html[dir="rtl"] & {
    margin-left : 0px;
    margin-right: 10px;
  }
`;

export const UserNameText = styled.p`
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  font-style: normal;
  color : #FFF;
  margin-bottom: 4px;
  overflow : hidden;
  width : 400px;
  text-overflow: ellipsis;
  white-space: nowrap;
  line-height: normal;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  }
`;

export const UserEmailAddressText = styled.p`
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  font-style: normal;
  color : #FFF;
  overflow : hidden;
  width : 400px;
  text-overflow: ellipsis;
  white-space: nowrap;
  line-height: normal;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  }
`;

export const ActionInfoDiv= styled.div`
  display : flex;
  flex-direction : column;
  justify-content : center;
  align-items : center;
  text-align: center;
  padding : 10px 15px;

  @media (max-width: 480px) {
    justify-content: flex-start;
    text-align: start;
  }
`;

export const MobileNumInfoText= styled.p`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.large.fontWeight};
  color: rgba(0,0,0,1);
  font-style: normal;
  line-height: 20px;
`;

export const SubmitButtonStyles : Partial<IButtonStyles> = {
  root: {
    background : '#137AD1',
    border: '1px solid #137AD1',
    color: '#FFF',
    fontSize: '15px',
    fontStyle: 'normal',
    fontWeight: 600,
    lineHeight: 'normal',
    padding : '16px 5px',

    ':hover': {
      background : '#137AD1 !important',
      border: '1px solid #137AD1 !important',
    },

    ':disabled' : {
      background : 'rgb(200, 200, 200) !important',
      border: '1px solid rgb(200, 200, 200) !important',
      color : 'rgb(0, 0, 0) !important'
    },

    '@media (max-width: 480px)': {
      width : '160px',
      height: '48px',
      alignSelf: 'baseline',
      marginBottom: '20px'
    }
  },
};

export const NewUserInfoText = styled.p`
  font-size: 15px;
  font-weight: ${fonts.xLarge.fontWeight};
  color: #000;
  font-style: normal;
  line-height: normal;
  padding-top : 15px;
  padding-bottom: 15px;
  width : 100%;
  a {
    color : #0078D4;
  }
`;

export const StatusContainer = styled.div`
  display : flex;
  flex-direction : column;
  justify-content : space-evenly;
  align-items: center;
  min-height : inherit;
  text-align : center;
`;

export const StatusHeading = styled.p`
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  color: rgba(33, 33, 33, 1);
  line-height: 28px;
  align-self: flex-start;
  margin : 5px 0px 10px 0px;
`;

export const StatusText = styled.p`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  color: #121212;
  line-height: 20px;
  font-style: normal;
  align-self : flex-start;
  text-align : start;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }

  @media (max-width: 480px) {
    font-size : ${fonts.small.fontSize};
  }
`;

export const TimerText = styled.p`
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  color: rgba(112, 108, 108, 0.59);
  font-style: normal;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const PhInputContainer = styled.div`
  padding-top:20px;
  padding-bottom:20px;
  width: 60%;
  display: inline-block;
  text-align : start;

  & > div:first-child {
    height: 100%;
  }

  input {
    font-size: ${fonts.medium.fontSize};
    font-weight: ${fonts.large.fontWeight};
    border : none;
    border-bottom : 1px solid #ccc;
    font-style: normal;
    padding : 2px 0px;
    margin: 0px 5px;

    ::placeholder {
      color: rgb(117, 117, 117);
      font-size: ${fonts.medium.fontSize};
    }

    @media (max-width : 480px) {
      border: none;
      border-left: 1px solid #ccc;
      padding: 0px;
      padding-left : 10px;
      margin: 0px;
      margin-left: 5px;
      height: 100%;

      :focus {
        outline: none;
      }
    }
  }

  @media (max-width: 480px) {
    height: 48px;
    width : 100%;
    box-sizing: border-box;
    border: 1px solid #ccc;
    border-radius : 2px;
    padding: 0px;
    padding-left: 10px;
    margin: 20px 0px;
  }
`;

export const PhNumberError = styled.p`
  color: #D30F00;
  margin-top: 8px;
`;

export const OTPInputContainer = styled.div`
  color : #404040;
  padding: 20px 0px;
  width : 80%;

  h1 {
    text-align : start;
  }

  @media (max-width : 480px) {
    width: 100%;
  }

`;

export const CheckSMSText = styled.h1`
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};

  @media (max-width: 480px) {
    font-size : ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
    color : rgb(33,33,33);
  }
`;

export const SMSInfoText = styled.h1`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.large.fontWeight};
  margin-top : 12px;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }

  @media (max-width: 480px) {
    font-weight: ${fonts.medium.fontWeight};
    color : rgb(110, 110, 110);
    text-wrap: pretty;
    padding-bottom : 10px;
    line-height : 18px;
  }
`;

export const MobileNum = styled.h1`
  font-size: ${fonts.large.fontSize};
  font-weight: 500;
  color : rgba(110, 110, 110, 1);
  padding : 10px 0px;
`;

export const OTPTimerText = styled.div`
  border: 1px solid #C33418;
  border-radius: 4px;
  padding: 5px 20px 5px 5px;
  display : flex;
  width: fit-content;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }

  img {
    height : 16px;
    width : 16px;
    margin-right : 5px;
  }

  p {
    font-size: ${fonts.small.fontSize};
    background-color: #FFF;
    color: #C33418;
    line-height: 15px;
  }
`;

export const ChangeNumberText = styled.p`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.large.fontWeight};
  color : #B84A4A;
  padding: 20px 0px;

  span {
    color : #0078D4;
    cursor : pointer;
  }
`;

export const OTPContainer = styled.div`
   margin-top:30px;
   text-align: start;

   input::-webkit-inner-spin-button {
    -webkit-appearance: none;
   }

   input[type=number] {
    -moz-appearance: textfield;
  }
`;

export const TextFieldStyles: IStyleFunctionOrObject<ITextFieldStyleProps, ITextFieldStyles> = {
  wrapper : {
    '&::after': {
      borderBottom : '1px solid rgb(0, 120 ,212)'
    },
    '@media (max-width: 480px)': {
      height: '48px',
      display: 'flex',
      alignItems: 'center',
      border: '1px solid #ccc',
      borderRadius : '2px',

      '::after': {
        borderBottom : '1px solid #ccc'
      },

      ':hover' : {
        borderBottom: 'none'
      }
    }
  }
};

export const ResendOTPContainer = styled<{ isResendOTP: boolean },'div'>('div')`
  position : relative;
  background: #0078d4;
  margin-top : 15px;
  padding: 10px;
  width: 70%;
  display : flex;
  justify-content : space-between;
  align-items : center;
  border: 1px solid #0078d4;
  display: ${(props)=> props.isResendOTP ? 'flex' : 'none'};

  @media (max-width: 480px) {
    width : inherit;
  }
`;

export const SquareShape = styled.span`
  position: absolute;
  top : -5px;
  left: 10%;
  transform: rotate(45deg);
  height: 10px;
  width: 10px;
  background: #0078d4;
`;

export const DefaultButtonStyles : Partial<IButtonStyles> = {
  root: {
    background : 'rgb(244, 244, 244)',
    color: 'rgb(51, 51, 51)',
    fontSize: '14px',
    fontWeight: 600,
    minWidth : '80px',
    width : '100px',
    boxSizing : 'border-box',

    ':disabled' : {
      background : 'rgb(200, 200, 200) !important',
      border: '1px solid rgb(200, 200, 200) !important',
      color : 'rgb(0, 0, 0) !important'
    }
  }
};
  
export const NoOTPtext = styled.p`
  color : #FFF;
  font-size : 13px;
  line-height: 16px;
  padding-right: 5px;
`;

export const childDialogStyles: Partial<IModalStyles> = {
  main: {
    position: 'absolute',
    width: 'auto',
    minWidth: '340px',
    minHeight: '120px',
    borderRadius : '4px',
    padding: '15px'
  },
  scrollableContent : {
    overflow: 'initial',
    minHeight: 'inherit'
  }
};


export const SpinnerStyles: IStyleFunctionOrObject<ISpinnerStyleProps, ISpinnerStyles> = {
  root: {
    position: 'absolute',
    left: 0,
    top: 0,
    bottom: 0,
    right: 0,
    background: 'rgba(255, 255, 255, 0.5)',
    zIndex: 10000000
  },
  circle : {
    borderColor : 'rgba(62, 69, 201, 1)',
    borderWidth: 3
  }
};

export const LogoImg = styled.img`
  height: auto;
  width: 40%;
  padding : 15px 15px 30px 15px;
`;

export const Okbtn = styled.button`
  background: none;
  border: none;
  padding: 0px;
  margin: 10px 0px;
  float : right;
  color : rgba(158, 63, 201, 1);
  font-size : ${fonts.medium.fontSize}
  font-weight: 500;
`;

export const StatusLogoutStyles : Partial<IButtonStyles> = {
  root: {
    background : '#137AD1',
    border: '1px solid #137AD1',
    color: '#FFF',
    fontSize: '12px',
    fontWeight: 600,
    height: '30px',
    margin : '10px 0px',

    ':hover': {
      background : '#137AD1 !important',
      border: '1px solid #137AD1 !important',
    },

    '@media (max-width: 480px)': {
      background : 'none',
      border: 'none',
      fontSize : '12px',
      color : '#137AD1',

      ':hover': {
        background : 'none !important',
        border: 'none',
        color : '#137AD1'
      },
    }
  }
}