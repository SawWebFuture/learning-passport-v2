import React, { useEffect, useState } from "react";
import DOMPurify from 'dompurify';
import { getRTL, Icon, Pivot, PivotItem, IconButton } from "@fluentui/react";
import { TFunction } from "i18next";
import { Translation } from "react-i18next";
import { NavLink } from "react-router-dom";
import {
  deleteCourseContent,
  deleteLessonContent,
  getAllDownloadedLessonContent,
  getDeletedLessonContent,
  removeDeletedContent,
} from "../../offline/lesson/OfflineLessonManager";
import {
  ILessonContentCache,
  IContentDeleteHistory,
} from "../../redux/lesson/models";
import { engTranslateOption, translateNameSpaces } from "../../utils/TranslationsHelper";
import ImageURLParse from '../../utils/ImageURLParse';
import { AppConfig } from '../../config/appConfig';
import {
  CourseContentWrapper,
  DeleteOfflineContent,
  OfflineContainerDiv,
  OfflineContentDiv,
  OfflineCourseImage,
  OfflineCourseName,
  OfflineCourseTitleName,
  OfflineLessonContent,
  OfflineLessonDiv,
  OfflineLessonFooter,
  OfflineLessonName,
  OfflineLessonNameContent,
  OfflinePageContentDiv,
  OfflinePivotStyles,
  OfflineCourseTitle,
  BackIconStyles,
  OfflineDownloadWrapperDiv,
  OfflineDeleteWrapperDiv,
  OfflineHeader,
  OfflineContentMessage,
  MessageHeader,
  MessageContent,
  DownloadCardDiv,
  OfflineCourseLessonName
} from "./styles";

const ContentDownloadPage: React.FunctionComponent<{}> = () => {
  const _mqMobile = window.matchMedia("screen and (max-width: 479px)");
  const _mqSmallMobile = window.matchMedia("screen and (max-width: 540px)");
  const _mqTablet = window.matchMedia("screen and (max-width: 720px)");
  const [downloadedLessons, setDownloadedLessons] = useState<
    ILessonContentCache[]
  >([]);
  const [deletedLessons, setDeletedLessons] = useState<IContentDeleteHistory[]>(
    []
  );
  const [imageError,setImageError] = useState<boolean>(false)
  const [showDownloadTab, setDownloadTab] = useState<boolean>();
  const [isMobile, setMobileView] = useState<boolean>();

  useEffect(() => {
    setDownloadTab(true);
    _GetDownloadedContent();
    _GetDeletedContent();
    _RemoveDeletedContent();
    window.addEventListener("resize", updateWindowDimensions);
    updateWindowDimensions();
    return () => window.removeEventListener("resize", updateWindowDimensions);
  }, []);

  const updateWindowDimensions = () => {
    const newWindowDimensions =
      _mqMobile.matches || _mqTablet.matches || _mqSmallMobile.matches;
    setMobileView(newWindowDimensions);
  };

  const _GetDownloadedContent = async () => {
    const downloadedContent = await getAllDownloadedLessonContent();
    const result = downloadedContent.reduce(
      (
        res,
        {
          courseId,
          courseItemId,
          courseName,
          lessonName,
          courseImage,
          fileType,
          totalCourses,
        }
      ) => {
        if (Object.keys(res).indexOf(courseId) > -1) {
          res[courseId].push({
            courseId,
            courseItemId,
            courseName,
            lessonName,
            courseImage,
            totalCourses,
            fileType,
            isDownloadedContent: true,
          });
        } else {
          res[courseId] ??= [
            {
              courseId,
              courseItemId,
              courseName,
              lessonName,
              courseImage,
              totalCourses,
              fileType,
              isDownloadedContent: true,
            },
          ];
        }

        return res;
      },
      {}
    );
    setDownloadedLessons(result as ILessonContentCache[]);
  };

  const _GetDeletedContent = async () => {
    const deletedContent = await getDeletedLessonContent();
    const result = deletedContent.reduce(
      (
        res,
        {
          courseId,
          courseItemId,
          courseName,
          lessonName,
          fileType,
          courseImage,
        }
      ) => {
        if (Object.keys(res).indexOf(courseId) > -1) {
          res[courseId].push({
            courseId,
            courseItemId,
            courseName,
            lessonName,
            courseImage,
            fileType,
            isDownloadedContent: false,
          });
        } else {
          res[courseId] ??= [
            {
              courseId,
              courseItemId,
              courseName,
              lessonName,
              courseImage,
              fileType,
              isDownloadedContent: false,
            },
          ];
        }

        return res;
      },
      {}
    );
    setDeletedLessons(result as IContentDeleteHistory[]);
  };

  const _OnClickDeleteLessonContent = async (courseItemId: number) => {
    await deleteLessonContent(courseItemId);
    const deleteLessonContents = Object.values(downloadedLessons)
      .map((item) => {
        return Object.values(item).filter(
          (lesson) => lesson.courseItemId !== courseItemId
        );
      })
      .filter((item) => item.length > 0) as [];

    setDownloadedLessons(deleteLessonContents as ILessonContentCache[]);
    _GetDeletedContent();
  };

  const _OnClickDeleteCourse = async (event: React.MouseEvent<HTMLElement>, courseId: string) => {
    event.stopPropagation();
    await deleteCourseContent(courseId);
    const deleteLessonContents = Object.values(downloadedLessons)
      .map((item) => {
        return Object.values(item).filter(
          (lesson) => lesson.courseId !== courseId
        );
      })
      .filter((item) => item.length > 0) as [];

    setDownloadedLessons(deleteLessonContents as ILessonContentCache[]);
    _GetDeletedContent();
  }

  const _RemoveDeletedContent = async () => {
    await removeDeletedContent();
  };

  const _OnClickDownloadLessonContent = async (courseId: string,itemId?:number) => {
    window.location.assign(`#/course/${courseId}/item/${itemId}`);
  };

  const _RenderDownloadedLessonItem = (
    translate: TFunction,
    item: ILessonContentCache | IContentDeleteHistory,
    isDownload: boolean = true
  ) => {
    const OnImageError=(event: React.SyntheticEvent<HTMLElement>)=>{
      if(event) {
        setImageError(true)
      }
    }
    const imageDict = item[0].courseImage && ImageURLParse(DOMPurify.sanitize(item[0].courseImage));
    const defaultImage = item[0].courseImage ? item[0].courseImage : AppConfig.defaultCourseIcon;
     
    return<OfflineContainerDiv isMobile={isMobile} isDownload={isDownload}>
      <OfflineCourseName onClick={()=>_OnClickDownloadLessonContent(item[0].courseId)}>
        <CourseContentWrapper>
          <OfflineCourseTitle>{translate("CourseEntity")}</OfflineCourseTitle>
          <OfflineCourseTitleName>
            {!imageError && imageDict ? (
            <picture onError={ e=>{ OnImageError(e) } }>
              <source srcSet={imageDict.webp} type="image/webp" />
              <OfflineCourseImage src={imageDict.compressed} />
            </picture>
            ):(
              <picture >
               <OfflineCourseImage src={defaultImage} />
              </picture>
            )}
            <OfflineCourseLessonName >{item[0].courseName}</OfflineCourseLessonName>
            {item[0].isDownloadedContent && <IconButton
              iconProps={{ iconName: 'Delete' }}
              styles={{ root : {height: '18px', position: 'absolute', right: '12px'}}}
              onClick={(event:React.MouseEvent<HTMLElement>) => _OnClickDeleteCourse(event, item[0].courseId)}
            />}
          </OfflineCourseTitleName>
        </CourseContentWrapper>
      </OfflineCourseName>
      <OfflineLessonDiv>
        {Object.values(item).map((lesson, index) =>
          _RenderLessonContent(lesson, lesson.isDownloadedContent, index)
        )}
      </OfflineLessonDiv>
      {item[0].isDownloadedContent && (
        <OfflineLessonFooter>
          {translate("LessonNotYetDownloaded", {
            0: (item[0].totalCourses !== undefined) ? item[0].totalCourses - Object.values(item).length : 0,
            1: item[0].totalCourses,
          })}
        </OfflineLessonFooter>
      )}
    </OfflineContainerDiv>
  };

  const _RenderLessonContent = (
    item: ILessonContentCache | IContentDeleteHistory,
    isDownloadedContent: boolean,
    index: number
  ) => {
    return (
      <OfflineLessonName onClick={()=> _OnClickDownloadLessonContent(item.courseId,item.courseItemId)}>
        <OfflineLessonContent>{index + 1}</OfflineLessonContent>
        <OfflineLessonNameContent>{item.lessonName}</OfflineLessonNameContent>
        <DeleteOfflineContent>
          {isDownloadedContent ? (
            <IconButton
              iconProps={{ iconName: "Delete" }}
              onClick={(event: React.MouseEvent<HTMLElement> ):void => {
                event.stopPropagation();
                _OnClickDeleteLessonContent(item.courseItemId)
              }}
            />
          ) : (
            <IconButton
              iconProps={{ iconName: "NavigateExternalInline" }}
              onClick={() => _OnClickDownloadLessonContent(item.courseId)}
            />
          )}
        </DeleteOfflineContent>
      </OfflineLessonName>
    );
  };

  const _OnTabClick = (item?: PivotItem): void => {
    if (item?.props.itemKey === "downloads") {
      setDownloadTab(true);
      _GetDownloadedContent();
    } else {
      setDownloadTab(false);
      _GetDeletedContent();
    }
  };

  const renderMobileLayout = (translate: TFunction,) => {
    return (
      <OfflineContentDiv>
        <OfflineDownloadWrapperDiv isMobile={true}>
          {showDownloadTab ?
            Object.entries(downloadedLessons).map(
              ([courseId, courseContent], item) => {
                return _RenderDownloadedLessonItem(
                  translate,
                  courseContent
                );
              }
            ) :
            Object.entries(deletedLessons).map(
              ([courseId, courseContent], item) => {
                return _RenderDownloadedLessonItem(
                  translate,
                  courseContent,
                  false
                );
              }
            )}
          {showDownloadTab && <OfflineContentMessage>
            <MessageHeader>
              {translate("EndOfDownloadedContent")}
            </MessageHeader>
            <MessageContent>
              {translate("EndOfDownloadedContentDescription")}
            </MessageContent>
          </OfflineContentMessage>}
        </OfflineDownloadWrapperDiv>
      </OfflineContentDiv>
    );
  };

  const renderDesktopLayout = (translate: TFunction) => {
    return (
      <OfflineContentDiv role='main'>
        <OfflineDownloadWrapperDiv isMobile={false}>
          <OfflineHeader>{translate("DownloadedContent")}</OfflineHeader>
          <DownloadCardDiv>
            {(showDownloadTab) &&
              Object.entries(downloadedLessons).map(
                ([courseId, courseContent], item) => {
                  return _RenderDownloadedLessonItem(
                    translate,
                    courseContent
                  );
                }
              )}
          </DownloadCardDiv>
          <OfflineContentMessage>
            <MessageHeader>
              {translate("EndOfDownloadedContent")}
            </MessageHeader>
            <MessageContent>
              {translate("EndOfDownloadedContentDescription")}
            </MessageContent>
          </OfflineContentMessage>
        </OfflineDownloadWrapperDiv>
        <OfflineDeleteWrapperDiv>
          <OfflineHeader>{translate("RecentlyDeleted")}</OfflineHeader>
          {Object.entries(deletedLessons).map(
            ([courseId, courseContent], item) => {
              return _RenderDownloadedLessonItem(
                translate,
                courseContent, false
              );
            }
          )}
        </OfflineDeleteWrapperDiv>
      </OfflineContentDiv>
    );
  };

  return (
    <Translation ns={translateNameSpaces}>
      {(translate) => (
        <OfflinePageContentDiv id="downloadsContainer">
          <NavLink to={"/"} className="back-to-course-link">
            <Icon
              styles={BackIconStyles}
              iconName={getRTL() ? "Forward" : "Back"}
              ariaLabel={translate("BackCourse", engTranslateOption)}
              tabIndex={-1}
            />
            {translate("BackCourse")}
          </NavLink>
          {isMobile && (
            <Pivot
              headersOnly={true}
              styles={OfflinePivotStyles}
              onLinkClick={_OnTabClick}
              selectedKey={showDownloadTab ? 'downloads' : 'recently-deleted'}
            >
              <PivotItem
                headerText={translate("DownloadedContent")}
                itemKey="downloads"
                headerButtonProps={{ "data-automation-id": "downloads-tab" }}
              />
              <PivotItem
                headerText={translate("RecentlyDeleted")}
                itemKey="recently-deleted"
                headerButtonProps={{ "data-automation-id": "delete-tab" }}
              />
            </Pivot>
          )}
          {isMobile ? renderMobileLayout(translate) : renderDesktopLayout(translate)}
        </OfflinePageContentDiv>
      )}
    </Translation>
  );
};

export default ContentDownloadPage;
