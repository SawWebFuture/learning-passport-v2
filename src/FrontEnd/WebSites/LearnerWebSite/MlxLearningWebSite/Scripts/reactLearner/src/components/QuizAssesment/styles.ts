import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IIconStyles } from 'office-ui-fabric-react/lib/Icon';

const { fonts, palette, spacing } = getTheme();

type QuestionOptionProps = StyledProps<{ optionType: OptionType }>;

export enum OptionType {
  Correct = 'Correct',
  InCorrect = 'InCorrect',
  MissedAnswer = 'MissedAnswer',
  Neutral = 'Neutral'
}

const setColorStyle = (option: OptionType) => {
  switch (option) {
    case OptionType.Correct:
      return palette.greenDark;
    case OptionType.InCorrect:
      return palette.redDark;
    case OptionType.MissedAnswer:
      return palette.greenDark;
    case OptionType.Neutral:
      return palette.black;
  }
};

const setBackgroundColorStyle = (option: OptionType) => {
  switch (option) {
    case OptionType.Correct:
      return '#39ce392e';
    case OptionType.InCorrect:
      return '#bd0e2817';   
    case OptionType.MissedAnswer:
      return '#acd7a3';
    case OptionType.Neutral:
      return '';
  }
};

export const Heading = styled.h1`
  margin: 0 auto;
  max-width: 60%;
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  line-height: ${spacing.l2};
  color: ${palette.black};
  @media (max-width: 480px) {
    max-width: 80%;
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
    line-height: ${spacing.l1};
  }
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const QuizAssessmentWrapper = styled.div`
  display: --webkit-flex;
  display: flex;
  flex: 1;
  flex-direction: column;
  overflow-y: auto;
  align-items: center;
  justify-content: flex-start;
  background: #fafafa;
  width: 100%;
  padding: ${spacing.l2} 0;
  @media (max-width: 480px) {
    padding: ${spacing.s1} 0;
  }
`;

export const AssesmentContent = styled.div`
  display: block;
  width: 100%;
  max-width: ${(props: StyledProps<{}>) => props.theme.quizCardMaxWidth};
  text-align: center;
  max-width: 640px;
  align-items: center;
  box-shadow: 0px 2px 4px rgba(0,0,0,0.12);
  padding: 32px 16px;
  background: #fff;
  margin-bottom: 20px;
  
  @media (max-width: 776px) {
    padding: ${spacing.s1};
    width: calc(100% - ${spacing.m});
  }
`;

export const AssesmentImage = styled.img`
  height: 240px;
  margin: ${spacing.m};
  @media (max-width: 480px) {
    height: 120px;
    margin: ${spacing.s2};
  }
`;

export const ScoreText = styled.p`
  color: ${palette.black};
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  line-height: ${spacing.m};
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const TabContent = styled.ol`
  width: 100%;
  padding: ${spacing.l1} 0;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  list-style: none;
  @media (max-width: 480px) {
    padding: ${spacing.s1} 0;
  }
`;

export const ExplanationTab = styled.ul`
  width: 100%;
  padding: 0;
  display: flex;
  flex-direction: column;
  list-style: none;
  margin-top: 32px;
  @media (max-width: 480px) {
    padding: 0;
  }
`;

export const TabWrapper = styled.div`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  flex-direction: row;
`;

export const QuestionSummLi = styled.li`
  flex-direction: row;
  width: 90%;
  margin: 5px auto;
  background: #fafafa;
  border: 1px solid #dedede;
  padding: 20px;

  @media (max-width: 480px) {
    flex-direction: column;
    max-width: calc(100% - 42px);
  }
`;

export const QuestionExplanationLi = styled.li`
  flex-direction: row;
  width:100%;
  margin: 0 auto;
  background: #fffff;
  border: 1px solid #dedede;

  @media (max-width: 480px) {
    flex-direction: column;
    width:100%;
    margin: 0;
  }
`;

export const QuestionDiv = styled.div`
  display: flex;
  position:relative;
  flex-direction: column;
  text-align: left;
  flex: 1;
  font-size: ${fonts.mediumPlus.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  line-height: ${spacing.l1};
  padding: 16px;
  div, span, p {
    font-family: inherit !important;
    font-size: ${fonts.medium.fontSize} !important;
  }
  & b {
    font-weight: ${fonts.tiny.fontWeight};
  }
  & i {
    font-style: italic;
  }
  & u {
    font-style: underline;
  }
  & ul {
    padding-left: 40px;
    list-style: disc;
  }
  & ol {
    padding-left: 40px;
    list-style: decimal;
  }
  & img {
    margin: 8px 0;
    max-width: 100%;
    vertical-align: middle;
  }
  & ul img, ol img{
    margin: 0;
  }
  html[dir="rtl"] & {
    text-align: right;
    border-right: 0px;
    border-left: 1px solid #dedede;
    unicode-bidi: plaintext;
  }
  html[dir="rtl"] & ul {
    padding-left: 0;
    padding-right: 40px;
  } 
  html[dir="rtl"] & ol {
    padding-left: 0;
    padding-right: 40px;
  }
`;

export const QuestionListItem = styled.li`
  unicode-bidi: plaintext;
  text-align: left;
  margin-left: 10;
  html[dir="rtl"] & {
    text-align: right;
    margin-right: 10;
  }
  border: 1px solid #C6C6C6;
`;

export const OptionRow = styled<{ optionType: OptionType }, 'li'>('li')`  
  display: flex;
  flex: 1;
  align-items: center;
  width: calc(100% - 8px);
  flex-direction: row;
  padding: 8px 4px;
  color: ${(props: QuestionOptionProps) => setColorStyle(props.optionType)};
  background-color : ${(props: QuestionOptionProps) => setBackgroundColorStyle(props.optionType)};
`;

export const FillBlankRow = styled<{ optionType: OptionType }, 'li'>('li')`  
  display: flex;
  flex: 1;
  align-items: center;
  width: calc(100% - 8px);
  flex-direction: row;
  padding: 8px 4px;
  color: ${(props: QuestionOptionProps) => setColorStyle(props.optionType)};
  background-color : ${(props: QuestionOptionProps) => setBackgroundColorStyle(props.optionType)};
`;

export const ExplanationRow = styled.li`  
  display: flex;
  flex: 1;
  align-items: center;
  width: calc(100% - 8px);
  flex-direction: row;
  padding: 8px 4px;
`;

export const AnswerMainDiv = styled.div`
  width: 75;
  display: 'flex';
`;

export const OptionList = styled.ul`
  flex: 1;
`;

export const FillBlankList = styled.ul`
  flex: 1;
`;



export const FillBlankListItem = styled.li`
  flex: 1;
  display: flex;
  align-items: center;
  counter-increment: option;
  ::before {
    content: "." counter(option, lower-alpha);
    display: inline-block; 
    width: 1em; 
    margin-right: 0.5em; 
    text-align: right; 
    direction: rtl;
  }
  html[dir="rtl"] &{
    ::before {
      content: counter(option, lower-alpha) ".";
      margin-right: 0;
      margin-left: 0.5em;
      text-align: left;
      direction: rtl;
    }
  }
`;


export const ListItem = styled.li`
  flex: 1;
  display: flex;
  align-items: center;
  counter-increment: option;
  ::before {
    content: "." counter(option, lower-alpha);
    display: inline-block; 
    width: 1em; 
    margin-right: 0.5em; 
    text-align: right; 
    direction: rtl;
  }
  html[dir="rtl"] &{
    ::before {
      content: counter(option, lower-alpha) ".";
      margin-right: 0;
      margin-left: 0.5em;
      text-align: left;
      direction: rtl;
    }
  }
`;

export const ListItemExplanation = styled.li`
  flex: 1;
  display: list-item;
  list-style-type: disc;
  align-items: center;
  ::before {
    display: inline-block; 
    width: 1em; 
    margin-right: 0.5em; 
    text-align: right; 
    direction: rtl;
  }
  html[dir="rtl"] &{
    ::before {
      margin-right: 0;
      margin-left: 0.5em;
      text-align: left;
      direction: rtl;
    }
  }
`;

export const AnswerIndicator = styled.div`
  display: -webkit-flex;
  display: flex;
  font-size: ${fonts.small.fontSize};
  font-weight: ${fonts.small.fontWeight};
  padding-right: 5px;
  justify-content: flex-end;
  html[dir="rtl"] & {
    padding-right: 0px;
    padding-left: 5px;
  }
`;

export const AssessmentResultIcon = styled.img`
  align-items: center;
  height: 16px;
  width: 16px;
  margin-right: 8px;
  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: 8px;
  }
`;

export const QuestionOptionsOl = styled.ol`
  flex: 1;
  counter-reset: option;
  list-style: none;
  text-align: left;
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const ExplanationUl = styled.ul`
  flex: 1;
  padding-left: 10px;
  list-style: none;
  text-align: left;
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const QuestionOptionsDiv = styled.div`
  flex-direction: column;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  line-height: ${spacing.l1};
  align-items: flex-start;
  flex: 1;
  text-align: left;
  html[dir="rtl"] & {
    margin-right: 0px;
    margin-left: 16px;
  }
  margin: 0 0 0 8px;
  & figure {
    display: flex;
    align-items: center;
  }
  & img {    
    max-width: 80px;
    max-height: 80px;
  }
  & figcaption {
    line-height: ${spacing.l1};
    margin: 0 0 0 8px;
  }
  html[dir="rtl"] & {
    margin: 0 8px 0 0;
    text-align: right;
    unicode-bidi: plaintext;
  }
  html[dir="rtl"] & figcaption {
    margin: 0 8px 0 0;
  }
`;

export const QuestionExplanationDiv = styled.div`
   height:auto;
   display:block;
   margin: 40px 0 0 0;
   text-align: left;
   align-items: flex-start;
`;

export const QuestionPlaceHolder = styled.div`
  font-weight: bold;
  margin: 16px 0 16px 20px;
  text-align: left;
  align-items: flex-start;
`;

export const QuestionIndex = styled.div`
  font-weight: bold;
  margin-top: 16px;
`;

export const IconPasedStyles: Partial<IIconStyles> = {
  root: {
    color: palette.green,
    marginRight: 8
  }
};

export const IconFailedStyles: Partial<IIconStyles> = {
  root: {
    color: palette.red,
    marginRight: 8
  }
};

export const TabScrollforMobileDiv = styled.div`
  margin: 0;
  padding: 0;
  @media (max-width: 776px){
    white-space: nowrap;
    overflow-X: auto;
    -webkit-overflow-scrolling: touch;
    -ms-overflow-style: -ms-autohiding-scrollbar;
    &::-webkit-scrollbar {
      display: none;
    }
  }
`;

export const AssessmentSummaryButtonContainer = styled.div`
  display: flex;
  position: fixed;
  bottom: 0px;
  left: 0px;
  right: 0px;
  padding: 8px;
  border-top: 1px solid #eaeaea;
  background: #ffffff;
  z-index: 3;
`;

export const AssesmentButtonStyles = {
  root: {
    fontSize: fonts.mediumPlus.fontSize,
  }
}

export const AlignOptionTextToTheRight = {
   root: { 
    marginRight: 24
  } 
}

export const AlignOptionTextToTheLeft  = {
  root: { 
    marginLeft: 10, 
    marginRight: 17
  } 
}