import React from 'react';
import { TooltipHost, ActionButton, PrimaryButton } from '@fluentui/react';
import { MaxCustomProfileFieldOptions } from '../../utilities/constants';

const AddOption = ({ profilefield, addNewOption, showAddOption=false, isDisabled = false, translate}) => (
  <div className="btn-option">
    <div style={{ display: "flex" }}>
      <label className="ms-radioBox" style={{ visibility: "hidden" }}></label>
      {showAddOption && 
      <TooltipHost
        content={(MaxCustomProfileFieldOptions <= profilefield?.dependentValues?.length) ? translate('BulkUploadOptionsHelperText') : ''}
        calloutProps={{ gapSpace: 0 }}
      >
        <ActionButton
          onClick={addNewOption}
          data-automation-id="add-option-btn"
          disabled={isDisabled}
          iconProps={{ iconName: 'Add' }}
        >
          {translate('CEAddOption')}
        </ActionButton>
      </TooltipHost>
      }
    </div>
  </div>
);

export default AddOption;