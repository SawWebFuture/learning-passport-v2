import { ofType, ActionsObservable, combineEpics } from 'redux-observable';
import { ActionTypes } from '../actionTypes';
import {
    InititateUserRolePolling, ContinueUserRolePolling, StopUserRolePolling, UserRolePollingError, UpdateUserPassword, UpdateUserPasswordStatus, UpdateUserResetPassword,
} from './actions';
import { mergeMap, map, catchError, switchMap, takeUntil } from 'rxjs/operators';
import { getUserRoleApi, updateUserPasswordApi } from '../../api';
import { AjaxError } from 'rxjs/ajax';
import { interval, of } from 'rxjs';
import { IUserRoleResponse } from '../../api/models';
import { trackException } from '../../utils/AppInsightHelper';
import { HideResetPasswordDialog } from '../ui/actions';

const UserRolePollingEpic = (action$: ActionsObservable<InititateUserRolePolling>) => {
    return action$.pipe(
        ofType(ActionTypes['@user/INITIATE_USER_ROLE_POLLING']),
        mergeMap(() => {
            const polling$ = interval(3000).pipe(
                switchMap(() => getUserRoleApi().pipe(
                    map((response: IUserRoleResponse) => {
                        if(
                            response.Processed !== 'Processed' &&
                            (response.Role === 'AnonymousAuthenticatedUser' || response.Role === 'Learner')
                        ) {
                            return ContinueUserRolePolling.create({});
                        } else {
                            return StopUserRolePolling.create({ userRole: response });
                        }
                    })
                )),
                takeUntil(action$.pipe(
                    ofType(ActionTypes['@user/STOP_USER_ROLE_POLLING'])
                ))
            );
            return polling$;
        }),
        catchError((error: AjaxError) => {
            trackException(error, 'INITIATE_USER_ROLE_POLLING');
            return of(UserRolePollingError.create({ error }))
        })
    );
};

const UpdateUserPasswordEpic = (action$: ActionsObservable<UpdateUserPassword>) => action$.pipe(
    ofType(ActionTypes['@user/UPDATE_USER_PWD']),
    mergeMap((action: UpdateUserPassword) =>
        updateUserPasswordApi(action.payload).pipe(
            mergeMap(() => {
                return of(
                    UpdateUserPasswordStatus.create({ error: undefined, success: true }),
                    HideResetPasswordDialog.create({}),
                    UpdateUserResetPassword.create({})
                );
            }),
            catchError((error: AjaxError) => {
                trackException(error, 'UPDATE_USER_PWD');
                return of(UpdateUserPasswordStatus.create({ error: error?.response?.Reason, success: false }));
            })
        )
    )
);

export default combineEpics(
    UserRolePollingEpic,
    UpdateUserPasswordEpic
);