import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';

const { fonts, spacing } = getTheme();
const palette = GetThemeObject(AppConfig.colorTheme);

export const ExceptionBoundaryDiv = styled.div`
	display: flex;
	flex-direction: column;
	align-items: center;
	flex: 1;
	justify-content: center;
`;

export const ExceptionBoundaryImage = styled.img`
  max-width: 40%;
  justify-content: center;
  align-items: center;
  @media screen and (max-width: 425px){
    max-width: 70%;
  }
`;

export const ExceptionBoundaryHeading = styled.h1`
  font-size: ${fonts.xLarge.fontSize};
  font-weight: 400;
	line-height: ${spacing.l1};
	text-align: center;
  margin: 10px;
  color: ${palette.themePrimary};
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const ExceptionBoundarySubHeading = styled.p`
  font-size: ${fonts.smallPlus.fontSize};
  text-align: center;
  margin-bottom: 16px;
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