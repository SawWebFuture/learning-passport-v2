import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import { ISpinnerStyleProps, ISpinnerStyles } from 'office-ui-fabric-react/lib/Spinner';

const { palette, fonts, spacing } = getTheme();

type QuizActionButtonProps = StyledProps<{ isSubmitButton: boolean }>;
type QuestionIndexProps = StyledProps<{ isMobile: boolean }>;

export const QuizWrapper = styled.div`
  display: --webkit-flex;
  display: flex;
  flex: 1;
  flex-direction: row;
  background: #fafafa;
  width: 100%;
  min-height: 0;
  @media (max-width: 776px) {
    flex-direction: column;
    margin-bottom: 52px;
  }
  @media (max-width: 480px) {
    padding: ${spacing.s1} 0;
    background: #F0F0F0;
  }
`;

export const QuestionCardMobile = styled.fieldset`
  display: block;
  width: calc(100% - 32px);
  height: auto;
  align-items: center;
  border-radius: 4px;
  overflow-y: scroll;
  box-shadow: 0 0 2px 2px rgba(0,0,0,0.06);
  max-width: ${(props: StyledProps<{}>) => props.theme.quizCardMaxWidth};
  margin: 0px auto 16px auto;
  background: #F5F5F5;
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const OptionsLegend = styled.legend`
  display: none;
`;

export const QuestionContainerMobile = styled.div`
  box-sizing: border-box;
  font-size: ${fonts.mediumPlus.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  line-height: ${spacing.l1};
  margin-top: 8px;
  padding: 16px;
  div, span, p {
    font-family: inherit !important;
    font-size: ${fonts.medium.fontSize} !important;
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
  & b {
    font-weight: bold;
  }
  & picture {
    margin: 8px 0;
    max-width: 100%;
    vertical-align: middle;
  }
  & img {
    margin: 8px 0;
    max-width: 100%;
    vertical-align: middle;
  }
  & i {
    font-style: italic;
  }
  & u {
    text-decoration: underline;
  }
  & ul {
    padding-left: 40px;
    list-style: disc;
  }
  & ol {
    padding-left: 40px;
    list-style: decimal;
  }
  & ul img, ol img{
    margin: 0;
  }
`;

export const QuizQuestionPanel = styled.div`
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  justify-content: flex-start;
  overflow: auto;
  height: 100%;
  flex: 0 0 40%;
  padding: 32px;
  box-sizing: border-box;
  background: ${palette.white};
  border-right: 1px solid ${palette.neutralLight};
  html[dir="rtl"] & {
    border-right: none;
    border-left: 1px solid ${palette.neutralLight};
  }
`;

export const AnswerOptionsPanel = styled.fieldset`
  background: #f2f2f2;
  overflow-y: auto;
  flex: 1;
  position: relative;
`;

export const QuestionContainer = styled.div`
  font-size: ${fonts.xxLarge.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  line-height: ${spacing.l1};
  color: #444;
  div, span {
    font-family: inherit !important;
    font-size: ${fonts.xxLarge.fontSize} !important;
    line-height: ${fonts.xxLarge.fontSize};
  }
  margin: 12px 0;
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
  & i {
    font-style: italic;
  }
  & u {
    text-decoration: underline;
  }
  & ul {
    padding-left: 40px;
    list-style: disc;
  }
  & ol {
    padding-left: 40px;
    list-style: decimal;
  }
  html[dir="rtl"] & ul {
    padding-left: 0;
    padding-right: 40px;
  }
  html[dir="rtl"] & ol {
    padding-left: 0;
    padding-right: 40px;
  }
  & b {
    font-weight: bold;
  }
  & picture {
    margin: 8px 0;
    max-width: 100%;
    vertical-align: middle;
  }
  & img {
    margin: 8px 0;
    max-width: 100%;
    vertical-align: middle;
  }
  & ul img, ol img{
    margin: 0;
  }
  & .fillInTheBlanksQuestionLabel {
    font-family: Segoe;
    font-size: 14px;
    font-style: normal;
    font-weight: 400;
    line-height: 19px;
    letter-spacing: 0em;
    text-align: left;
  }
`;

export const QuizCardWrapper = styled.div`
  position: absolute;
  display: block;
  height: 100%;
  text-align: center;
  width: 100%;
  height: 100%;
  overflow-y: auto;
  justify-content: center;
  align-items: center;
`;

export const QuizActionButtonStandard = styled.button`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  align-items: center;
  color: ${palette.themePrimary};
  border: 1px solid ${palette.themePrimary};
  padding: 8px 16px;
  border-radius: 4px;
  margin: 0 8px;

  &:hover {
    color: ${palette.white};
    background: ${palette.themeDarkAlt};
  }

  &:disabled {
    border: 1px solid ${palette.neutralLight};
    background: ${palette.neutralLight};
    color: ${palette.blackTranslucent40};
  }

  & .button-text {
    flex: 1;
    font-size: ${fonts.small.fontSize};
    font-weight: ${fonts.small.fontWeight};
    line-height: ${spacing.s1};
    margin: 0 8px;
  }

  @media (max-width: 776px) {
    margin: 0 8px;
    height: 48px;
    & .button-text {
      font-size: ${fonts.mediumPlus.fontSize};
    }
  }

  @media (max-width: 480px) {
    width: calc(50% - 16px);
  }
`;

export const QuizActionButton = styled<{ isSubmitButton?: boolean }, 'button'>('button')`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  align-items: center;
  background: ${palette.themePrimary};
  color: ${palette.white};
  border: 1px solid ${palette.themePrimary};
  padding: 8px 16px;
  border-radius: 4px;
  margin: 0 32px 0 8px;

  &:hover {
    background: ${palette.themeDarkAlt};
  }

  &:disabled {
    border: 1px solid ${palette.neutralLight};
    background: ${palette.neutralLight};
    color: ${palette.blackTranslucent40};
  }

  & .button-text {
    flex: 1;
    font-size: ${fonts.small.fontSize};
    font-weight: ${fonts.small.fontWeight};
    line-height: ${spacing.s1};
    margin: 0 8px;
    padding: ${(props: QuizActionButtonProps) => props.isSubmitButton && '3px 3px'};
  }

  @media (max-width: 776px) {
    margin: 0 8px;
    height: 48px;
    & .button-text {
      font-size: ${fonts.mediumPlus.fontSize};
    }
  }

  @media (max-width: 480px) {
    width: calc(50% - 16px);
  }
`;

export const QuestionIndex = styled.p`
  ${(props: QuestionIndexProps) => !props.isMobile ? `
    align-self: flex-start;
    margin-top: 16px;
    color: "#666666";
    text-align: center;
  ` : `
    margin: 8px 0px 8px 16px;
    color: #666666;
  `}
  font-size: ${fonts.medium.fontSize};
  margin-bottom: 0px;
  line-height: ${spacing.m};
`;

export const QuizActions = styled.div`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  height: 72px;
  width: 100%;
  border-top: 1px solid ${palette.neutralLight};
  background: ${palette.white};
  flex-direction: row;
  justify-content: flex-end;

  @media (max-width: 776px) {
    height: auto;
    padding: 15px 0;
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 3;
  }
`;

export const QuizSpinnerStyles: IStyleFunctionOrObject<ISpinnerStyleProps, ISpinnerStyles> = {
  root: {
    position: 'absolute',
    left: '50%',
    top: '50%',
    transform: 'translate(-50%, -50%)',
    selectors: {
      'html[dir="rtl"] & ': {
        left: '0',
        right: '50%'
      }
    }
  }
};

export const MultiChoiceLabel = styled.span`
  font-size: ${fonts.medium.fontSize};
  color: ${palette.themePrimary};
  margin: ${(props: StyledProps<{ isMobile: boolean }>) => props.isMobile ? "5px 0px 10px 15px" : "5px 0px 20px"};
`;


export const FillBlankChoiceLabel = styled.span`
font-size: ${fonts.medium.fontSize};
color: ${palette.themePrimary};
margin: ${(props: StyledProps<{ isMobile: boolean }>) => props.isMobile ? "5px 0px 10px 15px" : "5px 0px 20px"};
`;

