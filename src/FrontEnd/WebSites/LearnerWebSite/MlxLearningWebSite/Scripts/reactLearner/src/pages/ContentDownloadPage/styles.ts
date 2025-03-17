import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import {IPivotStyles, IStyleSet } from '@fluentui/react';

const { fonts, spacing, palette, effects } = getTheme();

interface IPageContentProps {
  marginTop?: number;
}

export const OfflinePivotStyles: Partial<IStyleSet<IPivotStyles>> = {
  root: {
    padding: '8px 9% 0 7%',
    boxShadow: 'none',
    zIndex: 1,
    margin: '0',
    selectors: {
      '@media (max-width: 640px)': {
        padding: '8px 0 0 0'
      }
    }
  },
  link: {
    '@media (max-width: 640px)': {
      width: '50%',
      color: '#919191',
    }
  },
  linkIsSelected: {
    '@media (max-width: 640px)': {
      width: '50%',
      color: '#919191'
    }
  }
};


export const BackIconStyles = {
  root: {
    margin: '0 16px 0 8%',
    fontSize: 20,
    color: palette.themePrimary
  }
}

export const OfflinePageContentDiv = styled.div`
  position: relative;
  height: 100%;
  width: 100%;
  display: flex;
  flex-direction: column;
  flex: 1;
  overflow-y: auto;
  
  .back-to-course-link {
    color: #000000;
    line-height: 48px;
    font-size: 16px;
    text-decoration: none;
    box-shadow: ${effects.elevation16};
  }
`;

export const OfflineContentDiv = styled<IPageContentProps, 'div'>('div')`
  display: flex;
  width: 100%;
  height: 100%;
`;

export const OfflineDownloadWrapperDiv = styled<{isMobile: boolean}, 'div'>('div')`
  display: flex;
  flex-direction: column;
  flex: ${(props) => props.isMobile ? 1 : 2};
  padding: ${(props) => props.isMobile ? '0 8% 0 8%' : '0 1% 0 8%'};
`;

export const DownloadCardDiv = styled.div`
  display: flex;
  flex-wrap: wrap;
`;

export const OfflineContentMessage = styled.div`
  margin-top: 3%;
  margin-bottom: 3%;
`;

export const MessageHeader = styled.p`
  font-family: Segoe UI;
  font-size: 16px;
  line-height: 19px;
  letter-spacing: 0em;
  text-align: center;
  color: #222222;
`;

export const MessageContent = styled.p`
  font-family: Segoe UI;
  font-size: 12px;
  line-height: 14px;
  letter-spacing: 0em;
  text-align: center;  
  color: #666666;
  padding-top: 3px;
`;

export const OfflineDeleteWrapperDiv = styled.div`
  flex: 1;
  background: #E0E0E0;
  height: 100%;
  padding-left: 15px;
  box-shadow: ${effects.elevation4};
`;

export const OfflineHeader = styled.p`
    padding: 20px 15px 20px 0px;
    line-height: 19px;
    letter-spacing: 0em;
    //text-align: left;
    column-span: all;
    font-family: Segoe UI;
    font-size: 16px;
    line-height: 19px;
    color: #222222;

    @media (max-width: 640px){
      display:none;
    }
`;

export const OfflineContainerDiv = styled<{isMobile: boolean | undefined, isDownload: boolean}, 'div'>('div')`
  background: #fff;
  padding: 8px 0px 0 4%;
  cursor: pointer;
  border: 1px solid #DDDDDD;
  vertical-align: top;
  box-shadow: ${effects.elevation4};
  width: ${props => props.isDownload ? '48%' : '90%'};
  margin-bottom: 13px;
  margin-top: 10px;
  margin-right: 8px;
  padding: 0px 0px;
  position: relative;

  @media (max-width: 480px){
    -webkit-column-break-inside: avoid;
    break-inside: avoid;
    width: 100%;
  };

  @media (min-width: 960px){
    width: ${props => props.isDownload ? '48%' : '95%'};;
  }

  @media (min-width: 481px) and (max-width: 959px){
    position: relative;
    display: flex;
    flex-direction: column;
    border: 1px solid #DDDDDD;
    padding: 0px 0px 10px 0px;
    margin: 10px auto 10px auto;
    width: 75%;
  };

  @media (min-width: 721px) and (max-width: 959px){
    width: ${props => props.isDownload ? '75%' : '95%'};
  };
 `;

export const OfflineLessonDiv = styled.div`
  outline: 1px solid transparent;
  padding: 100px 50px;

  @media (min-width: 481px){
    width: 94%;
    height: auto;
    display: block;
    flex-direction: column;
    max-height: auto;
  };

  @media (max-width: 640px){
    width: 95%;
    height: auto;
    display: block;
    flex-direction: column;
  };

  ${OfflineDownloadWrapperDiv} & {
    @media (min-width: 481px){
       padding: 12px 12px 30px 12px;
    }

    @media (max-width: 640px){
      padding: 16px 0px 23px 9px;
    }
  }

  ${OfflineDeleteWrapperDiv}  & {
    @media (min-width: 481px){
      padding: 12px 12px 12px 12px;
    }

    @media (max-width: 640px){
      padding: 12px 12px 0px 12px;
    }
  }

  
`;

export const OfflineCourseTitle = styled.p`
font-size: ${fonts.small.fontSize};
font-weight: ${fonts.large.fontWeight};
font-family: Segoe UI;
color: #666666;
line-height: ${spacing.l2};

html[dir="rtl"] & {
  unicode-bidi: plaintext;
}
& b {
  font-weight: ${fonts.large.fontWeight};
}

@media (min-width: 481px) {
  margin-left:10px;
}

@media (max-width: 640px) {
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.small.fontWeight};
  line-height: ${spacing.l2};
  margin-left:6px;
  padding: 0px 16px 0px 10px;
  font-family: Segoe UI;
}
`;

export const OfflineLessonName = styled.p`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  line-height: 47px;
  border: 1px solid #DDDDDD;
  height: 46px;
  margin-bottom: 10px;
  box-shadow: ${effects.elevation4};
  transform: translateZ(0);
  display: flex;
  position: relative;
  text-overflow: ellipsis;
  overflow: hidden; 
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
  & b {
    font-weight: ${fonts.mediumPlus.fontWeight};
  }

  @media (max-width: 640px) {
    font-size: ${fonts.mediumPlus.fontSize};
    font-weight: ${fonts.mediumPlus.fontWeight};
    line-height: ${spacing.l2};
    padding: 5px 0px 10px 15px;
    margin-bottom: 13px;
    height: fit-content;
  }
`;

export const OfflineLessonContent = styled.div`
height:19px;
width:19px;
border-radius:50%;
background-color: #666666;
line-height:18px;
font-size:12px;
color: white;
text-align: center;
vertical-align: middle;
margin: 15px 5px 0 5px;
box-shadow: ${effects.elevation4};

@media (max-width: 640px){
  margin: 9px 5px 0 5px;
};
`;

export const OfflineLessonNameContent = styled.p`
  margin-top: 4px;
  max-width:76%;
  min-width:76%;
  word-break: break-word;
  display: block;
  line-height: 24px;
`;

export const OfflineCourseName = styled.div`
padding: 0px;
width:100%;
transform: translateZ(0);
border-bottom: 1px solid #DDDDDD;
display: flex;
outline: 1px solid transparent;
height:83px;
margin-top:0px;
box-shadow: ${effects.elevation4};

@media (min-width: 481px){
  width: 100%;
};

@media (max-width: 640px){
  width: 100%;
  border-bottom: 1px solid #DDDDDD;
  margin-bottom: 1px;
  height: fit-content
};
`;

export const OfflineCourseTitleName = styled.div`
font-size: ${fonts.medium.fontSize};
font-weight: ${fonts.mediumPlus.fontWeight};
line-height: 19px;
display: flex;
overflow: hidden;
text-overflow: ellipsis;
display: -webkit-box;
-webkit-line-clamp: 2;
-webkit-box-orient: vertical;
html[dir="rtl"] & {
  unicode-bidi: plaintext;
}
& b {
  font-weight: ${fonts.mediumPlus.fontWeight};
}

@media (min-width: 481px){
  margin-left:10px;
};

@media (max-width: 640px) {
  display:flex;
  font-size: ${fonts.mediumPlus.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  line-height: 19px;
  margin-left: 6px;
  padding: 0px 16px 0px 10px;
}
`; 
export const OfflineCourseLessonName= styled.p`
@media (max-width: 640px) {
  margin-left: 8px;
  margin-bottom: 8px;
  max-width: 76%;
  min-width:76%;
  word-break:break-word;
}
`; 
export const DeleteOfflineContent = styled.p`
@media (min-width: 481px) {
    width: 16px;
    height: 16px;
    font-size: 16px;
    line-height: 47px;
    color: #666666;
    position: absolute;
    right: 18px;
}

@media (max-width: 640px) {
  width: 16px;
  height: 16px;
  font-size: 16px;
  line-height: 19px;
  color: #666666;
  position: absolute;
  right: 18px;
}
`;

export const OfflineCourseImage = styled.img`
    max-width: 32px;
    min-width:32px;
    max-height:32px;
    min-height:32px;
    margin-bottom:8px;
    display: inline-block;
    vertical-align: top;
    float: left;
    border-left: 1px solid #DDDDDD;
  `;

export const CourseContentWrapper = styled.div`
  flex: 1;
`;

export const OfflineLessonFooter = styled.div`
@media (min-width: 481px) {
   position: absolute;
   bottom:0px;
   margin-bottom:10px;
   padding-left: 14px;
   border: none;
   width: 96%;
   border:none;
   box-shadow: none;
}

@media (max-width: 640px) {
  position: absolute;
  bottom:0px;
  margin: 0px;
  padding: 8px 0px 4px 14px;
  margin-bottom:6px;
  border: none;
  width: 100%;
  border:none;
  box-shadow: none;
}
`;

export const iconStyles = { zIndex: 10, icon: { color: 'rgb(51, 51, 51)' } };