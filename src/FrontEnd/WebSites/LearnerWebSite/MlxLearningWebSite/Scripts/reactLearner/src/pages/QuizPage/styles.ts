import { IButtonStyles } from 'office-ui-fabric-react/lib/Button';
import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, spacing, palette } = getTheme();
type QuizPanelHeaderProps = StyledProps<{ showSummary: boolean }>;
type QuizContainerProps = StyledProps<{ isMobile: boolean, showSummary: boolean }>;

export const SubmitButtonStyles: Partial<IButtonStyles> = {
  root: {
    marginLeft: 'auto',
    borderRadius: 4,
  },
};

export const QuizContainer = styled.div`
  position: relative;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
  align-items: flex-start;
  background: ${(props: QuizContainerProps) => props.isMobile ? '#F0F0F0' : '#fafafa'};
  overflow: hidden;
  ${(props: QuizContainerProps) => props.showSummary && `
    margin-top: 61px;
  `}
  overflow: ${(props: QuizContainerProps) => props.isMobile ? 'visible' : 'hidden'};
  @media (max-width: 776px) {
    margin-top: 61px;
  }
`;

export const QuizPanelHeader = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  padding: 12px 16px;
  align-items: center;
  justify-content: flex-start;
  height: 36px;
  border-bottom: 1px solid #dedede;
  ${(props: QuizPanelHeaderProps) => props.showSummary && `
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    z-index: 3;
    background: ${palette.white};
  `}
  @media (max-width: 776px) {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    z-index: 3;
    background: ${palette.white};
  }
`;

export const QuizPanelHeading = styled.h2`
  font-size: ${fonts.xLarge.fontSize};
  line-height: ${spacing.l1};
  font-weight: ${fonts.xLarge.fontWeight};
  color: ${palette.themePrimary};
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  text-align: left;
  flex: 1;
  padding-bottom: 2px;
  height: 22px;
  unicode-bidi: plaintext;
  @media (max-width: 480px){
    max-height: 30vh;
  }
  html[dir="rtl"] & {
    text-align: right;
  }
`;