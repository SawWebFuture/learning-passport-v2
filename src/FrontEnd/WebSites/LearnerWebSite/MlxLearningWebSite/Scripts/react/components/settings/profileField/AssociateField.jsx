import React from 'react';
import DOMPurify from 'dompurify';
import { MaxCustomProfileFieldOptions } from '../../utilities/constants';
import { AssociateOptionsWrapper } from './styles';
import FieldOption from './fieldOption';
import AddOption from './AddOption';

const AssociateField = ({
  dependentValue, profilefield, self, isDropDown, addNewOption, hasDependentField, translate,onUpdate
}) => (
  <AssociateOptionsWrapper>
    {
      dependentValue.dependentValues.map((item, index) => (
        <FieldOption
          key={`assoc-${index}`}
          self={self}
          isEdit={item.isEdit}
          isNew={item?.isNew}
          isDelete={item.isDelete}
          onUpdate={onUpdate}
          isDropDown={isDropDown}
          profilefield={profilefield}
          optionkey={index}
          dependentValue={dependentValue}
          optionvalue={DOMPurify.sanitize(item.value)}
          placeholder={`${translate('CEOptionLabel')} ${(1 + index)}`}
          hasDependentField={hasDependentField}
          translate={translate}
        />
      ))
    } 
    <AddOption
      showAddOption
      profilefield={dependentValue}
      addNewOption={(e) => addNewOption(e, dependentValue.value)}
      isDisabled={(MaxCustomProfileFieldOptions <= dependentValue.dependentValues.length) || (!profilefield.newField && !(profilefield.TopLevelMappingId > 0))}
      translate={translate}
    />
  </AssociateOptionsWrapper>
);
export default AssociateField;
