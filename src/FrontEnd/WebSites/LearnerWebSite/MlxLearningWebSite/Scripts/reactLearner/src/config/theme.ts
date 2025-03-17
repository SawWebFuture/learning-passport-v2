import { createGlobalStyle } from './styled-components';
import { CreateCustomPalette } from '../utils/CreateCustomPalette';
import { ITheme, loadTheme } from 'office-ui-fabric-react/lib/Styling';

export const LoadFabricTheme = (color: string): ITheme => {
  return loadTheme({
    palette: CreateCustomPalette(color),
  });
};

export const GetThemeObject = (color: string) => {
  return {
    ...CreateCustomPalette(color),
    lightBorderColor: '#979797',
    textPrimaryColor: '#555555',
    textSecondaryColor: '#777777',
    smallPadding: 4,
    mediumPadding: 8,
    largePadding: 16,
    textHeadingSize: 32,
    cardHeadingText: 21,
    cardSubHeadingText: 15,
    navBarHeight: '56px',
    mobileExpandedNavBar: '104px',
    quizCardMinHeight: '530px',
    quizCardMaxWidth: '640px',
    courseCardFontSize: '18px',
    courseCardLineHeight: '19px',
    customNavbarHeight: '30px',
    customNavbarMobileHeight: '56px',
    customNavbarBackground: '#F5F5F5',
    customNavbarColor: '#666'
  };
};

export const IsMobileView = () => {
  const isLargeScreen = window.matchMedia("(min-width: 520px)");
  if (isLargeScreen.matches) {
    return false;
  } else {
    return true;
  }
}

export const GlobalStyles = createGlobalStyle`
  body {
    margin: 0;
    padding: 0;
  }
`;