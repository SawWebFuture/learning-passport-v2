import * as React from 'react';
import DOMPurify from 'dompurify';
import { Trans as Translate } from 'react-i18next';
import {
  EmptyStateContainer,
  EmptyStateImage,
  ErrorSubHeading,
  ErrorHeading
} from './styles';

interface IProps {
  image?: string;
  headerId?: string;
  subHeaderId?: string;
  link?: JSX.Element;
  name: string;
}

const EmptyStateNotification: React.FunctionComponent<IProps> = (props: IProps) => (
  <EmptyStateContainer>
    <EmptyStateImage
      id="empty-state-error-image"
      src={props.image}
      aria-label={DOMPurify.sanitize(props.name as string)}
      alt={DOMPurify.sanitize(props.name as string)}
    />
    <ErrorHeading id="empty-state-error-heading">
      <Translate i18nKey={props.headerId} />
    </ErrorHeading>
    <ErrorSubHeading id="empty-state-error-sub-heading">
      <Translate i18nKey={props.subHeaderId} /> {props.link}
    </ErrorSubHeading>
  </EmptyStateContainer>
);

export default EmptyStateNotification;