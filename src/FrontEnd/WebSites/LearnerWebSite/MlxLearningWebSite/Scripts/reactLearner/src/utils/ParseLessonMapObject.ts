import { IContent, ICourseItem, ILessonMapObject, CourseItemType, ILessonItem, LessonItemType, ExternalContentMetadata } from '../redux/lesson/models';
import { AppConfig } from '../config/appConfig';

const parseMetadata = (metadata: string) => {
  try {
    return metadata ? JSON.parse(metadata) as ExternalContentMetadata : undefined;
  } catch (error) {
    return undefined;
  }
}

export function ParseLessonMapObject (content: IContent, courseId: number): ILessonMapObject {
  let lessons = content.CourseItems
  return lessons.reduce((acc: ILessonMapObject, curr: ICourseItem) => {
    if(curr.ItemType === CourseItemType.Lesson) {
      if(curr.Data.LessonType === null || 
        curr.Data.LessonType === LessonItemType.ExternalLink || 
        curr.Data.LessonType === LessonItemType.HTML || 
        curr.Data.LessonType === LessonItemType.Scorm1_2) {
        curr = {
          ...curr,
          ParsedMetadata: curr.Data.LessonType === LessonItemType.Scorm1_2 ? parseMetadata(curr.Metadata): undefined,
          Data: {
            ...curr.Data,
            LessonType: getFileType(curr.Data.DownloadUrl,curr.Data.LessonType)
          }
        } as ILessonItem;
      }
    }
    if (curr.ItemType === CourseItemType.Certificate) {
      const certId = `cert_${courseId}`;
      acc.sortOrder.push(certId);
      acc.lessons[certId] = curr;
    } else {
      acc.sortOrder.push(curr.CourseItemId.toString());
      acc.lessons[curr.CourseItemId] = curr;
    }
    acc.courseName = content.courseName;
    acc.learningFlowType = content.LearningFlowType;
    acc.feedbackFormUrl = content.FeedbackFormUrl;
    acc.courseDescription = content.courseDescription;
    return acc;
  }, {
    sortOrder: [],
    lessons: {},
    courseName: '',
    courseDescription: '',
    learningFlowType: true,
    feedbackFormUrl: ''
  });
}

const docTypeMap = {
  'pdf': LessonItemType.Pdf,
  'epub': LessonItemType.Epub,
  'xls': LessonItemType.Xls, 
  'xlsx': LessonItemType.Xlsx,
  'ppt': LessonItemType.Ppt,
  'pptx': LessonItemType.Pptx,
  'doc': LessonItemType.Doc,
  'docx': LessonItemType.Docx,
}

export function getFileType(lessonUrl: string, lessonFileType: string): string {
  const { videoTypes, audioTypes, docTypes, pdfTypes } = AppConfig;
  if(lessonUrl) {
    const splitArr: string[] = lessonUrl.split('.');
    const fileTypeVar = splitArr[splitArr.length - 1];
    const fileType = fileTypeVar.indexOf('?')  > -1 ? fileTypeVar.substring(0, fileTypeVar.indexOf('?')) : fileTypeVar;
    if (videoTypes.indexOf(fileType) !== -1) {
      return LessonItemType.Video;
    }
    if (audioTypes.indexOf(fileType) !== -1) {
      return LessonItemType.Audio;
    }
    if (pdfTypes.indexOf(fileType) !== -1 || docTypes.indexOf(fileType) !== -1) {
      return docTypeMap[fileType];
    }
  }
  return lessonFileType ? lessonFileType : '';
}