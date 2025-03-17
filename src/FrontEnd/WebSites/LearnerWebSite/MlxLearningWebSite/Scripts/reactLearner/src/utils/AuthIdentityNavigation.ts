import { AppConfig } from '../config/appConfig';
const { idpType } = AppConfig;
const {
  EmailLoginPageNavigation,
  PhoneLoginPageNavigation,
  AzureADLoginPageNavigation,
  DefaultSignOut,
  PhoneSignOut,
  isHubDevice
} = AppConfig;

export enum AuthType {
  Email = 'Email',
  Phone = 'Phone',
  AzureAD = 'AzureAD'
}

export const signInUrl = () => {
  if (idpType === AuthType.Email) {
    return EmailLoginPageNavigation;
  } else if (idpType === AuthType.Phone) {
    return PhoneLoginPageNavigation;
  } else if (idpType === AuthType.AzureAD) {
    return AzureADLoginPageNavigation;
  } else {
    return undefined;
  }
};

export const signOutUrl = () => {
  if(idpType === AuthType.Phone) {
    return PhoneSignOut;
  } else if(idpType === AuthType.Email) {
    return DefaultSignOut;
  } else {
    return DefaultSignOut;
  }
};

export const signOutDefaultUrl = () => {
    return isHubDevice? '/Account/LogOut': DefaultSignOut;
};