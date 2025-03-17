import React from 'react';
import DOMPurify from 'dompurify';
import { SearchBox, Icon, DefaultButton, IconButton, Pivot, PivotLinkSize, PivotItem, TooltipHost } from '@fluentui/react';
import Alert from 'react-s-alert';
import { parenticonbutton, fetchInstructorMenuIcon } from '../utilities/commonContentHelper.jsx';
import { childiconbutton } from '../utilities/courseHelper.jsx';
import { NavLink } from "react-router-dom";
import { navbarActionButtonStyles, addIconButtonStyle } from '../utilities/styles';
import * as constants from './../utilities/constants.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';
import { getLearningPathData } from '../utilities/learningPathHelper';

const {
  SuperAdministrator,
  Administrator,
  Instructor,
  LearningPathAdministrator
} = window;
const ContentTabStyles = {
  root: {
    borderBottom: '2px solid #E1E1E1'
  },
  linkIsSelected: {
    selectors: {
      ':before': {
        backgroundColor: '#6C179A'
      }
    }
  }
};

const searchBoxPadding = { root: { margin: '10px 10px 10px 10px' } };

class SideNavbar extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      searchResultParentList: this.props.parentlist,
      searchResultChildList: this.props.childlist,
      showSearchResult: false,
      selectedId: window.location.pathname.substr(window.location.pathname.indexOf('/learningpath/') + 14),
    }

    this._OnTabClick = this._OnTabClick.bind(this);
    this._onSearch = this._onSearch.bind(this);
    this._onchangeSearch = this._onchangeSearch.bind(this);
  }

  _onSearch(val) {
    trackEvent({
      name: IEventNames.courseSearchChange,
      pageName: IEventPages.sideNavBar,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    const searchResultfilterFunction = (...arrayCollection) => {
      let returnArray = arrayCollection.filter((value, index, self) => {
        return self.indexOf(value) === index;
      });
      return returnArray;
    }

    const matchListFilterFunction = (arrayCollection, isParent = false) => {
      const lang = constants.appLanguages[this.props.selectedLanguage]?.code;
      const returnArray = arrayCollection.filter((arrItem) => {
        const name = (this.props.isLearningPath || isParent) ? getLearningPathData(arrItem, lang, "Names") : arrItem.Name;
        return name.toLowerCase().indexOf(val.toLowerCase()) != -1;
      });
      return returnArray;
    }

    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      let searchResultMatchingParentList = matchListFilterFunction(this.props.parentlist, true);
      
      if(!this.props.isLearningPath){
        let searchResultMatchingChildList = matchListFilterFunction(this.props.childlist);
        let searchResultDerivedFromChildItems = searchResultMatchingChildList.map((childItem) => {
          return this.props.childToParentMap.get(childItem.Id);
        });

        let searchResultDerivedFromParentItems = [];
        searchResultMatchingParentList.map((parentItem) => {
          searchResultDerivedFromParentItems = [...searchResultDerivedFromParentItems, ...this.props.parentToChildMap.get(parentItem.Id)];
        });

         //[TODO] self.indexOf is O(N^2), will move it to map/set in future if needed.
      this.setState({
        showSearchResult: true,
        searchResultParentList: searchResultfilterFunction(...searchResultDerivedFromChildItems, ...searchResultMatchingParentList), 
        searchResultChildList: searchResultfilterFunction(...searchResultMatchingChildList, ...searchResultDerivedFromParentItems)  
      });
      } else{      
        this.setState({
          showSearchResult: true,
          searchResultParentList: searchResultfilterFunction(...searchResultMatchingParentList)  
        });
      }    
    } else {
      Alert.error(this.props.translate('EnterThreeCharacters'));
    }
  }

  _onchangeSearch(val) {
    if (val && val.target && !val.target.value) {
      this.setState({
        showSearchResult: false,
      });
    }
  }

  _OnTabClick(item) {
    if (item && item.props && item.props.itemKey) {
      window.location.assign('/' + item.props.itemKey + '/home');
    }
  }

  getLearningPathActiveClass = (parentItemId, initialId) => {
    if ((window.location.pathname.indexOf('/learningpath/home') > -1) && (parentItemId == initialId)) {
        return 'active-learning-path';
      } else {
        return (window.location.pathname.indexOf(`/learningpath/${parentItemId}`) > -1) && (parentItemId == this.state.selectedId) ? 'active-learning-path' : '';
      }
  }

  updateSelectedId = (selectedId) => {
    this.setState({
      selectedId: selectedId.toString(),
    })
  }

  clearSearch = () => {
    this.setState({
      showSearchResult: false,
    });
  }

  render() {
    const {
      selectedLanguage,
      loading,
      parentlist,
      childlist,
      parentCollapse,
      componentstate,
      childdropdown,
      childDialog,
      AddNewParent,
      lbladdnewparent,
      lbladdnewIcon,
      lbladdnewchild,
      manageAdmin,
      activeTab,
      isLearningPath,
      translate,
      showMarketPlaceDialog,
      addOrUploadCourse,
      categoryForImport,
      categoryId
    } = this.props;
    const { searchResultParentList, searchResultChildList, showSearchResult } = this.state;
    let parentFinalList = [];
    let childFinalList = [];
    const currentLanguage = constants.appLanguages[selectedLanguage]?.code;
    if (showSearchResult) {
      parentFinalList = searchResultParentList;
      childFinalList = searchResultChildList;
    }
    else {
      parentFinalList = parentlist;
      childFinalList = childlist;
    }
    return (
      <div className="nav-sub-sidebar">
        <Pivot
          headersOnly={true}
          linkSize={PivotLinkSize.large}
          selectedKey={activeTab}
          onLinkClick={this._OnTabClick}
          id="contentTabs"
          styles={ContentTabStyles}>
          {(Instructor === "True" || Administrator === "True") && <PivotItem headerText={translate('CategoryTabText')} itemKey="Administration" ariaLabel="Categories" headerButtonProps={{ "data-automation-id": "categories-tab" }} />}
          {LearningPathAdministrator === "True" && <PivotItem headerText={translate('LearningPathSectionText')} itemKey="learningpath" ariaLabel="Learning Path" headerButtonProps={{ "data-automation-id": "learning-paths-tab" }} />}
        </Pivot>

        {(<SearchBox
          styles={searchBoxPadding}
          placeholder={isLearningPath ? translate('SearchLearningPaths'): translate('SearchCategoriesOrCourses')}
          onSearch={newValue => this._onSearch(newValue)}
          onChange={newValue => this._onchangeSearch(newValue)}
          ariaLabel={isLearningPath ? translate('SearchLearningPaths'): translate('SearchCategoriesOrCourses')}
          onClear={this.clearSearch}
          data-automation-id="search-courses-or-categories-input"
        />)}

        <ul className="nav-sub-menu">
          {parentFinalList.map((parentitem, parentIndex) => {
            return (
              <li key={`parent-id-${parentitem.Id}-${parentIndex}`}>
                <div className="header-collapse">
                  <div role="presentation" tabIndex="0" onKeyPress={((e) => !isLearningPath && parentCollapse(parentitem.Id))} onClick={((e) => !isLearningPath && parentCollapse(parentitem.Id))} className={`panel_header ms-fontColor-neutralPrimary ${isLearningPath ? this.getLearningPathActiveClass(parentitem.Id, parentFinalList[0].Id) : ''}`} >
                    {!isLearningPath &&
                      <Icon
                        tabIndex="0"
                        role="button"
                        aria-label={`Toggle ${(componentstate.categoryId === parentitem.Id) ? 'expand' : 'collapse'}`}
                        onClick={((e) => parentCollapse(parentitem.Id))}
                        iconName={showSearchResult ? '' : (componentstate.categoryId === parentitem.Id ? 'ChevronUp' : 'ChevronDown')}
                        className='ms-IconExample ms-fontSize-m'
                        aria-expanded={componentstate.categoryId === parentitem.Id}
                      />
                    }
                    <img src={parentitem.Logo ? parentitem.Logo : "/Content/images/media_fallback_icon_350px.png"} alt={translate('ImageLogo')} />
                    {!isLearningPath &&
                      <span className="categoryTitle ms-font-l ms-fontWeight-semibold" title={DOMPurify.sanitize(getLearningPathData(parentitem, currentLanguage, "Names"))} data-automation-id={`category-id-${parentitem.Id}`}>
                        {DOMPurify.sanitize(getLearningPathData(parentitem, currentLanguage, "Names"))}
                      </span>
                    }
                    {isLearningPath &&
                      <NavLink
                        to={`/learningpath/${parentitem.Id}`}
                        activeClassName="active"
                        title={DOMPurify.sanitize(getLearningPathData(parentitem, currentLanguage, "Names"))}
                        aria-label={DOMPurify.sanitize(getLearningPathData(parentitem, currentLanguage, "Names"))}
                        className="learningPathTitle"
                        onClick={() => this.updateSelectedId(parentitem.Id)}
                      >
                        <span className="ms-font-l ms-fontWeight-semibold" title={DOMPurify.sanitize(getLearningPathData(parentitem, currentLanguage, "Names"))}>
                          {DOMPurify.sanitize(getLearningPathData(parentitem, currentLanguage, "Names"))}
                        </span>
                      </NavLink>
                    }
                    {!parentitem.HasEditAccess &&
                      <TooltipHost
                      content={translate("CommonContent")}
                      calloutProps={{ gapSpace: 0 }}
                      >
                          <Icon iconName="Globe" className="globe-icon" />
                      </TooltipHost>
                    }
                    {(SuperAdministrator === 'True' || Administrator === 'True') && !isLearningPath && parentitem.HasEditAccess &&
                      <IconButton
                        role="button"
                        className="icon-add"
                        iconProps={{ iconName: 'Add' }}
                        title={lbladdnewchild}
                        styles={addIconButtonStyle}
                        ariaLabel={DOMPurify.sanitize(getLearningPathData(parentitem, currentLanguage, "Names")) + ' Add Course'}
                        onClick={((e) => childDialog(e, parentitem))}
                        data-automation-id="add-course-btn"
                      />
                    }
                    {((SuperAdministrator === 'True' || Administrator === 'True' || LearningPathAdministrator === 'True') && parenticonbutton(this.props, parentitem, isLearningPath)) || (Instructor === 'True' && fetchInstructorMenuIcon(this.props, parentitem))}
                  </div>
                </div>
                { !isLearningPath &&
                  <div className={showSearchResult ? "collapse in" : ("collapse" + (componentstate.categoryId === parentitem.Id ? ' in' : ''))}>
                    {[...childFinalList.filter((child) => {
                      return child.ParentId === parentitem.Id;
                    }), ...(parentitem.HasEditAccess ? [{
                      isNotACourse: true,
                      title: translate("AddOrImportCourse"),
                    }] : [])].map((childitem) => {
                      return (
                        <>
                          {childitem.isNotACourse ?
                          <div role="navigation" key={`category-${parentitem.Id}`} className="sub-div" onClick={() => addOrUploadCourse(parentitem)}>
                            <NavLink
                              tabIndex={0}
                              role="link"
                              to={`/category/import/${parentitem.Id}`}
                              className={`ms-fontSize-mPlus ms-fontWeight-semilight import-course-item navcourseId` + parentitem.Id}
                              activeClassName="active"
                              title={childitem.title}
                              aria-label={childitem.title}
                              isActive={() => !!categoryForImport && categoryForImport.Id === parentitem.Id}
                              data-automation-id="add-or-upload-course-btn"
                            >
                              {childitem.title}
                            </NavLink>
                          </div> :
                          <div role="navigation" key={`child-id-${childitem.Id}`} className="sub-div" onClick={() => this.props.updateSelectedCourse(childitem)}>
                            <NavLink
                              tabIndex={0}
                              role="link"
                              to={`/course/${childitem.Id}`}
                              className={`ms-fontSize-mPlus ms-fontWeight-semilight navcourseId` + childitem.Id}
                              activeClassName="active"
                              title={childitem.Name}
                              aria-label={childitem.Name}
                              isActive={(match, location) => {
                                if ((location.pathname.indexOf('/Administration/home') > -1) && ((childFinalList.length > 0) && childFinalList[0].Id == childitem.Id)) {
                                  return true;
                                } else {
                                  return (location.pathname.substr(location.pathname.indexOf('/course/')+8) == childitem.Id);
                                }
                              }}
                            >
                              <img className="course-image" src={childitem.Logo || "/Content/images/media_fallback_icon_350px.png"} alt={translate('ImageLogo')} />
                              <span className="course-name">{childitem.Name}</span>
                            </NavLink>
                            {childdropdown === "course" && childiconbutton(this.props, parentitem, childitem)}
                          </div>
                          }
                        </>
                      )
                    })
                    }
                  </div>
                }
              </li>
            )
          })}
          {parentlist.length == 0 && !loading &&
            <div className="no-content-sidebar">
              <img src="/Content/images/NoContentSidebar.svg" alt={translate('NoContent')} />
              <div className="no-content-title">{`${isLearningPath ? translate('NoLearningPathCreated') : translate('NoCategoryCreated')}`}</div>
              <div className="no-content-subtitle">{isLearningPath ? translate('CreateLearningPathPrompt') : translate('CreateCategoryPrompt')}</div>
            </div>
          }
        </ul>
        {(SuperAdministrator === "True" || (isLearningPath && LearningPathAdministrator === "True") || (!isLearningPath && Administrator === "True")) &&
          <div className="add-new-content">
            <DefaultButton
              role="button"
              description={lbladdnewparent}
              ariaLabel={lbladdnewparent}
              ariaDescription={lbladdnewparent}
              onClick={AddNewParent}
              text={lbladdnewparent}
              iconProps={{
                iconName: lbladdnewIcon,
                styles: { root: { fontSize: 16 } }
              }}
              styles={navbarActionButtonStyles}
              data-automation-id="new-parent-content-btn"
            />
            {!!parentFinalList.length && !isLearningPath && <DefaultButton
              className="category-marketplace-button"
              role="button"
              description={translate("Marketplace")}
              ariaLabel="Marketplace"
              ariaDescription="Marketplace"
              onClick={() => showMarketPlaceDialog()}
              text={translate("Marketplace")}
              iconProps={{
                iconName: "ShoppingCart",
                styles: { root: { fontSize: 16 } }
              }}
              styles={navbarActionButtonStyles}
              data-automation-id="market-place-btn"
            />}
          </div>
        }
      </div>
    );
  }
}

export default SideNavbar;
