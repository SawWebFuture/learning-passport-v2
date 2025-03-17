import React from 'react';
import { PrimaryButton, DefaultButton, Text, Icon, FocusTrapZone } from '@fluentui/react';
import { ConfirmationWrapper } from './styles';

const ConfirmationComponent = ({ handleYes, handleNo, handleCancel, translate }) => (
  <ConfirmationWrapper>
    <div className="confirmation-container">
      <Icon iconName="ShieldAlert" className="confirm-icon" />
      <Text as="div" variant="large" className="pad-ver-10">{translate('ValidationSaveHeading')}</Text>
      <Text as="p" variant="medium" className="pad-ver-10 describe-text">{translate('ValidationSaveDescription')}</Text>
      <FocusTrapZone>
        <div className="confirmation-footer">
          <PrimaryButton className="yes-btn" ariaLabel="Yes" onClick={handleYes} data-automation-id="confirm-yes-btn">
            {translate('Yes')}
          </PrimaryButton>
          <DefaultButton className="no-btn" ariaLabel="No" onClick={handleNo} data-automation-id="confirm-no-btn">
            {translate('No')}
          </DefaultButton>
          <DefaultButton className="cancel-btn" ariaLabel="Cancel" onClick={handleCancel} data-automation-id="confirm-cancel-btn">
            {translate('CancelSmall')}
          </DefaultButton>
        </div>
      </FocusTrapZone>
    </div>
  </ConfirmationWrapper>
);

export default ConfirmationComponent;
