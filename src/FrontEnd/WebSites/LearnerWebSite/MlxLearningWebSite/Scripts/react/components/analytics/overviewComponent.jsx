import React from 'react';
import DOMPurify from 'dompurify';
import { withLocalize } from 'react-localize-redux';
import { styles } from './../utilities/styles.jsx';
import LineChart from './lineChart.jsx';
import ScrollableDetailsGrid from './ScrollableDetailsGrid.jsx';
import LearnersBar from './learnersBar.jsx';
import { getanalyticsAjax, getLearnersEnrolledSeries, getCourseEnrollmentsSeries, ListBox, ProgressBox, DialogBox, getCategoryColumns } from './../utilities/analyticshelper.jsx';
import { getCategoryPageUrl, categoriesDownloadUrl } from './../utilities/ApiPathConstants.jsx';
import { PivotItem, Pivot } from 'office-ui-fabric-react/lib/Pivot';
import { TooltipHost } from 'office-ui-fabric-react/lib/Tooltip';
import { SearchBox } from 'office-ui-fabric-react/lib/SearchBox';
import Alert from 'react-s-alert';
import { getScheduledJobTimeLocale, getFormattedResource } from './../utilities/commonhelper.jsx';
import DetailsGridHeader from './DetailsGridHeader.jsx';
import * as constants from './../utilities/constants.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const divStyle = {
  background: styles.background,
}

const {
  CoursesMap,
  CourseMap,
  CollegesMap,
  CollegeMap
} = window;

const searchBoxPadding = { root: { marginBottom: 16 } };

class Overview extends React.Component {
  constructor(props) {
    super(props);
    this.componentTitle = React.createRef();
    this.state = {
      count: 0,
      categoriesCount: 0,
      coursesCount: 0,
      lessonsCount: 0,
      quizzesCount: 0,
      LearnersEnrolled: 0,
      CourseCompletions: 0,
      categoriesDataSource: [],
      categoriesDataSearchResult: [],
      LearnersEnrolledChart: null,
      CourseEnrollmentsChart: null,
      TopModulesByEnrollment: [],
      TopModulesByCompletion: [],
      ModulesWithNoEnrollments: [],
      ModulesNotCompleted: [],
      hideDialog: true,
      dataList: [],
      titleDialog: ""
    };
    this._onSearch = this._onSearch.bind(this);
    this._onchangeSearch = this._onchangeSearch.bind(this);

    /** Refs to display tooltip on keyboard focus */
    this.enrollmentsToolTipRef = React.createRef();
    this.completionsToolTipRef = React.createRef();
  }

  /** To dynamically render the PivotItem button with Tooltip wrapped over header text */
  onRenderItemLink = (content, tooltipRef) => (properties, defaultRenderer) => {
    return (
      <TooltipHost content={content} calloutProps={{ gapSpace: 0 }} componentRef={tooltipRef}>
        {defaultRenderer(properties)}
      </TooltipHost>
    );
  };

  onMenuItemFocus = (tooltipRef) => () => {
    if (tooltipRef.current) {
      tooltipRef.current.show();
    }
  };

  componentDidMount() {
    getanalyticsAjax(this.getCategoriesCallback.bind(this), this.props.translate);
    this.componentTitle.current.focus();
  }

  getCategoriesCallback(data) {
    let jsonData = JSON.parse(data.model.Categories);
    let jsonLearnerEnrolled = JSON.parse(data.model.LearnersEnrolledOverTime);
    let jsonCourseEnrollments = JSON.parse(data.model.CourseEnrollmentsAndCompletionsOverTime);
    let jsonByEnrollment = JSON.parse(data.model.TopModulesByEnrollment);
    let jsonByCompletion = JSON.parse(data.model.TopModulesByCompletion);
    let jsonNotCompletedList = JSON.parse(data.model.ModulesNotCompletedList);
    let jsonWithNoEnrollmentsList = JSON.parse(data.model.ModulesWithNoEnrollmentsList);
    this.setState({
      count: jsonData.length,
      categoriesDataSource: jsonData,
      categoriesDataSearchResult: jsonData,
      LearnersEnrolledChart: jsonLearnerEnrolled,
      CourseEnrollmentsChart: jsonCourseEnrollments,
      categoriesCount: data.categoriesCount,
      coursesCount: data.coursesCount,
      lessonsCount: data.lessonsCount,
      quizzesCount: data.quizzesCount,
      TopModulesByEnrollment: jsonByEnrollment,
      TopModulesByCompletion: jsonByCompletion,
      LearnersEnrolled: data.LearnersEnrolled,
      CourseCompletions: data.CourseCompletions,
      ModulesNotCompleted: jsonNotCompletedList,
      ModulesWithNoEnrollments: jsonWithNoEnrollmentsList
    });
  }

  openDialog(data, title) {
    this.setState({ hideDialog: false, dataList: data, titleDialog: title });
  }
  _closeDialog() {
    this.setState({ hideDialog: true, dataList: [], titleDialog: "" });
  };

  _onActiveItemChanged = (item) => {
    const categoryUrl = getCategoryPageUrl(item.OfferId, item.OfferName);
    this.props.history.push(categoryUrl);
  }

  _onSearch(val) {
    trackEvent({
      name: IEventNames.categorySearchChange,
      pageName: IEventPages.analytics,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      const categories = this.state.categoriesDataSource.filter(data => (data.OfferName.toLowerCase().indexOf(val.toLowerCase()) != -1));
      this.setState({
        categoriesDataSearchResult: [ ...categories ],
        count: categories.length
      });
    } else {
      Alert.error(this.props.translate('EnterThreeCharacters'));
    }
  }

  _onchangeSearch(val) {
    if (val && val.target && !val.target.value) {
      this.setState({
        categoriesDataSearchResult: [ ...this.state.categoriesDataSource ],
        count: this.state.categoriesDataSource.length
      });
    }
  }

  clearSearch = () => {
    this.setState({
      categoriesDataSearchResult: [ ...this.state.categoriesDataSource ],
      count: this.state.categoriesDataSource.length
    });
  }

  render() {
    const { translate } = this.props;
    const { hideDialog, dataList, titleDialog, CourseCompletions, LearnersEnrolled, categoriesDataSource, categoriesDataSearchResult, count, LearnersEnrolledChart, CourseEnrollmentsChart, categoriesCount, coursesCount, lessonsCount, quizzesCount, TopModulesByEnrollment, TopModulesByCompletion, ModulesWithNoEnrollments, ModulesNotCompleted } = this.state;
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
      let maxValue = Math.max.apply(Math, TopModulesByEnrollment.map(tm => { return tm.TotalLearners; }));
      progressDiv = <ProgressBox heading={translate('TopCourses', { 0: translate(CoursesMap) })} caption={translate('ByEnrolments')}>
        {TopModulesByEnrollment.map((itm, idx) => {
          const { ModuleName: name, TotalLearners: value } = itm;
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
            return (<li key={idx}>{itm.CourseName}</li>)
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
            return (<li key={idx}>{itm.CourseName}</li>)
          })}
        </ul>
      </ListBox>
    } else {
      col22 = null;
    }
    let completionDiv = null;
    if (TopModulesByCompletion.length > 0) {
      let maxValue = Math.max.apply(Math, TopModulesByCompletion.map(tm => { return tm.TotalLearnersCompleted }));
      completionDiv = <ProgressBox heading={translate('TopCourses', { 0: translate(CoursesMap) })} caption={translate('ByCompletions')}>
        {TopModulesByCompletion.map((itm, idx) => {
          const { ModuleName: name, TotalLearnersCompleted: value } = itm;
          const ariaLabel = getFormattedResource(translate('TopCourseBarCompletedAriaLabel'), [value, name]);
          return (<LearnersBar key={idx} data={itm} value={value} name={name} maxValue={maxValue} ariaLabel={ariaLabel} />)
        })}
      </ProgressBox>
    } else {
      completionDiv = null;
    }
    let tableGrid = null;
    if (count > 0) {
      tableGrid =
        <React.Fragment>
          <div className="pad-hor-20">
            <DetailsGridHeader gridName="Category" title={translate(CollegesMap)} count={count} downloadUrl={categoriesDownloadUrl} />
            <SearchBox
              styles={searchBoxPadding}
              placeholder={translate('SearchBoxPlaceholder')}
              onSearch={newValue => this._onSearch(newValue)}
              onChange={newValue => this._onchangeSearch(newValue)}
              onClear={this.clearSearch}
              ariaLabel="Category search"
            />
          </div>
          <ScrollableDetailsGrid
            isHeaderInfoIcon={false}
            items={categoriesDataSearchResult}
            columns={getCategoryColumns(translate)}
            onActiveItemChanged={this._onActiveItemChanged}
            ariaLabelForGrid="Categories Grid"
            rowsClickable={true}
          />
        </React.Fragment>
    } else {
      tableGrid = null;
    }
    return (
      <div className="main-wrapper-small ms-bgColor-neutralLighter analyticsMainWrapper">
        <div className="main-top-head-sticky main-top-head-sticky-small analyticsMainWrapper">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-clearfix analyticsBodyContent">
              <div className="pull-left">
                <div className="media-main-analytics">
                  <div className="media-head-right">
                    <h4 tabIndex="-1" ref={this.componentTitle} className="ms-fontSize-l ms-fontWeight-semibold text-trucate analyticsoverview">{translate('Overview')}</h4>
                    <small className="ms-fontSize-mi ms-fontWeight-semilight">
                      {categoriesCount > 0 && (categoriesCount + (categoriesCount > 1 ? ` ` + translate(CollegesMap) + ` | ` : ` ` + translate(CollegeMap) + ` | `))}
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
              <PivotItem
                linkText={translate('TotalUsers')}
                itemCount={LearnersEnrolled}
                headerButtonProps={{
                  onFocus: this.onMenuItemFocus(this.enrollmentsToolTipRef)
                }}
                onRenderItemLink={this.onRenderItemLink(translate('TotalUsersOnThePlatform'), this.enrollmentsToolTipRef)}
              >
                <div className="tab-content-pivot">
                  <div className="rounded-white-box">
                    <LineChart
                      DataSource={LearnersEnrolledChart}
                      series={getLearnersEnrolledSeries(translate)}
                      translate={translate}
                    />
                  </div>
                  <div className="ms-Grid-row sub-graphs-container">
                    {progressDiv}
                    {col2}
                  </div>
                </div>
              </PivotItem>
              <PivotItem
                linkText={translate('CourseCompletions', { 0: translate(CourseMap) })}
                itemCount={CourseCompletions}
                headerButtonProps={{
                  onFocus: this.onMenuItemFocus(this.completionsToolTipRef)
                }}
                onRenderItemLink={this.onRenderItemLink(<div dangerouslySetInnerHTML={{ __html: DOMPurify.sanitize(translate('CompletionsOfCoursesInThisCategories', { 0: translate(CoursesMap), 1: translate(CollegesMap), 2: translate(CourseMap), 3: translate(CourseMap) })) }}></div>, this.completionsToolTipRef)}
              >
                <div className="tab-content-pivot">
                  <div className="rounded-white-box">
                    <LineChart
                      DataSource={CourseEnrollmentsChart}
                      series={getCourseEnrollmentsSeries(translate)}
                      translate={translate}
                    />
                  </div>
                  <div className="ms-Grid-row sub-graphs-container">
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
      </div>
    )
  }
}

export default withLocalize(Overview);
