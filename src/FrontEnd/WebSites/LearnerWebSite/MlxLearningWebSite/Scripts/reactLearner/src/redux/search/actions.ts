import { AjaxError } from 'rxjs/ajax';
import { ActionTypes } from '../actionTypes';
import { ICKBSearchResults } from '../course/models';

export class GetSearchResultsRequest {
  public readonly type = ActionTypes['@search/GET_SEARCH_RESULTS_REQUEST'];
  public static create(payload: {
    searchTerm: string;
  }):GetSearchResultsRequest {
    return Object.assign({}, new GetSearchResultsRequest(payload));
  }
  constructor (public payload: {
    searchTerm: string;
  }) {}
}

export class GetSearchResultsReceive {
  public readonly type = ActionTypes['@search/GET_SEARCH_RESULTS_RECIEVE'];
  public static create(payload: {
    courses: ICKBSearchResults;
    lessons: ICKBSearchResults;
    searchTerm: string;
  }): GetSearchResultsReceive {
    return Object.assign({}, new GetSearchResultsReceive(payload));
  }
  constructor (public payload: {
    courses: ICKBSearchResults;
    lessons: ICKBSearchResults;
    searchTerm: string;
  }) {}
}

export class GetSearchResultsError {
  public readonly type = ActionTypes['@search/GET_SEARCH_RESULTS_ERROR'];
  public static create(payload: {
    error: AjaxError;
  }): GetSearchResultsError {
    return Object.assign({}, new GetSearchResultsError(payload));
  }
  constructor (public payload: {
    error: AjaxError;
  }) {}
}

export class SetCurrentPage {
  public readonly type = ActionTypes['@course/SHOW_SEARCH_PAGE'];
  public static create(payload: { currentPageName: string }): SetCurrentPage {
    return Object.assign({}, new SetCurrentPage(payload));
  }
  constructor(public payload: { currentPageName: string }) { }
}

export class SetSearchString {
  public readonly type = ActionTypes['@course/SET_SEARCH_STRING'];
  public static create(payload: { searchString: string }): SetSearchString {
    return Object.assign({}, new SetSearchString(payload));
  }
  constructor(public payload: { searchString: string }) { }
}

export type SearchActions =
    GetSearchResultsRequest
  | GetSearchResultsReceive
  | GetSearchResultsError
  | SetCurrentPage
  | SetSearchString;