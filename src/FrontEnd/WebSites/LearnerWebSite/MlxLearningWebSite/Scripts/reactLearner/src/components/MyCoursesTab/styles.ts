import { IShimmerStyles } from 'office-ui-fabric-react/lib/Shimmer';
import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, palette } = getTheme();

interface IShimmerWhiteProps {
  _height: number;
}

interface IActiveClassProps {
  active: boolean;
}

export const CourseShimmerStyles: Partial<IShimmerStyles> = {
  dataWrapper: {
    display: 'grid',
    gridTemplateColumns: 'repeat(auto-fill, minmax(216px, 1fr))',
    gridAutoRows: 'auto',
    gridGap: '32px',   
    '@media (max-width: 480px)':{
      gridGap: '8px'
    }
  },
  root: {
    height: 'auto'
  }
};

export const ContentHeader = styled.p`
  padding: 0 4px;
`;

export const CourseCardsShimmerWrapper = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  grid-auto-rows: auto;
  grid-gap: 16px;
`;

export const LearningPathCardsShimmerWrapper = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(360px, 1fr));
  grid-auto-rows: auto;
  grid-gap: 16px;
  @media (max-width : 480px) {
    grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  }
  @media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    grid-template-columns: auto;
  }
`;

export const CategoryList = styled.nav`
  list-style: none;
  margin: 0;
  padding: 0;
  @media (max-width: 480px){
    padding-left: 16px;
    margin-left: -16px;
    margin-right: -16px;
    background: #ffffff;
  }
  @media (max-width: 1024px){
    white-space: nowrap;
    overflow-X: auto;
    -webkit-overflow-scrolling: touch;
    -ms-overflow-style: -ms-autohiding-scrollbar;
    &::-webkit-scrollbar {
      display: none;
    }
  }
`;

export const CategoryLi = styled<IActiveClassProps, 'a'>('a')`
  display: inline-block;
  padding: 8px 14px;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  border: 1.5px solid ${(props: StyledProps<IActiveClassProps>) =>
    props.active ? palette.themeSecondary : palette.blackTranslucent40};
  margin: 10px;
  margin-left:0px;
  color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.white : palette.neutralPrimaryAlt};
  text-decoration: none;
  border-radius: 35px;
  background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : '#e8e8e8'};
  cursor: pointer;
  @media (max-width: 480px) {
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
  } 
`;

export const CategoryLiHeading = styled<IActiveClassProps, 'h3'>('h3')`
  display: inline-block;
  padding: 8px 14px;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  border: 1.5px solid ${(props: StyledProps<IActiveClassProps>) =>
    props.active ? palette.themeSecondary : palette.blackTranslucent40};
  margin: 10px;
  margin-left:0px;
  color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.white : palette.neutralPrimaryAlt};
  text-decoration: none;
  border-radius: 35px;
  background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : '#e8e8e8'};
  cursor: pointer;
  @media (max-width: 480px) {
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
  }
`;

export const FlexColumn = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  background: transparent;
`;

export const ShimmerWhite = styled<IShimmerWhiteProps, 'div'>('div')`
  width: 100%;
  height: ${(props: StyledProps<IShimmerWhiteProps>) => props._height}px;
  background-color: #fff;
`;

export const LearnerDashboardMetrics = styled.div`
 margin-bottom: 16px;
 border: 1px solid rgba(22, 42, 86, 0.15);
 box-sizing: border-box;
 border-radius: 4px;
 background: #FAF9F8;
 height: 68px;
 display: flex;
 @media (max-width: 480px) {
  background: #FFF;
 }
`;

export const ProgressContent = styled.div`
 display: flex;
 flex: 1;
 align-items: center;
 @media (max-width: 767px) {
  display: none;
 }
`;

export const LearnerData = styled.div`
 display: flex;
 @media (max-width: 767px) {
  width: 100%;
 }
`;

export const UserMetric1 = styled.div`
@media (max-width: 767px) {
  width: calc(50% - 26px);
 } 
 margin: 4px 0px;
 padding: 0px 12px;
}
`;

export const UserMetric2 = styled.div`
@media (max-width: 767px) {
  width: calc(50% - 26px);
 } 

 margin: 4px 0px;
 padding: 0px 12px;
 border-left: 2px solid #E1DFDD;
 html[dir="rtl"] & {
  border-right: 2px solid #E1DFDD;
  border-left: 0px;
}
}
`;

export const MyProgressText = styled.h1`
  font-size: 18px;
  font-weight: bold;
  padding: 0 24px;
`;

export const UserMetricValue1 = styled.div`
  display: flex;
  flex-direction: column;
  justify-content: center;
  height: 60px;
  font-size: 18px;
  font-weight: bold;
  float: left;
  margin-right: 10px;
  html[dir="rtl"] & {
    float: right;
    margin-left: 10px;
   }
`;

export const UserMetricValue2 = styled.div`
  font-size: 18px;
  font-weight: bold;
  float: left;
  margin-right: 10px;
  line-height: 56px;
  html[dir="rtl"] & {
    float: right;
    margin-left: 10px;
   }
`;

export const UserMetricTitle = styled.div`
  font-size: 14px;
  line-height: 18px;
  height: 60px;
  max-width: 106px;
  display: flex; 
  align-items: center;
  word-break: break-word;
  &.course-completed {
    overflow: hidden;
    text-overflow: ellipsis;
  }
  @media (min-width: 767px) {
    float: left;
  } 
  @media (max-width: 400px){
  font-size: 11px;
  }
  @media (max-width: 360px){
  font-size: 9px;
  }
`;

export const MobileProgressText = styled.div`
 font-size: 18px; 
 font-weight: bold;
 padding: 0;
 margin: 0px 0px 10px 0px;
 @media (min-width: 801px) {
   display: none;
 }
`;

export const CoursesCompletedValue = styled.div`
  border-bottom: 2px solid grey;
  padding: 0 2px 4px 2px;
  text-align: center;
}`;

export const CoursesEnrolledValue = styled.div`
  padding-top: 2px;
  text-align: center;
}`;

export const LearningPathCardsWrapper = styled.div`
  margin-bottom: 24px;

  @media (max-width: 479px){
    margin : 16px 0;
  }
`;

export const LearningPathShimmerStyles: Partial<IShimmerStyles> = {
  dataWrapper: {
    display: 'grid',
    gridTemplateColumns: 'repeat(auto-fill, minmax(360px, 1fr))',
    gridAutoRows: 'auto',
    gridGap: '32px',   
    '@media (max-width: 480px)':{
      gridGap: '16px',
      gridTemplateColumns: 'repeat(auto-fill, minmax(216px, 1fr))'
    }
  },
  root: {
    height: 'auto'
  }
};

export const FlexContainer = {
  root: {
    display: 'flex'
  }
};