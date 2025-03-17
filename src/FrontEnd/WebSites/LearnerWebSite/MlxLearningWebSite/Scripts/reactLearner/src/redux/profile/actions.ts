import { ActionTypes } from '../actionTypes';
import { AjaxError } from 'rxjs/ajax';
import { IProfileData, IOptionsResponse, ISearchOptionsParam, ListProp, IOptionParam, IGetProfileDetailsParam, IProfileField } from './models';
import { IProfileResponse } from '../../api/models';

export class GetProfileRequest {
  public readonly type = ActionTypes['@profile/GET_PROFILE_REQUEST'];
  public static create(payload: IGetProfileDetailsParam): GetProfileRequest {
    return Object.assign({}, new GetProfileRequest(payload));
  }
  constructor (public payload: IGetProfileDetailsParam) {}
}

export class GetProfileRecieve {
  public readonly type = ActionTypes['@profile/GET_PROFILE_RECIEVE'];
  public static create(payload: {
    profileItems: IProfileResponse
  }): GetProfileRecieve {
    return Object.assign({}, new GetProfileRecieve(payload));
  }
  constructor (public payload: {
    profileItems: IProfileResponse
  }) {}
}

export class GetProfileError {
  public readonly type = ActionTypes['@profile/GET_PROFILE_ERROR'];
  public static create(payload: {
    error: AjaxError;
  }): GetProfileError {
    return Object.assign({}, new GetProfileError(payload));
  }
  constructor (public payload: {
    error: AjaxError;
  }) {}
}

export class PutProfileRequest {
  public readonly type = ActionTypes['@profile/PUT_PROFILE_REQUEST'];
  public static create(payload: IProfileData, params: IGetProfileDetailsParam): PutProfileRequest {
    return Object.assign({}, new PutProfileRequest(payload, params));
  }
  constructor (public payload: IProfileData, public params: IGetProfileDetailsParam) {}
}

export class PutProfileRecieve {
  public readonly type = ActionTypes['@profile/PUT_PROFILE_RECIEVE'];
  public static create(payload: {
    successMsg: String;
  }): PutProfileRecieve {
    return Object.assign({}, new PutProfileRecieve(payload));
  }
  constructor (public payload: {
    successMsg: String;
  }) {}
}

export class PutProfileError {
  public readonly type = ActionTypes['@profile/PUT_PROFILE_ERROR'];
  public static create(payload: {
    error: AjaxError;
  }): PutProfileError {
    return Object.assign({}, new PutProfileError(payload));
  }
  constructor (public payload: {
    error: AjaxError;
  }) {}
}

export class PostProfilePicRequest {
  public readonly type = ActionTypes['@profile/POST_PROFILE_PIC_REQUEST'];
  public static create(payload: { data: FormData, profileData: IProfileField[] }, params: IGetProfileDetailsParam): PostProfilePicRequest {
    return Object.assign({}, new PostProfilePicRequest(payload, params));
  }
  constructor (public payload: { data: FormData, profileData: IProfileField[] }, public params: IGetProfileDetailsParam) {}
}

export class PostProfilePicRecieve {
  public readonly type = ActionTypes['@profile/POST_PROFILE_PIC_RECIEVE'];
  public static create(payload: {
    ProfilePicUrl: String
  }): PostProfilePicRecieve {
    return Object.assign({}, new PostProfilePicRecieve(payload));
  }
  constructor (public payload: {
    ProfilePicUrl: String
  }) {}
}

export class PostProfilePicError {
  public readonly type = ActionTypes['@profile/POST_PROFILE_PIC_ERROR'];
  public static create(payload: {
    error: AjaxError;
  }): PostProfilePicError {
    return Object.assign({}, new PostProfilePicError(payload));
  }
  constructor (public payload: {
    error: AjaxError;
  }) {}
}

export class GetProfileOptionsRequest {
  public readonly type = ActionTypes['@profile/GET_PROFILE_OPTIONS_REQUEST'];
  public static create(payload: IOptionParam, params: IGetProfileDetailsParam): GetProfileOptionsRequest {
    return Object.assign({}, new GetProfileOptionsRequest(payload, params));
  }
  constructor (public payload: IOptionParam, public params: IGetProfileDetailsParam) {}
}

export class GetProfileOptionsRecieve {
  public readonly type = ActionTypes['@profile/GET_PROFILE_OPTIONS_RECIEVE'];
  public static create(payload: {
    options: IOptionsResponse
  }): GetProfileOptionsRecieve {
    return Object.assign({}, new GetProfileOptionsRecieve(payload));
  }
  constructor (public payload: {
    options: IOptionsResponse
  }) {}
}

export class UpdateProfileOptionsRecieve {
  public readonly type = ActionTypes['@profile/UPDATE_PROFILE_OPTIONS'];
  public static create(payload: {
    options: IOptionsResponse
  }): UpdateProfileOptionsRecieve {
    return Object.assign({}, new UpdateProfileOptionsRecieve(payload));
  }
  constructor (public payload: {
    options: IOptionsResponse
  }) {}
}

export class GetProfileOptionsError {
  public readonly type = ActionTypes['@profile/GET_PROFILE_OPTIONS_ERROR'];
  public static create(payload: {
    error: AjaxError;
  }): GetProfileOptionsError {
    return Object.assign({}, new GetProfileOptionsError(payload));
  }
  constructor (public payload: {
    error: AjaxError;
  }) {}
}

export class GetProfileOptionsSearchRequest {
  public readonly type = ActionTypes['@profile/GET_PROFILE_OPTIONS_SEARCH_REQUEST'];
  public static create(payload: ISearchOptionsParam, params: IGetProfileDetailsParam): GetProfileOptionsSearchRequest {
    return Object.assign({}, new GetProfileOptionsSearchRequest(payload, params));
  }
  constructor (public payload: ISearchOptionsParam, public params: IGetProfileDetailsParam) {}
}

export class GetProfileOptionsSearchRecieve {
  public readonly type = ActionTypes['@profile/GET_PROFILE_OPTIONS_SEARCH_RECIEVE'];
  public static create(payload: {
    options: ListProp[]
  }): GetProfileOptionsSearchRecieve {
    return Object.assign({}, new GetProfileOptionsSearchRecieve(payload));
  }
  constructor (public payload: {
    options: ListProp[]
  }) {}
}

export type ProfileActions =
    GetProfileRequest
  | GetProfileRecieve
  | GetProfileError
  | PutProfileRequest
  | PutProfileRecieve
  | PutProfileError
  | PostProfilePicRequest
  | PostProfilePicRecieve
  | PostProfilePicError
  | GetProfileOptionsRequest
  | GetProfileOptionsRecieve
  | UpdateProfileOptionsRecieve
  | GetProfileOptionsError
  | GetProfileOptionsSearchRequest
  | GetProfileOptionsSearchRecieve;