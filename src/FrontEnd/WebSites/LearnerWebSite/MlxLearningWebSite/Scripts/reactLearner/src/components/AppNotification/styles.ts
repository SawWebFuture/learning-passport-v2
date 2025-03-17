import styled, { StyledProps } from '../../config/styled-components';
import { INotificationType } from './AppNotification';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
const paletteTheme = GetThemeObject(AppConfig.colorTheme);
const {palette, fonts, spacing } = getTheme();

type PropsWithType = StyledProps<{ type: INotificationType}>;
type NotificationImageProps = StyledProps<{ image: string }>;

const getAccentColor = (type: INotificationType): string => {
  switch (type) {
    case INotificationType.error:
      return palette.red;
    case INotificationType.generic:
    case INotificationType.withImage:
      return paletteTheme.themePrimary;
    default:
      return paletteTheme.themePrimary;
  }
};

export const NotificationContainer = styled<{ type: INotificationType}, 'div'>('div')`
  min-height: 64px;
  border-left: 4px solid ${(props: PropsWithType) => getAccentColor(props.type)};
  html[dir="rtl"] & {
    border-left: 0px;
    border-right: 4px solid ${(props: PropsWithType) => getAccentColor(props.type)};
  }
`;

export const NotificationContent = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
`;

export const NotificationImage = styled<{ image: string }, 'div'>('div')`
  height: 40px;
  width: 40px;
  border-radius: 50%;
  margin-right: 8px;
  background: url(${(props: NotificationImageProps) => props.image});
  background-size: cover;
  background-position: center;
  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: 8px;
  }
`;

export const NotificationContentWrapper = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  padding: 14px 8px;
  align-items: flex-start;
`;

export const NotificationTitle = styled<{ type: INotificationType}, 'p'>('p')`
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.small.fontWeight};
  color: ${(props: PropsWithType) => getAccentColor(props.type)};
  line-height: ${spacing.s2};
  margin-bottom: 4px;
`;

export const NotificationBody = styled.p`
  font-size: ${fonts.medium.fontSize};
  line-height: ${spacing.l1};
  font-weight: ${fonts.medium.fontWeight};
  color: ${palette.black};
`;