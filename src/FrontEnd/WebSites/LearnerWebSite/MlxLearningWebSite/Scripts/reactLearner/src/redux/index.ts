import { createStore, combineReducers, Store, Reducer, applyMiddleware } from 'redux';
import { composeWithDevTools } from 'redux-devtools-extension';
import userReducer from './user/reducer';
import userEpics from './user/epic';
import { IAppState, AppActions } from './models';
import courseEpics from './course/epic';
import learningPathEpics from './learningpath/epic';
import lessonEpics from './lesson/epic';
import quizEpics from './quiz/epic';
import searchEpics from './search/epic';
import profileEpics from './profile/epic';
import courseReducer from './course/reducer';
import profileReducer from './profile/reducer';
import forumEpics from './forum/epic';
import { combineEpics, createEpicMiddleware, Epic } from 'redux-observable';
import lessonReducer from './lesson/reducer';
import quizReducer from './quiz/reducer';
import uiReducer from './ui/reducer';
import notificationReducer from './notification/reducer';
import notificationEpics from './notification/epic';
import { reducer as formReducer } from 'redux-form';
import searchReducer from './search/reducer';
import forumReducer from './forum/reducer';
import categoryReducer from './categories/reducer';
import announcementReducer from './announcement/reducer';
import announcementEpics from './announcement/epic';
import learningPathReducer from './learningpath/reducer';

const rootReducer: Reducer<IAppState, AppActions> = combineReducers({
  user: userReducer,
  categories: categoryReducer,
  courses: courseReducer,
  lessons: lessonReducer,
  quiz: quizReducer,
  profile: profileReducer,
  ui: uiReducer,
  notification: notificationReducer,
  announcement: announcementReducer,
  search: searchReducer,
  form: formReducer,
  forum: forumReducer,
  learningPath: learningPathReducer,
});

const rootEpic: Epic<any> = combineEpics(
  courseEpics,
  lessonEpics,
  quizEpics,
  profileEpics,
  notificationEpics,
  announcementEpics,
  searchEpics,
  forumEpics,
  userEpics,
  learningPathEpics
);

const epicMiddleware = createEpicMiddleware();
const composeEnhancers = composeWithDevTools({});

export /**
 * creates and return a store Object for Redux
 *
 * @returns {Store<AppState>}
 */
const configureStore = (): Store<IAppState, AppActions> => {
  const store = createStore(
    rootReducer,
    composeEnhancers(
      applyMiddleware(epicMiddleware)
    )
  );

  epicMiddleware.run(rootEpic);

  return store;
};