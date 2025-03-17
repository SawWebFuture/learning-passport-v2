import * as React from 'react';
import {
  Dialog,
  DialogFooter
} from 'office-ui-fabric-react/lib/Dialog';
import {
  PrimaryButton,
  DefaultButton
} from 'office-ui-fabric-react/lib/Button';
import { Translation } from 'react-i18next';
import { DialogContentHelper } from '../../utils/DialogContentHelper';

interface IProps {
  hideDialog: boolean;
  confirmDialog: (event: React.MouseEvent<HTMLButtonElement>) => void;
  dismissDialog: (event: React.MouseEvent<HTMLButtonElement>) => void;
  closeDialog: (event?: React.MouseEvent<HTMLAnchorElement | HTMLButtonElement>) => void;
}

const QuizAlertDialog: React.SFC<IProps> = (props: IProps) => (
  <Translation>
    {(translate) => (
      <Dialog
        onDismiss={props.closeDialog}
        hidden={props.hideDialog}
        dialogContentProps={
          DialogContentHelper(translate('AreYouSure') as string, translate('Assessment_KCSubmitAlert') as string)
        }
        modalProps={{
          isBlocking: true
        }}
        styles={{
            main: {
                selectors: {
                    'html[dir="rtl"] &': {
                        unicodeBidi: 'plaintext'
                    }
                }
            }
        }}
      >
        <DialogFooter>
          <PrimaryButton
            text={translate('Submit') as string}
            onClick={props.confirmDialog}
            name="Submit"
          />
          <DefaultButton
            text={translate('Cancel') as string}
            onClick={props.dismissDialog}
            name="Cancel"
          />
        </DialogFooter>
      </Dialog>
    )}
  </Translation>
);

export default QuizAlertDialog;