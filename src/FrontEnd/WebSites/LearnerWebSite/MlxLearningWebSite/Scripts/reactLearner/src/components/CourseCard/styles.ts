import styled, { StyledProps } from '../../config/styled-components';
import { IProgressIndicatorStyles } from 'office-ui-fabric-react/lib/ProgressIndicator';
import { IIconStyles } from 'office-ui-fabric-react/lib/Icon';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, palette, effects } = getTheme();

type CardTitleProps = StyledProps<{ width?: number | string }>;
type CardContainerProps = StyledProps<{ locked?: boolean }>;

export const CardContainerDiv = styled<{ locked?: boolean },'div'>('div')`
  background: #fff;
  box-shadow: ${effects.elevation8};
  cursor: ${(props: CardContainerProps) => props.locked ? 'inital' : 'pointer'};
  outline: 1px solid transparent;
  &:hover {
    outline: 2px solid #dedede;
  }
  @media (max-width: 480px) {
    display: flex;
    flex-flow: row; 
    border-radius: ${effects.roundedCorner4};
    box-shadow: 0px 1px 1px rgba(0, 0, 0, 0.14), 0px 2px 1px rgba(0, 0, 0, 0.12), 0px 1px 3px rgba(0, 0, 0, 0.2);
  }
`;

export const CardImageDiv = styled.div`
  position: relative;
  width: 100%;
  padding-top: 56.25%;
  background-size: cover;
  background-position: top center;
  overflow: hidden;
  @media (max-width: 380px){
    display: inline-block;
    width: 144px;
    height: 81px;
    padding-top: 0px;
    border-right: 1px solid rgb(222, 222, 222);
    html[dir="rtl"] & {
      border-left: 1px solid rgb(222, 222, 222);
      border-right: 0px;
    }
    border-radius: ${effects.roundedCorner4};
    flex: 1;
  };

  @media (min-width: 381px) and (max-width: 479px){
    display: inline-block;
    width: 160px;
    height: 90px;
    flex: 1;
    padding-top: 0px;
    border-right: 1px solid rgb(222, 222, 222);
    border-radius: ${effects.roundedCorner4};
    html[dir="rtl"] & {
      border-left: 1px solid rgb(222, 222, 222);
      border-right: 0px;
    }
  };
`;

export const CoursePicture = styled.picture`
  position: absolute;
  top: 0;
  right: 0;
  width: 100%;
  @media (max-width: 480px){
    height: 100%;
  };
`;

export const CourseImage = styled.img`
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  @media (max-width: 480px){
    height: 100%;
    object-fit: contain;
  };
`;

export const CompleteIconStyle: Partial<IIconStyles> = {
  root: {
    padding: 6,
    background: palette.green,
    color: palette.white,
    position: 'absolute',
    bottom: 8,
    right: 8,
    borderRadius: '50%',
    '@media (max-width: 479px)': {
      display: 'none'
    }
  }
};

export const CourseCardTitle = styled<{ width?: number | string }, 'h3'>('h3')`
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
  margin-bottom: 10px;
  line-height: 1.5em;  
  white-space: nowrap;
  
  @media (max-width: 380px){
    padding: 5px 6px 0px 16px;
    -webkit-line-clamp: 2;
    margin: 0 5px 0 0;
    font-size: 16px;
    height: auto;
  };

 @media (min-width: 381px) and (max-width: 480px){
    padding: 5px 6px 0px 16px;
    -webkit-line-clamp: 3;
    margin: 0 5px 0 0;
    font-size: 16px;
    height: auto;
  }
`;

export const CardInfoDiv =  styled.div`
  border-top: 1px solid #dedede;
  padding: 8px 16px 0 16px;
  display: block;
  
  @media (max-width: 380px){
    border-top: none;
    vertical-align: top;
    width: calc(100% - 144px);
    padding: 4px 0 0 0;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
  };

  @media (min-width: 381px) and (max-width: 479px){
    border-top: none;
    vertical-align: top;
    width: calc(100% - 160px);
    padding: 4px 0 0 0;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
  };
`;

export const PriorityInfoDiv = styled.div`
  border: 1px solid #dedede;
  margin-top: 20px;
  padding: 5px 8px;
  border-radius: 0px 25px 25px 0px;
  color: #ffffff;
  position: absolute;
  top: 0px;
  left: 0px;
  right: auto;
  z-index: 1;
  @media (max-width: 479px){
    margin-top: 10px; 
    font-size: 12px;
  };
  html[dir="rtl"] & {
    right: 0px;
    left: auto;
    border-radius: 25px 0 0 25px;
  };
`;

export const EntityProgressWrapper = styled.div`
  width: 100%;
  padding: 8px 8px 0;
  box-sizing: border-box;
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.small.fontWeight};
  margin-top: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
  height: 25px;
  margin-bottom: 5px;

  @media (max-width: 380px){
    margin-top: 0px;
    padding-left: 16px;
  };
`;

export const CardEntityText = styled.span`
  font-weight: 500;
  float: left;
  html[dir="rtl"] & {
    float: right;
  }
`;

export const ProgressText = styled.span`
  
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
    borderRadius: '0 2px 2px 0',
  }
};

export const CourseImageWebp = styled.source`
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
`;

export const CourseLockIconStyle: Partial<IIconStyles> = {
  root: {
    padding: 6,
    background: '#FAF9F8',
    color: palette.black,
    position: 'absolute',
    bottom: 8,
    right: 8,
    borderRadius: '50%'
  }
};