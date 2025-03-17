import { IDialogContentProps, DialogType } from 'office-ui-fabric-react/lib/Dialog';
export const DialogContentHelper = (titleStr: string, subTextStr: string): IDialogContentProps => {
    const DialogContent: IDialogContentProps = {
        className: 'alert-dialog',
        type: DialogType.normal,
        title: titleStr,
        subText: subTextStr,
        styles: {
          title:{
            selectors: {
              'html[dir="rtl"] &': {
                unicodeBidi: 'plaintext'
              }
            }
          },
          subText: {
            selectors: {
              'html[dir="rtl"] &': {
                unicodeBidi: 'plaintext'
              }
            }
          }
        }
    };
    return(DialogContent);
};