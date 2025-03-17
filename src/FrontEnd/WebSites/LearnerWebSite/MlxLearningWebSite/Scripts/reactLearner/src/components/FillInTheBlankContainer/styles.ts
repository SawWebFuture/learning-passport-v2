import styled, { StyledProps } from '../../config/styled-components';
import { QuestionDiv } from '../QuizAssesment/styles';
import { AnswerOptionsPanel } from '../QuizHome/styles';

type QuestionAnswerProps = StyledProps<{ answerType: AnswerType }>;

export enum AnswerType {
  Correct = 'Correct',
  InCorrect = 'InCorrect',
  MissedAnswer = 'MissedAnswer'
}

const setColorStyle = (answerType: AnswerType) => {
  switch (answerType) {
    case AnswerType.Correct:
      return '#107C10';
    case AnswerType.InCorrect:
      return '#C33418;';
    case AnswerType.MissedAnswer:
      return '#107C10';
  }
};

export const FillInTheBlanksContainer = styled.div`
height: auto;
font-family: Segoe;
font-size: 20px;
font-style: normal;
font-weight: 400;
text-align: left;
counter-reset: answer;

${AnswerOptionsPanel}  & {
  position: absolute;
  top: 113px;
  left: 104px;
}
`;

export const FillBlankQuestion = styled.span`
position:relative;
height:auto;
display:inline-block;
margin-bottom: 15px;
`;

export const FillBlankContainer = styled.span`
  position:relative;
  height:auto;
`;

export const FillBlankTextBox = styled.input`
    height:30px;
    background: #FFFFFF;
    border: 1px solid #605E5C;
    box-sizing: border-box;
    border-radius: 2px;
    ${QuestionDiv}  & {
     text-align: center;
    }
`;

export const FillBlankTextBoxContainer = styled.span`
padding-bottom:8px;
border-bottom: 1px solid #605E5C;
vertical-align: text-top;
margin-right:5px;
margin-left: 5px;
`;

export const FillBlankAnswer =styled<{ answerType: AnswerType }, 'span'>('span')`
${QuestionDiv}  & {
  text-align: center;
 }
 padding-bottom:0px;
 border-bottom: 1px solid #605E5C;
 display: inline-block;
 min-width: 111px;
 width: auto;
 margin-right:5px;
margin-left: 5px;
counter-increment: answer;
color: ${(props: QuestionAnswerProps) => setColorStyle(props.answerType)};
::before {
  content: "(" counter(answer, lower-alpha) ")    ";
}
`;