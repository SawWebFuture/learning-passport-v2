import { ActionTypes } from '../actionTypes';
import { IQuizItem } from '../lesson/models';
import { IPostQuizAnswersBody, IGetQuizDataResponse } from '../../api/models';
import { AjaxError } from 'rxjs/ajax';
import { IAnswer } from './model';

export class SetQuizDate {
  public readonly type = ActionTypes['@quiz/SET_QUIZ_DATA'];
  public static create(payload: {}): SetQuizDate {
    return Object.assign({}, new SetQuizDate(payload));
  }
  constructor(public payload: {}) {}
}

export class GetQuizDataRequest {
  public readonly type = ActionTypes['@quiz/GET_QUIZ_DATA_REQUEST'];
  public static create(payload: { quizId: string }): GetQuizDataRequest {
    return Object.assign({}, new GetQuizDataRequest(payload));
  }
  constructor(public payload: { quizId: string }) {}
}

export class GetQuizDataRecieve {
  public readonly type = ActionTypes['@quiz/GET_QUIZ_DATA_RECIEVE'];
  public static create(payload: { response: IGetQuizDataResponse }): GetQuizDataRecieve {
    return Object.assign({}, new GetQuizDataRecieve(payload));
  }
  constructor(public payload: { response: IGetQuizDataResponse }) {}
}

export class GetQuizDataError {
  public readonly type = ActionTypes['@quiz/GET_QUIZ_DATA_ERROR'];
  public static create(payload: { error: AjaxError }): GetQuizDataError {
    return Object.assign({}, new GetQuizDataError(payload));
  }
  constructor(public payload: { error: AjaxError }) {}
}

export class PostQuizAnswersRequest {
  public readonly type = ActionTypes['@quiz/POST_QUIZ_ANSWERS_REQUEST'];
  public static create(payload: {
    courseId: string;
    quiz: IQuizItem;
    request: IPostQuizAnswersBody
  }): PostQuizAnswersRequest {
    return Object.assign({}, new PostQuizAnswersRequest(payload));
  }
  constructor(public payload: {
    courseId: string;
    quiz: IQuizItem;
    request: IPostQuizAnswersBody;
  }) {}
}

export class PostQuizAnswersRecieve {
  public readonly type = ActionTypes['@quiz/POST_QUIZ_ANSWERS_RECIEVE'];
  public static create(payload: {
    isCompleted: boolean;
    lessonId: number;
    score: number;
    bestScore: number;
  }): PostQuizAnswersRecieve {
    return Object.assign({}, new PostQuizAnswersRecieve(payload));
  }
  constructor(public payload: {
    isCompleted: boolean;
    lessonId: number;
    score: number;
    bestScore: number;
  }) {}
}

export class PostQuizAnswersError {
  public readonly type = ActionTypes['@quiz/POST_QUIZ_ANSWERS_ERROR'];
  public static create(payload: {
    error: AjaxError;
    courseId: string;
    quiz: IQuizItem;
    request: IPostQuizAnswersBody;
  }): PostQuizAnswersError {
    return Object.assign({}, new PostQuizAnswersError(payload));
  }
  constructor(public payload: {
    error: AjaxError;
    courseId: string;
    quiz: IQuizItem;
    request: IPostQuizAnswersBody;
  }) {}
}

export class UpdateQuizAnswers {
  public readonly type = ActionTypes['@quiz/UPDATE_QUIZ_ANSWERS'];
  public static create(payload: {
    quizId: string;
    answers: IAnswer[];
    isComplete: boolean;
  }): UpdateQuizAnswers {
    return Object.assign({}, new UpdateQuizAnswers(payload));
  }
  public constructor(public payload: {
    quizId: string;
    answers: IAnswer[];
    isComplete: boolean;
  }) {}
}

export type QuizActions =
    SetQuizDate
  | GetQuizDataRequest
  | GetQuizDataRecieve
  | GetQuizDataError
  | PostQuizAnswersRequest
  | PostQuizAnswersRecieve
  | PostQuizAnswersError
  | UpdateQuizAnswers;