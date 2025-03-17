import { AjaxError } from 'rxjs/ajax';

export interface IUser {
  isAdmin: boolean;
  isAuthenticated: boolean;
  authToken: string;
  AccessToken: string;
  CityName: string;
  College: string;
  CollegeId: number;
  EmailAddress: string;
  FirstName: string;
  Id: number;
  IsActive: boolean;
  IsComplete: boolean;
  IsReferrer: boolean;
  LastName: string;
  Name: string;
  OrganizationChannel: string;
  OrganizationId: number;
  PasswordResetRequired: boolean;
  Phone: string;
  Points: number;
  ProfilePicUrl: string;
  RoleBitmask: number;
  SignInEmailAddress: string;
  SignInName: string;
  SignInToken: string;
  StateName: string;
  userIdHash: string;
  CreateDatetime : Date;
}

export interface IUserRole {
  Processed: string;
  Role: string;
}

export interface IUserState {
  userDetails: IUser;
  userRole: IUserRole;
  error?: AjaxError;
  currentLanguage?: string;
  updateUserPasswordStatus?: IUserPasswordStatus;
}

export interface IUserPasswordStatus {
  error?: string;
  success?: boolean;
}

export interface IUserPasswords {
  OldPassword: string;
  NewPassword: string;
  ConfirmPassword: string;
}
