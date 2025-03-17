import React, { useState, useCallback, createRef } from 'react';
import { TextField, Text, PrimaryButton, TextFieldBase } from '@fluentui/react';
import { useTranslation } from 'react-i18next';
import { connect } from "react-redux";
import { Dispatch } from "redux";
import CommonModal from '../../utils/CommonModal';
import { ProfileFieldItem } from '../ProfileForm/styles';
import { modalStyles, ModalContainer, buttonStyles, Divider } from './styles';
import { HideResetPasswordDialog } from '../../redux/ui/actions';
import { UpdateUserPassword } from '../../redux/user/actions';
import { IUserPasswords } from '../../redux/user/models';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

interface IProps {
  isBlocked: boolean;
  dispatch: Dispatch;
};

/**
 * returns true/false if value matches expression that accepts
 * a minimum of 4 characters
 * */
const isValidPassword = (value: string) => {
  const expr = new RegExp(/^.{4,}$/);
  return expr.test(value);
}

const initialData: IUserPasswords = { OldPassword: "", NewPassword: "", ConfirmPassword: "" };

const ResetPasswordDialog = ({ isBlocked, dispatch }: IProps) => {
  const [data, setData] = useState<IUserPasswords>({ ...initialData });
  const [passwordError, setPasswordError] = useState('');
  const oldPasswordRef = createRef<TextFieldBase>();
  const newPasswordRef = createRef<TextFieldBase>();
  const confirmPasswordRef = createRef<TextFieldBase>();
  const { t: translate } = useTranslation(translateNameSpaces);

  const onChangeInput = useCallback((e, value) => {
    let updatedData = { ...data };
    if (e.target.name === 'old-password') {
      updatedData = { ...data, OldPassword: value };
    } else if (e.target.name === 'new-password') {
      updatedData = { ...data, NewPassword: value };
    } else {
      updatedData = { ...data, ConfirmPassword: value };
    }
    setPasswordError('');
    setData(updatedData);
  }, [data]);

  const onKeyDownInput = useCallback((event) => {
    if(event.which === 13) {
      updatePassword();
    }
  }, [data]);

  const focusInput = useCallback((inputRef: React.RefObject<TextFieldBase>) => inputRef?.current?.focus(), []);

  const updatePassword = useCallback(() => {
    const { OldPassword, NewPassword, ConfirmPassword } = data;
    if (!OldPassword || !NewPassword || !ConfirmPassword) {
      setPasswordError(translate('FillRequiredFields') as string);
      !ConfirmPassword && focusInput(confirmPasswordRef);
      !NewPassword && focusInput(newPasswordRef);
      !OldPassword && focusInput(oldPasswordRef);
      return false;
    }
    if (!isValidPassword(NewPassword)) {
      setPasswordError(translate('PasswordInputErrorMessage') as string);
      focusInput(newPasswordRef);
      return false;
    }
    if (!isValidPassword(ConfirmPassword)) {
      setPasswordError(translate('PasswordInputErrorMessage') as string);
      focusInput(confirmPasswordRef);
      return false;
    }
    if (NewPassword !== ConfirmPassword) {
      setPasswordError(translate('PasswordsNotMatch') as string);
      return false;
    }
    dispatch(UpdateUserPassword.create(data));
    return true;
  }, [data]);

  const hideDialog = () => dispatch(HideResetPasswordDialog.create({}));

  return (
    <CommonModal
      closeModal={hideDialog}
      className="reset-passowrd-dialog"
      modalStyles={modalStyles}
      isOpen
      hideHeader
      isBlocking={isBlocked}
    >
      <ModalContainer className="modal-container">
        <Text as="h3" block className="dialog-heading">{translate('ResetPassword')}</Text>
        <Text as="p" className="sub-text">{translate('ChangePasswordHelperText')}</Text>
        <ProfileFieldItem className="custom-input">
          <TextField
            ariaLabel={translate('OldPassword', engTranslateOption)}
            type="password"
            value={data.OldPassword}
            label={translate('OldPassword') as string}
            name="old-password"
            componentRef={oldPasswordRef}
            placeholder={translate('EnterPassword') as string}
            onChange={onChangeInput}
            onKeyDown={onKeyDownInput}
            autoComplete="current-password"
            data-automation-id="old-password-input"
            canRevealPassword
            required
          />
          <Divider />
        </ProfileFieldItem>
        <ProfileFieldItem className="custom-input">
          <TextField
            ariaLabel={translate('NewPassword', engTranslateOption)}
            type="password"
            value={data.NewPassword}
            label={translate('NewPassword') as string}
            name="new-password"
            componentRef={newPasswordRef}
            placeholder={translate('EnterPassword') as string}
            onChange={onChangeInput}
            onKeyDown={onKeyDownInput}
            autoComplete="new-password"
            data-automation-id="new-password-input"
            maxLength={20}
            canRevealPassword
            required
          />
        </ProfileFieldItem>
        <ProfileFieldItem className="custom-input">
          <TextField
            ariaLabel={translate('ConfirmPassword', engTranslateOption)}
            type="password"
            value={data.ConfirmPassword}
            label={translate('ConfirmPassword') as string}
            name="confirm-password"
            componentRef={confirmPasswordRef}
            placeholder={translate('EnterPassword') as string}
            onChange={onChangeInput}
            onKeyDown={onKeyDownInput}
            autoComplete="new-password"
            data-automation-id="confirm-password-input"
            maxLength={20}
            canRevealPassword
            required
          />
          {passwordError && <Text as="p" role="alert" className="error-message">{passwordError}</Text>}
        </ProfileFieldItem>
        <ProfileFieldItem className="custom-input">
          <PrimaryButton name="Reset-password" styles={buttonStyles} onClick={updatePassword} data-automation-id="reset-password-btn">
            {translate('ResetPassword')}
          </PrimaryButton>
        </ProfileFieldItem>
      </ModalContainer>
    </CommonModal>
  )
};

export default connect()(ResetPasswordDialog);
