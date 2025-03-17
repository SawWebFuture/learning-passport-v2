import React from 'react';
import { Text } from '@fluentui/react/lib/Text';

const EmptyStateNote = ({ infoText, translate }) => {
  return (
    <div className="emptyStateContainer" tabIndex={0}>
      <img src="/Content/images/noCourses.svg" alt={infoText} className="emptyStateImage" />
      <p className="emptyStateTitle">{translate('EmptyOrganizationAdminHeader')}</p>
      <Text>{infoText}</Text>
    </div>
  );
}

export default EmptyStateNote;
