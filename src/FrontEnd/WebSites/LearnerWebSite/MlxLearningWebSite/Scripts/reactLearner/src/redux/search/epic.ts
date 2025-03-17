import { ActionsObservable, ofType, combineEpics } from 'redux-observable';
import { GetSearchResultsRequest, GetSearchResultsReceive, GetSearchResultsError } from './actions';
import { mergeMap, map, catchError } from 'rxjs/operators';
import { getSearchResultsApi } from '../../api';
import { AjaxError } from 'rxjs/ajax';
import { of } from 'rxjs';
import { ICKBSearchResults } from '../course/models';
import { ActionTypes } from '../actionTypes';
import { trackException } from '../../utils/AppInsightHelper';

/**
 *
 *
 * @param {ActionsObservable<GetSearchResultsRequest>} action$
 */
const GetSearchResultsEpic = (action$: ActionsObservable<GetSearchResultsRequest>) => action$.pipe(
  ofType(ActionTypes['@search/GET_SEARCH_RESULTS_REQUEST']),
  mergeMap((action: GetSearchResultsRequest) =>
    getSearchResultsApi(action.payload.searchTerm).pipe(
      map((response: { LessonSearchResults: ICKBSearchResults, CourseSearchResults: ICKBSearchResults }) =>
        GetSearchResultsReceive.create({
          courses: response.CourseSearchResults,
          lessons: response.LessonSearchResults,
          searchTerm: action.payload.searchTerm
        })
      ),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_SEARCH_RESULTS_REQUEST');
        return of(GetSearchResultsError.create({ error }))
      })
    )
  )
);

export default combineEpics(
  GetSearchResultsEpic
);