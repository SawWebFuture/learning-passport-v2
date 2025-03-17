import { IUserState } from './user/models';
import { UserActions } from './user/actions';
import { ICourseState } from './course/models';
import { CourseActions } from './course/actions';
import { ProfileActions } from './profile/actions';
import { LessonActions } from './lesson/actions';
import { ILessonState } from './lesson/models';
import { QuizActions } from './quiz/actions';
import { IQuizState } from './quiz/model';
import { IProfileState } from './profile/models';
import { UIActions } from './ui/actions';
import { IUIState } from './ui/models';
import { INotificationState } from './notification/model';
import { NotificationActions } from './notification/actions';
import { AnnouncementActions } from './announcement/actions';
import { IForumsState } from './forum/model';
import { ForumActions } from './forum/actions';
import { FormStateMap } from 'redux-form';
import { ISearchState } from './search/model';
import { SearchActions } from './search/actions';
import { ICategoryState } from './categories/models';
import { IAnnouncementState } from './announcement/model';
import { ILearningPathState } from './learningpath/models';
import { LearningPathActions } from './learningpath/actions';

export interface IAppState {
  user: IUserState;
  categories: ICategoryState;
  courses: ICourseState;
  lessons: ILessonState;
  quiz: IQuizState;
  profile: IProfileState;
  search: ISearchState;
  ui: IUIState;
  notification: INotificationState;
  announcement: IAnnouncementState;
  form: FormStateMap;
  forum: IForumsState;
  learningPath: ILearningPathState;
}

export type AppActions =
    CourseActions
  | LessonActions
  | QuizActions
  | ProfileActions
  | UIActions
  | NotificationActions
  | AnnouncementActions
  | SearchActions
  | ForumActions
  | UserActions
  | LearningPathActions;
