import * as React from 'react';
import { ActionButton } from 'office-ui-fabric-react/lib/Button';
import { Translation } from 'react-i18next';
import {
  ExternalImage,
  ExternalLinkWrapper,
  ExternalCard,
  ExternalHeader,
  ExternalDetails,
  ViewLessonButtonStyles,
  ArrowUpRightIcon
} from './styles';
import { ILessonItem } from '../../redux/lesson/models';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

interface IProps {
  Url: string;
  IsTeamsDeployment: boolean;
  updateCourseModule: (lesson: ILessonItem, status: string) => void;
  lesson: ILessonItem;
}

const ExternalLinkCard: React.SFC<IProps> = (props: IProps) => (
  <Translation ns={translateNameSpaces}>
    {(translate) => (
      <ExternalLinkWrapper id="external-link-wrapper">
        <ExternalCard id="external-card">
          <ExternalImage src={require('./../../assets/ExternalLink.svg')} alt={translate('ViewLesson') as string} aria-label={translate('ViewLesson', engTranslateOption)} />
          <ExternalHeader id="external-link-header">{translate('LessonInNewPage')}</ExternalHeader>
          <ExternalDetails id="external-link-details">{translate('GetBackAfterDone')}</ExternalDetails>
          <ActionButton
            onClick={() => {
              props.updateCourseModule(props.lesson, 'completed');
              props.IsTeamsDeployment ?
                window.open(props.Url, 'newwindow', 'width=960px,height=500px') :
                window.open(props.Url, 'newwindow', 'width=calc(100%),height=calc(100%)');
              return false;
            }}
            styles={ViewLessonButtonStyles}
            iconProps={ArrowUpRightIcon}
            text={translate('ViewLesson') as string}
            name={translate('ViewLesson') as string}
          />
        </ExternalCard>
      </ExternalLinkWrapper>)}
  </Translation>
);

export default ExternalLinkCard;