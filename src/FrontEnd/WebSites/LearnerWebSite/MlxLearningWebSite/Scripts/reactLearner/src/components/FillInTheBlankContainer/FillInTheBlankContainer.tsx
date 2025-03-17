import DOMPurify from "dompurify";
import * as React from "react";
import { TFunction } from "i18next";
import { AppConfig } from "../../config/appConfig";
import { IQuestion } from "../../redux/lesson/models";
import { IAnswer, IBlankAnswer } from "../../redux/quiz/model";
import { AnswerType, FillBlankAnswer, FillBlankContainer, FillBlankQuestion, FillBlankTextBox, FillBlankTextBoxContainer, FillInTheBlanksContainer } from "./styles";


interface IProps {
  question: IQuestion;
  onUpdateAnswer?: (answer: IAnswer) => void;
  textBoxEnabled: boolean;
  answersArray?: IAnswer[];
  translate: TFunction;
}

interface IState {
  submittedAnswers: IBlankAnswer[];
  blankAnswers: string[];
}

class FillBlanksCard extends React.PureComponent<IProps, IState> {
  constructor(props: IProps) {
    super(props);
    this.state = {
      submittedAnswers: [],
      blankAnswers: []
    };
    this._isCorrectAnswer = this._isCorrectAnswer.bind(this);
  }

  public componentDidMount(): void {
    this.InitializeFillInBlanks();
  }

  public componentDidUpdate(prevProps: IProps): void {
    const { question } = this.props;
    if (prevProps.question.Id !== question.Id) {
      this.InitializeFillInBlanks();
    }
  }

  private InitializeFillInBlanks = (): void => {
    const { question , answersArray } = this.props;
    const questionContent = question.QuestionContent.split('|');
    const contentLength = questionContent.length -1;
    const blankAnswers: string[] = [];
    const initializeBlankAnswers = () => {
      questionContent.map((item, index) => {
        if (index < contentLength) {
          blankAnswers.push('');
        }
      });
    }
    if (answersArray) {
      const fillblankanswers = answersArray[answersArray.findIndex(x => x.QuestionId == this.props.question.Id)].FillBlankAnswers;
      if (fillblankanswers && fillblankanswers.fillBlankUserAnswers) {
        fillblankanswers.fillBlankUserAnswers.forEach((blankAnswer: { answer: string; }) => {
          blankAnswers.push(blankAnswer.answer === AppConfig.skippedAnswer ? '' : blankAnswer.answer);
        });
      }
      else {
        initializeBlankAnswers();
      }
    }
    else {
      initializeBlankAnswers();
    }
    const submittedAnswers = blankAnswers.map((item, index) => {
      return { blankId: (index + 1).toString(), answer: item };
    });
    this.setState({
      submittedAnswers: submittedAnswers,
      blankAnswers: blankAnswers,
    });
  }

  private onUpdateAnswer = (
    e: React.ChangeEvent<HTMLInputElement>,
    blankId: string
  ) => {
    const answerValue = e.target.value;
    const { onUpdateAnswer, question } = this.props;
    this.setState((prevState) => {
      if (prevState.submittedAnswers.every((x) => x.blankId !== blankId)) {
        prevState.submittedAnswers.push({
          blankId: blankId,
          answer: answerValue,
        });
        prevState.blankAnswers.push(answerValue);
      } else {
        const blankIndex = prevState.submittedAnswers.findIndex(
          (x) => x.blankId == blankId
        );
        prevState.submittedAnswers[blankIndex].answer = answerValue;
        prevState.blankAnswers[blankIndex] = answerValue;
      }
      if (onUpdateAnswer) {
        const blankAnswersForUpdate = prevState.blankAnswers.filter(blank => blank !== '');
        const submittedAnswersForUpdate = prevState.submittedAnswers.map(blank => blank.answer == '' ? {answer: AppConfig.skippedAnswer, blankId: blank.blankId }: blank);
        onUpdateAnswer({
          QuestionId: question.Id,
          Answer: blankAnswersForUpdate.length > 0 ? blankAnswersForUpdate.toString() : AppConfig.skippedAnswer,
          FillBlankAnswers: {
            fillBlankUserAnswers: submittedAnswersForUpdate,
          },
          SelectedAnswersIndex: "",
        });
      }
      return {
        submittedAnswers: [...prevState.submittedAnswers],
        blankAnswers: [...prevState.blankAnswers],
      };
    });
  };

  private _isCorrectAnswer(answer: any, userAnswer: string, matchCriterion: number): boolean {
    const correctAnswer = answer.answers[0];
    if(matchCriterion === 0) {
      return correctAnswer === userAnswer;
    } else {
      const currentCorrectAnswer = correctAnswer.toLowerCase().split(';').map((answer: string) => answer.trim()).filter((ele: string) => ele !== "");
      return currentCorrectAnswer.includes((userAnswer !== AppConfig.skippedAnswer && userAnswer !== undefined) ? userAnswer.trim().toLowerCase() : "");
    }
  }

  public render(): JSX.Element {
    const questionContent = this.props.question.QuestionContent.split('|');
    const contentLength = questionContent.length -1;
    const { translate, textBoxEnabled, answersArray } = this.props;
    const answers = answersArray != undefined ? answersArray[answersArray.findIndex(x => x.QuestionId == this.props.question.Id)].Answer.split(',') : [];
    const correctAnswers = !textBoxEnabled ? JSON.parse(this.props.question.Answer).correctAnswers: '';
    const matchCriterion = JSON.parse(this.props.question.AdditionalInfo).fillBlankInfo;
    const { blankAnswers } = this.state;
    return (
      <FillInTheBlanksContainer>
           {
             questionContent.map((item, index) => {
               return (
                 <FillBlankContainer>
                   <FillBlankQuestion
                     dangerouslySetInnerHTML={{
                       __html: item
                     }} />
                     {
                         textBoxEnabled ? (
                         <FillBlankTextBoxContainer>
                           {
                              (index < contentLength &&                 
                                <FillBlankTextBox
                                  key={this.props.question.Id}
                                  onChange={(e) => this.onUpdateAnswer(e, (index + 1).toString())}
                                  disabled={!textBoxEnabled}
                                  placeholder={translate("FillBlankTextBoxContent") as string}
                                  value={blankAnswers[index] ? blankAnswers[index] : ''}
                                />)
                           }                     
                         </FillBlankTextBoxContainer>
                         ):
                         (index < contentLength && 
                        <FillBlankAnswer
                         answerType={answers[0] === AppConfig.skippedAnswer ? AnswerType.MissedAnswer : this._isCorrectAnswer(correctAnswers[index], answers[index] ,matchCriterion[index].matchCriterion) ? AnswerType.Correct : AnswerType.InCorrect }
                         dangerouslySetInnerHTML={{
                           __html: answers[index] !== AppConfig.skippedAnswer ? DOMPurify.sanitize(answers[index]) : ""  as string
                         }}
                         placeholder={translate("FillBlankTextBoxContent") as string} />
                        )
                     }
                 </FillBlankContainer>
               );
             })
           }
      </FillInTheBlanksContainer>
    );
  }
}

export default FillBlanksCard;

