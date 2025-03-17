import React, { useEffect } from 'react';
import DOMPurify from 'dompurify';
import { Translation } from 'react-i18next';
import { ResponsiveIframe, DocumentContainer } from './styles';
import { ILessonItem, MimeTypeMap } from '../../redux/lesson/models';
import EmptyStateNotification from '../EmptyStateNotification';
import { EmptyStateWrapper } from '../../styles';
import { SessionStorageKeys } from '../../config/appConfig';
import { useSelector } from "react-redux";
import { IAppState } from '../../redux/models';
import { NetworkConnectivityStatus } from '../../redux/ui/models';
import { PrimaryButton } from '@fluentui/react';
import { IntentHost, intentUriBuilder } from '../../utils/AppUtils';
import { engTranslateOption } from '../../utils/TranslationsHelper';
import { useParams } from 'react-router-dom';

interface IProps {
  updateCourseModule: (lesson: ILessonItem, status: string) => void;
  lesson: ILessonItem;
  isLocked: boolean;
}

interface IRouteParams {
  lessonId: string;
}

const MS_OFFICE_VIEWER = 'https://view.officeapps.live.com/op/embed.aspx?src=';
const FAIL_TO_LOAD_FILE = require('../../assets/fail_to_load_file.svg');

const DocumentViewer: React.FunctionComponent<IProps> = ({
  lesson,
  updateCourseModule,
  isLocked
}) => {

  const { lessonId } = useParams<IRouteParams>()
  const nativeLaunchMode = sessionStorage.getItem(SessionStorageKeys.NativeLaunchMode);
  const networkConnectivityStatus = useSelector((state: IAppState) => state.ui.networkStatus);
  const isActive = parseInt(lessonId, 10) === lesson.CourseItemId;

  useEffect(() => {
    updateCourseModuleStatus();
  }, [lesson.Data.Id]);

  const updateCourseModuleStatus = () => {
    // check if lesson isn't locked, isActive and online
    // offline case handled in onClickViewLesson()
    if (!isLocked && isActive && networkConnectivityStatus === NetworkConnectivityStatus.Online) {
      lesson && updateCourseModule(lesson, 'completed');
    }
  }

  const parseUri = (uri: string) => {
    let parsed = encodeURIComponent(uri);
    parsed = parsed.replace(/\./g, '%2E');
    return parsed;
  }

  /**
   * Click handler for opening the document file
   * using installed apps on the device that can handle the specific
   * MIME type
   */
  const onClickViewLesson = () => {
    const intentQueryParams = new URLSearchParams({
      contentType: MimeTypeMap.get(lesson.Data.LessonType) as string,
      fileName: `lesson_${lesson.Data.Id}.${lesson.Data.LessonType.toLowerCase()}`
    });

    const intentUri = intentUriBuilder(IntentHost.FileView, intentQueryParams);
    let intentLink = document.createElement('a');
    intentLink.href = intentUri;

    intentLink.click();
    if (!isLocked) {
      lesson && updateCourseModule(lesson, 'completed');
    }
  }

  return (
    <DocumentContainer id="content-document-container">
      <Translation>
        {(translate) =>
          lesson.Data.Url ?
            (networkConnectivityStatus === NetworkConnectivityStatus.Offline && nativeLaunchMode === "true" ?
              (
                <PrimaryButton
                  text={translate('ViewLesson')}
                  name={translate('ViewLesson')}
                  aria-label={translate('ViewLesson', engTranslateOption)}
                  onClick={onClickViewLesson}
                />
              ) :
              (
                <ResponsiveIframe
                  src={`${MS_OFFICE_VIEWER}${parseUri(DOMPurify.sanitize(lesson.Data.Url))}`}
                  frameBorder="0"
                  aria-label={DOMPurify.sanitize(lesson.Data.LessonType)}
                />
              )
            ) :
            (
              <EmptyStateWrapper>
                <EmptyStateNotification
                  image={FAIL_TO_LOAD_FILE}
                  headerId={'UnexpectedErrorHeading'}
                  subHeaderId={'UnexpectedErrorSubHeading'}
                  name={translate('UnexpectedErrorSubHeading')}
                />
              </EmptyStateWrapper>
            )
        }
      </Translation>
    </DocumentContainer>
  );
}

export default DocumentViewer;