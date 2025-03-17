import { getTheme } from '@fluentui/react';
import styled, { StyledProps } from '../../config/styled-components';

const { effects, palette,fonts } = getTheme();

interface LPBackLinkProps {
  topPosition: number;
}

interface IActiveClassProps {
  active: boolean;
}


export const LearningPathContainer = styled.div`
  display: flex;
  width: 100%;
  margin-left: 0;
  flex-direction: column;
`;

export const LearningPathCertificateInfo = styled.div`
  display: flex;
  align-items: center;
  flex: 1;
  margin-left: 15px;
  @media (max-width: 480px) {
    flex-direction: column;
    margin-left: 5px;
    background: #FFF;
  }
`;
export const CertificateImage = styled.img`
  height: 100%;
`;

export const ImageDiv = styled.div`
  display: flex;
  position: relative;
`;
export const DocumentDiv = styled.img`
  height: 55px;
  @media (max-width: 480px) {
    height: 65px;
  }
  width: 90px;
  filter: contrast(${(props: StyledProps<{certificateUrl: string | undefined; completionPercentage: number}>) => (props.certificateUrl && props.completionPercentage === 100) ? '1' : '0.5'})
`;

export const LearningPathPageCertificateDiv = styled.div`
  display: flex;
  align-items: center;
  margin-bottom: 16px;
  border: 1px solid rgba(22, 42, 86, 0.15);
  box-sizing: border-box;
  border-radius: 4px;
  background: #FAF9F8;
  border-radius: 3px;
  width: 100%;
  margin-left: 0;
  .learning-path-certificate-button.is-disabled {
    .ms-Button-icon {
      color: #A3A3A3;
    }
    color: #A3A3A3;
  }
  .learning-path-certificate-button {
    @media (max-width: 480px) {
      height: 32px;
    }
    color: ${palette.themePrimary};
    .ms-Button-icon {
      margin: 0;
      color: ${palette.themePrimary};
    }
  }
  &.my-courses-tab-certificate {
    cursor: pointer;

    .learning-path-certificate-button {
      .ms-Button-icon {
        margin-right: 2px;
      }
    }
    .is-disabled {
      cursor: not-allowed;
    }
  }
  &.is-disabled {
    cursor: not-allowed;
  }
`;

export const LearningPathPageContentDiv = styled.div`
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

export const LearningPathInfoContainer = styled.div`
display: flex;
flex-direction: column;
 margin-bottom: 16px;
 border: 1px solid rgba(22, 42, 86, 0.15);
 box-sizing: border-box;
 border-radius: 4px;
 background: #FAF9F8;
 border-radius: 3px;
 padding: 16px 16px 0 16px;
 width: 100%;
 @media (max-width: 480px) {
  background-color: ${palette.themePrimary};
  margin-bottom: 0px;
  margin-top: -5px;
}
};
`;

export const LearningPathSectionTitle = styled.div`
  font-size: 20px;
  line-height: 24px;
  font-weight: 500;
  color: #333333;
  display: inline-block;
  margin-bottom: 16px;
  max-height: 44px;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
  @media (max-width: 480px) {
    display: none;
  }
`;

export const LearningPathCertificateTitle = styled.div`
  flex-grow: 1;
  font-size: 20px;
  line-height: 30px;
  font-weight: 500;
  color: #333333;
  display: inline-block;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
  @media (max-width: 480px) {
    width: 100%;
    padding-left: 6px;
    margin-top: 2px;
  }
  @media (max-width: 359px) {
    font-size: 16px;
  }
`;

export const LearningPathDescriptionDiv = styled.div`
  flex-grow: 1;
`;

export const LearningPathDescription = styled.p`
  font-size: 16px;
  line-height: 20px;
  display: block;
  display: -webkit-box;
  max-height: 60px;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
  margin-bottom: 12px;
  word-break: break-word;
  @media (max-width: 480px) {
    max-height: fit-content;
    display: -webkit-box;
    -webkit-line-clamp: 3;
    -webkit-box-orient: vertical;
    overflow: hidden;
    color: white;
  }
`;

export const LearningPathCertificateDescription = styled(LearningPathDescription)`
  flex-grow: 1
  @media (max-width: 480px) {
    display: none;
  }
`;

export const LearningPathStats = styled.span`
  font-size: 14px;
  line-height: 16px;
  margin-bottom: 8px;
  color: #292827;
  opacity: 0.85;
  @media (max-width: 480px) {
    color: #ffffff;
    opacity: 1;
    margin-right: 10px;
  }
  
`;

export const LearingPathStatsWrapper = styled.span`
  height: 18px;
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const LearingPathProgressTextWrapper = styled.span`
  float: right;
  @media (max-width: 480px) {
    color: #ffffff;
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    float: left;
  }
`;

export const ProgressBarLabel = styled.div`
  padding: 0 16px;
  margin-bottom: 5px;
  @media (max-width: 480px) {
    padding: 10px 16px;
  }
`;

export const CategoryContainer = styled.div`
  margin-bottom: 16px;
`;

export const LearningPathProgressWrapper = styled.div`
  margin: 8px -16px 0 -16px;
`;


export const CategoryList = styled.nav`
  list-style: none;
  margin: 0;
  padding: 0;
  @media (max-width: 1024px){
    white-space: nowrap;
    overflow-X: auto;
    -webkit-overflow-scrolling: touch;
    -ms-overflow-style: -ms-autohiding-scrollbar;
    &::-webkit-scrollbar {
      display: none;
    }
  }
  @media (max-width: 480px) {
    padding-left: 16px;
    margin-left: -16px;
    margin-right: -16px;
    margin-bottom: 10px;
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
  background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : 'transparent'};
  cursor: pointer;
  @media (max-width: 480px) {
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
    background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : '#e8e8e8'};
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
  background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : 'transparent'};
  cursor: pointer;
  @media (max-width: 480px) {
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
  }
`;

export const BackLinkContainer =  styled<LPBackLinkProps, 'div'>('div')`
  width: 100%;
  box-shadow: ${effects.elevation8};
  z-index: 1;
  @media (max-width: 480px) {
    display: none;
  }
`;

export const LearningPathCategorySectionTitle = styled.div`
  font-size: 20px;
  line-height: 24px;
  font-weight: 500;
  color: #333333;
  display: inline-block;
  margin-bottom: 16px;
  height: 24px;
  width: 100%;
  -webkit-line-clamp: 1;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
  padding-bottom: 6px;
  border-bottom: 1px solid rgb(222, 222, 222);
`;

export const LockIconStyles = {
  root: {
    '&.learning-path-mobile-lock': {
      border: '0px solid',
      borderRadius: 19,
      boxShadow: '0px 1px 8px rgb(0 0 0 / 25%)',
      width: 30,
      height: 30,
      position: 'absolute',
      right: 30,
      bottom: 12,
      background: '#FFFFFF',
      '.ms-Button-icon': {
        fontSize: 15,
      },
      '@media (max-width: 480px)': {
        bottom: 17,
      },
    }
  }
}