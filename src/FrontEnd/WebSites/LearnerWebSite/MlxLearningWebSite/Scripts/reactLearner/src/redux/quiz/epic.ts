import { ActionsObservable, ofType, combineEpics } from 'redux-observable';
import {
  PostQuizAnswersRequest,
    PostQuizAnswersRecieve,
    PostQuizAnswersError,
  GetQuizDataRequest,
  GetQuizDataRecieve,
  GetQuizDataError
} from './actions';
import { ActionTypes } from '../actionTypes';
import { mergeMap, map, catchError, filter, ignoreElements } from 'rxjs/operators';
import { postQuizAnswersApi, getQuizDataApi } from '../../api';
import { AjaxError } from 'rxjs/ajax';
import { of, merge } from 'rxjs';
import { IGetQuizDataResponse, IPostQuizAnswerResponse } from '../../api/models';
import { trackException } from '../../utils/AppInsightHelper';
import { getAssessmentResult } from '../../utils/QuizHelper';
import { updateQuizCompletionStatusCache } from '../../offline/quiz/OfflineQuizManager';
import { GetAppRuntimeContext } from '../../utils/AppRuntimeContextHelper';
import { AppRuntimeContext } from '../ui/models';

const GetQuizDataEpic = ($action: ActionsObservable<GetQuizDataRequest>) => $action.pipe(
  ofType(ActionTypes['@quiz/GET_QUIZ_DATA_REQUEST']),
  mergeMap((action: GetQuizDataRequest) =>
    getQuizDataApi(action.payload.quizId).pipe(
      map((response: IGetQuizDataResponse) => GetQuizDataRecieve.create({ response })),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_QUIZ_DATA_REQUEST');
        return of(GetQuizDataError.create({ error }));
      })
    )
  )
);

const PostQuizAnswersEpic = ($action: ActionsObservable<PostQuizAnswersRequest>) => $action.pipe(
  ofType(ActionTypes['@quiz/POST_QUIZ_ANSWERS_REQUEST']),
  mergeMap((action: PostQuizAnswersRequest) =>
    postQuizAnswersApi(action.payload.request).pipe(
      mergeMap((response: IPostQuizAnswerResponse) => {
          const { quiz, request } = action.payload;
          const { isComplete, score, bestScore } = getAssessmentResult(
            quiz,
            request.submittedAnswers,
            response
          );
          
          return merge(
            of(
              PostQuizAnswersRecieve.create({
                isCompleted: isComplete,
                lessonId: quiz.CourseItemId,
                score: score,
                bestScore: bestScore,
              })
            ),
            updateQuizCompletionStatusCache(
              quiz.CourseItemId,
              isComplete,
              score
            ).pipe(ignoreElements()),
          );
        }),
      catchError((error: AjaxError) => {
        trackException(error, 'POST_QUIZ_ANSWERS_REQUEST');
        return of(
          PostQuizAnswersError.create({
            error: error,
            request: action.payload.request,
            courseId: action.payload.courseId,
            quiz: action.payload.quiz,
          })
        );
      })
    )
  )
);

const PostQuizAnswersInPWAEpic = (
  action$: ActionsObservable<PostQuizAnswersError>,
) =>
  action$.pipe(
    ofType(ActionTypes["@quiz/POST_QUIZ_ANSWERS_ERROR"]),
    filter((action: PostQuizAnswersError) =>
      GetAppRuntimeContext() === AppRuntimeContext.PWA &&
      !action.payload.quiz.Data.QuizData.IsAnswerCorrectnessHidden &&
      action.payload.error
        ? action.payload.error?.response === null
        : false
    ),
    mergeMap((action: PostQuizAnswersError) => {
      const { quiz, request } = action.payload;
      const { isComplete, score, bestScore } = getAssessmentResult(
        quiz,
        request.submittedAnswers
      );
      
      return merge(
        of(
          PostQuizAnswersRecieve.create({
            isCompleted: isComplete,
            lessonId: quiz.CourseItemId,
            score: score,
            bestScore: bestScore,
          })
        ),
        updateQuizCompletionStatusCache(
          quiz.CourseItemId,
          isComplete,
          score
        ).pipe(ignoreElements()),
      )
    }),
  );

export default combineEpics(PostQuizAnswersEpic, GetQuizDataEpic, PostQuizAnswersInPWAEpic);