import React from 'react';
import { withLocalize } from 'react-localize-redux';
import { styles } from './../utilities/styles.jsx';
import ScrollableDetailsGrid from './ScrollableDetailsGrid.jsx';
import LineChart from './lineChart.jsx';
import { learnerChart, courseChart, getCourseLearnerAnalyticsWithSearchAjax, getCourseLessonAnalyticsAjax, getCourseQuizAnalyticsAjax, getCourseGraphAnalyticsAjax, getLearnerColumns, getLessonColumns, getQuizColumns, getLearnerQuizReport, getquizModalRecord, ModalLearner } from './../utilities/analyticshelper.jsx';
import { getLearnersDownloadUrl, getLessonsDownloadUrl, getQuizzesDownloadUrl } from './../utilities/ApiPathConstants.jsx';
import { PivotItem, Pivot } from 'office-ui-fabric-react/lib/Pivot';
import { NavLink } from "react-router-dom";
import { SearchBox } from 'office-ui-fabric-react/lib/SearchBox';
import { TooltipHost } from 'office-ui-fabric-react/lib/Tooltip';
import { getScheduledJobTimeLocale } from './../utilities/commonhelper.jsx';
import Alert from 'react-s-alert';
import { removeHtmlTags } from "./../utilities/HtmlHelper.jsx";
import DetailsGridHeader from './DetailsGridHeader.jsx';
import * as constants from './../utilities/constants.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const {
  SuperAdministrator,
  Administrator,
  CourseMap,
  IsProfileFieldsMaskEnabled
} = window;

const divStyle = {
  background: styles.background,
}

const searchBoxPadding = { root: { marginBottom: 10 } };

class Course extends React.Component {
  constructor(props) {
    super(props);
    this.componentTitle = React.createRef();
    this.state = {
      learnercount: 0,
      lessonsCount: 0,
      quizzesCount: 0,
      LearnersEnrolled: 0,
      CourseCompletions: 0,
      learnerDatasourse: [],
      lessonDatasourse: [],
      quizDatasourse: [],
      LearnersEnrolledChart: null,
      CourseEnrollmentsChart: null,
      CategoriesObj: {},
      offerId: 0,
      courseId: 0,
      offerName: '',
      courseName: '',
      showModal: false,
      quizFlag: false,
      learnerQuizCount: 0,
      learnerLessonCount: 0,
      quizModalCount: 0,
      learnerQuizDatasourse: [],
      learnerLessonDatasourse: [],
      quizModalDatasourse: [],
      learnerChart: {},
      courseChart: {},
      UserEmail: '',
      modalHeaderHeight: 0,
      selectedUserID: 0,
      showingSearchData: false
    }
  }
  componentDidMount() {
    const { translate } = this.props;
    let catergoryProps = this.getJsonFromUrl(this.props.location.search);
    this.setState({
      learnerChart: learnerChart(catergoryProps.courseName, this.props.translate),
      courseChart: courseChart(catergoryProps.courseName, this.props.translate)
    })
    getCourseLearnerAnalyticsWithSearchAjax(this.getCourseLearnerAnalyticsAjaxCallback.bind(this), catergoryProps, '', translate);
    getCourseLessonAnalyticsAjax(this.getCourseLessonAnalyticsAjaxCallback.bind(this), catergoryProps, translate);
    getCourseQuizAnalyticsAjax(this.getCourseQuizAnalyticsAjaxCallback.bind(this), catergoryProps, translate);
    getCourseGraphAnalyticsAjax(this.getCourseGraphAnalyticsAjaxCallback.bind(this), catergoryProps, translate);
    this.componentTitle.current.focus();
  }
  _onActiveItemChanged = (item, e) => {
    let catergoryProps = this.getJsonFromUrl(this.props.location.search);
    let getLearnerCallback = this.getLearnerCallback.bind(this);
    this.setState({ selectedUserID: item.UserID });
    getLearnerQuizReport(getLearnerCallback, catergoryProps.courseId, item.UserID, item.Contact, this.props.translate);
  }
  getLearnerCallback(data, Contact) {
    let getLearnerLessonReport = data.filter((o) => { return o.IsKC == false; });
    let getLearnerQuizReport = data.filter((o) => { return o.IsKC == true; });
    this.setState({
      showModal: true,
      learnerQuizCount: getLearnerQuizReport.length,
      learnerLessonCount: getLearnerLessonReport.length,
      learnerQuizDatasourse: getLearnerQuizReport,
      learnerLessonDatasourse: getLearnerLessonReport,
      contact: Contact,
      quizFlag: false
    });
    if ($(".ms-modalExample-header").length > 0) {
      this.setState({
        modalHeaderHeight: $(".ms-modalExample-header").outerHeight()
      });
    }
  }
  _onActiveLearnerQuizRowCallback = (item) => {
    let catergoryProps = this.getJsonFromUrl(this.props.location.search);
    let getQuizCallback = this.getQuizCallback.bind(this);
    if (item.Score > 0) {
      getquizModalRecord(getQuizCallback, catergoryProps.courseId, item.ModuleId, this.state.selectedUserID, this.props.translate);
    }
  }
  getQuizCallback(data) {
    let resultItems = data.ResultItems;
    for (var index = 0; index < resultItems.length; index++) {
      resultItems[index].QuestionText = "Q" + (index + 1) + ". " + removeHtmlTags(resultItems[index].QuestionText);
    }

    this.setState({
      showModal: true,
      quizFlag: true,
      quizModalCount: data.ResultItems.length,
      quizModalDatasourse: resultItems,
    })
  }
  getJsonFromUrl(search) {
    var query = search.substr(1);
    var result = {};
    query.split("&").forEach(function (part) {
      var item = part.split("=");
      result[item[0]] = decodeURIComponent(item[1]);
    });
    this.setState({ CategoriesObj: result })
    return result;
  }

  getCourseLearnerAnalyticsAjaxCallback(data, isSearchTermEmpty) {
    let jsonLearnerData = JSON.parse(data);

    this.setState({
      learnercount: jsonLearnerData.length,
      learnerDatasourse: jsonLearnerData,
      showingSearchData: isSearchTermEmpty ? false : true
    });
  }

  getCourseLessonAnalyticsAjaxCallback(data) {
    this.setState({
      lessonDatasourse: JSON.parse(data.LessonsInCourseAnalytics),
      lessonsCount: data.lessonsCount
    });
  }

  getCourseQuizAnalyticsAjaxCallback(data) {
    this.setState({
      quizDatasourse: JSON.parse(data.QuizzesInCourseAnalytics),
      quizzesCount: data.quizzesCount
    });
  }

  getCourseGraphAnalyticsAjaxCallback(data) {
    let jsonLearnerEnrolled = JSON.parse(data.LearnersEnrolledOverTime);
    let jsonCourseEnrollments = JSON.parse(data.CourseEnrollmentsAndCompletionsOverTime);

    this.setState({
      LearnersEnrolledChart: jsonLearnerEnrolled,
      CourseEnrollmentsChart: jsonCourseEnrollments,
      LearnersEnrolled: data.learnersEnrolled,
      CourseCompletions: data.courseCompletions,
      offerId: data.offerId,
      offerName: data.offerName,
      courseName: data.courseName,
      courseId: data.courseId
    });
  }

  _closeModal() {
    this.setState({ showModal: false, quizFlag: false });
  }

  backDialog() {
    this.setState({ quizFlag: false });
  }

  _onSearch(val) {
    trackEvent({
      name: IEventNames.userSearchChange,
      pageName: IEventPages.analytics,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      getCourseLearnerAnalyticsWithSearchAjax(this.getCourseLearnerAnalyticsAjaxCallback.bind(this), this.getJsonFromUrl(this.props.location.search), val, this.props.translate);
      this.setState({ showingSearchData: true });
    } else {
      Alert.error(this.props.translate('EnterThreeCharacters'));
    }
  }

  _onchangeSearch(val) {
    if (val && val.target && !val.target.value) {
      getCourseLearnerAnalyticsWithSearchAjax(this.getCourseLearnerAnalyticsAjaxCallback.bind(this), this.getJsonFromUrl(this.props.location.search), '', this.props.translate);
    }
  }

  clearSearch = () => {
    getCourseLearnerAnalyticsWithSearchAjax(this.getCourseLearnerAnalyticsAjaxCallback.bind(this), this.getJsonFromUrl(this.props.location.search), '', this.props.translate);
  }

  render() {
    const { translate } = this.props;
    const { quizModalCount, UserEmail, learnerChart, courseChart, learnerQuizCount, learnerLessonCount, quizFlag, showModal, courseName, offerId, courseId, offerName, CourseCompletions, LearnersEnrolled, learnerDatasourse, lessonDatasourse, quizDatasourse, learnercount, LearnersEnrolledChart, CourseEnrollmentsChart, lessonsCount, quizzesCount, learnerQuizDatasourse, learnerLessonDatasourse, quizModalDatasourse, modalHeaderHeight } = this.state;
    LearnersEnrolledChart && LearnersEnrolledChart.map((itm) => {
      if (itm.EnrollmentDate != null && itm.EnrollmentDate != "") {
        itm.EnrollmentDate = new Date(itm.EnrollmentDate);
      }
    });
    CourseEnrollmentsChart && CourseEnrollmentsChart.map((itm) => {
      if (itm.DateValue != null && itm.DateValue != "") {
        itm.DateValue = new Date(itm.DateValue);
      }
    });
    let LearnerGrid = null;
    if (learnercount > 0 || this.state.showingSearchData) {
      const learnersDownloadUrl = getLearnersDownloadUrl(courseId);
      const isCountGreater = learnercount === 1000 && LearnersEnrolled > learnercount;
      LearnerGrid =
        <React.Fragment>
          <div className="pad-hor-20">
            <DetailsGridHeader gridName="Learner Performance" title={translate('LearnerPerformance')} count={isCountGreater ? translate('ShowingFirst') : (this.state.showingSearchData ? 'search results' : learnercount)} downloadUrl={learnersDownloadUrl} />
            {!IsProfileFieldsMaskEnabled && <SearchBox
              styles={searchBoxPadding}
              placeholder={translate('SearchBoxPlaceholder')}
              onSearch={newValue => this._onSearch(newValue)}
              onChange={newValue => this._onchangeSearch(newValue)}
              onClear={this.clearSearch}
              ariaLabel="User search"
            />}
          </div>
          <ScrollableDetailsGrid
            isHeaderInfoIcon={false}
            items={learnerDatasourse}
            columns={getLearnerColumns(translate)}
            onActiveItemChanged={this._onActiveItemChanged}
            ariaLabelForGrid="Learners Performance Grid"
            rowsClickable={true}
          />
        </React.Fragment>
    } else {
      LearnerGrid = null;
    }
    let LessonGrid = null;
    if (lessonsCount > 0) {
      const lessonsDownloadUrl = getLessonsDownloadUrl(courseId);
      LessonGrid =
        <ScrollableDetailsGrid
          items={lessonDatasourse}
          title={translate('Lessons')}
          count={lessonsCount}
          columns={getLessonColumns(translate)}
          downloadUrl={lessonsDownloadUrl}
          ariaLabelForGrid="Lessons Grid"
          rowsClickable={false}
          gridName="Lessons"
        />
    } else {
      LessonGrid = null;
    }
    let QuizzGrid = null;
    if (quizzesCount > 0) {
      const quizzesDownloadUrl = getQuizzesDownloadUrl(courseId);
      QuizzGrid =
        <ScrollableDetailsGrid
          items={quizDatasourse}
          title={translate('Quizzes')}
          count={quizzesCount}
          columns={getQuizColumns(translate)}
          downloadUrl={quizzesDownloadUrl}
          ariaLabelForGrid="Quizzes Grid"
          rowsClickable={false}
          gridName="Assessments"
        />
    } else {
      QuizzGrid = null;
    }
    return (
      <div className="main-wrapper-small ms-bgColor-neutralLighter analyticsMainWrapper">
        <div className="main-top-head-sticky main-top-head-sticky-small analyticsMainWrapper">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-clearfix analyticsBodyContent">
              <div className="pull-left">
                <div className="media-main-analytics">
                  <div className="media-head-right">
                    <h4 tabIndex="-1" ref={this.componentTitle} className="ms-fontSize-l ms-fontWeight-semibold text-trucate">{(SuperAdministrator == 'True') ? <NavLink to="/analytics">{translate('Overview')}</NavLink> : translate('Overview')} {'>'} {(SuperAdministrator == 'True' || Administrator == 'True') ? <NavLink to={`/analytics/catergory?offerId=` + offerId + `&OfferName=` + offerName}>{offerName}</NavLink> : offerName} {'>'} {courseName}</h4>
                    <small className="ms-fontSize-mi ms-fontWeight-semilight">
                      {lessonsCount > 0 && quizzesCount > 0 && (lessonsCount + (lessonsCount > 1 ? ` ` + translate('Lessons') + ` | ` : ` ` + translate('Lesson') + ` | `) + quizzesCount + (quizzesCount > 1 ? ` ` + translate('Quizzes') : ` ` + translate('Quiz')))}
                      {lessonsCount > 0 && quizzesCount == 0 && (lessonsCount + (lessonsCount > 1 ? ` ` + translate('Lessons') : ` ` + translate('Lesson')))}
                      {quizzesCount > 0 && lessonsCount == 0 && (quizzesCount + (quizzesCount > 1 ? ` ` + translate('Quizzes') : ` ` + translate('Quiz')))}
                    </small>
                  </div>
                </div>
              </div>
              <div className="graph-update-msg">
                {`${translate('LastUpdated')} : ${getScheduledJobTimeLocale()}`}
              </div>
            </div>
          </div>
        </div>
        <div className="main-body-content course-analytics-container pad-0 analyticsBodyContent">
          <div className="ms-pivot-head">
            <Pivot>
              <PivotItem linkText={<TooltipHost content={translate('learnersEnroledForThisCourse', { 0: translate(CourseMap) })} calloutProps={{ gapSpace: 0 }}>{translate('CourseEnrolments', { 0: translate(CourseMap) })}</TooltipHost>} itemCount={LearnersEnrolled}>
                <div className="tab-content-pivot">
                  <div className="rounded-white-box">
                    <LineChart
                      DataSource={LearnersEnrolledChart}
                      series={learnerChart}
                      translate={translate}
                    />
                  </div>
                </div>
              </PivotItem>
              <PivotItem linkText={<TooltipHost content={translate('WhoHaveCompletedThisCourse', { 0: translate(CourseMap) })} calloutProps={{ gapSpace: 0 }}>{translate('CourseCompletions', { 0: translate(CourseMap) })}</TooltipHost>} itemCount={CourseCompletions} >
                <div className="tab-content-pivot">
                  <div className="rounded-white-box">
                    <LineChart
                      DataSource={CourseEnrollmentsChart}
                      series={courseChart}
                      translate={translate}
                    />
                  </div>
                </div>
              </PivotItem>
            </Pivot>
          </div>
          {LearnerGrid}
          {LessonGrid}
          {QuizzGrid}
        </div>
        <ModalLearner
          title={translate('PerformanceOfUserInCourse', { 0: UserEmail, 1: courseName })}
          openModal={showModal}
          dismissModal={this._closeModal.bind(this)}
          learnerQuizCount={learnerQuizCount}
          learnerLessonCount={learnerLessonCount}
          quizModalCount={quizModalCount}
          learnerQuizDatasourse={learnerQuizDatasourse}
          learnerLessonDatasourse={learnerLessonDatasourse}
          quizModalDatasourse={quizModalDatasourse}
          quizFlag={quizFlag}
          closeDialog={this._closeModal.bind(this)}
          backDialog={this.backDialog.bind(this)}
          modalHeaderHeight={modalHeaderHeight}
          onActiveLearnerQuizRowCallback={this._onActiveLearnerQuizRowCallback}
          translate={translate}
        />
      </div>
    )
  }
}

export default withLocalize(Course);
