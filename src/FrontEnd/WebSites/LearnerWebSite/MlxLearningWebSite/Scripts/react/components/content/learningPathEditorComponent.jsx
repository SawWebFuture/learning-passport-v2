import React from 'react';
import DOMPurify from 'dompurify';
import { CommandBar } from 'office-ui-fabric-react/lib/CommandBar';
import { PrimaryButton, DefaultButton, IconButton } from 'office-ui-fabric-react/lib/Button';
import { styles, publishButtonStyle } from './../utilities/styles.jsx';
import ConfirmDialog from './../common/ConfirmDialog.jsx';
import { TooltipHost } from 'office-ui-fabric-react/lib/Tooltip';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { _sortItems } from '../utilities/commonhelper.jsx';
import { Panel, PanelType } from 'office-ui-fabric-react/lib/Panel';
import { GroupedList } from 'office-ui-fabric-react/lib/components/GroupedList/index';
import { getAssignedCourses, manageCategoryCourseList, UpdateLearningPathCourses, getLearningPathData } from '../utilities/learningPathHelper.jsx';
import { Link } from 'office-ui-fabric-react/lib/Link';
import { Checkbox } from 'office-ui-fabric-react/lib/Checkbox';
import MeetingDispatch from '../meeting/teams/src/MeetingDispatch';
import { TeamsMaxParticipationLimit, appLanguages } from '../utilities/constants.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const divStyle = {
  background: styles.background,
}
const iconStyles = { zIndex: 10, icon: { color: 'rgb(51, 51, 51)' } };

class LearningPathEditor extends React.Component {
  _mqBigScreenDesktop = window.matchMedia('screen and (max-width: 1097px)');
  constructor(props) {
    super(props);
    this.state = {
      width: 0,
      childItemWidth: 0,
      learningPathId: this.props.learningPath.Id,
      IsPublished: false,
      disablePublishButton: true,
      isBigScreen: this._mqBigScreenDesktop.matches,
      selectedCourses: [],
      deselectedCourses: [],
      panelCategoriesList: [],
      panelCoursesList: [],
      publishedCourses: [],
      currentCourses: [],
      currentContentData: { categories: [] },
      activeCategoryId: 0,
      draggedItemIndex: 0,
      draggedChildItemIndex: 0,
      showEditCard: false,
      courseCount: 0,
      hideConfirmCategoryDialog: true,
      hideConfirmCourseDialog: true,
      hideMeetingDialog: true,
      enableMeetings: (window.enableMeetings.toLowerCase() === "true") ? true : false
    };

    // this.PublishCourse = this.PublishCourse.bind(this);
    this.ManageUsers = this.ManageUsers.bind(this);
    this.Preview = this.Preview.bind(this);
    this._mqBigScreenDesktop.addEventListener('resize', this._HandleMediaQuery.bind(this));
    this.openAssignCoursePanel = this.openAssignCoursePanel.bind(this);
    this.closeAssignCoursePanel = this.closeAssignCoursePanel.bind(this);
    this.PublishLearningPath = this.PublishLearningPath.bind(this);
    this.updateDimensions = this.updateDimensions.bind(this);
    this.updateDimensions = this.updateDimensions.bind(this);
  }

    getChildActionBarMenu = (translate) => ([
        {
            key: 'newCourses',
            tabIndex: 0,
            id: 'newLessonButton',
            className: 'learning-path-add-categories',
            name: translate('AddCategories'),
            iconProps: {
              iconName: 'PageAdd'
            },
            onClick: () => this.openAssignCoursePanel(),
            buttonStyles: {
                root: {
                    '&.learning-path-add-categories.is-disabled': {
                        pointerEvents: 'auto'
                    },
                }
            }
        }
    ]);

  getMenuItems = (translate) => {
    const hasEditAccess = this.props.learningPath.HasEditAccess;
    const bigScreenMenuItems = hasEditAccess ? [
      {
        key: 'manage',
        iconProps: {
          iconName: 'Badge',
        },
        name: translate('ManageAdmin'),
        onClick: (e) => this.props.manageAdmin(e, this.props.learningPath)
      },
      {
        key: 'edit',
        iconProps: {
          iconName: 'Edit',
        },
        name: translate('EditLearningPath'),
        onClick: () => this.props.editLearningPath(this.props.learningPath)
      },
      {
        key: 'delete',
        iconProps: {
          iconName: 'Delete'
        },
        name: translate('DeleteLearningPath'),
        onClick: () => this.props.DeleteLearningPath(this.props.learningPath.Id)
      }
    ] : [];
    const smallScreenMenuItems = [
      {
        key: 'viewAsLearner',
        iconProps: {
          iconName: "View"
        },
        name: translate('Preview'),
        onClick: this.Preview.bind(this),
      },
      ...(hasEditAccess ? [{
        key: "manageUsers",
        iconProps: {
          iconName: "Group"
        },
        name: translate('ManageUsers'),
        onClick: this.ManageUsers.bind(this),
      }] : []),
      ...bigScreenMenuItems,
    ];
    return !this.state.isBigScreen ? bigScreenMenuItems : smallScreenMenuItems;
  };

  _HandleMediaQuery() {
    this.setState({ isBigScreen: this._mqBigScreenDesktop.matches });
  }

  updateDimensions() {
    let widthSortableList = $("#sortable-basic").width();
    this.setState({ width: widthSortableList, childItemWidth: widthSortableList - 120 });
  }

  componentWillMount() {
    this.updateDimensions();
  }

  componentDidMount() {
    this.updateDimensions();
    window.addEventListener("resize", this.updateDimensions);
    getAssignedCourses(this, this.state.learningPathId);
    let { parentContext, learningPath } = this.props;
    parentContext.setState({ learningPathId: learningPath.Id });
    window.onbeforeunload = function (event) {
      if (!this.state.disablePublishButton) {
        event.stopPropagation();
        return "";
      }
    }.bind(this);
  }

  componentWillUnmount() {
    window.removeEventListener("resize", this.updateDimensions);
    this._mqBigScreenDesktop.removeEventListener('resize', this._HandleMediaQuery.bind(this));
  }

  componentDidUpdate(previousProps, previousState) {
    if (previousProps.learningPath.Id != this.props.learningPath.Id) {
      getAssignedCourses(this, this.props.learningPath.Id);
      this.setState({
        learningPathId: this.props.learningPath.Id,
        IsPublished: false,
        disablePublishButton: true,
        selectedCourses: [],
        deselectedCourses: [],
        panelCategoriesList: [],
        panelCoursesList: [],
        currentCourses: [],
        activeCategoryId: 0,
        showEditCard: false,
        hideConfirmCategoryDialog: true,
        hideConfirmCourseDialog: true,
        hideMeetingDialog: true
      });
    }
  }

  openAssignCoursePanel() {
    this.setState({
      selectedCourses: [],
      deselectedCourses: [],
      showAssignCoursePanel: true
    });
    manageCategoryCourseList(this, true,this.props.learningPath.Id);
  }

  closeAssignCoursePanel() {
    this.setState({ showAssignCoursePanel: false });
  }

  Preview() {
    var url = `/#/learningpath/${this.props.learningPath.Id}`;
    window.open(url, '_blank');
  }

  ManageUsers() {
    this.props.manageUser(null, this.props.learningPath);
  }

  panelHeader(title, itemName, iconName) {
    const { translate } = this.props;
    return (
      <div className="panel-header ms-fontColor-white">
        <Icon iconName={iconName} className='ms-fontSize-su pull-left' aria-label="Panel header" />
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">{title}</h2>
        <h3 className="ms-fontSize-l ms-fontWeight-semibold">{itemName}</h3>
      </div>
    )
  }

  panelFooter(dismiss) {
    const { translate } = this.props;
    return (
      <div className="ms-textAlignRight btn-custom-bgcolor">
        <DefaultButton data-automation-id="cancel-learningpath-btn" role="button" onClick={dismiss} ariaLabel="Cancel">{translate('CancelSmall')}</DefaultButton>
        <PrimaryButton data-automation-id="add-learningpath-btn" role="button" className="ms-button-yellow" onClick={this.ApplyCourse.bind(this)} ariaLabel="Done">{translate('CEDone')}</PrimaryButton>
      </div>
    )
  }

  ApplyCourse() {
    let { selectedCourses, deselectedCourses, assignableCategoryDictionary, assignableCourseDictionary, currentContentData, disablePublishButton, panelCoursesList } = this.state;
    if (selectedCourses.length != 0 || deselectedCourses.length != 0) {
      disablePublishButton = false;
      const eventData = { pageName: IEventPages.learningpath, eventType: IEventTypes.click };
      if (selectedCourses.length != 0) {
        trackEvent({
          name: IEventNames.addCategoriesCoursesLearningPathClick,
          metadata: { selected_courses: selectedCourses},
          ...eventData
        });
      }
      if (deselectedCourses.length != 0) {
        trackEvent({
          name: IEventNames.removeCategoriesCoursesLearningPathClick,
          metadata: { deselected_courses: deselectedCourses},
          ...eventData
        });
      }
    }
    selectedCourses.forEach((selectedCourse) => {
      let courseInfo = assignableCourseDictionary[parseInt(selectedCourse.key)];
      let categoryId = courseInfo.ParentId;
      let viewCategory = { courses: [], lessonCount: 0, courseCount: 0 };
      let categoryIndex = currentContentData.categories.findIndex((item) => { return item.Id === categoryId });
      if (categoryIndex != -1) {
        viewCategory = currentContentData.categories[categoryIndex];
      }
      else {
        viewCategory.DisplayOrder = currentContentData.categories.length;
        currentContentData.categories.push(viewCategory);
      }
      viewCategory.Id = categoryId;
      viewCategory.Name = assignableCategoryDictionary[categoryId].Name;
      viewCategory.Logo = assignableCategoryDictionary[categoryId].Logo;
      let courseIndex = viewCategory.courses.findIndex((courseItem) => { return courseItem.Id == selectedCourse.key });
      if (courseIndex == -1) {
        courseInfo.DisplayOrder = viewCategory.courses.length;
        courseInfo.navigation = '/course/' + courseInfo.Id;
        courseInfo.lessonCount = courseInfo.NumPublishedLessons
        courseInfo.quizCount = courseInfo.NumPublishedKCs;
        viewCategory.courses.push(courseInfo);
        viewCategory.lessonCount = viewCategory.lessonCount + courseInfo.lessonCount;
        viewCategory.courseCount = viewCategory.courseCount + 1;
      }
      let panelCourseIndex = panelCoursesList.findIndex((item) => { return item.Id == selectedCourse.key });
      if (panelCourseIndex != -1) {
        panelCoursesList[panelCourseIndex].IsSelected = true;
      }
    });

    deselectedCourses.forEach((deselectedCourse) => {
      let courseInfo = assignableCourseDictionary[parseInt(deselectedCourse.key)];
      let categoryId = courseInfo.ParentId;
      let categoryIndex = currentContentData.categories.findIndex((item) => { return item.Id === categoryId });
      if (categoryIndex != -1) {
        let viewCategory = currentContentData.categories[categoryIndex];
        // here === comparison will not work as key is stored as string
        let courseIndex = viewCategory.courses.findIndex((courseItem) => { return courseItem.Id == deselectedCourse.key });
        if (courseIndex != -1) {
          viewCategory.courseCount = viewCategory.courseCount - 1;
          viewCategory.lessonCount = viewCategory.lessonCount - viewCategory.courses[courseIndex].lessonCount;
          viewCategory.courses.splice(courseIndex, 1);
        }
        //If there's no course in category, remove that category
        if (viewCategory.courses.length === 0) {
          currentContentData.categories.splice(categoryIndex, 1);
        }
      }
      let panelCourseIndex = panelCoursesList.findIndex((item) => { return item.Id == deselectedCourse.key });
      if (panelCourseIndex != -1) {
        panelCoursesList[panelCourseIndex].IsSelected = false;
      }
    });

    // Update DisplayOrder
    let categoryDisplayOrder = 0;
    currentContentData.categories.forEach(category => {
      category.DisplayOrder = categoryDisplayOrder;
      categoryDisplayOrder = categoryDisplayOrder + 1;
      let courseDisplayOrder = 0;
      category.courses.forEach(course => {
        course.DisplayOrder = courseDisplayOrder;
        courseDisplayOrder = courseDisplayOrder + 1;
      });
    });
    this.closeAssignCoursePanel();
    this.setState({ currentContentData, disablePublishButton, showAssignCoursePanel: false, panelCoursesList });
  }

  PublishLearningPath() {
    let { learningPathId, publishedCourses, assignableCourseDictionary, currentContentData, deselectedCourses, selectedCourses } = this.state;
    let currentViewCopy = _.cloneDeep(currentContentData);
    // Update with flattened Display order
    let displayOrder = 0;
    let reorderedCourses = [];
    currentViewCopy.categories.forEach(category => {
      category.courses.forEach(course => {
        course.DisplayOrder = displayOrder;
        displayOrder = displayOrder + 1;
        let selectedIndex = selectedCourses.findIndex((item) => { return item.key == course.Id });
        let deSelectedIndex = deselectedCourses.findIndex((item) => { return item.key == course.Id });
        if (selectedIndex === -1 && deSelectedIndex === -1) {
          reorderedCourses.push({
            CourseId: course.CourseId,
            MappingId: course.MappingId,
            CategoryId: course.CategoryId,
            DisplayOrder: displayOrder
          });
        }
      })
    })

    //compute deleted courses
    let removedCourseIds = [];
    deselectedCourses.forEach(c => {
      // Here === comparison wont work as key is stored as string
      let index = publishedCourses.findIndex((item) => { return item.CourseId == c.key });
      if (index != -1) {
        removedCourseIds.push(publishedCourses[index].CourseId);
      }
    });

    // Compute newly added Courses
    let addedCourses = [];
    selectedCourses.forEach(c => {
      let index = publishedCourses.findIndex((item) => { return item.CourseId == c.key });
      const categoryId = assignableCourseDictionary[c.key].ParentId;
      let categoryIndex = currentViewCopy.categories.findIndex((item) => { return item.Id === categoryId });
      if (categoryIndex != -1) {
        let courseIndex = currentViewCopy.categories[categoryIndex].courses.findIndex((item) => { return item.Id == c.key });
        if (courseIndex != -1 && index === -1) {
          addedCourses.push({
            CourseId: currentViewCopy.categories[categoryIndex].courses[courseIndex].Id,
            CategoryId: categoryId,
            DisplayOrder: currentViewCopy.categories[categoryIndex].courses[courseIndex].DisplayOrder + 1
          });
        }
      }
    });
    UpdateLearningPathCourses(learningPathId, addedCourses, reorderedCourses, removedCourseIds, this);
    this.setState({ disablePublishButton: true, selectedCourses: [], deselectedCourses: [] });
  }

  _onPanelRenderCell(nestingDepth, item, itemIndex) {
    let { selectedCourses, deselectedCourses, courseCount } = this.state;
    const Divchange = (ev, isChecked) => {
      if (isChecked) {
        selectedCourses.push({ key: ev.currentTarget.name });
        if (deselectedCourses.length > 0) {
          let deselectIndex = deselectedCourses.findIndex((item) => { return item.key == ev.currentTarget.name });
          if (deselectIndex != -1) {
            deselectedCourses.splice(deselectIndex, 1);
          }
        }
        courseCount = courseCount + 1;
      }
      else {
        if (selectedCourses.length > 0) {
          let index = selectedCourses.findIndex((item) => { return item.key == ev.currentTarget.name });
          if (index != -1) {
            selectedCourses.splice(index, 1);
          }
          courseCount = courseCount - 1;
        }
        deselectedCourses.push({ key: ev.currentTarget.name });
      }
      this.setState({ courseCount });
    };

    const uniqueId = item.Id + '-' + item.ParentId;
    return (
      <div data-selection-index={uniqueId} key={uniqueId}>
        <span className='ms-GroupedList-item ms-fontColor-neutralPrimary ms-font-m' key={uniqueId}>
          <Checkbox name={item.Id}
            ariaLabel={item.Name}
            className="ms-custom-checkbox"
            onChange={Divchange}
            key={uniqueId}
            defaultChecked={item.IsSelected}
          />
          {item.Name}
        </span>
      </div>
    );
  }

  _onPanelRenderHeader(props) {
    const toggleCollapse = () => {
      props.onToggleCollapse(props.group);
    };
    const { translate } = this.props;
    return (
      props.group.count !== 0 ?
        (<div data-selection-index={props.group.key} key={props.group.key}>
          <Link role="button" onClick={toggleCollapse} aria-label={props.group.name} aria-pressed={props.group.isCollapsed ? false : true}>
            <Icon aria-label="Toggle collapse" iconName={props.group.isCollapsed ? 'ChevronUp' : 'ChevronDown'} className='ms-IconExample ms-fontSize-m' />
            {props.group.name}
          </Link>
        </div>) : undefined
    );
  }

  EditCategory(item) {
    if (this.state.showEditCard == false || this.state.activeCategoryId != item.Id) {
      this.setState({
        showEditCard: true,
        activeCategoryId: item.Id,
        activeItem: item,
        draggedChildItemIndex: 0
      });
    }
    else {
      this.setState({ showEditCard: false, draggedChildItemIndex: 0 });
    }
  }

  onDragStart = (index) => {
    this.setState({ draggedItemIndex: index });
  };

  onChildDragStart = (index) => {
    this.setState({ draggedChildItemIndex: index });
  };

  onDragOver = (event) => {
    event.preventDefault();
  }

  onDropItem = index => {
    let { currentContentData, draggedItemIndex } = this.state;
    if (draggedItemIndex === index) {
      return false;
    }
    const draggedItem = currentContentData.categories.splice(draggedItemIndex, 1);
    currentContentData.categories.splice(index, 0, draggedItem[0]);
    let startIndex = 0;
    currentContentData.categories.forEach((category) => {
      category.DisplayOrder = startIndex;
      startIndex = startIndex + 1;
    })
    this.setState({ currentContentData, draggedChildItemIndex: 0, disablePublishButton: false });
  }

  onChildDropItem = index => {
    let { currentContentData, activeCategoryId, draggedChildItemIndex } = this.state;
    if (draggedChildItemIndex === index) {
      return false;
    }
    let categoryIndex = currentContentData.categories.findIndex((item) => { return item.Id === activeCategoryId });
    const draggedItem = currentContentData.categories[categoryIndex].courses.splice(draggedChildItemIndex, 1);
    currentContentData.categories[categoryIndex].courses.splice(index, 0, draggedItem[0]);
    let startIndex = 0;
    currentContentData.categories[categoryIndex].courses.forEach((course) => {
      course.DisplayOrder = startIndex;
      startIndex = startIndex + 1;
    })
    this.setState({ currentContentData, disablePublishButton: false });
  }

  ShowDeleteCategoryConfirmDialog(e, category) {
    e.stopPropagation();
    trackEvent({
      name: IEventNames.categoryDeleteClick,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.click,
      metadata: { categoryId: category.Id, courseCount: category.courseCount }
    });
    this.setState({ hideConfirmCategoryDialog: false, selectedCategory: category });
  }

  ShowDeleteCourseConfirmDialog(e, course) {
    e.stopPropagation();
    trackEvent({
      name: IEventNames.courseDeleteClick,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.click,
      metadata: { categoryId: course.CategoryId, courseId: course.CourseId, lessonCount: course.lessonCount }
    });
    this.setState({ hideConfirmCourseDialog: false, selectedCourse: course });
  }

  HideDeleteCategoryConfirmDialog() {
    this.setState({ hideConfirmCategoryDialog: true, selectedCategory: null });
  }

  HideDeleteCourseConfirmDialog() {
    this.setState({ hideConfirmCourseDialog: true, selectedCourse: null });
  }

  DeleteCategory() {
    let { courseCount, currentContentData, deselectedCourses, selectedCategory } = this.state;
    let categoryIndex = currentContentData.categories.findIndex((item) => { return item.Id === selectedCategory.Id });
    currentContentData.categories.splice(categoryIndex, 1);
    selectedCategory.courses.forEach(course => {
      deselectedCourses.push({ "key": course.Id });
    })
    this.setState({ hideConfirmCategoryDialog: true, currentContentData: currentContentData, courseCount: courseCount - selectedCategory.courses.length, deselectedCourses: deselectedCourses, disablePublishButton: false });
  }

  DeleteCourse() {
    let { courseCount, currentContentData, activeCategoryId, deselectedCourses, selectedCourse } = this.state;
    let categoryIndex = currentContentData.categories.findIndex((item) => { return item.Id === activeCategoryId });
    currentContentData.categories[categoryIndex].courseCount = currentContentData.categories[categoryIndex].courseCount - 1;
    currentContentData.categories[categoryIndex].lessonCount = currentContentData.categories[categoryIndex].lessonCount - selectedCourse.lessonCount;
    let courseIndex = currentContentData.categories[categoryIndex].courses.findIndex((item) => { return item.Id === selectedCourse.Id });
    currentContentData.categories[categoryIndex].courses.splice(courseIndex, 1);
    if (currentContentData.categories[categoryIndex].courses.length === 0) {
      currentContentData.categories.splice(categoryIndex, 1);
    }
    deselectedCourses.push({ "key": selectedCourse.Id });
    this.setState({ hideConfirmCourseDialog: true, currentContentData: currentContentData, courseCount: courseCount - 1, deselectedCourses: deselectedCourses, disablePublishButton: false });
  }

    createMeeting() {
      trackEvent({
        name: IEventNames.createMeetingClick,
        pageName: IEventPages.learningpath,
        eventType: IEventTypes.click,
      });
        this.props.manageUser(null, this.props.learningPath, false);
        if (this.props.users) {
            this.setState({
                hideMeetingDialog: false,
            });
        }
    }

  render() {
    const { currentContentData, IsPublished, disablePublishButton, courseCount, showEditCard, activeCategoryId, showAssignCoursePanel, panelCoursesList, panelCategoriesList, hideConfirmCategoryDialog, hideConfirmCourseDialog } = this.state;
    const { learningPath, loading, translate, selectedLanguage } = this.props;

    let { Logo } = learningPath ? learningPath : null;
    const currentLanguage = appLanguages[selectedLanguage]?.code;
    let Name = DOMPurify.sanitize(getLearningPathData(learningPath, currentLanguage, "Names"));
    const imageName = Logo ? Logo : "/Content/images/media_fallback_icon_350px.png";
    const hideCourseLink = window.LearningPathAdministrator && !window.Instructor && !window.Administrator;
    const hasEditAccess = learningPath && learningPath.HasEditAccess;
    return (
      <div className={`main-wrapper ms-bgColor-neutralLighter ${!hasEditAccess && 'lp-top-adjust'}`}>
        <div className="main-top-head-sticky">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-clearfix flex-box">
              <div className="media-main">
                <div className="media-img ms-hiddenMdDown" >
                  <img src={imageName} alt={translate('LearningPathThumbnail')} />
                </div>
                <div className="media-head-right" ref={(menuButton) => this._menuButtonElement = menuButton}>
                  <h4 className="ms-fontSize-l ms-fontWeight-semibold text-trucate" title={Name}>{Name}</h4>
                  {currentContentData.categories.length > 0 &&
                    <small className="ms-fontSize-mi ms-fontWeight-semilight">
                      {currentContentData.categories.length} Categories | {courseCount} Courses
                        </small>
                  }
                </div>
              </div>
              <div className="course-button-group">
                <div className="course-button-sub-group">
                    {this.state.enableMeetings &&
                        <TooltipHost
                            content={
                                (this.state.hideMeetingDialog ||
                                    !(
                                        this.props.users.length >= TeamsMaxParticipationLimit ||
                                        this.props.users.length <= 0
                                    ))
                                    ? translate('CreateMeetingPrompt')
                                    : translate('MaxParticipationPrompt', { 0: translate("LearningPathSectionText").toLowerCase() , 1: TeamsMaxParticipationLimit.toString() })
                            }
                            calloutProps={{ gapSpace: 0 }}
                        >
                            <IconButton
                                role="button"
                                className="icon-rounded"
                                iconProps={{ iconName: "TeamsLogo" }}
                                ariaLabel="Create a meeting"
                                onClick={this.createMeeting.bind(this)}
                            />
                        </TooltipHost>
                    }
                  <TooltipHost content={translate('Preview')} calloutProps={{ gapSpace: 0 }}>
                    <IconButton role="button" className="icon-rounded" iconProps={{ iconName: 'View' }} ariaLabel="Preview" onClick={this.Preview} data-automation-id="preview-btn" />
                  </TooltipHost>
                  {hasEditAccess && <TooltipHost content={translate('ManageUsers')} calloutProps={{ gapSpace: 0 }}>
                    <IconButton role="button" className="icon-rounded" iconProps={{ iconName: 'Group' }} ariaLabel="Manage Users" onClick={this.ManageUsers} data-automation-id="user-list-btn" />
                  </TooltipHost>}
                </div>
                {!!(this.getMenuItems(translate).length) && <TooltipHost content={translate('More')} calloutProps={{ gapSpace: 0 }}>
                  <IconButton
                    id="show-less-moreButton"
                    role="button"
                    className="icon-more icon-rounded"
                    iconProps={{ iconName: 'More' }}
                    ariaLabel="More"
                    menuProps={{
                      shouldFocusOnMount: true,
                      className: "ms-sidebar-callout",
                      items: this.getMenuItems(translate)
                    }}
                  />
                </TooltipHost>}
                <TooltipHost content={translate('Publish')} calloutProps={{ gapSpace: 0 }}>
                  <PrimaryButton
                    role="button"
                    ariaLabel="Publish"
                    iconProps={{ iconName: 'Upload' }}
                    disabled={disablePublishButton || !hasEditAccess}
                    className="ms-button-yellow"
                    text={IsPublished ? translate('Published') : translate('Publish')}
                    styles={publishButtonStyle}
                    onClick={this.PublishLearningPath.bind(this)}
                    data-automation-id="publish-lp-btn"
                  />
                </TooltipHost>
              </div>
            </div>
          </div>
          {hasEditAccess && <div className="ms-container">
            <CommandBar className="commandbarMenu" isSearchBoxVisible={false} items={this.getChildActionBarMenu(translate)} />
          </div>}
        </div>
        {!this.state.hideMeetingDialog && !(this.props.users.length >= TeamsMaxParticipationLimit || this.props.users.length <= 0) &&
            <MeetingDispatch
                parentContext={this.props.parentContext}
                groupName={this.props.learningPath.Name}
                items={this.props.users}
            />
        }
        <div className="main-body-content">
          <div className="ms-container">
            <ul id="sortable-basic">
              {(loading || currentContentData.categories.length > 0) ?
                currentContentData.categories.map((category, rootindex) => {
                  return <li
                    data-displayorder={category.DisplayOrder}
                    className={`ms-listCard sortable ms-fontColor-black ${hasEditAccess ? '' : 'imported-lesson-card'}`}
                    onClick={() => hasEditAccess && this.EditCategory(category)}
                    style={{ width: this.state.width }}
                    key={"LPCategory" + rootindex}
                    data-prefix={"LPCategory"}
                    data-itemid={category.Id}
                    data-activityid={category.Id}
                    draggable={hasEditAccess}
                    onDragStart={() => this.onDragStart(rootindex)}
                    onDragOver={(event) => this.onDragOver(event)}
                    onDrop={() => this.onDropItem(rootindex)}
                  >
                    <span className="index ms-font-mi ms-fontColor-white">{rootindex + 1}</span>
                    <div className="list-image" aria-label={`${DOMPurify.sanitize(category.Name)} learningpath`} role="img" tabIndex={0} onKeyDown={(event) => (event.which === 13 || event.keyCode === 13) && hasEditAccess && this.EditCategory(category)}>
                      <img src={(category.Logo && category.Logo != "") ? category.Logo : "/Content/images/media_fallback_icon_350px.png"} alt={translate('ThumbnailUrl')} />
                    </div>
                    <div className="list-content">
                      <div className="list-context">
                        <h2 className="ms-font-m learningpath-category-title">{DOMPurify.sanitize(category.Name)}</h2>
                        {category.courseCount > 0 && category.lessonCount > 0 &&
                          <div className="learningPathCategorySubtext">{category.courseCount} Courses | {category.lessonCount} Lessons</div>
                        }
                        {category.courseCount > 0 && category.lessonCount == 0 &&
                          <div className="learningPathCategorySubtext">{category.courseCount} Courses</div>
                        }
                      </div>
                      {hasEditAccess && <div className="list-right">
                        <IconButton
                          styles={iconStyles}
                          iconProps={{ iconName: 'Delete' }}
                          title={translate('DeleteLesson')}
                          ariaLabel="Delete Lesson"
                          onClick={((e) => this.ShowDeleteCategoryConfirmDialog(e, category))}
                          data-automation-id="delete-category-btn"
                        />
                      </div>}
                    </div>
                    {showEditCard && category.Id === activeCategoryId &&
                      <React.Fragment>
                        <hr />
                        <ul className="learningpath-child">
                          {category.courses.map((course, childIndex) => {
                            return (
                              <li
                                data-displayorder={course.DisplayOrder}
                                className="ms-listCard sortable ms-fontColor-black learningpath-course-list"
                                style={{ width: this.state.childItemWidth }}
                                key={"LPCourse_" + rootindex + "_" + childIndex}
                                data-prefix={"LPCourse"}
                                data-itemid={course.Id}
                                data-activityid={course.Id}
                                draggable={true}
                                onDragStart={() => this.onChildDragStart(childIndex)}
                                onDragOver={(event) => this.onDragOver(event)}
                                onDrop={() => this.onChildDropItem(childIndex)}
                              >
                                <div className="list-image">
                                  <img src={(course.Logo && course.Logo != "") ? course.Logo : "/Content/images/media_fallback_icon_350px.png"} alt={translate('ThumbnailUrl')} className="learningpath-course-logo" />
                                </div>
                                <div className="list-content">
                                  <div className="list-context">
                                    <div>
                                      {!hideCourseLink &&
                                        <a href={course.navigation} target="_blank" className="ms-font-m learningpath-course-title learningpath-course-title-color">{DOMPurify.sanitize(course.Name)}</a>
                                      }
                                      {hideCourseLink &&
                                        <span className="ms-font-m learningpath-course-title">{DOMPurify.sanitize(course.Name)}</span>
                                      }
                                    </div>
                                    {course.lessonCount > 0 && course.quizCount > 0 &&
                                      <span className="learningPathCategorySubtext">{course.lessonCount} {translate('Lessons')} | {course.quizCount} {translate('Quizzes')}</span>
                                    }
                                    {course.lessonCount > 0 && course.quizCount == 0 &&
                                      <span className="learningPathCategorySubtext">{course.lessonCount} {translate('Lessons')}</span>
                                    }
                                    {course.lessonCount == 0 && course.quizCount > 0 &&
                                      <span className="learningPathCategorySubtext">{course.quizCount} {translate('Quizzes')}</span>
                                    }
                                  </div>
                                  <div className="list-right">
                                    <IconButton
                                      styles={iconStyles}
                                      iconProps={{ iconName: 'Delete' }}
                                      title={translate('DeleteLesson')}
                                      ariaLabel="Delete Lesson"
                                      onClick={((e) => this.ShowDeleteCourseConfirmDialog(e, course))}
                                      data-automation-id="delete-sub-category-btn"
                                    />
                                  </div>
                                </div>
                              </li>
                            )
                          })
                          }
                        </ul>
                      </React.Fragment>
                    }
                  </li>
                })
                :
                <li className="no-content-main">
                  <img src="/Content/images/noCourses.svg" alt={translate('NoCourses')} />
                  <div className="no-content-title">{translate('NoCourseTextAdmin')}</div>
                  <div className="no-content-subtitle">{translate('LearningPathStartAddingCourse')}</div>
                </li>
              }
            </ul>
          </div>
        </div>
        {showAssignCoursePanel == true &&
          <Panel
            className="custom-panel"
            closeButtonAriaLabel="Close panel"
            isFooterAtBottom={true}
            isLightDismiss={true}
            onRenderHeader={this.panelHeader.bind(this, "Add", translate('LearningPathSelectCourse'), "Dictionary")}
            onRenderFooterContent={this.panelFooter.bind(this, this.closeAssignCoursePanel)}
            isOpen={showAssignCoursePanel}
            onDismiss={this.closeAssignCoursePanel}
            type={PanelType.medium}>

            <div className="panel-content-mainbody ms-custom-grouplist" >
              <GroupedList
                items={panelCoursesList}
                onRenderCell={this._onPanelRenderCell.bind(this)}
                groupProps={{
                  onRenderHeader: this._onPanelRenderHeader.bind(this)
                }}
                obj={this.state}
                groups={panelCategoriesList}
              />
            </div>
          </Panel>
        }
        <ConfirmDialog
          confirmDialogProp={hideConfirmCategoryDialog}
          title={translate('DeleteConfirmation')}
          dismissDialog={this.HideDeleteCategoryConfirmDialog.bind(this)}
          saveDialog={this.DeleteCategory.bind(this)} />
        <ConfirmDialog
          confirmDialogProp={hideConfirmCourseDialog}
          title={translate('DeleteConfirmation')}
          dismissDialog={this.HideDeleteCourseConfirmDialog.bind(this)}
          saveDialog={this.DeleteCourse.bind(this)} />
      </div>
    );
  }
}

export default LearningPathEditor;
