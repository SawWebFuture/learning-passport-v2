import * as React from 'react';
import { isEmpty } from 'lodash';
import { Translation, Trans as Translate } from 'react-i18next';
import { IAppState } from '../../redux/models';
import { IQuizState, IAnswer } from '../../redux/quiz/model';
import { connect } from 'react-redux';
import { Dispatch } from 'redux';
import { UpdateQuizAnswers, SetQuizDate } from '../../redux/quiz/actions';
import { IQuestion, ICourseItem, IQuizItem, IQuizData } from '../../redux/lesson/models';
import {
  OptionsLegend,
  QuizCardWrapper,
  QuizSpinnerStyles,
  QuizWrapper,
  QuestionIndex,
  QuizActions,
  QuizActionButtonStandard,
  QuizActionButton,
  QuizQuestionPanel,
  AnswerOptionsPanel,
  QuestionContainer,
  QuestionCardMobile,
  QuestionContainerMobile,
  MultiChoiceLabel,
  FillBlankChoiceLabel,
} from './styles';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import QuizAssesment from '../QuizAssesment';
import OptionsContainer from '../OptionsContainer';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { GetCourseContentRequest } from '../../redux/lesson/actions';
import EmptyStateNotification from '../EmptyStateNotification';
import { toastHelper } from '../../utils/toastHelper';
import { INotificationType } from '../AppNotification/AppNotification';
import { EmptyStateWrapper } from '../../styles';
import { getRTL } from 'office-ui-fabric-react/lib/Utilities';
import QuizImageHelper from '../../utils/QuizImageHelper';
import { QuestionTypes } from "../../utils/QuizHelper";
import { GetAppRuntimeContext } from '../../utils/AppRuntimeContextHelper';
import { AppRuntimeContext } from '../../redux/ui/models';
import { AppConfig } from '../../config/appConfig';
import FillBlanksCard from '../FillInTheBlankContainer';
import { translateNameSpaces } from '../../utils/TranslationsHelper';

const FAIL_TO_LOAD_FILE = require('../../assets/fail_to_load_file.svg');

interface IProps {
  dispatch: Dispatch;
  quizId: string;
  quizState: IQuizState;
  loadingCourse: boolean;
  courseId: number;
  courseItemId: number;
  lessonsMap: {
    [key: string]: ICourseItem;
  };
  notCertifiedCourse: boolean;
  isMobile: boolean;
  _SubmitQuiz: () => void;
  getNextLessonURL: () => string;
  hasMoreLessons: boolean;
  setShouldReloadCourseContent: (value: boolean) => void;
}

interface IState {
  activeQuestion: number;
  questions: IQuestion[];
}

const LoadingView: React.SFC<{ translateKey: string }> = (props: { translateKey: string }) => (
  <Translation>
      {(translate) =>
        <QuizCardWrapper>
          <Spinner
            styles={QuizSpinnerStyles}
            label={translate(props.translateKey) as string}
            size={SpinnerSize.large}
          />
        </QuizCardWrapper>
      }
  </Translation>
);

class QuizHome extends React.Component<IProps, IState> {
  public state: IState = {
    activeQuestion: 0,
    questions: []
    };

  public constructor(props: IProps) {
    super(props);
    this._OnOptionChanged = this._OnOptionChanged.bind(this);
    this._onAnswerUpdated = this._onAnswerUpdated.bind(this);
    this._AllQuestionAnswered = this._AllQuestionAnswered.bind(this);
    this._NextQuestion = this._NextQuestion.bind(this);
    this._PrevQuestion = this._PrevQuestion.bind(this);
    this._CheckingForAPIErrors = this._CheckingForAPIErrors.bind(this);
    this._RenderMobileLayout = this._RenderMobileLayout.bind(this);
    this._RenderDesktopLayout = this._RenderDesktopLayout.bind(this);
  }

  public componentDidMount(): void {
    const { courseId, courseItemId, lessonsMap } = this.props;
    if (courseId && courseItemId && lessonsMap) {
      const quizItem = lessonsMap[courseItemId] as IQuizItem;
      quizItem
        ? this._IntializeQuiz(quizItem.Data)
        : this.props.dispatch(GetCourseContentRequest.create({ courseId: courseId }));
    }
  }

  public componentDidUpdate(prevProps: IProps): void {
    // Parse Quiz Data to Answer Array on reuqest response
    const { courseItemId, courseId } = this.props;
    const prevItem = prevProps.lessonsMap[courseItemId] as IQuizItem;
    const currentItem = this.props.lessonsMap[courseItemId] as IQuizItem;
    this._CheckingForAPIErrors(prevProps);
    if (
    prevProps.courseItemId !== this.props.courseItemId
    || (prevItem && currentItem && prevItem.Data.Questions !== currentItem.Data.Questions)
    || (!isEmpty(this.props.lessonsMap) && prevProps.lessonsMap !== this.props.lessonsMap && !this.props.quizState.showSummary)
    ) {
    currentItem
        ? this._IntializeQuiz(currentItem.Data)
        : this.props.dispatch(GetCourseContentRequest.create({ courseId: courseId }));
    }
  }

  public render(): JSX.Element | null {
    const loading = this.props.loadingCourse || this.props.quizState.postRequest.loading;
    const { activeQuestion } = this.state;
    const question = this.state.questions[activeQuestion];
    const { isMobile, courseId, setShouldReloadCourseContent } = this.props;
    const { showSummary } = this.props.quizState;
    const answersArray = this.props.quizState.answers[this.props.quizId] && this.props.quizState.answers[this.props.quizId].answers;
    const quizData = this.props.lessonsMap[this.props.courseItemId] && this.props.lessonsMap[this.props.courseItemId].Data as IQuizData;
    const assessmentSummary = this.props.quizState.assessmentSummary;
    return loading
      ? <LoadingView translateKey={this.props.loadingCourse ? 'Home_CPlayer_LoadQuiz' : 'QuizComputing'} />
      : showSummary && quizData && answersArray
        ? (
          <QuizAssesment
            quizData={quizData}
            answersArray={answersArray}
            assessmentSummary={assessmentSummary}
            getNextLessonURL={this.props.getNextLessonURL}
            courseId={courseId}
            lessonId={this.props.courseItemId}
            hasMoreLessons={this.props.hasMoreLessons}
            isMobile={this.props.isMobile}
            setShouldReloadCourseContent={setShouldReloadCourseContent}
          />
        ) : answersArray
          ? (
            isMobile
              ? this._RenderMobileLayout(question, activeQuestion)
              : this._RenderDesktopLayout(question, activeQuestion)
          ) :
          <Translation>
          {(translate) =>
            <EmptyStateWrapper>
              <EmptyStateNotification
                image={FAIL_TO_LOAD_FILE}
                headerId={'UnexpectedErrorHeading'}
                subHeaderId={'UnexpectedErrorSubHeading'}
                name={translate('FailedToLoad') as string}
              />
            </EmptyStateWrapper>
          }
          </Translation>;
  }

  /**
   *
   *
   * @private
   * @param {IProps} prevProps
   * @memberof QuizHome
   */
  private _CheckingForAPIErrors(prevProps: IProps): void {
    const { getRequest, postRequest } = this.props.quizState;
    if (
      prevProps.quizState.getRequest !== getRequest ||
      prevProps.quizState.postRequest !== postRequest
    ) {
      if (
        getRequest.error !== undefined ||
        postRequest.error !== undefined
      ) {
        const isPWA = GetAppRuntimeContext() === AppRuntimeContext.PWA;
        const quizData = this.props.lessonsMap[this.props.courseItemId] && this.props.lessonsMap[this.props.courseItemId].Data as IQuizData;
        const showNetworkErrorToast = !isPWA || quizData.QuizData.IsAnswerCorrectnessHidden;
          postRequest.error!.response ?
          toastHelper(
            '',
            'Update_Failed',
            INotificationType.error,
            postRequest.error!.response.Reason
          ) : showNetworkErrorToast ? toastHelper(
            'UnexpectedErrorSubHeading',
            'Update_Failed',
            INotificationType.error,
          ): '';
      }
    }
  }

  /**
   *
   * @private
   * @memberof QuizHome
   */
  private _RenderMobileLayout(question: IQuestion, activeQuestion: number): JSX.Element {
    const isMobile = this.props.isMobile;
    const answersArray = this.props.quizState.answers[this.props.quizId] && this.props.quizState.answers[this.props.quizId].answers;
    const selectedKey = answersArray && answersArray[activeQuestion] ? answersArray[activeQuestion].SelectedAnswersIndex : '';
    const selectedAnswers = answersArray && answersArray[activeQuestion] ? answersArray[activeQuestion].Answer : '0';
    const newQuestionContent = question ? (AppConfig.isHubDevice ? question.QuestionContent : QuizImageHelper(question.QuestionContent)) : '';
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) =>
          <React.Fragment>
            {question && <QuizWrapper id="content-for-quiz">
              <QuestionIndex isMobile={isMobile} id="question-index">
                {`${translate('Question')} ${activeQuestion + 1} ${translate('Of')} ${answersArray.length}`}
              </QuestionIndex>
                   {(question.QuestionTypeId === QuestionTypes.SingleChoiceQuestionTypeId || QuestionTypes.MultiChoiceQuestionTypeId) &&
                      <MultiChoiceLabel isMobile={true}>{question.QuestionTypeId === QuestionTypes.MultiChoiceQuestionTypeId ? translate("MultiChoiceLabel") : translate("SingleChoiceQuestionInfo")}</MultiChoiceLabel>                      
                    }
                     {(question.QuestionTypeId === QuestionTypes.FillInTheBlanksQuestionTypeId) &&
                      <FillBlankChoiceLabel isMobile={true}>{translate("FillInTheBlankChoice")}</FillBlankChoiceLabel>                      
                     }
                     {(question.QuestionTypeId === QuestionTypes.TrueOrFalseQuestionTypeId) &&
                      <MultiChoiceLabel isMobile={true}>{translate("TrueOrFalseChoice")}</MultiChoiceLabel>                      
                     }
            <QuestionCardMobile id="question-card">
                {question &&
                  <React.Fragment>
                    {
                      question.QuestionTypeId !== QuestionTypes.FillInTheBlanksQuestionTypeId ?
                      (<QuestionContainerMobile
                      id="question-container"
                      dangerouslySetInnerHTML={{
                        __html: newQuestionContent
                      }}
                    />) :
                    (<QuestionContainerMobile id="question-container"><p className="fillInTheBlanksQuestionLabel">{translate("FillInTheBlanksQuestionContent")}</p></QuestionContainerMobile>) 
                    }
                    {
                    (question.QuestionTypeId !== QuestionTypes.FillInTheBlanksQuestionTypeId && question) ? (
                      <React.Fragment>
                        <OptionsLegend>Options for Question {activeQuestion + 1}</OptionsLegend>
                        <OptionsContainer
                          onChangeOption={this._OnOptionChanged}
                          index={activeQuestion}
                          question={question}
                          selectedKey={selectedKey}
                          selectedAnswers={selectedAnswers}
                          isMobile={isMobile}
                          translate={translate}
                        />
                    </React.Fragment>
                    ):(
                      <React.Fragment>
                        {
                          question &&
                          <FillBlanksCard
                            onUpdateAnswer={this._onAnswerUpdated}
                            textBoxEnabled={true}
                            question = {question}
                            translate={translate}
                            answersArray={answersArray}
                          /> 
                        }
                      </React.Fragment>
                     )
                   }
                  </React.Fragment>
                      
                }
              </QuestionCardMobile>
            </QuizWrapper>}
            {answersArray.length && (
              <QuizActions id="content-quiz-actions">
                <QuizActionButtonStandard
                  disabled={activeQuestion <= 0}
                  onClick={this._PrevQuestion}
                  name={'Previous'}
                >
                  <p className="button-text">
                    <Translate i18nKey="Previous" />
                  </p>
                </QuizActionButtonStandard>
                <QuizActionButton
                  onClick={(activeQuestion + 1) === answersArray.length ? this.props._SubmitQuiz : this._NextQuestion}
                  name={(activeQuestion + 1) === answersArray.length ? 'Submit' : 'Next'}
                  isSubmitButton={(activeQuestion + 1) === answersArray.length ? true : false}
                >
                  <p className="button-text">
                    <Translate
                      i18nKey={(activeQuestion + 1) === answersArray.length ? 'Submit' : 'Assessment_Buttons_NextQuestion_Text' }
                    />
                  </p>
                  {activeQuestion + 1 !== answersArray.length &&
                    <Icon iconName={getRTL() ? 'ChevronLeftMed' : 'ChevronRightMed'} />
                  }
                </QuizActionButton>
              </QuizActions>
            )}
          </React.Fragment>
        }
      </Translation>
    );
  }

  /**
   *
   * @private
   * @memberof QuizHome
   */
  private _RenderDesktopLayout(question: IQuestion, activeQuestion: number): JSX.Element {
    const isMobile = this.props.isMobile;
    const answersArray = this.props.quizState.answers[this.props.quizId] && this.props.quizState.answers[this.props.quizId].answers;        
    const selectedKey = answersArray && answersArray[activeQuestion] ? answersArray[activeQuestion].SelectedAnswersIndex : '';
    const selectedAnswers = answersArray && answersArray[activeQuestion] ? answersArray[activeQuestion].Answer : '0';
    const newQuestionContent = question ? (AppConfig.isHubDevice ? question.QuestionContent : QuizImageHelper(question.QuestionContent)) : '';
    
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) =>
          <React.Fragment>
            <QuizWrapper id="content-for-practice-quiz">
              {question &&
                <React.Fragment>
                  <QuizQuestionPanel id="quiz-question-content-panel">
                    <QuestionIndex isMobile={isMobile} id="question-index">
                      {`${translate('Question')} ${activeQuestion + 1} ${translate('Of')} ${answersArray.length}`}
                    </QuestionIndex>
                    {(question.QuestionTypeId === (QuestionTypes.SingleChoiceQuestionTypeId || QuestionTypes.MultiChoiceQuestionTypeId)) &&
                      <MultiChoiceLabel isMobile={false}>{ question.QuestionTypeId !== QuestionTypes.SingleChoiceQuestionTypeId ? translate("MultiChoiceLabel") : translate("SingleChoiceQuestionInfo")}</MultiChoiceLabel>                      
                    }
                     {(question.QuestionTypeId === QuestionTypes.FillInTheBlanksQuestionTypeId) &&
                      <FillBlankChoiceLabel isMobile={false}>{translate("FillInTheBlankChoice")}</FillBlankChoiceLabel>                      
                     }
                     {(question.QuestionTypeId === QuestionTypes.TrueOrFalseQuestionTypeId) &&
                      <MultiChoiceLabel isMobile={false}>{translate("TrueOrFalseChoice")}</MultiChoiceLabel>                      
                     }
                     { question && question.QuestionTypeId != QuestionTypes.FillInTheBlanksQuestionTypeId ?  (
                        
                          <QuestionContainer
                            id="question-container"
                            dangerouslySetInnerHTML={{
                              __html: newQuestionContent
                            }}
                          />
                     ) :
                     <QuestionContainer id= "question-container"><p className="fillInTheBlanksQuestionLabel">{translate("FillInTheBlanksQuestionContent")}</p></QuestionContainer>
                    }
                    
                    </QuizQuestionPanel>
                   
                     <AnswerOptionsPanel id="answer-content-wrapper">
                     {(question.QuestionTypeId !== QuestionTypes.FillInTheBlanksQuestionTypeId && question) ? (
                       <React.Fragment>
                         <OptionsLegend>Options for Question {activeQuestion + 1}</OptionsLegend>
                         <OptionsContainer
                           onChangeOption={this._OnOptionChanged}
                           index={activeQuestion}
                           question={question}
                           selectedKey={selectedKey}
                           selectedAnswers={selectedAnswers}
                           isMobile={isMobile}
                           translate={translate}
                         />
                       </React.Fragment>
                     ) : (
                      <React.Fragment>
                        {
                          question &&
                          <FillBlanksCard
                            onUpdateAnswer={this._onAnswerUpdated}
                            textBoxEnabled={true}
                            question = {question}
                            translate={translate}
                            answersArray={answersArray}
                          /> 
                        }
                      </React.Fragment>
                     )
                    }
                   </AnswerOptionsPanel>
                </React.Fragment>
              }
            </QuizWrapper>
            {answersArray.length && (
              <QuizActions id="content-quiz-actions">
                <QuizActionButtonStandard
                  disabled={activeQuestion <= 0}
                  onClick={this._PrevQuestion}
                  name={'Previous'}
                >
                  <Icon iconName={getRTL() ? 'ChevronRightMed' : 'ChevronLeftMed'} />
                  <p className="button-text">
                    <Translate i18nKey="Previous" />
                  </p>
                </QuizActionButtonStandard>
                <QuizActionButton
                  onClick={(activeQuestion + 1) === answersArray.length ? this.props._SubmitQuiz : this._NextQuestion}
                  name={(activeQuestion + 1) === answersArray.length ? 'Submit' : 'Next'}
                  isSubmitButton={(activeQuestion + 1) === answersArray.length ? true : false}
                >
                  <p className="button-text">
                    <Translate
                      i18nKey={(activeQuestion + 1) === answersArray.length ? 'Submit' : 'Assessment_Buttons_NextQuestion_Text' }
                    />
                  </p>
                  {activeQuestion + 1 !== answersArray.length &&
                    <Icon iconName={getRTL() ? 'ChevronLeftMed' : 'ChevronRightMed'} />
                  }
                </QuizActionButton>
              </QuizActions>
            )}
          </React.Fragment>
        }
      </Translation>
    );
  }

  private _IntializeQuiz(quizData: IQuizData): void {
    this.setState({
      activeQuestion: 0,
      questions: quizData.Questions
    });
    this.props.dispatch(SetQuizDate.create({}));
    this.props.dispatch(UpdateQuizAnswers.create({
      quizId: this.props.quizId,
      answers: this._CreateAnswersArray(quizData.Questions),
      isComplete: false
}));
  }

  /**
   * Update State to prev question index
   *
   * @private
   * @memberof QuizHome
   */
  private _PrevQuestion(): void {
    const { activeQuestion } = this.state;
    if (activeQuestion > 0) {
      this.setState({ activeQuestion: activeQuestion - 1 });
    }
  }

  /**
   * Update State to next question index
   *
   * @private
   * @memberof QuizHome
   */
  private _NextQuestion(): void {
    const { activeQuestion, questions } = this.state;
    if (activeQuestion <= questions.length - 1) {
      this.setState({ activeQuestion: activeQuestion + 1 });
    }
  }

  /**
   * Method to update state of answersArray when option changed in question
   *
   * @private
   * @param {IAnswer} answer
   * @memberof QuizHome
   */
  private _OnOptionChanged(answer: IAnswer): void {
    const answersArray = this.props.quizState.answers[this.props.quizId].answers;
    answersArray.splice(this.state.activeQuestion, 1, answer);
    this.props.dispatch(UpdateQuizAnswers.create({
      quizId: this.props.quizId,
      answers: answersArray,
      isComplete: this._AllQuestionAnswered(answersArray),
}));
  }

  /**
   * Method to update state of answersArray when option changed in question
   *
   * @private
   * @param {IAnswer} answer
   * @memberof QuizHome
   */
  private _onAnswerUpdated(answer: IAnswer): void {
   const answersArray = this.props.quizState.answers[this.props.quizId].answers;
   answersArray.splice(this.state.activeQuestion, 1, answer);
   this.props.dispatch(UpdateQuizAnswers.create({
      quizId: this.props.quizId,
      isComplete: true,
      answers: answersArray
   }));
  }

  /**
   * Checks if all questions are attempted
   *
   * @private
   * @param {IAnswer[]} answers
   * @returns {boolean}
   * @memberof QuizHome
   */
  private _AllQuestionAnswered(answers: IAnswer[]): boolean {
    return answers.reduce((acc: boolean, curr: IAnswer) => {
      if (curr.Answer === '0') {
        return false;
      }
      return acc;
    }, true);
  }

  /**
   * Returns intial answersArray object
   *
   * @private
   * @param {IQuestion[]} questions
   * @returns {IAnswer[]}
   * @memberof QuizHome
   */
  private _CreateAnswersArray(questions: IQuestion[]): IAnswer[] {
    return questions.map((question: IQuestion) => ({
      QuestionId: question.Id,
      Answer: '0',
      SelectedAnswersIndex: '0',
      FillBlankAnswers:''
    }));
  }
}


const mapStateToProps = (state: IAppState) => ({
  quizState: state.quiz,
  lessonsMap: state.lessons.lessons,
  loadingCourse: state.lessons.loading
});

export default connect(mapStateToProps)(QuizHome);