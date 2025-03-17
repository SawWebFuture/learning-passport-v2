import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';

const { fonts, spacing } = getTheme();
const palette = GetThemeObject(AppConfig.colorTheme);

export const OfflineHeading = styled.h6`
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  margin-bottom: 8px;
  color: ${palette.themePrimary};
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const OfflineSubHeading = styled.p`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  text-align: center;
  line-height: ${spacing.l2};
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const OfflineStateImage = styled.img`
  padding: 32px 0;
  max-width: 40%;
  @media screen and (max-width: 425px) {
    max-width: 70%;
  }
  @media screen and (max-width: 320px) {
    display: none;
  }
`;

export const TroubleshootList = styled.ul`
  margin-left: 2em;
  list-style-position: outside;
  html[dir="rtl"] & {
    margin-left: 0;
    margin-right: 2em;
    unicode-bidi: plaintext;
  }
`;

export const TroubleshootItem = styled.li`
  &::before {
    content: "•";
    font-weight: ${fonts.tiny.fontWeight};
    color: ${palette.themePrimary};
    display: inline-block;
    width: 1em;
    margin-left: -1em;

    html[dir="rtl"] & {
      margin-left: 0;
      margin-right: -1em;
    }
  }
`;

export const TroubleshootItemText = styled.p`
  display: inline;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  line-height: ${spacing.l2};

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;