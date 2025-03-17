import React, { useState, useCallback, useRef, useMemo } from 'react';
import {
  Dialog, DialogType, DialogFooter, PrimaryButton, DefaultButton, TextField, ChoiceGroup, Text,
} from '@fluentui/react';
import { isValidPassword } from '../utilities/commonhelper';

const getOptions = (translate) => ([
  { key: 1, text: translate('SystemGenerated') },
  { key: 2, text: translate('CreateManually') },
]);
const devicePrefix = window.devicePrefix;

const AddUserOffline = ({
  hideDialog, dismissDialog, submitUser, translate,
}) => {
  const [userName, setUserName] = useState(devicePrefix);
  const [password, setPassword] = useState('');
  const [option, setOption] = useState(1);

  const passwordRef = useRef();
  const passwordTypes = useMemo(() => getOptions(translate), []);

  const updateUserName = useCallback((e, value) => setUserName(value), []);
  const updatePassword = useCallback((e, value) => setPassword(value), []);
  const updateOption = useCallback((e, value) => {
    (value.key === passwordTypes[0].key) && setPassword('');
    setOption(value.key);
  }, []);

  const submitDialog = useCallback(() => {
    let userData = { Username: userName };
    if (option === passwordTypes[1].key) {
      if (!password.trim()) {
        passwordRef.current.focus();
        return false;
      }
      userData = { ...userData, Password: password };
    }
    userName && submitUser(userData);
  }, [userName, password, option]);

  const getUserNameErrorMessage = (val) => (val ? ((val.length < 3) ? <Text aria-live="assertive">{translate('EnterAtleastThreeChars')}</Text> : '') : <Text aria-live="assertive">{translate('EnterUserName')}</Text>);

  const checkedPwdInput = (val) => {
    if (option === passwordTypes[1].key) {
      return isValidPassword(val) ? "" : <Text aria-live="assertive">{translate('PasswordInputErrorMessage')}</Text>;
    } else {
      return "";
    }
  };

  return (
    <Dialog
      hidden={hideDialog}
      onDismiss={dismissDialog}
      dialogContentProps={{ type: DialogType.normal, title: translate('AddUser') }}
      modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }}
    >
      <TextField
        label={translate('UserName')}
        maxLength={150}
        value={userName}
        onChange={updateUserName}
        onGetErrorMessage={val => getUserNameErrorMessage(val)}
        data-automation-id="usename-input"
        required
      />
      <ChoiceGroup className='mar-t-xl' selectedKey={option} options={passwordTypes} onChange={updateOption} label={translate('LearnerPassword')} />
      <TextField
        type='password'
        label={(option !== passwordTypes[0].key) ? translate('SetPassword') : translate('SystemGeneratedPassword')}
        maxLength={20}
        value={password}
        componentRef={passwordRef}
        onChange={updatePassword}
        data-automation-id="password-input"
        onGetErrorMessage={val => checkedPwdInput(val)}
        disabled={(option === passwordTypes[0].key)}
        revealPasswordAriaLabel="Show password"
        canRevealPassword
      />
      <DialogFooter className="btn-custom-bgcolor mar-t-xl">
        <DefaultButton
          onClick={dismissDialog}
          text={translate('CancelSmall')}
          data-automation-id="user-cancel-btn"
        />
        <PrimaryButton
          className="ms-button-yellow"
          onClick={submitDialog}
          text={translate('Add')}
          data-automation-id="user-save-btn"
          disabled={!userName}
        />
      </DialogFooter>
    </Dialog>
  )
};

export default AddUserOffline;