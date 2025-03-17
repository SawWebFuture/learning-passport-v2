import { Dexie } from 'dexie';
import { ICategory } from '../redux/categories/models';
import { ICacheLearningPath } from '../redux/learningpath/models';
import { ICacheCourse } from '../redux/course/models';
import { ICacheCourseContent, ICacheCourseItem, IContentDeleteHistory, ILessonContentCache } from '../redux/lesson/models';

const STORE_VERSION = 4;

export class OfflineStore extends Dexie {
  category: Dexie.Table<ICategory, number>;
  learningPath: Dexie.Table<ICacheLearningPath, number>;
  course: Dexie.Table<ICacheCourse, number>;
  courseContent: Dexie.Table<ICacheCourseContent, number>;
  courseItem: Dexie.Table<ICacheCourseItem, number>;
  lessonContent: Dexie.Table<ILessonContentCache, number>;
  contentDeleteHistory: Dexie.Table<IContentDeleteHistory, number>;

  constructor() {
    super("offline-store");
    this.version(STORE_VERSION).stores({
      category: 'CategoryId',
      learningPath: 'id',
      course: 'ProductId, CategoryId',
      courseContent: 'CourseId',
      courseItem: 'CourseItemId, CourseId',
      lessonContent: 'courseItemId, courseId',
      contentDeleteHistory: 'courseItemId, timestamp',
    });

    this.category = this.table("category");
    this.learningPath = this.table("learningPath");
    this.course = this.table("course");
    this.courseContent = this.table("courseContent");
    this.courseItem = this.table("courseItem");
    this.lessonContent = this.table("lessonContent");
    this.contentDeleteHistory = this.table("contentDeleteHistory");
  }
};

export const offlineDb = new OfflineStore();