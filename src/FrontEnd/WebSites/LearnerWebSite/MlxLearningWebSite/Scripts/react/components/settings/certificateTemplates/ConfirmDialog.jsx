import React from 'react';
import { Dialog, DialogType, DialogFooter } from '@fluentui/react/lib/Dialog';
import { PrimaryButton, DefaultButton } from '@fluentui/react/lib/Button';
import { Translate } from 'react-localize-redux';

const ConfirmDialog = ({ title, content, hideDialog, onConfirm, onDismiss }) => {

  const dialogContentProps = {
    type: DialogType.normal,
    title,
    subText: content
  };

  return (
    <Dialog
      minWidth={450}
      maxWidth={450}
      hidden={hideDialog}
      onDismiss={onDismiss}
      dialogContentProps={dialogContentProps}
      modalProps={{ isBlocking: true }}
    >
      <Translate>
        {({ translate }) => (
          <DialogFooter>
            <PrimaryButton data-automation-id='confirm-btn' onClick={onConfirm} text={translate('Confirm')} />
            <DefaultButton data-automation-id='cancel-btn' onClick={onDismiss} text={translate('CancelSmall')}/>
          </DialogFooter>
        )}
      </Translate>
    </Dialog>    
  );
};

export default ConfirmDialog;