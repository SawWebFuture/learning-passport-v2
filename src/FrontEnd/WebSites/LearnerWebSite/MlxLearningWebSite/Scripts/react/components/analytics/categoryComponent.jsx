import React from 'react';
import { withLocalize } from 'react-localize-redux';
import { styles } from './../utilities/styles.jsx';
import LineChart from './lineChart.jsx';
import ScrollableDetailsGrid from './ScrollableDetailsGrid.jsx';
import LearnersBar from './learnersBar.jsx';
import { getCategoriesAjax, getCourseColumns, learnerChart, courseChart, ListBox, ProgressBox, DialogBox } from './../utilities/analyticshelper.jsx';
import { getCoursePageUrl, getCoursesDownloadUrl } from './../utilities/ApiPathConstants.jsx';
import { PivotItem, Pivot } from 'office-ui-fabric-react/lib/Pivot';
import { SearchBox } from 'office-ui-fabric-react/lib/SearchBox';
import Alert from 'react-s-alert';
import { NavLink } from "react-router-dom";
import { TooltipHost } from 'office-ui-fabric-react/lib/Tooltip';
import { getScheduledJobTimeLocale, getFormattedResource } from './../utilities/commonhelper.jsx';
import DetailsGridHeader from './DetailsGridHeader.jsx';
import * as constants from './../utilities/constants.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const {
  SuperAdministrator,
  CoursesMap,
  CourseMap,
  CollegeMap
} = window;
const divStyle = {
  background: styles.background,
}

const searchBoxPadding = { root: { marginBottom: 16 } };

let offerId;
class Category extends React.Component {
  constructor(props) {
    super(props);
    this.componentTitle = React.createRef();
    this.state = {
      count: 0,
      coursesCount: 0,
      lessonsCount: 0,
      quizzesCount: 0,
      LearnersEnrolled: 0,
      CourseCompletions: 0,
      courseDatasourse: [],
      courseDataSearchResult: [],
      LearnersEnrolledChart: null,
      CourseEnrollmentsChart: null,
      TopModulesByEnrollment: [],
      TopModulesByCompletion: [],
      ModulesWithNoEnrollments: [],
      ModulesNotCompleted: [],
      CategoriesObj: {},
      hideDialog: true,
      dataList: [],
      titleDialog: "",
      offerId: 0,
      learnerChart: {},
      courseChart: {}
    }
  }
  componentDidMount() {
    let catergoryProps = this.getJsonFromUrl(this.props.location.search);
    this.setState({
      learnerChart: learnerChart(catergoryProps.OfferName, this.props.translate),
      courseChart: courseChart(catergoryProps.OfferName, this.props.translate)
    })
    getCategoriesAjax(this.getCategoriesCallback.bind(this), catergoryProps, this.props.translate);
    this.componentTitle.current.focus();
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
  getCategoriesCallback(data, props) {
    let jsonData = JSON.parse(data.model.ModulesInCategoryAnalytics);
    let jsonLearnerEnrolled = JSON.parse(data.model.LearnersEnrolledOverTime);
    let jsonCourseEnrollments = JSON.parse(data.model.CourseEnrollmentsAndCompletionsOverTime);
    let jsonByEnrollment = JSON.parse(data.model.TopModulesByEnrollment);
    let jsonByCompletion = JSON.parse(data.model.TopModulesByCompletion);
    let jsonNotCompletedList = JSON.parse(data.model.ModulesNotCompletedList);
    let jsonWithNoEnrollmentsList = JSON.parse(data.model.ModulesWithNoEnrollmentsList);
    offerId = data.OfferId
    this.setState({
      count: jsonData.length,
      courseDatasourse: jsonData,
      courseDataSearchResult: jsonData,
      LearnersEnrolledChart: jsonLearnerEnrolled,
      CourseEnrollmentsChart: jsonCourseEnrollments,
      coursesCount: data.coursesCount,
      lessonsCount: data.lessonsCount,
      quizzesCount: data.quizzesCount,
      TopModulesByEnrollment: jsonByEnrollment,
      TopModulesByCompletion: jsonByCompletion,
      LearnersEnrolled: data.LearnersEnrolled,
      CourseCompletions: data.CourseCompletions,
      ModulesNotCompleted: jsonNotCompletedList,
      ModulesWithNoEnrollments: jsonWithNoEnrollmentsList,
      offerId: data.OfferId
    });
  }
  openDialog(data, title) {
    this.setState({ hideDialog: false, dataList: data, titleDialog: title });
  }
  _closeDialog() {
    this.setState({ hideDialog: true, dataList: [], titleDialog: "" });
  };
  _onActiveItemChanged = (item) => {
    const courseUrl = getCoursePageUrl(this.state.offerId, item.ModuleId, item.ModuleName);
    this.props.history.push(courseUrl);
  }

  _onSearch(val) {
    trackEvent({
      name: IEventNames.courseSearchChange,
      pageName: IEventPages.analytics,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      const courses = this.state.courseDatasourse.filter(data => (data.ModuleName.toLowerCase().indexOf(val.toLowerCase()) != -1));
      this.setState({
        courseDataSearchResult: [ ...courses ],
        count: courses.length
      });
    } else {
      Alert.error(this.props.translate('EnterThreeCharacters'));
    }
  }

  _onchangeSearch(val) {
    if (val && val.target && !val.target.value) {
      this.setState({
        courseDataSearchResult: [ ...this.state.courseDatasourse ],
        count: this.state.courseDatasourse.length
      });
    }
  }

  clearSearch = () => {
    this.setState({
      courseDataSearchResult: [ ...this.state.courseDatasourse ],
      count: this.state.courseDatasourse.length
    });
  }

  render() {
    const { translate } = this.props;
    const { learnerChart, courseChart, hideDialog, dataList, titleDialog, CategoriesObj, CourseCompletions, LearnersEnrolled, courseDatasourse, courseDataSearchResult, count, LearnersEnrolledChart, CourseEnrollmentsChart, coursesCount, lessonsCount, quizzesCount, TopModulesByEnrollment, TopModulesByCompletion, ModulesWithNoEnrollments, ModulesNotCompleted } = this.state;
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
    let progressDiv = null;
    if (TopModulesByEnrollment.length > 0) {
      let maxValue = Math.max.apply(Math, TopModulesByEnrollment.map(tm => { return tm.LearnersEnrolled; }));
      progressDiv = <ProgressBox heading={translate('TopCourses', { 0: translate(CoursesMap) })} caption={translate('ByEnrolments')}>
        {TopModulesByEnrollment.map((itm, idx) => {
          const { ModuleName: name, LearnersEnrolled: value } = itm;
          const ariaLabel = getFormattedResource(translate('TopCourseBarEnrolledAriaLabel'), [value, name]);
          return (<LearnersBar key={idx} data={itm} value={value} name={name} maxValue={maxValue} ariaLabel={ariaLabel} />)
        })}
      </ProgressBox>
    } else {
      progressDiv = null;
    }
    let col2 = null;
    if (ModulesWithNoEnrollments.length > 0) {
      col2 = <ListBox datasource={ModulesWithNoEnrollments} heading={translate('CoursesWith', { 0: translate(CoursesMap) })} caption={translate('NoEnrolments')} opendialog={this.openDialog.bind(this)} translate={translate}>
        <ul className="ul-list-courseName">
          {ModulesWithNoEnrollments.slice(0, 5).map((itm, idx) => {
            return (<li key={idx}>{itm.ModuleName}</li>)
          })}
        </ul>
      </ListBox>
    } else {
      col2 = null;
    }
    let col22 = null;
    if (ModulesNotCompleted.length > 0) {
      col22 = <ListBox datasource={ModulesNotCompleted} heading={translate('CoursesWith', { 0: translate(CoursesMap) })} caption={translate('NoCompletions')} opendialog={this.openDialog.bind(this)} translate={translate}>
        <ul className="ul-list-courseName">
          {ModulesNotCompleted.slice(0, 5).map((itm, idx) => {
            return (<li key={idx}>{itm.ModuleName}</li>)
          })}
        </ul>
      </ListBox>
    } else {
      col22 = null;
    }
    let completionDiv = null;
    if (TopModulesByCompletion.length > 0) {
      let maxValue = Math.max.apply(Math, TopModulesByCompletion.map(tm => { return tm.LearnersCompleted; }));
      completionDiv = <ProgressBox heading={translate('TopCourses', { 0: translate(CoursesMap) })} caption={translate('ByCompletions')}>
        {TopModulesByCompletion.map((itm, idx) => {
          const { ModuleName: name, LearnersCompleted: value } = itm;
          const ariaLabel = getFormattedResource(translate('TopCourseBarCompletedAriaLabel'), [value, name]);
          return (<LearnersBar key={idx} data={itm} value={value} name={name} maxValue={maxValue} ariaLabel={ariaLabel} />)
        })}
      </ProgressBox>
    } else {
      completionDiv = null;
    }
    let tableGrid = null;
    if (count > 0) {
      const downloadUrl = getCoursesDownloadUrl(this.state.offerId);
      tableGrid =
        <React.Fragment>
          <div className="pad-hor-20">
            <DetailsGridHeader gridName="Course" title={translate(CoursesMap)} count={count} downloadUrl={downloadUrl} />
            <SearchBox
              styles={searchBoxPadding}
              placeholder={translate('SearchBoxPlaceholder')}
              onSearch={newValue => this._onSearch(newValue)}
              onChange={newValue => this._onchangeSearch(newValue)}
              ariaLabel="Course search"
              onClear={this.clearSearch}
            />
          </div>
          <ScrollableDetailsGrid
            isHeaderInfoIcon={false}
            items={courseDataSearchResult}
            onActiveItemChanged={this._onActiveItemChanged}
            columns={getCourseColumns(translate)}
            ariaLabelForGrid="Courses Grid"
            rowsClickable={true}
            enableRowTooltip={true}
          />
        </React.Fragment>
    } else {
      tableGrid = null;
    }
    return (<div className="main-wrapper-small ms-bgColor-neutralLighter analyticsMainWrapper">
      <div className="main-top-head-sticky main-top-head-sticky-small analyticsMainWrapper">
        <div className="head-title-top ms-fontColor-white" style={divStyle}>
          <div className="ms-clearfix analyticsBodyContent">
            <div className="pull-left">
              <div className="media-main-analytics">
                <div className="media-head-right">
                  <h4 tabIndex="-1" ref={this.componentTitle} className="ms-fontSize-l ms-fontWeight-semibold text-trucate">{(SuperAdministrator == 'True') ? <NavLink to="/analytics">{translate('Overview')}</NavLink> : translate('Overview')} {'>'} {CategoriesObj.OfferName}</h4>
                  <small className="ms-fontSize-mi ms-fontWeight-semilight">
                    {coursesCount > 0 && (coursesCount + (coursesCount > 1 ? ` ` + translate(CoursesMap) + ` | ` : ` ` + translate(CourseMap) + ` | `))}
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
      <div className="main-body-content pad-0 analyticsBodyContent">
        <div className="ms-pivot-head">
          <Pivot>
            <PivotItem linkText={<TooltipHost content={translate('UniqueLearnersEnroledCategory', { 0: translate(CollegeMap) })} calloutProps={{ gapSpace: 0 }}>{translate('CourseEnrolments', { 0: translate(CourseMap) })}</TooltipHost>} itemCount={LearnersEnrolled}>
              <div className="tab-content-pivot">
                <div className="rounded-white-box">
                  <LineChart
                    DataSource={LearnersEnrolledChart}
                    series={learnerChart}
                    translate={translate}
                  />
                </div>
                <div className="ms-Grid-row">
                  {progressDiv}
                  {col2}
                </div>
              </div>
            </PivotItem>
            <PivotItem linkText={<TooltipHost className="ms-tooltip-top" tooltipProps={{ onRenderContent: () => { return (<div dangerouslySetInnerHTML={{ __html: translate('CourseCompletionsAcrossAllCoursesCategory', { 0: translate(CoursesMap), 1: translate(CollegeMap), 2: translate(CourseMap), 3: translate(CourseMap) }) }}></div>); } }} calloutProps={{ gapSpace: 0 }}>{translate('CourseCompletions', { 0: translate(CourseMap) })}</TooltipHost>} itemCount={CourseCompletions} >
              <div className="tab-content-pivot">
                <div className="rounded-white-box">
                  <LineChart
                    DataSource={CourseEnrollmentsChart}
                    series={courseChart}
                    translate={translate}
                  />
                </div>
                <div className="ms-Grid-row">
                  {completionDiv}
                  {col22}
                </div>
              </div>
            </PivotItem>
          </Pivot>
        </div>
        {tableGrid}
      </div>
      <DialogBox hideDialog={hideDialog} closeDialog={this._closeDialog.bind(this)} datasource={dataList} title={titleDialog} translate={translate} />
    </div>)
  }
}

export default withLocalize(Category);
