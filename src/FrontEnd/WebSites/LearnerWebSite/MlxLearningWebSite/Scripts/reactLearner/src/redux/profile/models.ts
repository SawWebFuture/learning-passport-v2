import { AjaxError } from 'rxjs/ajax';

export enum FieldTypes {
  string = 'TextfieldUnit',
  dropdown = 'DropdownUnit',
  multiselect = 'MultiselectUnit'
}

export enum FieldMappingId {
  ProfilePic = -4,
  Terms = -5,
}

export interface IProfileFieldNames {
  IsDefault?: boolean;
  LanguageCode: string;
  Value: string;
  Description?: string;
}

export interface IProfileFieldValidations {
  ErrorMessage: IProfileFieldNames[];
  Regex: string;
  AssociationValue: string;
}

export interface IProfileField {
  DefaultValue: string | null;
  DisplayOrder: number;
  Editable: boolean;
  Mandatory: boolean;
  MappingId: number;
  Name: IProfileFieldNames[];
  PossibleValues?: string[];
  Type: FieldTypes;
  ValidationLogic?: IProfileFieldValidations[] | null;
  Value?: string;
  Values?: string;
  error: AjaxError | undefined;
  TopLevelMappingId: number;
}

export interface IProfileData {
  ProfileFields: IProfileField[];
}

export interface IProfileObject {
  [key: string]: string | string[] | undefined;
}

export interface IProfileState {
  loading: boolean;
  profileData: IProfileField[];
  error?: AjaxError;
  putComplete: boolean;
  errorProfilePic?: AjaxError;
  isProfilePicNotUploaded: boolean;
  profileFieldOptions: IOptionsResponse;
}

export interface IGetProfileDetailsParam {
  OrganizationId: number;
  Id: number;
}

export interface IOptionParam {
  nextPage: string;
  mappingId: number;
}

export interface ListProp {
  text: string;
  isChecked: boolean;
}

export interface IOptionsResponse {
  value: ListProp[];
  nextPageLink: string;
}

export interface IGetOptionsResponse {
  value: string[];
  nextPageLink: string;
}

export interface ISearchOptionsParam {
  searchTerm: string;
  mappingId: number;
  resultCount: number;
  associationValue: string;
}
