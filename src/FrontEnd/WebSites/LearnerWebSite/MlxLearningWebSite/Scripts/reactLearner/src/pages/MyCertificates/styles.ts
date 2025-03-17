import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, effects, palette } = getTheme();

type CardTitleProps = StyledProps<{ width?: number | string }>;

export const AllCertificatesContainer = styled.div`
  background-color: #E5E5E5;
  position: relative;
  flex-grow: 1;

  @media (min-width: 600px) {
    padding: 24px 8%;
  }

  @media (max-width: 480px) {
    padding: 10px;
  }
`;

export const MyCertificatesPageContainer = styled.div`
  display: flex;
  overflow: auto;
  flex-direction: column;
  flex-grow: 1;
`;

export const CertificatesContentDiv = styled.div`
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
  
  .back-to-course-link {
    color: #000000;
    line-height: 48px;
    font-size: 16px;
    text-decoration: none;
  }

  @media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    overflow : visible;
    min-height : inherit;
  }
`;

export const BackIconStyles = {
  root: {
    margin: '0 16px 0 8%',
    fontSize: 20,
    color: palette.themePrimary
  }
}

export const CertificateHeaderText = styled.h2`
  color: #333;
  font-size: 18px;
  line-height: 24px;
  font-weight: 500;
`;

export const LearningPathContainer = styled.div`
    opacity: 1;
    background: none transparent;
    border: none;
    transition: opacity 200ms ease 0s;
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(360px, 1fr));
    grid-auto-rows: auto;
    gap: 32px;
    margin: 20px 0px;
    @media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
      grid-template-columns: auto;
    }
`;

export const CourseContainer = styled.div`
  opacity: 1;
  background: none transparent;
  border: none;
  transition: opacity 200ms ease 0s;
  display: grid;
  grid-template-columns: repeat(auto-fill,minmax(220px,1fr));
  grid-auto-rows: auto;
  gap: 32px;
  @media (max-width: 480px):{
    gap: 8px;
  }
  margin: 20px 0px;
`;

export const LearningPathCard = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(360px, 1fr));
  grid-auto-rows: auto;
  gap: 16px;
  '@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))':{
    grid-template-columns: auto;
  }
`;

export const CardContainerDiv = styled.div`
  background: #fff;
  box-shadow: ${effects.elevation4};
  display: flex;
  cursor: pointer;
  outline: 1px solid transparent;
  @media (max-width: 480px){
    flex-direction: column;
  };

  &:hover {
    outline: 2px solid #dedede;
  }
`;

export const CardImageDiv = styled.div`
  position: relative;
  width: 100%;
  padding: 25px 0;
  display: flex;
  justify-content: center;
  background-color: #ECECEC;
  overflow: hidden;
  text-align: center;

  @media (min-width: 481px){
    width: 159px;
    height: 55px;
    border-right: 1px solid rgb(222, 222, 222);
    html[dir="rtl"] & {
      border-left: 1px solid rgb(222, 222, 222);
      border-right: 0px;
    }
  };
`;

export const LearningPathPicture = styled.picture`
  position: absolute;
  top: 0;
  right: 0;
  width: 100%;
`;

export const LearningPathImage = styled.img`
  width: 20%;
`;

export const CardInfoDiv = styled.div`
  border-top: 1px solid #dedede;
  padding: 8px 16px 0 16px;
  display: block;

  @media (min-width: 481px){
    display: inline-block;
    border-top: none;
    vertical-align: top;
    width: calc(100% - 160px);
    padding: 4px 0 0 0;
  };
`;

export const LearningPathCardTitle = styled<{ width?: number | string }, 'h3'>('h3')`
  display: block;
  display: -webkit-box;
  max-width: 250px;
  height: 38px;
  margin: 2px;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
  font-size: ${(props: StyledProps<{}>) => props.theme.courseCardFontSize};
  font-weight: ${fonts.large.fontWeight};
  opacity: .83;
  color: ${(props: CardTitleProps) => props.theme.textPrimaryColor};
  text-align: left;
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  };
  padding-top: 3px;
  margin-bottom: 3px;
  line-height: ${(props: StyledProps<{}>) => props.theme.courseCardLineHeight};  
  
  @media (min-width: 481px){
    padding: 0px 6px;
    height: 60px;
    -webkit-line-clamp: 3;
    margin: 0px;
    line-height: 20px;
    font-size: 16px;
  }
`;

export const CourseContainerDiv = styled.div`
background: #fff;
box-shadow: ${effects.elevation4};
display: flex;
cursor: pointer;
outline: 1px solid transparent;
&:hover {
  outline: 2px solid #dedede;
}

@media (min-width: 481px){
  flex-direction: column;
}
`;

export const CourseCard = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  grid-auto-rows: auto;
  grid-gap: 16px;
`;

export const CourseCardImageDiv = styled.div`
  position: relative;
  width: 100%;
  padding: 25px 0;
  display: flex;
  justify-content: center;
  background-color: #ECECEC;
  overflow: hidden;

  @media (max-width: 380px){
    width: 143px;
    height: 50px;
    border-right: 1px solid rgb(222, 222, 222);
    html[dir="rtl"] & {
      border-left: 1px solid rgb(222, 222, 222);
      border-right: 0px;
    }
  };

  @media (min-width: 381px) and (max-width: 479px){
    width: 159px;
    height: 55px;
    border-right: 1px solid rgb(222, 222, 222);
    html[dir="rtl"] & {
      border-left: 1px solid rgb(222, 222, 222);
      border-right: 0px;
    }
  };
`;
