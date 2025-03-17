import * as React from 'react';
import { Route, RouteProps, Redirect } from 'react-router-dom';
import PhoneAuthMigrationModal from '../pages/PhoneAuthMigration';
import { AppConfig } from '../config/appConfig';
import { Translation } from "react-i18next";

const { authMigrationStatus, PhoneAuthMigrationEnabledDate } = AppConfig;
const isCurrentUserMigrated = (authMigrationStatus == 1);

const showPhoneAuthMiration = () => {
  if(PhoneAuthMigrationEnabledDate) {
    const { CreateDatetime } = GetUserInfo();
    const migrationEnabledDate = new Date(PhoneAuthMigrationEnabledDate).toISOString();
    if ((CreateDatetime).toString() > migrationEnabledDate) {
      if (!isCurrentUserMigrated) {
        return true;
      } else {
        return false;
      }
    } else {
      return false;
    }
  }
  return false;
};

const PrivateRoute = ({ component: Component, ...args }: RouteProps) => (
  <Route
    {...args}
    render={(props) => {
      if (GetUserInfo().isAuthenticated === true && Component) {
        if(showPhoneAuthMiration()) {
          return(
            <Translation>
              {(translate) => (
                <PhoneAuthMigrationModal translate={translate} userMigrationStatus = {authMigrationStatus}/>
              )}
            </Translation>
           )
        } else {
          return (
            <Component {...props} />
          )
        }
      }else { 
        return (
          <Redirect to={'/'} />
        )
      }
    }}
  />
);

export default PrivateRoute;
