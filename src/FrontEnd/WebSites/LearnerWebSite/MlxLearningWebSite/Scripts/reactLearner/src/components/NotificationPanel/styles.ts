import styled, { StyledProps, css } from '../../config/styled-components';
import { IPanelStyleProps, IPanelStyles } from 'office-ui-fabric-react/lib/Panel';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { AppConfig } from '../../config/appConfig';
import { GetThemeObject } from '../../config/theme';
import { IIconStyles } from '@fluentui/react';
const paletteTheme = GetThemeObject(AppConfig.colorTheme);

const { fonts, spacing } = getTheme();
const { enableCustomNavbar } = AppConfig;
type NotificationContainerProps = StyledProps<{ status: string }>;

const isActionPerformed = (status: string) => status !== 'ActionPerformed';

export const NotificationPanelStyle: IStyleFunctionOrObject<IPanelStyleProps, IPanelStyles> = {
  root: {
    marginTop: enableCustomNavbar ? paletteTheme.customNavbarHeight : paletteTheme.navBarHeight
  },
  overlay: {
    selectors: {
      '@media screen and (max-width: 480px)': {
        height: 'calc(100% - 3rem)',
      },
      [`@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))`] : {
        height: '100vh'
      }
    }
  },
  main: {
    height: 'auto',
    selectors: {
      '@media screen and (max-width: 480px)': {
        height: 'calc(100% - 3rem)',
        boxShadow: 'none',
        backgroundColor: '#ffffff'
      },
      [`@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))`]: {
        height: '100vh'
      }
    }
  },
  scrollableContent: {
    height: 'calc(var(--vh, 1vh) * 100)',
    'overflow-x': 'hidden'
  },
  content: {
    paddingTop: 10,
    paddingLeft: 24,
    paddingRight: 24,
    selectors: {
      '@media screen and (min-width: 1366px)': {
        paddingTop: 10,
        paddingLeft: 24,
        paddingRight: 24
      },
      '@media screen and (min-width: 768px)': {
        paddingTop: 10,
        paddingLeft: 16,
        paddingRight: 16
      },
      '@media screen and (min-width: 480px)': {
        maxWidth: '100%',
      }
    }
  }
};

const NotificationStyle = css`
  text-decoration: none;
  color: inherit;
  display: -webkit-flex;
  display: flex;
  padding: 16px;
  flex-direction: row;
  align-items: center;
  margin: 8px 0;
  cursor: pointer;
  border:none;
  width: 100%;
  background: ${(props: NotificationContainerProps) =>
    isActionPerformed(props.status)
      ? '#ffffff'
      : '#fafafa'
  };
  ${(props: NotificationContainerProps) =>
    isActionPerformed(props.status)
      ? `box-shadow: 0 0 6px 0 rgba(0, 0, 0, 0.1);`
      : `box-shadow: 0 0 2px 0 rgba(0, 0, 0, 0.1);`
  }
  ${(props: NotificationContainerProps) =>
    isActionPerformed(props.status) && `border-left: 4px solid ${props.theme.themePrimary};`
  }
  html[dir="rtl"] & {
    ${(props: NotificationContainerProps) =>
      isActionPerformed(props.status) && `border-left: 0px; border-right: 4px solid ${props.theme.themePrimary};`
    }
  }
  .notification-text-div {
    width: calc(100% - 56px);

  }
  & .notification-text {
    font-size: ${fonts.smallPlus.fontSize};
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    width: 100%;
    line-height: ${spacing.m};
    font-weight: ${(props: NotificationContainerProps) =>
      isActionPerformed(props.status) && `${fonts.tiny.fontWeight};`
    };
    word-wrap: break-word;
    text-align: left;
    unicode-bidi: plaintext;
    @media screen and (device-aspect-ratio: 40/71) {
      width: 100%;
      font-size: ${fonts.large.fontSize};
      font-weight: ${(props: NotificationContainerProps) =>
        isActionPerformed(props.status) && `${fonts.tiny.fontWeight};`
      };
    };
    html[dir="rtl"] & {
      text-align: right;
    }
  }

  & .notification-subheading {
    max-width: inherit;
    margin-top:16px;
    font-size:${fonts.tiny.fontSize};
    padding-bottom: 4px;
    overflow: hidden;
    white-space:initial;
    text-overflow: ellipsis;
    flex: 0;
    font-weight: ${(props: NotificationContainerProps) =>
      isActionPerformed(props.status) && `${fonts.tiny.fontWeight};`
    };
    text-align: left;
    @media screen and (device-aspect-ratio: 40/71) {
      max-width: inherit;
      margin-bottom: 2px;
      font-size:${fonts.smallPlus.fontSize};
      padding-bottom: 4px;
      overflow: hidden;
      white-space:initial;
      text-overflow: ellipsis;
      font-weight: ${(props: NotificationContainerProps) =>
        isActionPerformed(props.status) && `${fonts.small.fontWeight};`
      };
    }
    html[dir="rtl"] & {
      text-align: right;
    }
  }
  & .username {
    overflow: hidden;
    white-space:nowrap;
    text-overflow: ellipsis;
    unicode-bidi: plaintext;
    margin-right: 5px;
    html[dir="rtl"] & {
      margin-right: 0px;
      margin-left: 5px;
    }
  }
  & .timestamp {
    margin-left: 5px;
    html[dir="rtl"] & {
      margin-right: 5px;
      margin-left: 0px;
    }
  }
  @media screen and (max-width: 480px) {
    padding: 1% 4% 5%;;
    background: #ffffff;

    .notification-text{
      color: ${(props: NotificationContainerProps) => props.status === "Read" ? '#212121' : '#6E6E6E'};
    }
    .notification-subheading {
      display: flex;
      margin-top: 5px;
      .username {
        flex: 1;
      }
    }
    .notification-seperator {
      display: none;
    }
    img {
      height: 32px;
      width: 32px;
    }
  }
`;

export const NotificationContainer = styled<{ status: string }, 'button'>('button')`
  ${NotificationStyle}
`;

export const NoticeBoardContainer = styled<{ status: string }, 'div'>('div')`
  ${NotificationStyle}
  cursor: default;
  @media screen and (max-width: 480px) {
    width: auto;
  }
`;


const labelStyle = css`
  display: none;
  @media screen and (max-width: 480px) {
    display: flex;
    color: #21212;
    font-weight: 400;
    font-size: 12px;
    line-height: 16px;
    margin-top: 10px;
  }
`;

export const UnReadNotificationLabel = styled.p`
  ${labelStyle}
`;

export const PreviousNotificationLabel = styled.p`
  ${labelStyle}
  color: #6E6E6E;
`;

export const NotificationAdminPicture = styled.img`
  height: 40px;
  object-fit: cover;
  width: 40px;
  border-radius: 50%;
  margin-right: 16px;
  overflow: hidden;

  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: 16px;
  }
`;

export const DeletedNotificationPicture = styled.div`
    height: 44px;
    object-fit: cover;
    width: 68px;
    border-radius: 50%;
    margin-right: 16px;
    background-color: #C53601;
    border: none;
    color: white;
    font-size: 19px;
    line-height: 2;

    html[dir="rtl"] & {
      margin-right: 0px;
      margin-left: 16px;
    }

    @media (max-width: 680px) {
      width: 106px;
      height: 46px;
    }
`;

export const alertIconStyle: Partial<IIconStyles> = {
  root: {
    'margin-top':'3px'
  }
}

export const ProfilePicImg = styled.img`
  height: 86px;
  width: 86px;
  border-radius: 50%;
  object-fit: cover;
  object-position: center;
  border: 1px solid #dedede;
`;

export const FormWrapperDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 20px 0;
`;

export const ShowMoreStyle = styled.div`
  text-align: center;
  padding: 10px;
  font-size:${fonts.medium.fontSize};
`;

export const NotificationEmptyIcon = styled.img`
  height: 180px;
  width: 180px;
  object-fit: cover;
  object-position: center;
  border-radius: 2px;
  padding-left: 46px;
`;

export const NotificationMessage = styled.div`
  align-content: center;
`;