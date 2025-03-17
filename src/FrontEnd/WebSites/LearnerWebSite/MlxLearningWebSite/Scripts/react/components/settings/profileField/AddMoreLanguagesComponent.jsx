import React from 'react';
import { Text, Link } from '@fluentui/react';
import { HelperTextCss, HelperLinkCss } from './styles';

const AddMoreLanguagesComponent = ({ addMoreLanguages, translate }) => (
  <Text variant="small" styles={HelperTextCss}>
    {translate('LocalizedOneLanguageOnly')}{' '}
    <Link styles={HelperLinkCss} onClick={addMoreLanguages}>{translate('AddInMoreLanguages')}</Link>
  </Text>
);

export default AddMoreLanguagesComponent;
