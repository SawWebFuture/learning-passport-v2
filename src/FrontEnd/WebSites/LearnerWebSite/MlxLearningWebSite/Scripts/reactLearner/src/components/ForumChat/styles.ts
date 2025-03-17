import { IPanelStyleProps, IPanelStyles } from 'office-ui-fabric-react/lib/Panel';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import styled from '../../config/styled-components';
import { ITextFieldStyleProps, ITextFieldStyles } from 'office-ui-fabric-react/lib/TextField';
import { IButtonStyles } from 'office-ui-fabric-react/lib/Button';
import { AppConfig } from '../../config/appConfig';
import { GetThemeObject } from '../../config/theme';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
const paletteTheme = GetThemeObject(AppConfig.colorTheme);

const  { palette, fonts } = getTheme();
const { enableCustomNavbar } = AppConfig;

export const ForumPanelStyle: IStyleFunctionOrObject<IPanelStyleProps, IPanelStyles> = {
  root: {
    selectors: {
      '@media screen and (min-device-width: 1280px)': {
        marginTop: enableCustomNavbar ? paletteTheme.customNavbarHeight : paletteTheme.navBarHeight
      }
    }
  },
  main: {
    height: 'auto'
  },
  content: {
    paddingLeft: 24,
    paddingRight: 24,
    selectors: {
      '@media screen and (min-width: 1366px)': {
        paddingLeft: 24,
        paddingRight: 24
      },
      '@media screen and (min-width: 768px)': {
        paddingLeft: 16,
        paddingRight: 16
      }
    }
  },
  scrollableContent: {
    height: 'calc(var(--vh, 1vh) * 100)'
  }
};

export const ChatAvatar = styled.img`
  height: 32px;
  width: 32px;
  border-radius: 50%;
  margin-right: 8px;
  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: 8px;
  }
`;

export const ChatReplyAvatar = styled.img`
  height: 24px;
  width: 24px;
  border-radius: 50%;
  margin-right: 8px;
  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: 8px;
  }
`;

export const ChatContainerDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  flex: 1;
  align-items: flex-start;
  margin-bottom: 12px;

  & > .chat-content-root {
    display: -webkit-flex;
    display: flex;
    flex-direction: column;
    flex: 1;

    .chat-content {
      align-self: flex-start;
      flex: 0;
      font-size: ${fonts.smallPlus.fontSize};
      font-weight: ${fonts.smallPlus.fontWeight};
      color: ${palette.black};
      background: #f1f1f1;
      padding: 10px 12px;
      border-radius: 18px;

      .author {
        color: ${palette.themePrimary};
        margin-right: 5px;
        html[dir="rtl"] & {
          float: right;
          margin-right: 0px;
          margin-left: 5px;
          unicode-bidi: plaintext;
        }
      }
      .author-message {
        html[dir="rtl"] & {
          unicode-bidi: plaintext;
        }
      }
    }

    .chat-root-info {
      display: -webkit-flex;
      display: flex;
      margin-top: 4px;
      padding: 0px 12px;
      flex-direction: row;
      align-items: center;

      .time-stamp {
        font-size: ${fonts.small.fontSize};
        color: ${palette.themeDark};
      }
    }

    .chat-replies-container {
      padding: 8px 0;
    }
  }
`;

export const ReplyTextField: IStyleFunctionOrObject<ITextFieldStyleProps, ITextFieldStyles> = {
  field: {
    backgroundColor: '#f1f1f1',
    borderRadius: 16,
    fontSize: fonts.smallPlus.fontSize,
    margin: 0,
    marginRight: 8,
    color: '#333333',
    selectors: {
      '&::placeholder': {
        color: '#060606',
      }
    }
  },
  fieldGroup: {
    border: 'none',
    background: 'transparent',
  },
  prefix: {
    background: 'transparent',
    padding: 4
  },
  suffix: {
    background: 'transparent',
    padding: 4
  }
};

export const SendIconButton: IButtonStyles = {
  root: {
    background: palette.themePrimary,
    borderRadius: '50%',
    boxShadow: '0 0 6px 2px rgba(0,0,0,.12)',
    selectors: {
      '&:hover': {
        background: palette.themeDark
      }
    }
  },
  icon: {
    color: palette.white
  }
};

export const ForumInputDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  width: 300px;
`;

export const ForumSubmitReplyHyperlink = styled.a`
  position: absolute;
  right: 27px;
  top: 23px;
  cursor: pointer;
`;

export const AuthorNameDiv = styled.div`
  color: #474242;
  font-size: 11px;
  font-weight: 500;
  line-height: 14px;
  width: 94%;
  text-overflow: ellipsis;
  overflow: hidden;
  white-space: nowrap;
  padding-top: 10px;
`;

export const PostedMessageDiv = styled.div`
  white-space: pre-line;
  margin-top: 5px;
  font-size: 14px;
  color: #474242;
  margin-bottom: 5px;
  `;

export const PostedMessageDateDiv = styled.div`
  font-size: 11px;
  color: #A8A8A5;
  margin-left: 5px;
  padding-bottom: 15px;
  `;

 export const FooterWrapper = styled.div`
  padding: 16px;
  flex: 1;
 `;

 export const TimeStamp = styled.p`
  font-size: ${fonts.small.fontSize};
  color: ${palette.themeDark};
  margin-left: 10px;
  margin-top: 4px;
  padding: 0px 16px;
  `;
