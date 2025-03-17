import { ActionTypes } from '../actionTypes';
import { AjaxError } from 'rxjs/ajax';
import { IForumGetResponse, IForumPostRequest } from '../../api/models';
import { IForum } from './model';

export class GetLessonForumsRequest {
  public readonly type = ActionTypes['@forum/GET_FORUMS_REQUEST'];
  public static create(payload: {
    lessonId: number;
  }): GetLessonForumsRequest {
    return Object.assign({}, new GetLessonForumsRequest(payload));
  }
  constructor(public payload: {
    lessonId: number;
  }) {}
}

export class GetLessonForumsRecieve {
  public readonly type = ActionTypes['@forum/GET_FORUMS_RECIEVE'];
  public static create(payload: {
    lessonId: number;
    forums: IForumGetResponse
  }): GetLessonForumsRecieve {
    return Object.assign({}, new GetLessonForumsRecieve(payload));
  }
  constructor (public payload: {
    lessonId: number;
    forums: IForumGetResponse
  }) {}
}

export class GetLessonForumsError {
  public readonly type = ActionTypes['@forum/GET_FORUMS_ERROR'];
  public static create(payload: { error: AjaxError }): GetLessonForumsError {
    return Object.assign({}, new GetLessonForumsError(payload));
  }
  constructor(public payload: { error: AjaxError }) {}
}

export class PostLessonForumsRequest {
  public readonly type = ActionTypes['@forum/POST_FORUMS_REQUEST'];
  public static create(payload: {
    lessonId: number;
    req: IForumPostRequest
  }): PostLessonForumsRequest {
    return Object.assign({}, new PostLessonForumsRequest(payload));
  }
  constructor(public payload: {
    lessonId: number;
    req: IForumPostRequest
  }) {}
}

export class PostLessonForumsRecieve {
  public readonly type = ActionTypes['@forum/POST_FORUMS_RECIEVE'];
  public static create(payload: {
    lessonId: number;
    message: IForum
  }): PostLessonForumsRecieve {
    return Object.assign({}, new PostLessonForumsRecieve(payload));
  }
  constructor (public payload: {
    lessonId: number;
    message: IForum
  }) {}
}

export class PostLessonForumsError {
  public readonly type = ActionTypes['@forum/POST_FORUMS_ERROR'];
  public static create(payload: { error: AjaxError }): PostLessonForumsError {
    return Object.assign({}, new PostLessonForumsError(payload));
  }
  constructor(public payload: { error: AjaxError }) {}
}

export type ForumActions =
  | GetLessonForumsRequest
  | GetLessonForumsRecieve
  | GetLessonForumsError
  | PostLessonForumsRequest
  | PostLessonForumsRecieve
  | PostLessonForumsError;
