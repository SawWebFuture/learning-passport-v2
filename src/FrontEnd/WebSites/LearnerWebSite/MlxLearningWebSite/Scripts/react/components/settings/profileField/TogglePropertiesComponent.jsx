import React from 'react';
import { IconButton, TooltipHost, ActionButton } from '@fluentui/react';
import { validationBtnStyles } from './styles';
import { ProfileFieldTypes } from '../../utilities/constants';

const TogglePropertiesComponent = ({
  profilefield,
  hasDependentField,
  CheckToggleReadOnly,
  CheckToggleHidden,
  CheckToggleMandatory,
  HideToolTip,
  dependentParentName,
  showToolTip,
  toggleValidationPanel,
  translate,
}) => (
  <div className="list-toggle" onClick={(e) => e.stopPropagation()}>
    {!profilefield.TopLevelMappingId && (profilefield.Type === ProfileFieldTypes.string) && (
      <div className="validation-button-wrapper">
        <ActionButton styles={validationBtnStyles} iconProps={{ iconName: 'AlertSettings' }} ariaLabel="Set validation criteria" onClick={() => toggleValidationPanel(true)}>
          {translate('SetValidationCriteria')}
        </ActionButton>
      </div>
    )}
    <div className="profileField-property-buttons">
      <div className="toggle-button-wrapper">
        <TooltipHost
          tooltipProps={{
            onRenderContent: () => {
              return (
                <div className="custom-Tooltip">
                  <span><b>{!profilefield.Editable ? translate('EditableToolTip') : translate('NonEditableToolTip')}</b></span>
                  <br></br>
                  {
                    (profilefield.TopLevelMappingId) ? <span className="subTooltip-text">{translate('ProfileFieldToolTipContext',{0: dependentParentName})}</span> : null
                  }
                </div>
              );
            }
          }}
          calloutProps={{ gapSpace: 0, hidden: !showToolTip }}
        >
          <div className={!profilefield.Editable ? "toggleIcon-click-state" : "toggleIcon"} onMouseLeave={() => HideToolTip()}>
            <IconButton data-automation-id="editable-status-icon" onClick={(e) =>profilefield.TopLevelMappingId ? e.stopPropagation : CheckToggleReadOnly(e, profilefield)} ariaLabel="Non-editable" iconProps={{ iconName: 'Uneditable' }} />
          </div>
        </TooltipHost>
        <span className={(!profilefield.Editable ? "ProfileFieldToggleBoldText" : "ProfileFieldToggleText")}>{translate('NonEditableString')}</span>
      </div>
      <div className="toggle-button-wrapper">
        <TooltipHost
          tooltipProps={{
            onRenderContent: () => {
              return (
                <div className="custom-Tooltip">
                  <span><b>{profilefield.Hidden ? translate('UnHideToolTip') : translate('HideToolTip')}</b></span>
                  <br></br>
                  {
                    (profilefield.TopLevelMappingId) ? <span className="subTooltip-text">{translate('ProfileFieldToolTipContext',{0: dependentParentName})}</span> : null
                  }
                </div>
              );
            }
          }}
          calloutProps={{ gapSpace: 0, hidden: !showToolTip }}
        >
          <div className={profilefield.Hidden ? "toggleIcon-click-state" : "toggleIcon"} onMouseLeave={() => HideToolTip()}>
            <IconButton data-automation-id="hidden-status-icon" onClick={(e) =>profilefield.TopLevelMappingId ? e.stopPropagation() : CheckToggleHidden(e, profilefield)} ariaLabel="Hidden" iconProps={{ iconName: 'Hide' }} />
          </div>
        </TooltipHost>
        <span className={(profilefield.Hidden ? "ProfileFieldToggleBoldText" : "ProfileFieldToggleText")}>{translate('HiddenString')}</span>
      </div>
      <div className="toggle-button-wrapper">
        <TooltipHost
          tooltipProps={{
            onRenderContent: () => { 
              return (
                <div className="custom-Tooltip">
                  <span><b>{profilefield.Mandatory ? translate('OptionalToolTip') : translate('MandatoryToolTip')}</b></span>
                  <br></br>
                  {
                    (profilefield.TopLevelMappingId) ? <span className="subTooltip-text">{translate('ProfileFieldToolTipContext',{0: dependentParentName})}</span> : null
                  }
                </div>
              );
            }
          }}
          calloutProps={{ gapSpace: 0, hidden: !showToolTip }}
        >
          <div className={profilefield.Mandatory ? "toggleIcon-click-state" : "toggleIcon"} onMouseLeave={() => HideToolTip()}>
            <IconButton data-automation-id="mandatory-status-icon" onClick={(e) => profilefield.TopLevelMappingId ? e.stopPropagation() : CheckToggleMandatory(e, profilefield)} ariaLabel="Mandatory" iconProps={{ iconName: 'AsteriskSolid' }} />
          </div>
        </TooltipHost>
        <span className={(profilefield.Mandatory ? "ProfileFieldToggleBoldText" : "ProfileFieldToggleText")}>{translate('MandatoryString')}</span>
      </div>
    </div>
  </div>
);

export default TogglePropertiesComponent;
