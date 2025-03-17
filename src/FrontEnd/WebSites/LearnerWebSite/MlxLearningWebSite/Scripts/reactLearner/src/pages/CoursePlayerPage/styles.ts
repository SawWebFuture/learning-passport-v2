import styled, { StyledProps, css, screenLayoutConstants } from '../../config/styled-components';
import { NavLink } from 'react-router-dom';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IProgressIndicatorStyles } from 'office-ui-fabric-react/lib/ProgressIndicator';
import { IButtonStyles } from 'office-ui-fabric-react/lib/Button';
import { FontIcon, IIconStyles, IModalStyles, getRTL } from '@fluentui/react';

const { palette, fonts, spacing, effects } = getTheme();

interface ICourseListItemProps {
  active: boolean;
  isLocked: boolean;
}

interface IQuizLabelProps {
  isExam: boolean;
  isLocked: boolean;
}

interface ICourseIndicatorProps {
  bgColor: string;
}

interface LessonsPanelProps {
  hide?:boolean;
}

interface ILessonScrollWrapperProps {
  isScormLesson?: boolean;
}

type CourseIndicatorPropsType = StyledProps<ICourseIndicatorProps>;
type CourseListItemPropsType = StyledProps<ICourseListItemProps>;
type QuizLabelPropsType =  StyledProps<IQuizLabelProps>;
type ContentWrapperProps = StyledProps<{ height: string, hide: boolean }>;
type SCOProps = StyledProps<{ isActive: boolean }>;

const getActiveStyling = (props: CourseListItemPropsType) => props.active
  ? `
  @media (min-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    background: #fafafa;
    box-shadow: inset 0 0 4px rgba(0,0,0,0.12);
  }
  ` : `
    background: transparent;
  `;

  export const ProgressStyle: IProgressIndicatorStyles = {
    itemName: {},
    itemDescription: {},
    progressBar: {
      height: 4,
      borderRadius: '0 2px 2px 0',
      '@media (max-width: 480px)': {
        opacity: 0.5,
      }
    },
    progressTrack: {
      height: 4,
      borderRadius: '0 2px 2px 0'
    },
    itemProgress: {
      padding: 0,
      height: 4,
     
      borderRadius: '0 2px 2px 0'
    },
    root: {
      width: '85%',
      borderRadius: '0 2px 2px 0',
    }
  };

const getQuizLabelBgColor = (isFinal: boolean, isLocked: boolean) => (isFinal)
  ? palette.themePrimary
  : (isLocked) ? (palette.neutralSecondaryAlt)
    : palette.themePrimary;

export const SelectedItemMarker = styled.div`
  width:5px;
  height: auto;
  margin-right:0px;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
  display:none;
  }
`;
export const BackButtonWrapper = styled<{}, 'div'>('div')` 
  display:flex;
  background: ${(props: StyledProps<{}>) => props.theme.white};
  color: ${palette.white};
  width:100%;
  padding-bottom:8px;
`;
 export const CourseNameTitle=styled.div`
  text-wrap: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  color:${palette.themePrimary};
  font-size: 16px;
  font-weight: 500;
  line-height: 24px;
  letter-spacing: 0px;
  text-align: left;
 `;
 export const FeedbackContainer=styled.div`
  margin-top:14px;
  color:inherit;
 `;
export const LessonsPanel = styled<LessonsPanelProps, 'div'>('div')`
  display: ${(props: LessonsPanelProps) => props.hide ? 'none' : '-webkit-flex'};
  display: ${(props:  LessonsPanelProps) => props.hide ? 'none' : 'flex'};
  flex-direction: column;
  flex: 1;
  max-width: 360px;
  background: ${palette.white};
  border-right: 1px solid ${palette.neutralLight};

  html[dir="rtl"] & {
    border-right: none;
    border-left: 1px solid ${palette.neutralLight};
  }
`;

export const LessonsPanelContainer = styled<LessonsPanelProps, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  min-width: ${(props) => props.hide ? '0px' : '360px'};
  -webkit-transition: all 400ms; /* Safari */
  transition: all 400ms;
`;

export const StyledLink = styled(NavLink)`
  display: flex;
  text-decoration: inherit;
  color: inherit;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    background: white;
    max-width: 80%;
    min-width: 80%;
  }
  &.active{
    ${SelectedItemMarker}{
      background-color:${palette.themePrimary};
    }
  }
`;

export const CoursePlayerContent = styled.div`
  display: -webkit-flex;
  height: 100%;
  display: flex;
  flex-direction: row;
  overflow: hidden;
  flex: 1;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    background: #ffffff;
    flex-direction: column;
    margin-top: 0px;
  }
  @media screen and (min-device-width: 1024px)
        and (calc(((${window.outerWidth/2})* 1px) - 20px) <= width <= calc((${window.outerWidth/2})* 1px)) {
    overflow: hidden scroll;
  }
  @media screen and (min-device-width: 1024px) 
      and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) { 
    overflow: hidden scroll;
  }
`;

export const LessonPanelHeader = styled<LessonsPanelProps, 'div'>('div')`
  display: ${(props: LessonsPanelProps) => props.hide ? 'none' : '-webkit-flex'};
  display: ${(props) => props.hide ? 'none' : 'flex'};
  flex-direction: row;
  padding: 0 16px;
  min-height: 72px;
  max-width: calc(100% - 32px);
  width: 100%;
  max-height: 72px;
  align-items: center;
  border-bottom: 1px solid ${palette.neutralLight};
  background: ${palette.white};

  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    max-height: auto;
    padding: 0px 8px;
    max-width: 100%;
    box-shadow: 0 3.2px 7.2px 0 rgb(0 0 0 / 13%), 0 0.6px 1.8px 0 rgb(0 0 0 / 11%);
  }

  @media only screen and (max-device-width: ${screenLayoutConstants.Max_Mobile_Width}) and (orientation: landscape) {
    display: none;
  }
`;

export const PanelHeader = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  padding: 0 16px;
  min-height: 72px;
  max-width: calc(100% - 32px);
  max-height: 72px;
  align-items: center;
  background: ${palette.white};

  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    min-height: 48px;
    max-height: auto;
    padding: 8px 16px;
  }

  @media only screen and (max-device-width: ${screenLayoutConstants.Max_Mobile_Width}) and (orientation: landscape) {
    display: none;
  }
`;

const HeadingStyles = css`
  font-size: ${fonts.xLarge.fontSize};
  line-height: ${spacing.l1};
  font-weight: ${fonts.xLarge.fontWeight};
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  justify-content: center;
  text-align: left;
  flex: 1;
  padding-bottom: 2px;
  height: 22px;
  unicode-bidi: plaintext;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    max-height: 30vh;
    
  }
  html[dir="rtl"] & {
    text-align: right;
  }
`;

export const PanelHeading = styled.h2`
  ${HeadingStyles}
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    color: ${palette.themePrimary};
   }
`;
export const PanelLessonHeading = styled.h3`
  display: none;
  ${HeadingStyles}
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
   display: block;
   padding: 10px 20px 10px;
   font-size: 14px;
   font-weight:500;
   line-height: 16px;
  }
`;

export const NavHeading = styled.h2`
  ${HeadingStyles}
`;

export const LessonScrollWrapper = styled<ILessonScrollWrapperProps, 'div'>('div')`
  display: block;
  overflow-y: auto;
  align-items: center;
  height: 100%;
  border-top: 1px solid ${palette.neutralLight};

  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    margin-bottom: ${(props: ILessonScrollWrapperProps)=> props.isScormLesson ? '50px': '10px'};
  }
`;

export const DisplayOrder = styled.p`
 display: none;

  @media (max-width: ${screenLayoutConstants.Max_LowerEnd_Mobile_Width}) {
    display: inline-block;
	margin-left: 5px;
  }
  @media only screen and (max-device-width: ${screenLayoutConstants.Max_Mobile_Width}) and (orientation: landscape) {
    display: none;
  }
`;

export const CourseItemIndicator = styled<ICourseIndicatorProps, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  min-width: 24px;
  min-height: 24px;
  border-radius: 50%;
  background: ${(props: CourseIndicatorPropsType) => props.bgColor};
  color: #fff;
  margin-right: ${(props: CourseIndicatorPropsType) => props.theme.largePadding}px;
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.small.fontWeight};
  align-items: center;
  justify-content: center;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    background: ${(props: CourseIndicatorPropsType) => props.bgColor};
    color: ${palette.themePrimary};
    display: none;
  }

  html[dir="rtl"] & {
    margin-left: ${(props: CourseIndicatorPropsType) => props.theme.largePadding}px;
    margin-right: 0px;
  }
`;


export const CourseItemIcon = styled.div`
  display:none;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    margin-top: 10px;
    display: block;
    margin-right: 10px;
    text-align: center;
  }
`;
export const DownloadActionContainer = styled.div`
  display: block;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    display:none;
  }
`;

export const CourseItemName = styled.p`
  flex: 2 1 0%;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  text-align: left;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  line-height: ${spacing.l1};
  line-height: 21px;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    padding: 10px 0px;
    font-size:${fonts.large.fontSize};
    max-width: calc(100% - 32px);
    min-width: calc(100% - 32px);
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  }
`;
export const CourseLessonItem = styled.p`
  display: none;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
   display:block;
   font-size:10px;
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  }
`;
export const CourseLessonItemPercentage = styled.p`
  display: none;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
   display:block;
   font-size:10px;
   margin: -10px 10px 0px 10px;
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  }
`;
export const CourseLessonItemIndicator = styled.div`
  display: none;
  @media only screen and (max-width: ${screenLayoutConstants.Max_LowerEnd_Mobile_Width}) {
   display:flex;
   margin-top: 5px;
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  }
`;

export const CourseItemImage = styled.img`
  min-height: 51px;
  min-width: 73px;
  max-width: 73px;
  max-height: 51px;
  object-fit: contain;
  object-position: center;
  border-radius: 2px;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
   display:none;
  }
  margin-right: ${(props: StyledProps<{}>) => props.theme.largePadding}px;
  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: ${(props: StyledProps<{}>) => props.theme.largePadding}px;
  }
`;

export const CourseLockedItemImage = styled.img`
  min-height: 51px;
  min-width: 73px;
  max-width: 73px;
  max-height: 51px;
  object-fit: contain;
  object-position: center;
  border-radius: 2px;
  margin-right: ${(props: StyledProps<{}>) => props.theme.largePadding}px;
  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: ${(props: StyledProps<{}>) => props.theme.largePadding}px;
  }
   @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
   display:none;
  }
  opacity:.5;
`;
export const CourseMobileViewIcon = styled.img` 
min-height: 60px;
min-width: 20px;
max-width: 30px;
max-height: 70px;
object-fit: contain;
object-position: center;

`;
export const CourseMobileDownload = styled.img` 
  object-fit: contain;
  object-position: center;
`;

export const LockedWrapper = styled.div`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  justify-content: center;
  position: absolute;
  top: 0;
  right: 0;
  left: 0;
  bottom: 0;
`;

export const CertificateItem = styled.span`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  justify-content: center;
  position: relative;
  color: #000;
  top: 0;
  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    align-items: left;
    justify-content: start;
   }

  `;


  export const CourseCommentButtonStyle = (hide = false,isPwa=false): IButtonStyles => {
    return !hide
      ? {
          root: {
            color: palette.themePrimary,
            selectors: {
              "@media (max-width: 480px)": {
                textAlign: "left",
                width: isPwa ? 'none' : '20%',
                height: isPwa ? 'none' : "100%",
                marginTop: 5
              },
            },
          },
        }
      : {
          root: {
            color: palette.themePrimary,
            selectors: {
              "@media (max-width: 480px)": {
                display: "none",
              },
            },
          },
        };
  };
  export const CourseCommentButtonStyleMobile = (hide = false,isPwa=false,enableDownload=false,isPdfLesson=false,offlineViewSupport=false): IButtonStyles => {
    return !hide
      ? {
          root: {
            color: palette.themePrimary,
            selectors: {
              "@media (max-width: 480px)": {
                textAlign: "left",
                width: isPwa ? 'none' : '20%',
                marginTop: 16,
                marginLeft:((enableDownload && isPdfLesson) || offlineViewSupport) ? "0px" : "32px",
              },
            },
          },
        }
      : {
          root: {
            color: palette.themePrimary,
            selectors: {
              "@media (max-width: 480px)": {
                display: "none",
              },
            },
          },
        };
  };
export const LockedImage = styled.img`
    max-width: 420px;

    @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}),
      (max-height: ${screenLayoutConstants.Max_Mobile_Height}) {
      max-width: 200px;
    }

    @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}),
      (max-height: ${screenLayoutConstants.Max_LowerEnd_Mobile_Height}) {
      display: none;
    }
  `;

export const ExamLockedCard = styled.div`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  flex-direction: column;
  justify-content: center;
  padding: 32px 24px;
  background: ${palette.white};
  box-shadow: 0 0 2px 2px rgba(0,0,0,0.06);
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    margin: 16px;
    padding: 16px 8px;
  }
`;

export const LessonLockedCard = styled.div`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  flex-direction: column;
  justify-content: center;
  padding: 32px 24px;
  background: ${palette.white};
  box-shadow: 0 0 2px 2px rgba(0,0,0,0.06);
  width: 800px;
  z-index:100;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    margin: 16px;
    padding: 16px 8px;
  }
`;

export const BlurLayer = styled.div`
filter: blur(10px);
-webkit-filter: blur(10px);
position:absolute;
background: #000;
height: 100%;
width: 100%;
z-index:99;
opacity:0.3;
`;

export const CourseListItem = styled<ICourseListItemProps, 'div'>('div')`
  display: flex;
  flex: 1;
  padding: 16px;
  align-items: center;
  text-decoration: none;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  background: none;
  border: none;
  ${(props: CourseListItemPropsType) => getActiveStyling(props)}
  cursor: pointer;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
   padding: 0px 0px 0px 8px;
   border-radius: 5px 0px 0px 5px;
   border-left: ${(props: CourseListItemPropsType) =>props.active ? `5px solid ${palette.themePrimary}` : '1px solid  rgba(22, 42, 86, 0.15)'};
  }
  color: ${(props: CourseListItemPropsType) => props.isLocked ? palette.neutralDark : palette.black};
  &:hover {
    @media (min-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    background: #fafafa;
    box-shadow: inset 0 0 2px rgba(0,0,0,0.12);
    }
  }
`;

export const CourseContentWrapper = styled<{ height: string }, 'div'>('div')`
  position: relative;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
  align-items: flex-start;
  background: #fafafa;

  @media only screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    min-height: ${(props: ContentWrapperProps) => props.height};
    max-height: ${(props: ContentWrapperProps) => props.height};
    overflow: hidden;
    align-items: center;
    justify-content: center;
    -webkit-transition: all 400ms; /* Safari */
    transition: all 400ms;
  }

  @media only screen and (min-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    max-width: ${(props: ContentWrapperProps) => props.hide ? 'calc(100%)' : 'calc(100% - 360px)'};
  }

  @media screen and (min-device-width: 1024px) 
      and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    overflow: visible;
  }
`;
export const CourseMaterialContainer = styled.div`
@media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
  display:flex;
  justify-content:space-between;
  margin:5px 16px;
  border-radius:5px;
  max-width:95%;
  box-shadow: 0px 1px 1px rgba(0, 0, 0, 0.14), 0px 2px 1px rgba(0, 0, 0, 0.12), 0px 1px 3px rgba(0, 0, 0, 0.2);
}
`;

export const CommentIconContainer = styled.div`
  margin-top:8px;
  border-top: none;
  border-bottom: none;
  border-radius: 0px 5px 5px 0px;
  margin-bottom:5px;
`
export const CourseContent = styled.div`
  width: 100%;
  position: relative;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: initial;
  height: 100%;
  
  @media only screen and (min-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    flex: 1;
    align-items: flex-start;
    background: #fafafa;
    overflow: auto;
  }
`;

export const CourseItemTypeHeader = styled.div`
  color: ${palette.neutralPrimary};
  font-size: ${fonts.smallPlus.fontSize};
  line-height: 20px;
  font-weight: ${fonts.smallPlus.fontWeight};
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  justify-content: center;
  text-align: left;
  flex: 1;
  padding-bottom: 2px;
  height: 22px;
  unicode-bidi: plaintext;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    max-height: 30vh;
    font-weight: 400;
    line-height: 16px;
    color: #605e5c;
    display: none;
  }
  html[dir="rtl"] & {
    text-align: right;
  }
`;

export const QuizTitleContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
  margin-bottom:12px;
`;

export const ErrorHeading = styled.p`
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
  margin-bottom: 8px;
  line-height: ${spacing.l1};
  color: ${palette.themePrimary};
`;

export const QuizLabel = styled<IQuizLabelProps, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  justify-content: center;
  flex: 0;
  padding: 4px 8px;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
   margin: -10px 0px 0px;
  }
  font-size: ${fonts.small.fontSize};
  margin-top: ${(props: QuizLabelPropsType) => props.theme.smallPadding}px;
  border-radius: 2px;
  color: #fff;
  max-width: ${(props) => props.isExam ? '100' : '120'}px;
  background: ${(props: QuizLabelPropsType) => getQuizLabelBgColor(props.isExam,props.isLocked)};
  line-height: 1.25;
`;

export const ErrorSubHeading = styled.p`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  line-height: ${spacing.l1};
  max-width: 80%;
  text-align: center;
  margin-bottom: 16px;
`;

export const LessonInfoContainer = styled.div`
  /* display: -webkit-flex;
  display: flex; */
  flex-direction: column;
  align-items: flex-start;
  flex: 1;
  min-width: 0;
  margin-left: ${(props: StyledProps<{}>) => props.theme.largePadding}px;
  margin-right: ${(props: StyledProps<{}>) => props.theme.largePadding}px;
  @media only screen and (max-device-width: ${screenLayoutConstants.Max_Mobile_Width}) and (orientation: landscape) {
    display: none;
  }
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    display: flex;
    flex-direction: column-reverse;
  }
`;

export const CertErrorImage = styled.img`
  height: 50%;

  @media (max-width: 481px){
    display: none;
  }

  @media (max-height: 669px){
    display: none;
  }
`;

export const ExamStartCard = styled.div`
  margin: 16px auto;
  display: flex;
  flex-flow: column;
  flex-wrap: nowrap;
  flex-shrink: 1;
  justify-content: center;
  align-items: center;
  min-width: 80%;
  min-height: 70%;
  padding: ${(props: StyledProps<{}>) => props.theme.largePadding * 2}px;
  box-shadow: ${effects.elevation16};
  max-width: ${(props: StyledProps<{}>) => props.theme.quizCardMaxWidth};
  max-height: ${(props: StyledProps<{}>) => props.theme.quizCardMinHeight};
  background: ${palette.white};
  border-radius: 4px;

  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    width: calc(100% - 32px);
    padding: 8px;
    margin: 8px auto;
  }
`;

export const ChatButtonStyles: Partial<IButtonStyles> = {
  root: {
    minWidth: 170
  }
};

export const EPUBContainerDiv = styled.div`
  width: 100%;
  height: 100%;
`;

export const PlayIcon = styled.img`
  position: absolute;
  width: 20px;
  left: 90px;
  @media (max-width: ${screenLayoutConstants.Min_Desktop_Width}) {
    margin-top: 2px;
  }
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    display:none;
  }
`;

export const FeedbackFormContainer = styled.div`
display: flex;
background: white;
justify-content: center;
align-items: center;
padding: 1%;
margin: 3px;
border-width: 1px;
border-style: solid;
border-color: ${palette.themePrimary};
:hover {
  border-style: none;
}
`;

export const FeedbackButtonStyle: Partial<IButtonStyles> = {
  root: {
    background: "white",
    color: palette.themePrimary,
    border: "none",
    width: "100%",
  },
};

export const IconStyle: Partial<IIconStyles> = { root: { fontSize: "16px" } };

export const CourseInfoContainer = styled.div`
  flex-direction: column;
  align-items: flex-start;
  flex: 1;
  min-width: 0;
  margin-right: ${(props: StyledProps<{}>) => props.theme.largePadding}px;
  @media only screen and (max-device-width: ${screenLayoutConstants.Max_Mobile_Width}) and (orientation: landscape) {
    display: none;
  }
`;

export const CertificateSummaryButtonContainer = styled.div`
  display: flex;
  margin: 15px auto;
`;

export const CloseAndExitLink = styled(NavLink)`
  display: flex;
  align-items: center;
  margin-left: 10px;
  font-size: 14px;
  font-weight: 600;
  box-sizing: border-box;
  border: 1px solid ${palette.themePrimary};
  text-decoration: none;
  text-align: center;
  cursor: pointer;
  padding: 0px 16px;
  border-radius: 2px;
  min-width: 80px;
  height: 32px;
  background-color: ${palette.themePrimary};
  color: ${palette.white};
`;

export const CourseDescription = styled.div`
  display: flex;
  justify-content: space-between;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    display: none;
  }
`;

export const closeButtonStyles: Partial<IButtonStyles> = {
  root: {
    color: palette.neutralPrimary,
    marginTop: '4px',
    marginRight: '2px',
  },
  rootHovered: {
    color: palette.neutralDark,
  },
};
export const backButtonStyle: Partial<IButtonStyles> = {
  root: {
    display:'block',
    marginTop: '10px',
    marginRight: '4px',
    marginLeft:'12px',
    color:palette.themePrimary
  },
};

export const modalContainerStyles: Partial<IModalStyles> = {
  main: {
    display: 'flex',
    flexFlow: 'column nowrap',
    maxWidth: '50%'
  }
}

export const ModalHeader = styled.div`
  font-size: 20px;
  font-weight: ${fonts.xLarge};
  flex: 1 1 auto;
  color: ${palette.neutralPrimary};
  display: flex;
  align-items: center;
  text-align: center;
  padding: 12px 12px 14px 24px;
`;

export const ModalHeaderName = styled.div`
  margin: auto;
`;

export const SummaryPDFViewer = styled.div`
 width: 100%;
 height: 100%;
 background: rgba(0, 0, 0, 0.1);
 overflow: auto;
`;

export const ModalBody = styled.div`
  flex: 4 4 auto;
  padding: 10px 24px 24px;
  overflow-y: hidden;
  line-height: 19px;
`;

export const CourseDescriptionLink = styled.button`
  white-space: nowrap;
  color: purple;
  cursor: pointer;
  text-decoration: none;
  border-top: none;
  border-right: none;
  border-left: none;
  border-bottom: 1px solid transparent;
  background: none transparent;
  border-image: initial;
  display: inline;
  font-size: inherit;
  font-weight: 400;
  margin: 0px;
  overflow: inherit;
  padding: 0px;
  text-align: left;
  text-overflow: inherit;
  user-select: text;
  @media only screen and (max-width: 480px){
    width: auto;
  }
  &:hover {
    color: rgb(71, 0, 71);
    text-decoration: underline;
  }
`;

export const DownloadButtonStyles = (setDefaultButtonWidth = false): Partial<IButtonStyles> => {
  const rtl = getRTL();
  return rtl ? 
    {
      root: {
        marginRight: 'auto',
        width: setDefaultButtonWidth ? '14%' : 'auto',
      '@media (max-width: 480px)': {
          display: 'none'
        }

      }
    } : {
      root: {
        marginLeft: 'auto',
        width: setDefaultButtonWidth ? '14%' : 'auto'
      }
    }
};

export const BackToWindowIcon = styled(FontIcon)`
  position: absolute;
  top: 10px;
  right: 15px;
  padding: 10px;
  z-index: 10000;
  background: inherit;
  background-clip: text;
  -webkit-background-clip: text;
  color: transparent;
  mix-blend-mode: difference;
  cursor: pointer;
`;
export const BackButton = styled(FontIcon)`
  display: none;
  position: absolute;
  top: 10px;
  right: 0px;
  left:16px;
  font-size:20px;
  padding: 10px;
  z-index: 10000;
  background: inherit;
  background-clip: text;
  -webkit-background-clip: text;
  color: #ffffff;
  mix-blend-mode: difference;
  cursor: pointer;
  @media (max-width: 480px) {
    display: inline;
  }
`;


export const SCOContainer = styled<{isActive: boolean}, 'div'>('div')`
  display: flex;
  align-items: center;
  border: 1px solid #F5F5F5;
  border-left:none;
  color: #444444;
  padding: 10px 10px 10px 15%;
  cursor: pointer;
  background:  ${(props:SCOProps) => props.isActive ? 'rgba(168, 117, 173, 0.1)': ''};
  font-weight:  ${(props:SCOProps) => props.isActive ? '600': 'inherit'};
`;

export const SCOModule = styled.div`
  color: rgb(139, 63, 147);
  font-size: 14px;
  border: 1px solid rgb(245, 245, 245);
  padding: 10px 10px 10px 15%;
  font-weight: 500;
  cursor: pointer;
`;

// export const ScrollListLessonItemContainer = styled.div`
//   display: flex;
//   flex-direction: row;
// `;

export const CompleteIconStyle: Partial<IIconStyles> = {
  root: {
    '@media (max-width: 480px)': {
      color: palette.white,
    }
  }
};

export const ScrollListLessonItemContainer = styled<
  { isActive: boolean },
  "div"
>("div")`
  display: flex;
  flex-direction: row;
`;

  // @media only screen and (max-width: 480px) {
  //   background: white;
  //   margin: 8px 16px;
	// border-bottom: ${(props: SCOProps) => (!props.isActive ? "1px solid" : "")};
  // }
	// border: ${(props: SCOProps) =>
  //   props.isActive ? `1px solid ${palette.themePrimary}` : ""};
  // }

export const SelectedItemMarkerNew = styled<{isActive: boolean}, 'div'>('div')`
  width:4px;
  height: auto;
  margin-right:0px;
  background-color: ${(props:SCOProps) => props.isActive ? palette.themePrimary: ''};
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    display: none;
  }
`;

export const ScrollListLessonItemContent = styled.div`
  display: flex;
  flex-direction: column;
  width: 100%;
`;

export const ScormLessonNavContainer = styled.div`
  background-color: #fafafa;
`;

export const ScormSCOCompleted = styled.img`
  padding-right: 10px;
`;

export const SCOCompletedContainer = styled.span`
  display: flex;
  width: 25px;
`;

export const NavActionButtonStyles: IButtonStyles = {
  root: {
    margin: '0 15px 0 8px',
    borderRadius: 4,
    selectors: {
      '@media (max-width: ${screenLayoutConstants.Max_Mobile_Width})': {
        margin: '0 8px',
        height: '48px',
      },
      '@media (max-width: 480px)': {
        width: 'calc(50% - 16px)'
      }
    }
  }
};

export const CourseNavigationActions = styled.div`
  display: flex;
  position: relative;
  bottom: 0px;
  align-items: center;
  height: 10%;
  width: 100%;
  border-top: 1px solid ${palette.neutralLight};
  background: ${palette.white};
  flex-direction: row;
  justify-content: flex-end;
  box-shadow: 0px -0.3px 0.9px rgb(0 0 0 / 10%), 0px -1.6px 3.6px rgb(0 0 0 / 13%);
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    display: none;
  }
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    height: auto;
    padding: 10px 0;
    z-index: 3;
  }
  @media screen and (min-device-width: 1024px)
      and (calc(((${window.outerWidth/2})* 1px) - 20px) <= width <= calc((${window.outerWidth/2})* 1px)) {
    position : absolute;
    bottom : 0;
  }
  @media screen and (min-device-width: 1024px) 
      and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    position : absolute;
    bottom : 0;
  }
  }
`;

export const CourseItemsAndActionsMobileContainer = styled.div`
  height: 100%;
  display: flex;
  overflow-y: auto;
  flex-direction: column;
  @media screen and (min-device-width: 1024px)
      and (calc(((${window.outerWidth/2})* 1px) - 20px) <= width <= calc((${window.outerWidth/2})* 1px)) {
    height : auto;
    overflow: initial;
  }
  @media screen and (min-device-width: 1024px) 
      and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    height : auto;
    overflow: initial;
  }
  
`;

export const ActionButtonText = styled.p`
  flex: 1;
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.small.fontWeight};
  line-height: ${spacing.s1};
  margin: 0px 8px;
  @media (max-width: ${screenLayoutConstants.Max_Mobile_Width}) {
    font-size: ${fonts.mediumPlus.fontSize};
  }
`;