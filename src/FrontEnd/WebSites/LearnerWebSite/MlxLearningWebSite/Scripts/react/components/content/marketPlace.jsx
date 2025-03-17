import React, { useEffect, useState, useCallback, useRef, useMemo } from 'react';
import {
  DefaultButton, Dialog, DialogType, Icon,
  Shimmer,
  ShimmerElementsGroup,
  ShimmerElementType as ElemType,
  ChoiceGroup,
  SearchBox,
  Text
} from '@fluentui/react';
import Alert from 'react-s-alert';
import { InfiniteLoader, List, AutoSizer, CellMeasurer, CellMeasurerCache } from 'react-virtualized';
import 'react-virtualized/styles.css';
import { fetchExternalProviders, fetchExternalProviderContent } from '../utilities/MarketplaceHelper';
import {
  MarketPlaceContainer, ProvidersContainer, ProvidersContent, ProviderCardsContainer, ProviderCard,
  CourseContainer, CourseInfoDiv, CardTitle, CourseCardInfo, CardDescription, ButtonsContainer,
  marketPlaceDialogStyles, TitleDiv, getCourseButtonStyles, CourseDetail, CourseDetailCard,
  CourseDetailInfoDiv, DetailCardTitle, shimmerStyles, CategorySelectionContainer, CategoryDetails,
  CategoryImportButtonDiv, ChoiceGroupImage, ChoiceGroupStyles, SearchBoxStyles, ProviderCoursesSearchBoxStyles,
  NoCourseContainer
} from './marketPlaceStyles';
import ReadMoreOrLess from '../utilities/ReadMoreOrLess';
import { apiConstants } from '../utilities/ApiPathConstants';
import { Default_Image, MinimumLengthOfSearchQuery } from '../utilities/constants';
import { toastHelper } from '../utilities/toastHelper';
import { cleanString } from '../utilities/commonhelper';
import { getLearningPathData } from '../utilities/learningPathHelper';

const Marketplace = ({
  category,
  showMarketPlace,
  closeMarketPlace,
  translate,
  importCourseHandler,
  categories,
  selectedLanguage
}) => {
  const [providers, setProviders] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState("");
  const [courses, setCourses] = useState({
    courseList: [],
    totalCourses: 1,
    rowCount: 1
  });
  const [selectedProvider, setSelectedProvider] = useState(null);
  const [currentCourse, setCurrentCourse] = useState(null);
  const [importingCourse, setImportingCourse] = useState(null);
  const currentItemIndex = useRef(null);
  const listRef = useRef();
  const readMoreIndex = useRef(null)

  const cache = new CellMeasurerCache({
    minHeight: 160,
    fixedWidth: true,
  });

  const registerList = useRef();
  const setListRef = ref => {
    listRef.current = ref;
    registerList.current(ref);
  };
  const resizeAllFlag = useRef();
  const mostRecentWidth = useRef();
  const infinitScrollRef = useRef();

  const resizeAll = () => {
    resizeAllFlag.current = false;
    cache.clearAll();
    if (listRef.current) {
      listRef.current.recomputeRowHeights();
    }
  };
  
  useEffect(() => {
    const getProviders = () => {
      const providersList = GetExternalProviders();
      setProviders(providersList);
      setSelectedProvider(providersList[0]);
    };
    getProviders();
  }, []);

  useEffect(() => {
    const getCourses = () => {
      const courses = GetCourses(searchTerm);
      setCourses({ ...courses, rowCount: courses.courseList.length });
    };
    !!selectedProvider && getCourses();
  }, [selectedProvider, searchTerm]);

  const GetExternalProviders = () => {
    const providersData = fetchExternalProviders();
    const content = providersData.getJsonDOM();
    return content ? content : [];
  };

  const GetCourses = (search, pagesize = 10, skip = 0) => {
    const providersData = fetchExternalProviderContent(selectedProvider.ContentProviderId, pagesize, skip, search);
    const content = providersData.getJsonDOM();
    return content ? content : { courseList: [] };
  };

  const handleProviderSelect = (provider) => {
    if (provider.ContentProviderId != selectedProvider.ContentProviderId) {
      setCourses({
        courseList: [],
        totalCourses: 1,
        rowCount: 1
      });
      setCurrentCourse(null);
      setSelectedProvider(provider);
    }
  };

  const handleMoreDetails = (course, index) => {
    currentItemIndex.current = index + 1;
    setCurrentCourse(course);
  };

  const handleBackToCourse = useCallback(() => {
    setCurrentCourse(null);
  }, [listRef.current, currentItemIndex]);

  const handleReadMoreClick = (e, index, isExpanded) => {
    e.preventDefault();
    cache.clear(index);
    listRef.current && listRef.current.recomputeRowHeights(index);
    readMoreIndex.current = isExpanded ? index : null;
  };
  
  const handleScroll = () => {
    if(readMoreIndex.current != null) {
      cache.clear(readMoreIndex.current);
      listRef.current && listRef.current.recomputeRowHeights(readMoreIndex.current);
    }
    readMoreIndex.current = null;
  }

  useEffect(() => {
    const goToPreviousRow = () => {
      if(currentItemIndex.current != null && listRef.current) {
        listRef.current.scrollToRow(currentItemIndex.current);
        currentItemIndex.current = null
      }
    };

    (!currentCourse || !importingCourse) && setTimeout(goToPreviousRow, 0);
  }, [currentItemIndex, currentCourse, importingCourse, listRef]);

  const handleImportCourse = (course, index) => {
    currentItemIndex.current = index + 1;
    setImportingCourse(course);
    category && importCourseHandler(course, category);
  };

  const backFromImport = () => {
    setImportingCourse(null);
  };

  const rowRenderer = ({ key, index, parent, style }) => {
    const course = courses.courseList[index];

    return (
      (isLoading || !course) ?
        <div role="row" key={key} style={style}>
          <Shimmer styles={shimmerStyles} />
          <Shimmer styles={shimmerStyles} />
          <Shimmer styles={shimmerStyles} />
        </div> :
        <CellMeasurer
          cache={cache}
          columnIndex={0}
          key={key}
          parent={parent}
          rowIndex={index}
          width={mostRecentWidth.current}
        >
          {({ measure, registerChild }) => (
            <div role="row" onLoad={measure} ref={registerChild} style={style}>
              <CourseContainer role="cell" image={course.LogoURL ? course.LogoURL : Default_Image}>
                <div className="course-image" />
                <CourseInfoDiv>
                  <CardTitle>{course.CourseName}</CardTitle>
                  {!!course.CourseDuration && <CourseCardInfo>
                    {calculateInHrsAndMins(course.CourseDuration, translate)}
                  </CourseCardInfo>}
                  <CardDescription>
                    <ReadMoreOrLess translate={translate} text={course.CourseDescription} handleClick={(e, isExpanded) => handleReadMoreClick(e, index, isExpanded)} />
                  </CardDescription>
                  <ButtonsContainer className="card-button-container">
                    <CardButton
                      text={translate("SeeMoreDetails")}
                      iconName="RedEye"
                      color="#666666"
                      automationId="see-more-details-btn"
                      handleClick={() => handleMoreDetails(course, index)}
                      ariaLabel="See more details"
                    />
                    <CardButton
                      text={translate("ImportCourse")}
                      iconName="Download"
                      color="#107C10"
                      automationId="import-course-btn"
                      handleClick={() => handleImportCourse(course, index)}
                      ariaLabel="Import course"
                    />
                  </ButtonsContainer>
                </CourseInfoDiv>
              </CourseContainer>
            </div>
          )}
        </CellMeasurer>
    );
  };

  const isRowLoaded = useCallback(({ index }) => {
    return !!courses.courseList[index];
  }, [courses]);

  const getRowsFromServer = (startIndex, stopIndex) => {
    return new Promise((resolve, reject) => {
      fetch(apiConstants.getExternalProviderContentUrl(selectedProvider.ContentProviderId, (stopIndex - startIndex + 1), startIndex))
      .then(response => response.json())
      .then(result => {
       resolve(result)
      }).catch(() => {
        Alert.error(translate("CourseImportFailure"));
      })
     });
  };

  const getSearchRowsFromServer = (startIndex, stopIndex) => {
    return new Promise((resolve, reject) => {
      fetch(apiConstants.getExternalProviderSearchContentUrl(selectedProvider.ContentProviderId, (stopIndex - startIndex + 1), startIndex, searchTerm))
      .then(response => response.json())
      .then(result => {
       resolve(result)
      }).catch(() => {
        Alert.error(translate("kcjs_ErSearch"));
      })
     });
  };
  
  const [scrollToIndex, setScrollToIndex] = useState(undefined);

  const resetList = () => {
    cache.clearAll();
    infinitScrollRef.current && infinitScrollRef.current.resetLoadMoreRowsCache();
    setScrollToIndex(0);
  };

  const onSearchValueChange = (searchStr) => {
    const value = cleanString(searchStr);
    if ((value || '').length >= MinimumLengthOfSearchQuery) {
      setSearchTerm(value);
      resetList();
    } else {
      toastHelper(translate('SearchInputLengthLabel'), 'error');
    }
  };

  const handleChange = (e, searchStr) => {
    const value = cleanString(searchStr);
    e.preventDefault();
    if (!!searchTerm && !value) {
      setSearchTerm(value);
      resetList();
    }
  };

  const onSearchValueClear = (e) => {
    e.preventDefault();
    setSearchTerm("");
    resetList();
  };

  const updateCourseList = (result) => {
    setCourses({
      ...courses,
      courseList: [
        ...courses.courseList,
        ...result.courseList,
      ],
      rowCount: courses.rowCount + result.courseList.length
    }); 
    setIsLoading(false);
  };

  const loadMoreRows = ({ startIndex, stopIndex }) => {
    setIsLoading(true);
    setScrollToIndex(undefined);
    !!searchTerm ? getSearchRowsFromServer(startIndex, stopIndex).then((result) => {
      updateCourseList(result);
    }) : getRowsFromServer(startIndex, stopIndex).then((result) => {
      updateCourseList(result);
    });
  };

  return (
    <Dialog
      id="category-dialog-editORnew"
      hidden={!showMarketPlace}
      onDismiss={closeMarketPlace}
      dialogContentProps={{
        type: DialogType.close,
        title: <TitleDiv><Icon iconName="ShoppingCart" className="marketplace-title-icon" /><span className="title-text">{translate("ContentMarketplace")}</span></TitleDiv>,
        showCloseButton: true,
        onDismiss: closeMarketPlace,
        className: 'market-place-dialog-content',
      }}
      modalProps={{
        isBlocking: false,
        containerClassName: 'market-place-dialog-container',
        className: 'market-place-dialog'
      }}
      styles={marketPlaceDialogStyles}
    >
      <MarketPlaceContainer>
        {(currentCourse && !importingCourse) ?
        <ViewCourseDetails
          handleBackToCourse={handleBackToCourse}
          translate={translate}
          currentCourse={currentCourse}
          handleImportCourse={handleImportCourse}
          className="view-course-details"
          currentItemIndex={currentItemIndex}
          category={category}
        /> : (!!importingCourse && !category ?
        <SelectCourseCategory
          handleBackToCourse={backFromImport}
          translate={translate}
          categories={categories}
          handleImport={(option) => importCourseHandler(importingCourse, option)}
          isCourseAvailable={!!currentCourse}
          selectedLanguage={selectedLanguage}
        />
        : <>
          <ProvidersContainer>
            <ProviderCardsContainer>
              <h3 className="content-header">{translate("ContentProviders")}</h3>
            </ProviderCardsContainer>
            <ProviderCardsContainer>
              {providers.map(obj => (
                <ProviderCard
                  tabIndex={0}
                  key={obj.ContentProviderId}
                  isActive={obj.ContentProviderId === selectedProvider.ContentProviderId}
                  onClick={() => handleProviderSelect(obj)}
                  onKeyPress={() => handleProviderSelect(obj)}
                >
                  {obj.ContentProviderName}
                </ProviderCard>
              ))}
            </ProviderCardsContainer>
          </ProvidersContainer>
          <SearchBox
            placeholder={translate("CourseSearchLabel")}
            onSearch={onSearchValueChange}
            onChange={handleChange}
            onClear={onSearchValueClear}
            className="marketplace-course-search"
            styles={ProviderCoursesSearchBoxStyles}
            role="search"
            ariaLabel="Search Course"
            value={searchTerm}
          />
          <ProvidersContent>
              {!!courses.courseList.length ?
              <InfiniteLoader
                isRowLoaded={isRowLoaded}
                loadMoreRows={loadMoreRows}
                rowCount={courses.totalCourses}
                ref={infinitScrollRef}
              >
                {({ onRowsRendered, registerChild }) => (
                    <AutoSizer>
                      {({ width, height }) => {
                        if (mostRecentWidth.current && mostRecentWidth.current !== width) {
                          resizeAllFlag.current = true;

                          setTimeout(resizeAll, 0);
                        }
                        mostRecentWidth.current = width;
                        registerList.current = registerChild;
                        return (
                          <List
                            estimatedRowSize={10}
                            height={height - 16}
                            onRowsRendered={(onRowsRendered)}
                            ref={setListRef}
                            rowCount={courses.rowCount}
                            deferredMeasurementCache={cache}
                            rowHeight={cache.rowHeight}
                            rowRenderer={rowRenderer}
                            width={width - 16}
                            onScroll={handleScroll}
                            role="grid"
                            scrollToIndex={scrollToIndex}
                          />
                        )
                      }}
                    </AutoSizer>
                )}
              </InfiniteLoader> :
              <NoContentDiv label={translate("NoCourseSearchLabel")} />
              }
          </ProvidersContent>
        </>)}
      </MarketPlaceContainer>
    </Dialog>
  );
}

const calculateInHrsAndMins = (totalminutes, translate) => {
  const hours = Math.floor(totalminutes / 60);
  const mins = totalminutes % 60;
  const hoursText = hours > 0 ? `${hours}${hours > 1 ? `${translate("HoursTime")} ` : `${translate("HourTime")} `}` : '';
  return `Duration: ${hoursText}${mins}${mins > 1 ? translate("MinsTime") : translate("MinTime")}`
}

const CardButton = ({
  text,
  iconName,
  color,
  automationId,
  handleClick,
  className,
  ariaLabel
}) => (
  <DefaultButton
    role="button"
    secondaryText={text}
    ariaLabel={ariaLabel}
    ariaDescription={text}
    onClick={handleClick}
    text={text}
    iconProps={{
      iconName,
      styles: { root: { fontSize: 16 } }
    }}
    styles={getCourseButtonStyles(color)}
    data-automation-id={automationId}
    className={className}
  />
);

export const ViewCourseDetails = ({
  handleBackToCourse,
  translate,
  currentCourse,
  handleImportCourse,
  currentItemIndex,
  className
}) => (
  <CourseDetail className={className}>
          {handleBackToCourse && <div className="back-marketplace-link" onClick={handleBackToCourse}>
            <Icon ariaLabel="Back to content marketplace" iconName="Back" className="marketplace-back-icon" /><span className="back-text">{translate("BackToMarketplace")}</span>
          </div>}
          <CourseDetailCard image={currentCourse.LogoURL ? currentCourse.LogoURL : Default_Image}>
            <div className="course-detail-image" />
            <CourseDetailInfoDiv>
              <DetailCardTitle>{currentCourse.CourseName}</DetailCardTitle>
              <CourseCardInfo className="detailseInfo">
                <ReadMoreOrLess text={currentCourse.CourseDescription} charLimit={1000} />
              </CourseCardInfo>
              {handleImportCourse && <ButtonsContainer className="details-button-container">
                  <CardButton
                    text={translate("ImportCourse")}
                    iconName="Download"
                    color="#107C10"
                    automationId="import-course-btn"
                    handleClick={() => handleImportCourse(currentCourse, currentItemIndex.current)}
                    className="details-course-import-button"
                    ariaLabel="Import course"
                  />
                </ButtonsContainer>}
            </CourseDetailInfoDiv>
          </CourseDetailCard>
        </CourseDetail>
);

export const SelectCourseCategory = ({
  translate,
  handleBackToCourse,
  categories,
  handleImport,
  isCourseAvailable,
  selectedLanguage,
  className = ""
}) => {
  const [options, setOptions] = useState([]);
  const [selectedOption, setselectedOption] = useState({ key: undefined });
  const [searchText, SetSearchText] = useState("");

  const filterOptions = (data = []) => data.map(item => ({
    key: item.Id,
    text: getLearningPathData(item, selectedLanguage, 'Names'),
    onRenderLabel: (p) => renderLabel(p, item)
  }));

  useEffect(() => {
    const getOptions = () => {
      const modifiedOptions = filterOptions(categories);
      setOptions(modifiedOptions);
    };
    getOptions();
  }, [categories]);

  const renderLabel = (p, item) => {
    return (
      <span id={p.labelId} className="ms-ChoiceFieldLabel">
        <ChoiceGroupImage src={!!item.Logo ? item.Logo : Default_Image} alt={translate('ImageLogo')} />
        {getLearningPathData(item, selectedLanguage, 'Names')}
      </span>
    )
  };

  const onChange = (e, option) => {
    setselectedOption(option);
  };

  const onSearchValueChange = (e, value) => {
    e.preventDefault();
    let options = [ ...categories ];
    if (value) {
      options = categories.filter(item => getLearningPathData(item, selectedLanguage, 'Names').toLowerCase().indexOf(value.toLowerCase()) > -1)
    }
    const modifiedOptions = filterOptions(options);
    SetSearchText(value);
    setOptions(modifiedOptions);
  };

  const onSearchValueClear = (e) => {
    e.preventDefault();
    const modifiedOptions = filterOptions(categories);
    SetSearchText("");
    setOptions(modifiedOptions);
  };

  return (
    <CategorySelectionContainer className={className}>
      {handleBackToCourse && <div className="back-marketplace-link" onClick={handleBackToCourse}>
        <Icon ariaLabel="Back to content marketplace" iconName="Back" className="marketplace-back-icon" /><span className="back-text">{isCourseAvailable ? translate("BackToCourse") : translate("BackToMarketplace")}</span>
      </div>}
      <CategoryDetails>
      <h3>{translate("ChooseCategory")}</h3>
      <SearchBox
        iconProps={{ iconName: 'Filter' }}
        placeholder={translate("CategorySearchLabel")}
        onChange={onSearchValueChange}
        onClear={onSearchValueClear}
        className="marketplace-category-search"
        styles={SearchBoxStyles}
        role="search"
        ariaLabel="Search Category"
        value={searchText}
      />
      {options.length ?
        <ChoiceGroup
          className="category-list-marketplace"
          selectedKey={selectedOption.key}
          options={options}
          onChange={onChange}
          ariaLabelledBy="category-info"
          styles={ChoiceGroupStyles}
        /> :
        <NoContentDiv label={translate("NoCategorySearchLabel")} className='category-search-info' />
      }
      </CategoryDetails>
      <CategoryImportButtonDiv>
      <CardButton
        text={translate("ImportCourse")}
        iconName="Download"
        color="#107C10"
        automationId="import-course-btn"
        handleClick={() => handleImport(selectedOption)}
        ariaLabel="Import course"
      />
      </CategoryImportButtonDiv>
    </CategorySelectionContainer>
  );
};

export const NoContentDiv = ({ label, className = "" }) => (
  <NoCourseContainer className={className}>
    <Text className="no-content-label">{label}</Text>
  </NoCourseContainer>
);

export default Marketplace;