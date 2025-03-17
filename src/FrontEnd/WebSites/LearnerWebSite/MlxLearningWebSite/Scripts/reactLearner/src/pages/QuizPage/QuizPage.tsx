import * as React from 'react';
import DOMPurify from 'dompurify';
import { RouteComponentProps } from 'react-router';
import { connect } from 'react-redux';
import { Dispatch } from 'redux';
import { Translation } from 'react-i18next';
import { PageContentDiv } from '../../styles';
import { QuizPanelHeader, QuizPanelHeading, QuizContainer, SubmitButtonStyles } from './styles';
import { NavLink } from 'react-router-dom';
import { IconButton, PrimaryButton } from 'office-ui-fabric-react/lib/Button';
import QuizHome from '../../components/QuizHome';
import { IAppState } from '../../redux/models';
import { IQuizState } from '../../redux/quiz/model';
import QuizAlertDialog from '../../components/QuizAlertDialog';
import { IQuizItem, ICourseItem, CourseItemType } from '../../redux/lesson/models';
import { PostQuizAnswersRequest } from '../../redux/quiz/actions';
import { getRTL } from 'office-ui-fabric-react/lib/Utilities';
import { GetNextLessonUrl } from '../../utils/GetNextLessonUrl';
import { HideAppNavbar, ShowAppNavbar } from '../../redux/ui/actions';
import { TooltipHost } from 'office-ui-fabric-react';
import { AssessmentSummaryHelper } from '../../utils/AssessmentSummaryHelper';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';
import { setCourseContentReload } from '../../utils/CourseHelper';
import {
  IEventType,
  ITrackEventNames,
  trackEvent,
} from "../../utils/AppInsightHelper";
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

const palette = GetThemeObject(AppConfig.colorTheme);
interface IRouteProps {
  quizId: string;
  courseId: string;
  lessonId: string;
}

interface IProps extends RouteComponentProps<IRouteProps> {
  dispatch: Dispatch;
  quiz: IQuizState;
  courseContent: {
    [key: string]: string[];
  };
  lessons: {
    [key: string]: ICourseItem;
  };
}

interface IState {
  hideAlert: boolean;
  notCertifiedCourse: boolean;
  quizType: string;
  isMobile: boolean;
}

class QuizPage extends React.Component<IProps, IState> {
  public _mqMobile = window.matchMedia('screen and (max-width: 776px)');
  private hasMoreLessons: boolean = true;

  public state: IState = {
    hideAlert: true,
    notCertifiedCourse: false,
    quizType: '',
    isMobile: this._mqMobile.matches
  };

  constructor(props: IProps) {
    super(props);
    this._SubmitQuiz = this._SubmitQuiz.bind(this);
    this._PostQuizData = this._PostQuizData.bind(this);
    this._HideQuizAlert = this._HideQuizAlert.bind(this);
    this._RenderActionButton = this._RenderActionButton.bind(this);
    this._GetNextLessonUrl = this._GetNextLessonUrl.bind(this);
    this._FindCertificateAvailability = this._FindCertificateAvailability.bind(this);
    window.addEventListener("resize", this._HandleMediaQuery.bind(this));
  }

  public componentDidMount(): void {
    const { courseId, lessonId } = this.props.match.params;
    const courseContent = this.props.courseContent[courseId];
    const currentLesson = this.props.lessons[lessonId];
    let quizType = '';
    courseContent && this._FindCertificateAvailability();
    if (currentLesson && currentLesson.ItemType === CourseItemType.Quiz) {
      quizType = currentLesson.Data.QuizData.QuizType;
    }
    this.setState({ quizType });
    this.props.dispatch(HideAppNavbar.create({}));
  }

  public componentDidUpdate(prevProps: IProps): void {
    const { courseId, lessonId } = this.props.match.params;
    const courseContent = this.props.courseContent[courseId];
    const currentLesson = this.props.lessons[lessonId];
    let quizType = '';
    if (currentLesson && currentLesson.ItemType === CourseItemType.Quiz) {
      document.title = currentLesson.Data.QuizData.Title;
    }
    if (courseId !== prevProps.match.params.courseId) {
      courseContent && this._FindCertificateAvailability();
      if (currentLesson.ItemType === CourseItemType.Quiz) {
        quizType = currentLesson.Data.QuizData.QuizType;
      }
      this.setState({ quizType });
    }
  }

  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleMediaQuery, false);
    this.props.dispatch(ShowAppNavbar.create({}));
  }

  public render(): JSX.Element {
    const { courseId, lessonId, quizId } = this.props.match.params;
    const { quiz } = this.props;
    const { isMobile } = this.state;    
    const quizTitle = this.props.lessons[lessonId] ? this._GetQuizTitle(this.props.lessons[lessonId]) : undefined;
    return (
      <PageContentDiv scroll={true} id="quiz-content">
        <QuizPanelHeader
          showSummary={quiz.showSummary}
        >
          <Translation ns={translateNameSpaces}>
            {(translate) => (
              <NavLink to={`/course/${courseId}/item/${lessonId}`}>
                <IconButton
                  ariaLabel={translate('BackToCourse', engTranslateOption)}
                  styles={{ root: { marginRight: 16, color: palette.themePrimary,fontSize: 20 }}}
                  iconProps={{ iconName: getRTL() ? 'Forward' : 'Back'}}
                  tabIndex={-1}
                />
              </NavLink>
            )}
          </Translation>
          {quizTitle &&
            <TooltipHost
              hostClassName={'tooltip-overflow-base'}
              content={DOMPurify.sanitize(quizTitle)}
            >
              <QuizPanelHeading>{DOMPurify.sanitize(quizTitle)}</QuizPanelHeading>
            </TooltipHost>
          }
          {this._RenderActionButton()}
        </QuizPanelHeader>
        <QuizContainer
          id={"quiz-container"+quizId}
          showSummary={quiz.showSummary}
          isMobile={ isMobile }
          role='main'
        >
          <QuizHome
            courseItemId={parseInt(lessonId, 10)}
            courseId={parseInt(courseId, 10)}
            quizId={quizId}
            notCertifiedCourse={this.state.notCertifiedCourse}
            _SubmitQuiz = {this._SubmitQuiz}
            isMobile={this.state.isMobile}
            getNextLessonURL = {this._GetNextLessonUrl}
            hasMoreLessons = {this.hasMoreLessons}
            setShouldReloadCourseContent={this.setShouldReloadCourseContent}
          />
        </QuizContainer>
        <QuizAlertDialog
          hideDialog={this.state.hideAlert}
          confirmDialog={this._PostQuizData}
          dismissDialog={this._HideQuizAlert}
          closeDialog = {this._HideQuizAlert}
        />
      </PageContentDiv>
    );
  }

  private _GetQuizTitle(lesson: ICourseItem): string | undefined {
    if (lesson.ItemType === CourseItemType.Quiz) {
      return lesson.Data.QuizData.Title;
    }
    return undefined;
  }

  private setShouldReloadCourseContent = (value: boolean) => {
    setCourseContentReload(this.props.dispatch, value);
  }

  private _RenderActionButton(): JSX.Element | undefined {
    const { notCertifiedCourse, quizType, isMobile } = this.state;
    const { quiz, courseContent } = this.props;
    const { courseId, lessonId } = this.props.match.params;
    const { isCompleted: passed } = this.props.quiz.assessmentSummary;
    const quizIndex = courseContent[courseId] && courseContent[courseId].findIndex((lId: string) => lId === lessonId);

    this.hasMoreLessons = !notCertifiedCourse || (courseContent[courseId].length - 2 !== quizIndex);

    if (quiz.getRequest.loading || quiz.postRequest.loading || !quiz.showSummary || isMobile) { return undefined; }

    const [buttonText, route] = AssessmentSummaryHelper.GetSummaryButtonDetails(
      this.hasMoreLessons,
      this._GetNextLessonUrl,
      passed || false, courseId, lessonId, quizType,
      this.setShouldReloadCourseContent);

    return (
      <Translation ns={translateNameSpaces}>
        {(translate) =>
          <NavLink
            to={route}
            aria-label={translate(buttonText, engTranslateOption)}
            style={{marginLeft: 'auto'}}
          >
            <PrimaryButton
              styles={SubmitButtonStyles}
              text={translate(buttonText) as string}
              name={translate(buttonText) as string}
            />
          </NavLink>
        }
      </Translation>
    );
  }

  private _HideQuizAlert(): void {
    this.setState({ hideAlert: true });
  }

  private _SubmitQuiz(): void {
    const { lessonId } = this.props.match.params;
    const quiz = this.props.lessons[lessonId] as IQuizItem;
    const quizInfo = this.props.quiz.answers[quiz.Data.QuizData.Id];
    if (quizInfo) {
      if (quizInfo.isComplete) {
        this._PostQuizData();
      } else {
        this.setState({ hideAlert: false });
      }
    }
    trackEvent(ITrackEventNames.learnerAssessmentSubmitClick, {
      type: IEventType.click,
    });
  }

  /**
   * Get Url for next lesson in course
   *
   * @private
   * @returns {string}
   * @memberof QuizPage
   */
  private _GetNextLessonUrl(): string {
    const { courseId, lessonId } = this.props.match.params;
    const { lessons, courseContent } = this.props;
    return GetNextLessonUrl(courseId, lessonId, courseContent, lessons);
  }

  /**
   * Media query change listner
   *
   * @private
   * @memberof QuizPage
   */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches
    });
  }

  /**
   * Get Url for next lesson in course
   *
   * @private
   * @returns {void}
   * @memberof QuizPage
   */
  private _FindCertificateAvailability(): void {
    const { courseId } = this.props.match.params;
    let add = true;
    let notCertifiedCourse = false;
    const courseContent = this.props.courseContent[courseId];
    courseContent.reduce((acc: ICourseItem[], key: string) => {
    const { lessons } = this.props;
    const currentLesson = lessons[key];
      if(currentLesson.ItemType === CourseItemType.Certificate) {
          if(currentLesson.Data.Availability === 'NotApplicable') {
            notCertifiedCourse = true;
          }
      }
      if (currentLesson.ItemType === CourseItemType.Certificate) {
        if (currentLesson.Data.Availability === 'NotApplicable') {
          add = false;
        }
      }
      add && acc.push(currentLesson);
      return acc;
    }, []);

    this.setState({ notCertifiedCourse });
  }

  /**
   * Dispatch Post Quiz Action
   *
   * @private
   * @memberof QuizPage
   */
  private _PostQuizData(): void {
    const { lessonId, courseId } = this.props.match.params;
    const quiz = this.props.lessons[lessonId] as IQuizItem;
    const quizInfo = this.props.quiz.answers[quiz.Data.QuizData.Id];
    this.setState({ hideAlert: true });
    this.props.dispatch(PostQuizAnswersRequest.create({
      quiz: quiz,
      courseId: courseId,
      request: {
        quizId: parseInt(quiz.Data.QuizData.Id, 10),
        submittedAnswers: quizInfo.answers
      }
    }));
  }
}

const mapStateToProps = (state: IAppState) => ({
  quiz: state.quiz,
  courseContent: state.lessons.courseContent,
  lessons: state.lessons.lessons
});

export default connect(mapStateToProps)(QuizPage);