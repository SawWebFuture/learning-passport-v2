import React, { useState, useEffect } from 'react';
import DOMPurify from 'dompurify';
import {
  TooltipHost,
  DirectionalHint,
  IconButton,
  Spinner,
  SpinnerSize,
  Icon,
  ProgressIndicator,
  ButtonType,
  getTheme
} from '@fluentui/react';
import { Translation } from 'react-i18next';
import { AppConfig, SessionStorageKeys } from '../../config/appConfig';
import {
  CourseLessonItem,
  CourseItemName,
  CourseListItem,
  CourseLockedItemImage,
  DownloadButtonStyles,
  PlayIcon,
  SCOCompletedContainer,
  SCOContainer,
  SCOModule,
  ScormLessonNavContainer,
  ScormSCOCompleted,
  ScrollListLessonItemContainer,
  ScrollListLessonItemContent,
  SelectedItemMarkerNew,
  StyledLink,
  ProgressStyle,
  CourseMobileViewIcon,
  CourseItemIcon,
  CourseLessonItemIndicator,
  CourseLessonItemPercentage,
  CourseItemImage,
  CourseCommentButtonStyleMobile,
  CourseMaterialContainer,
  CommentIconContainer
} from '../../pages/CoursePlayerPage/styles';
import { ILessonData, ILessonItem, LessonItemType, SCO, ScormLesson, ExternalContentMetadata } from '../../redux/lesson/models';
import { AppRuntimeContext } from '../../redux/ui/models';
import { GetAppRuntimeContext } from '../../utils/AppRuntimeContextHelper';
import { checkLessonDownloaded, downloadLessonContent, checkPWAOfflineSupport, checkTWAOfflineSupport, checkOfficeDocumentLessonType } from '../../offline/lesson/OfflineLessonManager';
import { isSCOComplete } from '../../externalContentAPI/scorm/scormHelper';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';
import { toastHelper } from '../../utils/toastHelper';
import { IntentHost, intentUriBuilder } from '../../utils/AppUtils';
import { trackException } from '../../utils/AppInsightHelper';

const SCOCompleted = require('../../assets/Completed.svg');
const { palette } = getTheme();

interface IProps {
  index: number;
  courseId: string;
  courseName: string;
  lessonId: number;
  courseItem: ILessonItem;
  isLockedItem: boolean;
  iconUrl: string;
  onRenderIndicator: (completion: number, count: number) => JSX.Element;
  scormData?: ScormLessonProps;
  isCourseDownloaded: boolean;
  checkCourseDownloaded: (courseId: string) => void;
  onClickComment:(materialId:number)=>void,
  isMobile:boolean;
}

export interface StyleType {
  border: string
}


export enum INotificationType {
  generic = 'generic',
  error = "error"
}

export interface ScormLessonProps {
  currentSCO: SCO | null;
  onSCOClick: (lesson: SCO) => void;
}

const mapScormLessons = (courseItem: ILessonItem) => {
  let copiedLessons: ScormLesson[] = [];
  let data = courseItem.Data as ILessonData;
  if (data?.HierarchialLessonItems) {
    copiedLessons = [...data.HierarchialLessonItems];
    flatten(copiedLessons, courseItem.ParsedMetadata);
  }
  return copiedLessons;
}

const flatten = (lessons: ScormLesson[], metadata: ExternalContentMetadata | undefined) => {
  lessons.forEach(lesson => {
    let status = '';
    if (metadata) {
      status = metadata[lesson.Identifier] ? metadata[lesson.Identifier]['cmi.core.lesson_status'] : '';
    }
    lesson.CompletionStatus = status;
    if (lesson.ChildItems.length > 0) {
      flatten(lesson.ChildItems, metadata);
    }
  });
}

const ScrollListLessonItem: React.FunctionComponent<IProps> = ({
  index,
  courseItem,
  courseId,
  courseName,
  lessonId,
  isLockedItem,
  iconUrl,
  onRenderIndicator,
  scormData,
  checkCourseDownloaded,
  isCourseDownloaded,
  onClickComment,
  isMobile
}) => {

  const [downloadInProgress, setDownloadInProgress] = useState<boolean>(false);
  const [scormLessons, setScormLessons] = useState<ScormLesson[]>([]);
  const [isLessonDownloaded, setIsLessonDownloaded] = useState<boolean>(false);

  useEffect(() => {    
    if (courseItem.Data.LessonType === LessonItemType.Scorm1_2) {
      setScormLessons(mapScormLessons(courseItem));
    }
  }, [courseItem]);

  // trigger check for lesson offline
  // availability everytime the component mounts
  // and whenever the course offline availability status
  // changes
  useEffect(() => {
    checkLessonAvailableOffline();
  }, [isCourseDownloaded]);

  useEffect(() => {
    if (courseItem.Data.LessonType === LessonItemType.Scorm1_2) {
      focusCurrentSCOInScorm();
    }
  }, [scormData]);


  const getDefaultImage = (event: any) => {
    event.preventDefault();
    event.target.src = AppConfig.externalLinkIcon;
  }

  /**
   * Click handler to initiate lesson download to indexedDB/native for offline viewing
   */
  const onClickSaveForOffline = async (event: React.MouseEvent<HTMLButtonElement>) => {
    // stop event from bubbling up the document tree
    event.preventDefault();
    setDownloadInProgress(true);

    // initiate download for lesson
    if (checkOfficeDocumentLessonType(courseItem.Data.LessonType)) {
      await initiateNativeDownload();
    } else {
      await initiateWebDownload();
    }
    
    // set control variables for component, once download is complete
    setDownloadInProgress(false);
    setIsLessonDownloaded(true);

    // generate toast and update download icon
    toastHelper("DownloadSuccessBody", "DownloadSuccess", INotificationType.generic);
    checkCourseDownloaded(courseId);
  }

  /**
   * Initiate download to native file storage
   */
  const initiateNativeDownload = async () => {
    const intentQueryParams = new URLSearchParams({
      url: courseItem.Data.Url,
      fileName: `lesson_${courseItem.Data.Id}.${courseItem.Data.LessonType.toLowerCase()}`
    });

    const intentUri = intentUriBuilder(IntentHost.FileDownload, intentQueryParams);
    let intentLink = document.createElement('a');
    intentLink.href = intentUri;
    intentLink.click();
    
    // save lesson on DB
    await downloadLessonContent(courseItem.Data.Title, courseItem.Data.LessonType, courseItem.CourseItemId, courseItem.Data.DownloadUrl, courseName, courseId)
  }

  /**
   * Initiate download to indexedDB
   */
  const initiateWebDownload = async () => {
    // initiate web download
    await downloadLessonContent(courseItem.Data.Title, courseItem.Data.LessonType, courseItem.CourseItemId, courseItem.Data.DownloadUrl, courseName, courseId)
  }

  const collapseSCOModule = (lesson: ScormLesson) => {
    setScormLessons(lessons => {
      lessons.forEach(les => {
        if (les.Identifier === lesson.Identifier) {
          les.IsExpanded = !les.IsExpanded;
        }
        else {
          les.IsExpanded = false;
        }
      })
      return [...lessons];
    })
  }

  const focusCurrentSCOInScorm = () => {
    const handle = (parent: ScormLesson | null, lessons: ScormLesson[]) => {
      lessons.forEach(lesson => {
        if (lesson.ChildItems.length > 0) {
          lesson.IsExpanded = false;
          handle(lesson, lesson.ChildItems);
        }
        else {
          if (parent && scormData && scormData.currentSCO && lesson.Identifier === scormData.currentSCO.Identifier) {
            parent.IsExpanded = true;
          }
        }
      })
    }
    setScormLessons(lessons => {
      handle(null, lessons);
      return [...lessons];
    })
  }

  const renderScormLessonNavigation = (lessons: ScormLesson[] | null, level: number) => {
    return (
      <>
        {lessons && lessons.map(lesson => {
          if (lesson.Url === '') { // lesson is a module
            return (
              <div key={lesson.Identifier}>
                <Translation ns={translateNameSpaces}>
                  {(translate) => (
                    <SCOModule onClick={() => collapseSCOModule(lesson)}>
                      {lesson.Title}
                      <Icon
                        aria-label={!lesson.IsExpanded ? translate("Collapsed", engTranslateOption) : translate("Expanded", engTranslateOption)}
                        iconName={!lesson.IsExpanded ? 'ChevronDown' : 'ChevronUp'}
                        className='ms-IconExample ms-fontSize-m collapse-icon'
                        style={{ float: 'right' }}
                      />
                    </SCOModule>
                  )}
                </Translation>
                {lesson.IsExpanded && renderScormLessonNavigation(lesson.ChildItems, level + 1)}
              </div>
            )
          }
          return (
            <SCOContainer
              isActive={lesson.Identifier === scormData?.currentSCO?.Identifier}
              key={lesson.Identifier}
              onClick={() => {
                scormData?.onSCOClick(lesson);
              }}
            >
              <Translation>
                {(translate) => (
                  <SCOCompletedContainer>
                    {isSCOComplete(lesson.CompletionStatus) &&
                      <ScormSCOCompleted src={SCOCompleted} alt={translate('Completed')} />}
                  </SCOCompletedContainer>
                )}
              </Translation>
              <span>{lesson.Title}</span>
            </SCOContainer>
          )
        })}
      </>
    );
  }

  const checkLessonAvailableOffline = async () => {
    try {
      if (await checkLessonDownloaded(courseItem.CourseItemId)) {
        setIsLessonDownloaded(true);
      }
    }
    catch (error) {
      trackException(error as Error, "LESSON_OFFLINE_CHECK_FAILURE");
    }
  }

  const isActive = lessonId === courseItem.CourseItemId;
  const count = index + 1;
  const lessonStatus = (isLockedItem) ? 'locked' : (courseItem.CompletionPercentage >= 100) ? 'completed' : 'incomplete';

  const data = courseItem ? courseItem.Data as ILessonData : null;
  const nativeLaunchMode = sessionStorage.getItem(SessionStorageKeys.NativeLaunchMode);

  // 1. if native launch mode (PWA within TWA), office documents are available for offline view
  // 2. if PWA and not native, office documents are not available for offline view
  // 3. if web, offline viewing is completely disabled
  let offlineViewSupport = false;
  if (nativeLaunchMode === "true" && GetAppRuntimeContext() === AppRuntimeContext.PWA) {
    offlineViewSupport = checkTWAOfflineSupport(courseItem.Data)
  } else if (nativeLaunchMode === "false" && GetAppRuntimeContext() === AppRuntimeContext.PWA) {
    offlineViewSupport = checkPWAOfflineSupport(courseItem.Data);
  }

  // if the lesson/course is already downloaded to the client device
  const isAvailableOffline = isLessonDownloaded;

  return (
    <ScrollListLessonItemContainer isActive={isActive}>
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <ScrollListLessonItemContent>
            <CourseMaterialContainer>
              <StyledLink
                role='link'
                aria-label={translate('CourseListStatus', { 0: count, 1: length, 2: translate('Lessons'), 3: courseItem.Data.Title, 4: lessonStatus, ...engTranslateOption })}
                to={`/course/${courseId}/item/${courseItem.CourseItemId}`}
                key={index}
                id={"course-item-list-lesson" + index}
                data-automation-id={"course-item-list-lesson" + index}
              >
                <SelectedItemMarkerNew isActive={isActive} />
                <CourseListItem
                  isLocked={isLockedItem}
                  active={isActive}
                  aria-hidden="true"
                  aria-label={translate('CourseListStatus', { 0: count, 1: length, 2: translate('Lessons'), 3: courseItem.Data.Title, 4: lessonStatus, ...engTranslateOption })}
                >
                  <CourseItemIcon>
                    <CourseMobileViewIcon
                      src={DOMPurify.sanitize(iconUrl)}
                      aria-label={DOMPurify.sanitize(courseItem.Data.Title)}
                      alt={DOMPurify.sanitize(courseItem.Data.Title)}
                    />
                  </CourseItemIcon>
                  {onRenderIndicator(courseItem.CompletionPercentage, count)}
                  {(isLockedItem) ? (
                    <CourseLockedItemImage
                      src={DOMPurify.sanitize(iconUrl)}
                      aria-label={DOMPurify.sanitize(courseItem.Data.Title)}
                      alt={DOMPurify.sanitize(courseItem.Data.Title)}
                      onError={getDefaultImage}
                    />) : (
                    <CourseItemImage
                      src={DOMPurify.sanitize(iconUrl)}
                      aria-label={DOMPurify.sanitize(courseItem.Data.Title)}
                      alt={DOMPurify.sanitize(courseItem.Data.Title)}
                    />
                  )}
                    <CourseItemName
                      role="link"
                      aria-label={courseItem.Data.LessonType}
                    >
                      <CourseLessonItem>
                        {translate("Lesson")}
                        {` ${count <= 9 ? "0" : ""}${count}`}
                      </CourseLessonItem>
                      <TooltipHost
                        key={index}
                        content={DOMPurify.sanitize(courseItem.Data.Title)}
                        directionalHint={DirectionalHint.bottomAutoEdge}
                        calloutProps={{ gapSpace: 0 }}
                      >
                        {DOMPurify.sanitize(courseItem.Data.Title)}
                      </TooltipHost>
                      <CourseLessonItemIndicator>
                        <ProgressIndicator
                          styles={ProgressStyle}
                          percentComplete={lessonStatus === 'locked' ? 0 : courseItem.CompletionPercentage / 100}
                        />
                        <CourseLessonItemPercentage>
                          {lessonStatus === 'locked' ? 0 : courseItem.CompletionPercentage}%
                        </CourseLessonItemPercentage>
                      </CourseLessonItemIndicator>
                    </CourseItemName>
                  {offlineViewSupport &&
                    (!isAvailableOffline ?
                      <IconButton
                        disabled={downloadInProgress}
                        styles={DownloadButtonStyles(true)}
                        onRenderIcon={() => (downloadInProgress ?
                          <Spinner size={SpinnerSize.small} />
                          : <Icon iconName="DictionaryDownload" />
                        )}
                        onClick={onClickSaveForOffline}
                        title={translate('SaveForOffline') as string}
                        ariaLabel={translate('SaveForOffline', engTranslateOption)}
                      /> :
                      <IconButton
                        disabled
                        iconProps={{ iconName: "DocumentApproval" }}
                        styles={DownloadButtonStyles(true)}
                        title={translate('LessonDownloadedTitle') as string}
                        aria-label={translate('LessonDownloadedTitle', engTranslateOption)} />
                    )
                  }
                  {courseItem.Data.ThumbnailUrl &&
                    <PlayIcon src={AppConfig.playIcon} alt={DOMPurify.sanitize(courseItem.Data.Title)} />
                  }
                </CourseListItem>
              </StyledLink>
              <CommentIconContainer>
                {isMobile && (
                  <>
                    {courseItem.Data.LessonType === LessonItemType.Pdf &&
                    AppConfig.enablePDFLessonDownload ? (
                      <IconButton
                        styles={{
                          icon: {
                            color: palette.themePrimary,
                            marginRight: "8px",
                            fontWeight: "bold",
                          },
                        }}
                        buttonType={ButtonType.primary}
                        iconProps={{ iconName: "Download" }}
                        name="DownloadPDF"
                        target="_blank"
                        download={true}
                        href={DOMPurify.sanitize(courseItem.Data.DownloadUrl)}
                        ariaLabel={translate("DownloadPDF", engTranslateOption)}
                      />
                    ) : (
                      <>
                        {GetAppRuntimeContext() === AppRuntimeContext.PWA &&
                          courseItem.Data.LessonType === LessonItemType.Pdf &&
                          (!isAvailableOffline ? (
                            <IconButton
                              styles={{
                                icon: {
                                  color: palette.themePrimary,
                                  marginRight: "8px",
                                  fontWeight: "bold",
                                },
                              }}
                              disabled={downloadInProgress}
                              onRenderIcon={() =>
                                downloadInProgress ? (
                                  <Spinner size={SpinnerSize.small} />
                                ) : (
                                  <Icon iconName="DictionaryDownload" />
                                )
                              }
                              onClick={onClickSaveForOffline}
                              title={translate("SaveForOffline") as string}
                              ariaLabel={translate("SaveForOffline", engTranslateOption)}
                            />
                          ) : (
                            <IconButton
                              disabled
                              iconProps={{ iconName: "DocumentApproval" }}
                              styles={{
                                icon: {
                                  color: palette.themePrimary,
                                  marginRight: "8px",
                                  fontWeight: "bold",
                                },
                              }}
                              title={translate("LessonDownloadedTitle") as string}
                              aria-label={translate(
                                "LessonDownloadedTitle",
                                engTranslateOption
                              )}
                            />
                          ))}
                      </>
                    )}
                    {offlineViewSupport &&
                      courseItem.Data.LessonType !== LessonItemType.Pdf &&
                      (!isAvailableOffline ? (
                        <IconButton
                          styles={{
                            icon: {
                              color: palette.themePrimary,
                              marginRight: "8px",
                              fontWeight: "bold",
                            },
                          }}
                          disabled={downloadInProgress}
                          onRenderIcon={() =>
                            downloadInProgress ? (
                              <Spinner size={SpinnerSize.small} />
                            ) : (
                              <Icon iconName="DictionaryDownload" />
                            )
                          }
                          onClick={onClickSaveForOffline}
                          title={translate("SaveForOffline") as string}
                          ariaLabel={translate("SaveForOffline", engTranslateOption)}
                        />
                      ) : (
                        <IconButton
                          disabled
                          iconProps={{ iconName: "DocumentApproval" }}
                          styles={{
                            icon: {
                              color: palette.themePrimary,
                              marginRight: "8px",
                              fontWeight: "bold",
                            },
                          }}
                          title={translate("LessonDownloadedTitle") as string}
                          aria-label={translate("LessonDownloadedTitle", engTranslateOption)}
                        />
                      ))}
                    {!AppConfig.isCommentDisabled && (
                      <IconButton
                        styles={CourseCommentButtonStyleMobile(
                          false,
                          GetAppRuntimeContext() === AppRuntimeContext.PWA,
                          AppConfig.enablePDFLessonDownload,
                          courseItem.Data.LessonType === LessonItemType.Pdf,
                          offlineViewSupport
                        )}
                        buttonType={ButtonType.primary}
                        iconProps={{ iconName: "SkypeMessage" }}
                        onClick={(e) => {
                          onClickComment(courseItem.CourseItemId);
                        }}
                        name="Add a Comment"
                        ariaLabel={translate("AddaComment", engTranslateOption)}
                      />
                    )}
                  </>
                )}
              </CommentIconContainer>
            </CourseMaterialContainer>
            {courseItem.Data.LessonType === LessonItemType.Scorm1_2 && courseItem.CourseItemId === lessonId && (
              <ScormLessonNavContainer>
                {data && renderScormLessonNavigation(scormLessons, 0)}
              </ScormLessonNavContainer>
            )}
          </ScrollListLessonItemContent>
        )}
      </Translation>
    </ScrollListLessonItemContainer>
  )
}

export default ScrollListLessonItem;