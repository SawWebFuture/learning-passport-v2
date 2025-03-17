import * as React from 'react';
import { Translation } from 'react-i18next';
import {
  ExceptionBoundaryDiv,
  ExceptionBoundaryImage,
  ExceptionBoundaryHeading,
  ExceptionBoundarySubHeading
} from './styles';
import { PrimaryButton } from 'office-ui-fabric-react/lib/Button';

const BROKEN_IMAGE_SVG = require('./../../assets/brokenImage.svg');

const ExceptionBoundary: React.SFC = () => (
  <Translation>
    {(translate) => (
      <ExceptionBoundaryDiv>
        <ExceptionBoundaryImage src={BROKEN_IMAGE_SVG} alt={translate("BrokenImage")} />
        <ExceptionBoundaryHeading>{translate("ErrorBoundaryHeading")}</ExceptionBoundaryHeading>
        <ExceptionBoundarySubHeading>{translate("ErrorBoundarySubHeading")}</ExceptionBoundarySubHeading>
        <PrimaryButton name={translate("Refresh")} onClick={() => location.reload()}>
          {translate('Refresh')}
        </PrimaryButton>
      </ExceptionBoundaryDiv>
    )}
  </Translation>
);

export default ExceptionBoundary;
