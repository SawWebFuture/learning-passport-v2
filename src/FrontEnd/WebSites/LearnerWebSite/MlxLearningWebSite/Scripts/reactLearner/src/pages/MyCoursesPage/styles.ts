import styled, { StyledProps } from '../../config/styled-components';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import { IPivotStyleProps, IPivotStyles } from 'office-ui-fabric-react/lib/Pivot';
import { ICommandBarStyleProps, ICommandBarStyles} from 'office-ui-fabric-react/lib/CommandBar';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';


const paletteTheme = GetThemeObject(AppConfig.colorTheme);
const { fonts, spacing } = getTheme();

export const GridCard = styled.div`
  position: relative;
  float: left;
  outline: none;
  margin: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
`;

export const CourseCardTag = styled.p`
  font-size: ${fonts.smallPlus.fontSize};
  font-weight: ${fonts.smallPlus.fontWeight};
  line-height: ${spacing.s2};
  color: ${(props: StyledProps<{}>) => props.theme.textSecondaryColor};
  margin-bottom: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
`;

export const CourseCardTitle = styled.p`
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
  line-height: ${spacing.l1};
  color: ${(props: StyledProps<{}>) => props.theme.textPrimaryColor};
`;

export const CoursePivotStyles = (isMobile: boolean): IStyleFunctionOrObject<IPivotStyleProps, IPivotStyles> => {
  return {
    root: {
      ...(isMobile ? {
        background: paletteTheme.themePrimary,
      '.ms-Pivot-link': {
        color: paletteTheme.white,
        opacity: 0.5,
        '@media (max-width: 480px)': {
          width: '50%',
          marginRight: '-8px',
          marginLeft: '-8px',
          paddingLeft: 0,
        }
      },
      '.ms-Pivot-link:focus': {
        color: paletteTheme.white,
        background: paletteTheme.themePrimary,
        opacity: 1
      },
      '.is-selected': {
        color: paletteTheme.white,
        opacity: 1
      },
      '.is-selected::before': {
        'background-color': paletteTheme.white
      },
      } : {}),
      padding: '8px 9% 0 8%',
      boxShadow: '0 0 6px 2px rgba(0,0,0,.12)',
      zIndex: 1,
      selectors: {
        '@media (max-width: 480px)': {
          padding: '8px 0 0 0',
          display: 'flex',
          '.ms-Pivot-link': {
            flex: 1
          }
        }
      }
    },
    linkContent: {
      textTransform: 'capitalize'
    }
  }
};

export const CommandBarStyles=(currentPageName: string | undefined,showCoursePagePanel:boolean): IStyleFunctionOrObject<ICommandBarStyleProps, ICommandBarStyles> => {
 return { 
  root: {
    display: 'none',
    selectors: {
      '@media (max-width: 480px)': {
        display: 'flex',
        minHeight: 50,
        padding: 0,
        borderTop: '1px solid #e5e5e5'
      }
    },
    '.ms-Button':{
    '&:active':{
      backgroundColor: '#FFFFFF'
      
    }},
    '#learner-home-button':{
    '.ms-Button-icon':{
      color:  currentPageName==='Home' && !showCoursePagePanel ? paletteTheme.themePrimary : '#6E6E6E',
    },
    '.ms-Button-label':{
      color:  currentPageName==='Home'  && !showCoursePagePanel ? paletteTheme.themePrimary : '#6E6E6E',
    }
    },
    '#learner-Search-button':{
      '.ms-Button-icon':{
        color:  currentPageName==='Search'  && !showCoursePagePanel ? paletteTheme.themePrimary : '#6E6E6E',
      },
      '.ms-Button-label':{
        color:  currentPageName==='Search'  && !showCoursePagePanel ? paletteTheme.themePrimary : '#6E6E6E',
      }
      },
      '#learner-course-library-button':{
        '.ms-Button-icon':{
          color:  currentPageName==='Library'  && !showCoursePagePanel ? paletteTheme.themePrimary : '#6E6E6E',
        },
        '.ms-Button-label':{
          color:  currentPageName==='Library'  && !showCoursePagePanel ? paletteTheme.themePrimary : '#6E6E6E',
        }
        },
    '.ms-OverflowSet': {
      'align-items': 'center'
    },
    '.ms-OverflowSet-item': {
      flex: 1,
      height: '100%',
      '.ms-CommandBarItem-link': {
        width: '100%',
        backgroundColor: '#ffffff !important'
      },
      '.ms-Button-flexContainer': {
        'flex-direction': 'column'
      },
      '.ms-Button-label': {
        fontSize: 12
      },
      '.ms-Button-icon': {
        margin: '5px 4px'
      }
    }
  }
}
};

export const MyPageContentDiv = styled.div`
  position: relative;
  overflow: hidden;
  height: auto;
  width: 100%;
  display: flex;
  flex-direction: column;
  min-height: calc(100% - 104px);
  flex: 1;
  @media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    overflow : visible;
    min-height : inherit;
  }
`;
