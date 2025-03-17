import { IProfileFieldNames, IProfileField, FieldTypes } from '../redux/profile/models';

export const getProfileFieldTranslationIndex = (data: IProfileFieldNames[] = [], language?: string): number => {
  const profileFieldNameIndex = data.findIndex(field => (language !== undefined) ? (field.LanguageCode === language) : field.IsDefault);
  return profileFieldNameIndex;
};

export const isProfileIncomplete = (data:IProfileField[] = []): boolean => (
  data.some((field: IProfileField) => {
    const fieldKey = (field.Type !== FieldTypes.multiselect) ? 'Value' : 'Values';
    return field.Mandatory && (field?.[fieldKey] === null || field?.[fieldKey] === undefined || field?.[fieldKey]?.length === 0);
  })
);
