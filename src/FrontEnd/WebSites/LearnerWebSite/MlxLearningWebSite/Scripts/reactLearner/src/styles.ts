import styled, { StyledProps, css } from './config/styled-components';
import { IButtonStyles } from 'office-ui-fabric-react/lib/Button';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import { ISpinnerStyleProps, ISpinnerStyles } from 'office-ui-fabric-react/lib/components/Spinner';

const { palette, fonts, spacing } = getTheme();

interface IPageContentProps {
  scroll: boolean;
  marginTop?: number;
}

interface IEmptyStateWrapperProps {
  position?: string;
  bottom?: string | number;
  top?: string | number;
}

interface IShimmerWhiteProps {
  _height: number;
}


type PageContentStyles = StyledProps<IPageContentProps>;
type EmptyStateWrapperProps = StyledProps<IEmptyStateWrapperProps>;
type ContainerProps = StyledProps<{ direction: 'row' | 'column' }>;
type ContentHeaderProps = StyledProps<{ isCourseTab?: boolean }>;

export const Container = styled<{ direction: 'row' | 'column' }, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  flex: 1;
  flex-direction: ${(props: ContainerProps) => props.direction};
  padding: 0 ${(props: ContainerProps) => props.theme.mediumPadding}px;

  @media (min-width: 1281px) {
    max-width: 1170px;
  }

  @media (min-width: 768px) and (max-width: 1024px) {
    max-width: 960px;
  }

  @media (min-width: 481px) and (max-width: 767px) {
    max-wdith: 500px;
  }

  @media (min-width: 320px) and (max-width: 480px) {
    max-wdith: 420px;
  }
`;

export const SpacerDiv = styled.div`
  flex: 1;
`;

export const PageHeaderDiv = styled.div`
  display: flex;
  display: -webkit-flex;
  flex-direction: column;
  background: #ffffff;
`;

export const PageDiv = styled<{ disableScroll?: boolean},'div'>('div')`
  position: absolute;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  top: 0;
  bottom: 0;
  right: 0;
  left: 0;
  overflow: hidden;
  &.flow-scroll { 
    @media screen and (min-device-width: 1024px) 
        and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
      overflow : ${(props) => props.disableScroll ? 'hidden' : 'hidden auto'};
    }
  }
`;

export const PageContentDiv = styled<IPageContentProps, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  flex: 1;
  height: 100vh;
  flex-direction: column;
  overflow-y: auto;
  overflow-x: ${(props: PageContentStyles) => props.scroll ? 'auto' : 'hidden'};
  margin-top: ${(props: PageContentStyles) => props.marginTop ? props.marginTop + 'px' : '0px'};
  @media (max-width: 480px) {
    background-color: #FFFFFF;
  }
  @media screen and (min-device-width: 1024px) 
      and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    overflow : inherit;
    height : auto
  }
`;

export const FlexWrapperDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  flex: 1;
`;

export const ContentWrapperDiv = styled.div`
  flex: 1;
  margin: 16px;

  @media (min-width: 600px) {
    margin: 24px 8%;
  }
`;

export const ContentSubHeading = styled.h3`
  color: ${(props: StyledProps<{}>) => props.theme.textPrimaryColor};
  padding: 8px 16px 16px;
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
  line-height: ${spacing.l1};
  @media (max-width: 480px) {
    padding: 24px 0;
  }
`;

export const ContentHeaderDiv = styled.div`
  grid-column: 1 / -1;
  width: 100%;
  padding: 16px 0px;
  flex-direction: row;
  @media (max-width: 480px) {
    padding: 0px;
  }
`;

const ContentHeadingStyles = css`
  width: 100%;
  padding: 16px 0px;
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  display: flex;
  flex-direction : row;
  align-items: flex-start;  
  @media (max-width: 480px){
    padding: 0px;
  }
`;

export const ContentHeading = styled.h2`
  ${ContentHeadingStyles}
`;

export const CompleteCourseContentHeading = styled.h2`
  ${ContentHeadingStyles}
`;

export const ContentHeader = styled<{ isCourseTab?: boolean },'p'>('p')`
  padding: 0 4px;
  @media (max-width: 480px) {
    display: ${(props: ContentHeaderProps) => props.isCourseTab ? 'flex' : 'none'};
    padding : ${(props: ContentHeaderProps) => props.isCourseTab ? '16px 0px' : '0px'}
  }
`;

export const Heading = styled.h1`
  font-size: ${(props: StyledProps<{}>) => props.theme.textHeadingSize}px;
  font-weight: 600;
  margin: 20px 0 40px;
`;

export const ContentFooter = styled.footer`
  background-color: ${palette.neutralSecondary};
  padding: 10px;
  margin-top: 10px;
`;

export const ContentFooterContainerDiv = styled.div`
  padding-left: 20px;
  padding-right: 20px;
`;

export const ContentFooterSpan = styled.span`
  float: left;
`;

export const ContentFooterDiv = styled.div`
  float: right;
`;

export const ContentFooterText = styled.h2`
  color: ${palette.white};
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  line-height: ${spacing.m};
`;

export const ContentFooterLinkText = styled.a`
  color: ${palette.white};
  font-size: ${fonts.medium.font};
  font-weight: ${fonts.medium.fontWeight};
  line-height: ${spacing.m};
  text-decoration: none;
`;

export const ShimmerWrapper = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  background: transparent;
`;

export const ShimmerRowWrapper = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  align-items: center;
  flex-wrap: wrap;
  background: transparent;
`;

export const ShimmerWhite = styled<IShimmerWhiteProps, 'div'>('div')`
  width: 100%;
  height: ${(props: StyledProps<IShimmerWhiteProps>) => props._height}px;
  background-color: #fff;
`;

export const ShimmerGrey = styled<IShimmerWhiteProps, 'div'>('div')`
  width: 100%;
  height: ${(props: StyledProps<IShimmerWhiteProps>) => props._height}px;
  background-color: #E5E5E5;
`;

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

export const ErrorHeading = styled.p`
  font-size: ${fonts.smallPlus.fontSize};
  font-weight: ${fonts.smallPlus.fontWeight};
  margin-bottom: 8px;
  color: ${palette.themePrimary};
  line-height: ${spacing.s2};
  html[dir="rtl"] & {
    unicode-bidi: plaintext
  }
`;

export const ErrorSubHeading = styled.p`
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.small.fontWeight};
  max-width: 80%;
  text-align: center;
  margin-bottom: 16px;
  line-height: ${spacing.s1};
  html[dir="rtl"] & {
    unicode-bidi: plaintext
  }
`;

export const CertErrorImage = styled.img`
  @media screen and (max-width: 425px){
    width: 100%;
    height: 100%;
  }
  @media screen and (min-width: 426px){
    width: 25%;
    height: 25%;
    justify-content: center;
    align-items: center;
  }
`;

export const PanelHeader1 =styled.div`
display: -webkit-flex;
display: flex
flex-direction: row;
padding: 14px 8px;
align-items: center;
justify-content: space-between;
height: 40px;
margin-bottom: -1px;
border-bottom: 1px solid #dedede;
background:  ${(props: StyledProps<{}>) => props.theme.themePrimary};
@media screen and (max-width: 480px){
  display: none;
}
`;

export const PanelHeader =styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  padding: 14px 8px;
  align-items: center;
  justify-content: space-between;
  height: 40px;
  margin-bottom: -1px;
  border-bottom: 1px solid #dedede;
  background:  ${(props: StyledProps<{}>) => props.theme.themePrimary};
`;

export const IconButtonChromeClose: IButtonStyles = {
  icon: {
    fontSize: fonts.xLarge.fontSize,
    fontWeight: fonts.smallPlus.fontWeight,
    color: palette.white,
    alignSelf: 'flex-start'
  },
  flexContainer: {
    height: 'auto'
  }
};

export const EmptyStateWrapper = styled<IEmptyStateWrapperProps, 'div'>('div')`
  position: ${(props: EmptyStateWrapperProps) => props.position ? props.position : 'absolute'};
  top: ${(props: EmptyStateWrapperProps) => props.top ? props.top : 'auto'};
  right: 0;
  left: 0;
  bottom: ${(props: EmptyStateWrapperProps) => props.bottom ? props.bottom : 'auto'};
  display: -webkit-flex;
  display: flex;
  align-items: center;
  justify-content: center;
`;

export const SpinnerStyles: IStyleFunctionOrObject<ISpinnerStyleProps, ISpinnerStyles> = {
  root: {
    position: 'absolute',
    left: '50%',
    top: '50%',
    transform: 'translate(-50%, -50%)'
  }
};

export const CategoryTitle = styled.h2`
  grid-column: 1 / -1;
  font-size: ${fonts.xLarge.fontSize};
  line-height: ${spacing.l1};
  font-weight: ${fonts.xxLarge.fontWeight};
  padding: 24px 16px;
  color: ${(props: StyledProps<{}>) => props.theme.textPrimaryColor};
`;

export const CourseGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(216px, 1fr));
  grid-auto-rows: auto;
  grid-gap: 32px;
  padding: 8px;  
  @media (max-width: 480px){
    grid-gap: 16px;
  }
`;

export const CardsShimmerWrapper = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  grid-auto-rows: auto;
  grid-gap: 16px;
`;

export const DocumentDiv = styled.img`
  height: 55px;
  @media (max-width: 480px) {
    height: 65px;
  }
  width: 90px;
  filter: contrast(1)
`;

export const FlexCenterDiv = styled.div`
display: flex;
justify-content: center;
align-items: center;
width:100%;
&.color-back-ground{
  background:grey;
}
&.disabled-photo{
  pointer-events:none;
}
`;