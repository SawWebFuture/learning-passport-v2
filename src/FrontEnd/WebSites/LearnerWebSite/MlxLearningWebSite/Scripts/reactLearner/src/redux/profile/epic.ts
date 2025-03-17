import { ofType, ActionsObservable, combineEpics, StateObservable } from 'redux-observable';
import { ActionTypes } from '../actionTypes';
import { mergeMap, map, catchError } from 'rxjs/operators';
import { getProfileApi, putProfileApi, ProfilePictureApi, getProfileOptionsApi, getProfileOptionsSearchApi } from '../../api';
import {
  GetProfileRequest,
  GetProfileRecieve,
  GetProfileError,
  PutProfileRequest,
  PutProfileRecieve,
  PutProfileError,
  PostProfilePicRequest,
  PostProfilePicError,
  GetProfileOptionsRequest,
  GetProfileOptionsRecieve,
  GetProfileOptionsError,
  GetProfileOptionsSearchRequest,
  GetProfileOptionsSearchRecieve,
} from './actions';
import { AjaxError } from 'rxjs/ajax';
import { of } from 'rxjs';
import { IGetOptionsResponse, IProfileData, IGetProfileDetailsParam, FieldMappingId } from './models';
import { IProfileResponse } from '../../api/models';
import { HideProfilePanel } from '../ui/actions';
import { IAppState } from '../models';
import { trackException } from '../../utils/AppInsightHelper';
import { processPutProfileData } from '../../utils/OfflineHelper';

const GetProfileEpic = (action$: ActionsObservable<GetProfileRequest>) => action$.pipe(
  ofType(ActionTypes['@profile/GET_PROFILE_REQUEST']),
  mergeMap((action: GetProfileRequest) =>
    getProfileApi(action.payload).pipe(
      map((response: IProfileResponse) => GetProfileRecieve.create({ profileItems: response })),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_PROFILE_REQUEST');
        return of(GetProfileError.create({ error }));
      })
    )
  )
);

const PutProfileEpic = (action$: ActionsObservable<PutProfileRequest>) => action$.pipe(
  ofType(ActionTypes['@profile/PUT_PROFILE_REQUEST']),
  mergeMap((action: PutProfileRequest) =>
    putProfileApi(processPutProfileData(action.payload), action.params).pipe(
      mergeMap((res: String) => of(
        PutProfileRecieve.create({ successMsg: res }),
        GetProfileRequest.create({ ...action.params } as IGetProfileDetailsParam),
        HideProfilePanel.create({})
      )),
      catchError((error: AjaxError) => {
        trackException(error, 'PUT_PROFILE_REQUEST');
        return of(PutProfileError.create({ error }));
      })
    )
  )
);

const PostProfilePicEpic = (action$: ActionsObservable<PostProfilePicRequest>, state: StateObservable<IAppState>) => action$.pipe(
  ofType(ActionTypes['@profile/POST_PROFILE_PIC_REQUEST']),
  mergeMap((action: PostProfilePicRequest) =>
    ProfilePictureApi(action.payload.data).pipe(
      mergeMap((res: string) => {
        const newProfileData = action.payload.profileData.map(item => (item.MappingId === FieldMappingId.ProfilePic) ? { ...item, Value: res } : { ...item });
        return of(
          PutProfileRequest.create({ ProfileFields: newProfileData } as IProfileData, { ...action.params } as IGetProfileDetailsParam)
        );
      }),
      catchError((error: AjaxError) => {
        trackException(error, 'POST_PROFILE_PIC_REQUEST');
        return of(PostProfilePicError.create({ error }));
      })
    )
  )
);

const GetProfileOptionsEpic = (action$: ActionsObservable<GetProfileOptionsRequest>) => action$.pipe(
  ofType(ActionTypes['@profile/GET_PROFILE_OPTIONS_REQUEST']),
  mergeMap((action: GetProfileOptionsRequest) =>
    getProfileOptionsApi(action.payload, action.params).pipe(
      map((response: IGetOptionsResponse) => GetProfileOptionsRecieve.create({
        options: {
          value: response.value.map(i => ({ text: i, isChecked: false })),
          nextPageLink: response.nextPageLink
        }
      })),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_PROFILE_OPTIONS_REQUEST');
        return of(GetProfileOptionsError.create({ error }));
      })
    )
  )
);

const GetProfileOptionsSearchEpic = (action$: ActionsObservable<GetProfileOptionsSearchRequest>) => action$.pipe(
  ofType(ActionTypes['@profile/GET_PROFILE_OPTIONS_SEARCH_REQUEST']),
  mergeMap((action: GetProfileOptionsSearchRequest) =>
    getProfileOptionsSearchApi(action.payload, action.params).pipe(
      map((response: string[]) => GetProfileOptionsSearchRecieve.create({ options: response.map(i => ({ text: i, isChecked: false })) })),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_PROFILE_OPTIONS_SEARCH_REQUEST');
        return of(GetProfileOptionsError.create({ error }));
      })
    )
  )
);

export default combineEpics(
  GetProfileEpic,
  PutProfileEpic,
  PostProfilePicEpic,
  GetProfileOptionsEpic,
  GetProfileOptionsSearchEpic
);