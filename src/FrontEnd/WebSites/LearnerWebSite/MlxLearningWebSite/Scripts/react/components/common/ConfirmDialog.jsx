import React from 'react';
import { Dialog, DialogType, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { Translate } from 'react-localize-redux';

const ConfirmDialog = ({ confirmDialogProp, title, dismissDialog, saveDialog, primaryActionText, headerTitle,isActionDisabled }) => {
  const closeDialog = () => {
    dismissDialog();
  };
  const confirmDialog = () => {
    saveDialog();
  }
  return (
    <Translate>
      {({ translate }) => (
        <div>
          {!confirmDialogProp && (
            <Dialog
              hidden={confirmDialogProp}
              onDismiss={closeDialog}
              dialogContentProps={{
                type: DialogType.normal,
                title: headerTitle || translate('ConfirmDialog'),
                subText: title
              }}
              modalProps={{ isBlocking: true, containerClassName: 'ms-dialogMainOverride' }}>
              <DialogFooter>
                <PrimaryButton onClick={confirmDialog} disabled={isActionDisabled} text={primaryActionText ? primaryActionText : translate('Ok')} data-automation-id="confirm-btn" />
                <DefaultButton onClick={closeDialog} text={translate('CancelSmall')} data-automation-id="cancel-confirm-btn" />
              </DialogFooter>
            </Dialog>
          )}
        </div>
      )}
    </Translate>
  );
};

export default ConfirmDialog;
