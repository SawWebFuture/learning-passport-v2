import * as React from 'react';
import DOMPurify from 'dompurify';
import { WithTranslation, withTranslation, Translation, Trans as Translate } from 'react-i18next';
import { IQuizData, IQuestion, QuizType } from '../../redux/lesson/models';
import { IAnswer, IAssesment, IQuestionSummary, IAssessmentSummary, IOption } from '../../redux/quiz/model';
import {
  Heading,
  AssesmentContent,
  AssesmentImage,
  ScoreText,
  TabContent,
  QuestionSummLi,
  QuestionExplanationLi,
  OptionList,
  QuestionOptionsOl,
  ExplanationUl,
  QuestionOptionsDiv,
  TabScrollforMobileDiv,
  AnswerMainDiv,
  ListItem,
  ListItemExplanation,
  QuestionDiv,
  OptionRow,
  ExplanationRow,
  AnswerIndicator,
  OptionType,
  AssessmentResultIcon,
  TabWrapper,
  QuizAssessmentWrapper,
  QuestionIndex, 
  QuestionPlaceHolder, 
  AssessmentSummaryButtonContainer,
  AssesmentButtonStyles,
  ExplanationTab,
  AlignOptionTextToTheRight,
  AlignOptionTextToTheLeft,
  FillBlankRow,
  FillBlankList,
  FillBlankListItem
} from './styles';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { Pivot, PivotItem, IPivotItemProps } from 'office-ui-fabric-react/lib/Pivot';
import { getRTL } from 'office-ui-fabric-react/lib/Utilities';
import { PrimaryButton } from '@fluentui/react';
import { AssessmentSummaryHelper } from '../../utils/AssessmentSummaryHelper';
import { NavLink } from 'react-router-dom';
import { arrayCompare, QuestionTypes } from '../../utils/QuizHelper';
import FillBlanksCard from '../FillInTheBlankContainer';
import { AppConfig } from '../../config/appConfig';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

const QuizFailImage = require('../../assets/exam-fail.svg');
const QuizSucessImage = require('../../assets/well-done.svg');
const QuizCanDoBetter = require('../../assets/can-do-better.svg');
const QuizCorrectImage = require('../../../../../Courses/images/correct.svg');
const QuizInCorrectImage = require('../../../../../Courses/images/incorrect.svg');
const QuizSkippedImage = require('../../../../../Courses/images/skipped.svg');

interface IProps extends WithTranslation {
  courseId: number;
  lessonId: number;
  quizData: IQuizData;
  answersArray: IAnswer[];
  assessmentSummary: IAssessmentSummary;
  getNextLessonURL: () => string;
  hasMoreLessons: boolean;
  isMobile: boolean;
  setShouldReloadCourseContent: (value: boolean) => void;
}

interface IState {
  assesment: IAssesment;
  selectedTab?: string;
  pivotArray: JSX.Element[];
}

export enum AssessmentResultType {
  'correct' = 'correct',
  'incorrect' = 'incorrect',
  'skipped' = 'skipped'
}

class QuizAssesment extends React.PureComponent<IProps, IState> {

  public state: IState = {
    assesment: {
      percentage: 0,
      correct: [],
      incorrect: [],
      skipped: [],
      passed: false
    },
    pivotArray: [],
  };

  constructor(props: IProps) {
    super(props);
    this._OnTabClick = this._OnTabClick.bind(this);
    this._isCorrectAnswer = this._isCorrectAnswer.bind(this);
    this._isUserAnswer = this._isUserAnswer.bind(this);
    this._ComputeAssesment = this._ComputeAssesment.bind(this);
    this._CreatePivotsArray = this._CreatePivotsArray.bind(this);
    this._RenderAssesmentHeader = this._RenderAssesmentHeader.bind(this);
  }

  public componentDidMount(): void {
    if (this.props.answersArray) {
      const assesment = this._ComputeAssesment(this.props.answersArray);
      const pivotArray = this._CreatePivotsArray(assesment);
      this.setState({
        assesment,
        pivotArray,
        selectedTab: !this.state.selectedTab && pivotArray.length ? pivotArray[0].props.itemKey : this.state.selectedTab
      });
    }
  }

  public componentDidUpdate(prevProps: IProps): void {
    if (this.props.answersArray !== prevProps.answersArray) {
      const assesment = this._ComputeAssesment(this.props.answersArray);
      const pivotArray = this._CreatePivotsArray(assesment);
      this.setState({
        assesment,
        pivotArray,
        selectedTab: !this.state.selectedTab && pivotArray.length ? pivotArray[0].props.itemKey : this.state.selectedTab
      });
    }
    this._SetQuestionContentAnchorTarget();
  }

  public render(): JSX.Element {
    const { selectedTab } = this.state;
    const { t: translate } = this.props;
    return (
      <QuizAssessmentWrapper id="content-for-results">
        <AssesmentContent id="assessment-content">
          {this._RenderAssesmentHeader()}
          {!this.props.quizData.QuizData.IsAnswerCorrectnessHidden && (
            <React.Fragment>
              <TabScrollforMobileDiv>
                <Pivot
                  selectedKey={selectedTab}
                  headersOnly={true}
                  onLinkClick={this._OnTabClick}
                  id="tabs-div"
                >
                  {this.state.pivotArray}
                </Pivot>
              </TabScrollforMobileDiv>
              {this._RenderTabContent(selectedTab as string, translate)}
            </React.Fragment>
          )}
          </AssesmentContent>
              {this.props.isMobile && this._RenderAssessmentSummaryButtons()}
      </QuizAssessmentWrapper>
    );
  }

  private _RenderAssesmentHeader(): JSX.Element {
    const assessmentSummary = this.props.assessmentSummary;
    const passed = assessmentSummary.isCompleted;
    const rawPercentage = assessmentSummary.score ? assessmentSummary.score : this.state.assesment.percentage;
    const percentage = Math.round(rawPercentage * 100) / 100;
    const { quizData, t: translate } = this.props;
    if (quizData.QuizData.QuizType === QuizType.Practice) {
      let heading = 'Assessment_Welldone';
      let image: string;
      if (percentage <= 50) {
        heading = 'Assessment_ConceptsNotClear';
        image = QuizFailImage;
      } else if (percentage <= 75) {
        heading = 'Assessment_YouCanDobetter';
        image = QuizCanDoBetter;
      } else {
        heading = 'Assessment_Welldone';
        image = QuizSucessImage;
      }
      return (
        <React.Fragment>
          <Heading id="assessment-content-heading">{translate(heading) as string}</Heading>
          <ScoreText role="alert" id="assessment-score-text">
            {`${translate('ScoreText') as string} ${percentage}%`}
          </ScoreText>
          <AssesmentImage
            src={image}
            aria-label={quizData.QuizData.QuizType as string}
            alt={translate(quizData.QuizData.QuizType) as string}
          />
        </React.Fragment>
      );
    }
    return (
      <React.Fragment>
        <Heading id="assessment-content-heading">
          {passed ? translate("WellDoneExamPassed") : translate("ExamFailed")}
        </Heading>
        <ScoreText id="assessment-score-text">
          {passed ? `${translate('ScoreText') as string} ${percentage}%`
            : translate("MinPassCriteria", { 0: quizData.QuizData.PassingPercent })}
        </ScoreText>
        <AssesmentImage
          src={passed ? QuizSucessImage : QuizFailImage}
          aria-label={quizData.QuizData.QuizType as string}
          alt={translate(quizData.QuizData.QuizType) as string}
        />
      </React.Fragment>
    );
  }

  private _ComputeAssesment(answers: IAnswer[]): IAssesment {
    const questions = this.props.quizData.Questions;
    // const passPercent = this.props.quizData.QuizData.PassingPercent;
    const answersHidden = this.props.quizData.QuizData.IsAnswerCorrectnessHidden;

    // Compute Assesment object comparing questions and answers
    return questions.reduce((acc: IAssesment, curr: IQuestion, index: number) => {     
      if (!answersHidden) {
        let correctAnswer: number[] = [];
        let userAnswer: string[] = [];
        if(curr.QuestionTypeId === 1 || curr.QuestionTypeId === 2){
          correctAnswer = JSON.parse(curr.Answer).correctAnswers;
        } else if(curr.QuestionTypeId == 3){
           const questionIndex = this.props.answersArray.findIndex(x => x.QuestionId === curr.Id);
           userAnswer.push(this.props.answersArray[questionIndex].Answer);
           correctAnswer.push(JSON.parse(curr.Answer).correctAnswers.map((x: { answers: any; }) => x.answers[0]));
        } else {
          correctAnswer.push(JSON.parse(curr.Answer).correctAnswers);    
        }

        const questionSummary = {
          question: curr,
          userAnswer: answers[index]
        };
      
        if (answers[index]) {
          if(curr.QuestionTypeId !== QuestionTypes.FillInTheBlanksQuestionTypeId){
            if (answers[index].SelectedAnswersIndex === '0') {
              acc.skipped.push(questionSummary);
            } else {
              if (curr.QuestionTypeId !== QuestionTypes.TrueOrFalseQuestionTypeId && arrayCompare(correctAnswer, answers[index].SelectedAnswersIndex.split(',').map(Number))) {
                acc.correct.push(questionSummary);
              } else if(curr.QuestionTypeId === QuestionTypes.TrueOrFalseQuestionTypeId && correctAnswer[0] === JSON.parse(curr.AnswerOptions).answerOptions[parseInt(answers[index].SelectedAnswersIndex, 10)-1]) {
                 acc.correct.push(questionSummary);
              } else {
                acc.incorrect.push(questionSummary);
              }
            }
          } else{
            const correctAnswers = JSON.parse(curr.Answer).correctAnswers;
            const isCorrect = correctAnswers.map((item: any, count: number) => {
               const matchCriterion = JSON.parse(curr.AdditionalInfo).fillBlankInfo[count].matchCriterion;     
               //Checks if all the blanks have been filled by the user for a fill in the blanks question
               return this._isUserAnswerCorrect(item, userAnswer[0] !== AppConfig.skippedAnswer ? userAnswer[0].split(',')[count] : "", matchCriterion);
            });
        
           const _isCorrectAnswer = isCorrect.every((x: boolean) => x === true);
            if(userAnswer[0] === AppConfig.skippedAnswer){
              acc.skipped.push(questionSummary);
            } else if(_isCorrectAnswer){
              acc.correct.push(questionSummary);
            } else {
              acc.incorrect.push(questionSummary);
            }
          }   
        }
      }
      return acc;
    }, {
      percentage: 0,
      correct: [],
      incorrect: [],
      skipped: [],
      passed: false
    });
  }

  private _CreatePivotsArray(assesment: IAssesment): JSX.Element[] {
    const questions = this.props.quizData.Questions;
    const pivotArray: JSX.Element[] = [];
    const { t: translate } = this.props;

    assesment.correct.length > 0 && pivotArray.push(
      <PivotItem
        key="correct"
        itemKey="correct"
        headerText={translate('Correct') as string + ' (' + assesment.correct.length + '/' + questions.length + ')'}
        onRenderItemLink={this._RenderCustomTab}
      />
    );

    assesment.incorrect.length > 0 && pivotArray.push(
      <PivotItem
        key="incorrect"
        itemKey="incorrect"
        headerText={translate('Incorrect') as string + ' (' + assesment.incorrect.length + '/' + questions.length + ')'}
        onRenderItemLink={this._RenderCustomTab}
      />
    );

    assesment.skipped.length > 0 && pivotArray.push(
      <PivotItem
        key="skipped"
        itemKey="skipped"
        headerText={translate('Assessment_Skipped') as string + ' (' + assesment.skipped.length + '/' + questions.length + ')'}
        onRenderItemLink={this._RenderCustomTab}
      />
    );

    return pivotArray;
  }

  /**
   * Renders correct incorect skipped count for each tab
   *
   * @private
   * @memberof QuizAssesment
   */
  private _RenderCustomTab = (props?: IPivotItemProps): JSX.Element | null => {
    if (props) {
      const { t: translate } = this.props;
      let image;
      switch (props.itemKey) {
        case AssessmentResultType.correct:
          image = QuizCorrectImage;
          break;
        case AssessmentResultType.incorrect:
          image = QuizInCorrectImage;
          break;
        case AssessmentResultType.skipped:
          image = QuizSkippedImage;
          break;
      }
      return image && (
        <TabWrapper>
          <AssessmentResultIcon
            src={image}
            alt={translate('Assessment') as string}
            aria-label={translate('Assessment', engTranslateOption)}
          />
          {props.headerText}
        </TabWrapper>
      );
    }
    return null;
  }

  /**
   *
   * @private
   * @memberof QuizAssesment
   * @summary Sets all anchor tags' targets to _blank
   */
  private _SetQuestionContentAnchorTarget(): void {
    const anchorElements = document.querySelectorAll('#question-content a');
    anchorElements.forEach((element: Element) => {
      element.removeAttribute('href');
    });
  }

  /**
   * Renders Content for each tab
   *
   * @private
   * @memberof QuizAssesment
   */
  private _RenderTabContent = (key: string, translateString: WithTranslation["t"] ) => {
    return this.state.assesment[key] && (
      <TabContent id="tab-content">
        {this.state.assesment[key].map((question: IQuestionSummary, index: number) =>
          <QuestionSummLi key={index}>
            <QuestionIndex>
              {`${translateString('Question') as string} ${index + 1}`}
            </QuestionIndex>
            {
              question.question.QuestionTypeId !== 3 ? (
                <QuestionDiv
                dangerouslySetInnerHTML={{
                  __html: `${DOMPurify.sanitize(question.question.QuestionContent)}`
                }}
              />
              ): (               
                  <QuestionDiv>
                        <FillBlanksCard
                            question = {question.question}
                            translate={translateString}
                            textBoxEnabled={false}
                            answersArray={this.props.answersArray}
                          /> 
                  </QuestionDiv>
              )
            }
           
            <QuestionOptionsOl>
               { question.question.QuestionTypeId === 3 ?
                  (
                    JSON.parse(question.question.Answer).correctAnswers.map((answer: any, index: number) => 
                      this._RenderBlankAnswers(answer, index, question)
                    )
                  )              
               : (             
                (question.question.QuestionTypeId !== 4 ? 
                  (JSON.parse(question.question.AnswerOptions)
                  .answerOptions
                  .map((option: IOption, count: number) => this._RenderOptionContent(option.optionName, count, question)))
                  : (JSON.parse(question.question.AnswerOptions)
                  .answerOptions
                  .map((option: string, count: number) => this._RenderOptionContent(option, count, question)))
                 )  
               )
             }
            </QuestionOptionsOl>  
            {question.question.UserAnswerExplanation && this._RenderExplanationTabContent(question)}        
          </QuestionSummLi>      
        )}        
      </TabContent>
    );
  }

    /**
   * Renders Content for each tab
   *
   * @private
   * @memberof QuizAssesment
   */
  private _RenderExplanationTabContent = (question:IQuestionSummary) => {
    const userAnswerExplanation = question.question.QuestionTypeId !== 3 ? JSON.parse(question.question.UserAnswerExplanation).answerExplanations :  JSON.parse(question.question.UserAnswerExplanation).answerExplanations.map((x: { explanation: any; }) => x.explanation);
    const isUserExplanationEmpty = userAnswerExplanation.every((element: string) => element == "");
    return !isUserExplanationEmpty && (
      <ExplanationTab id="explanation-content">      
          <QuestionExplanationLi>
            <Translation>
              {(translate) =>
                <QuestionPlaceHolder>
                     {translate('AnswerExplanation') as string}
                </QuestionPlaceHolder>
              }
            </Translation>
            <ExplanationUl>
              { userAnswerExplanation
                .map((explanation: string, count: number) => (explanation != "" && this._RenderExplanationContent(explanation, count)))
              }
            </ExplanationUl>          
          </QuestionExplanationLi>               
      </ExplanationTab>
    );
  }
  
  /**
   * Renders each option with styling
   *
   * @private
   * @memberof QuizAssesment
   */
  private _RenderOptionContent = (option: string, index: number, question: IQuestionSummary) => {
    const isCorrect = this._isCorrectAnswer(question, index);
    const isUserAnswer = this._isUserAnswer(question, index);
    const isMultiChoice = question.question.QuestionTypeId === 1;
    const optionType =  (isCorrect && !isUserAnswer && isMultiChoice) ? OptionType.MissedAnswer : isCorrect ? OptionType.Correct : isUserAnswer ? OptionType.InCorrect : OptionType.Neutral;
    return (
      <OptionRow optionType={optionType} key={index}>
        <Icon
          styles={getRTL() ? AlignOptionTextToTheRight : AlignOptionTextToTheLeft }
          iconName={isCorrect ? 'Accept' : ''}
        />
        <OptionList>
          <ListItem>
            <QuestionOptionsDiv
              dangerouslySetInnerHTML={{
                __html: DOMPurify.sanitize(option)
              }}
            />                 
          </ListItem>
        </OptionList>
        
        <AnswerMainDiv>
          {isUserAnswer && <AnswerIndicator><Translate i18nKey="Assessment_YourAnswer" /></AnswerIndicator>}
        </AnswerMainDiv>                                     
      </OptionRow>          
    );
  }

   /**
   * Renders each option with styling
   *
   * @private
   * @memberof QuizAssesment
   */
  private _RenderBlankAnswers = (answer: any, index: number, question: IQuestionSummary) => {
    const questionIndex = this.props.answersArray.findIndex(x => x.QuestionId == question.question.Id);
    const userAnswer = this.props.answersArray[questionIndex].Answer.split(',')[index];
    const matchCriterion = JSON.parse(question.question.AdditionalInfo).fillBlankInfo[index].matchCriterion;
    const isCorrect = this._isUserAnswerCorrect(answer, userAnswer, matchCriterion);
    const optionType = (userAnswer === AppConfig.skippedAnswer || userAnswer === undefined) && question.userAnswer.FillBlankAnswers === "" ? OptionType.Correct : isCorrect ? OptionType.Correct : OptionType.InCorrect;
    return (
      <FillBlankRow optionType={optionType}>
        <Icon
          styles={getRTL() ? AlignOptionTextToTheRight : AlignOptionTextToTheLeft }
          iconName={isCorrect ? 'Accept' : ''}
        />
         <FillBlankList>
            <FillBlankListItem>
            <QuestionOptionsDiv
              dangerouslySetInnerHTML={{
                __html: DOMPurify.sanitize(answer.answers[0])
              }}
            />   
            </FillBlankListItem>
         </FillBlankList>
      </FillBlankRow>
    );
  }
  /**
   * Renders each explanation with styling
   *
   * @private
   * @memberof QuizAssesment
   */
   private _RenderExplanationContent = (explanation: string, index: number) => (
     <ExplanationRow key={index}>
       <Icon styles = {getRTL() ? AlignOptionTextToTheRight : AlignOptionTextToTheLeft} />
       <OptionList>
         <ListItemExplanation>
           <QuestionOptionsDiv
             dangerouslySetInnerHTML={{
               __html: DOMPurify.sanitize(explanation)
             }} />
         </ListItemExplanation>
       </OptionList>
     </ExplanationRow>
   )

  /**
   * Returns if the option was selected by the user
   *
   * @private
   * @param {IQuestionSummary} question
   * @param {number} index
   * @returns {boolean}
   * @memberof QuizAssesment
   */
  private _isUserAnswer(question: IQuestionSummary, index: number): boolean {
    if (question.question.QuestionTypeId === QuestionTypes.MultiChoiceQuestionTypeId) {
      const selectedIndex = (question.userAnswer.SelectedAnswersIndex.split(",")).findIndex( value => Number(value) === (index + 1));
      return selectedIndex > -1;
    } else if(question.question.QuestionTypeId === QuestionTypes.TrueOrFalseQuestionTypeId){
       return question.question.AnswerOptions[parseInt(question.userAnswer.SelectedAnswersIndex,10) - 1] === question.question.AnswerOptions[index];
    } else{
      const answer = parseInt(question.userAnswer.SelectedAnswersIndex, 10);
      return (index + 1) === answer;
    }
  }

  /**
   * Returns if option is the corrrect answer
   *
   * @private
   * @param {IQuestionSummary} question
   * @param {number} index
   * @returns {boolean}
   * @memberof QuizAssesment
   */
  private _isCorrectAnswer(question: IQuestionSummary, index: number): boolean {
    if(question.question.QuestionTypeId === QuestionTypes.TrueOrFalseQuestionTypeId){
       return JSON.parse(question.question.Answer).correctAnswers === JSON.parse(question.question.AnswerOptions).answerOptions[index];
    } else {
      const answer: number[] = JSON.parse(question.question.Answer).correctAnswers;
      return answer.indexOf(index + 1) > -1;
    }
  }

   /**
   * Returns if option is the corrrect answer
   *
   * @private
   * @param {IAnswer} answer
   * @param {number} userAnswer
   * @param {number} matchCriterion
   * @returns {boolean}
   * @memberof QuizAssesment
   */
  private _isUserAnswerCorrect(answer: any, userAnswer: string, matchCriterion: number) : boolean{
     const correctAnswer = answer.answers[0];
      if(matchCriterion === 0) {
        return correctAnswer === userAnswer;
      } else {
        const currentCorrectAnswer = correctAnswer.toLowerCase().split(';').map((answer: string) => answer.trim()).filter((ele: string) => ele !== "");
        return currentCorrectAnswer.includes((userAnswer !== "" && userAnswer != undefined) ? userAnswer.trim().toLowerCase(): "");
      }
  }

  /**
   * On Click Handler for the Pivot Tabs
   *
   * @private
   * @param {PivotItem} [item]
   * @param {React.MouseEvent<HTMLElement>} [ev]
   * @memberof QuizAssesment
   */
  private _OnTabClick(item?: PivotItem, ev?: React.MouseEvent<HTMLElement>): void {
    
    if (item && item.props.itemKey && item.props.itemKey !== this.state.selectedTab) {
      this.setState({ selectedTab: item.props.itemKey });
    }
  }

  /**
   * Method to render Assessment summary buttons after completion of exam/quiz
   *
   * @private
   * @returns {JSX.Element}
   * @memberof QuizAssesment
   */
  private _RenderAssessmentSummaryButtons(): JSX.Element {
    const { QuizType: quizType } = this.props.quizData.QuizData;
    const { isCompleted: passed } = this.props.assessmentSummary;
    const { courseId, lessonId, setShouldReloadCourseContent, t: translate } = this.props;
    
    const [buttonText, route] = AssessmentSummaryHelper.GetSummaryButtonDetails(
      this.props.hasMoreLessons,
      this.props.getNextLessonURL,
      passed || false, courseId, lessonId, quizType, 
      setShouldReloadCourseContent);

    return (
      <AssessmentSummaryButtonContainer id="assessment-summary-button">
        <NavLink
          to={route}
          aria-label={translate(buttonText, engTranslateOption)}
          style={{ margin: 'auto' }}
        >
          <PrimaryButton
            text={translate(buttonText) as string}
            name={translate(buttonText) as string}
            styles={AssesmentButtonStyles}
          />
        </NavLink>
      </AssessmentSummaryButtonContainer>
    );
  }
}

export default withTranslation(translateNameSpaces)(QuizAssesment);