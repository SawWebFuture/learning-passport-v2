import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';

const { fonts, spacing } = getTheme();
const palette = GetThemeObject(AppConfig.colorTheme);

export const EmptyStateContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
  flex: 1;
  justify-content: center;
`;

export const EmptyCertContainer = styled.div`
  position: absolute;
  top: 0;
  bottom: 0;
  left: 0;
  right: 0;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
  flex: 1;
  justify-content: center;
`;

export const ErrorHeading = styled.h6`
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
  margin-bottom: 8px;
  color: ${palette.themePrimary};
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const ErrorSubHeading = styled.p`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  text-align: center;
  margin: 0px 40px 16px 40px;
  line-height: ${spacing.m};

  a {
    color: ${palette.themePrimary};
    text-decoration: none;
    font-weight: ${fonts.medium.fontWeight};
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const EmptyStateImage = styled.img`
  max-width: 40%;
  justify-content: center;
  align-items: center;
  @media screen and (max-width: 425px){
    max-width: 70%;
  }
`;