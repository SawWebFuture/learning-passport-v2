import * as React from 'react';
import DOMPurify from 'dompurify';
import { LessonCardContainerDiv, LessonCardTitle, LessonCardInfoDiv, LessonCardImageDiv } from './styles';
import { ILesson } from '../../redux/course/models';
import { AppConfig } from '../../config/appConfig';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/components/Tooltip';
interface IProps {
  lesson: ILesson;
  onClick: (item: ILesson) => void;
}

const getImage = (image?: string): string => {
    return image ? image : AppConfig.defaultLessonIcon;
};

const LessonCard: React.SFC<IProps> = (props: IProps) => (
  <LessonCardContainerDiv onClick={() => props.onClick(props.lesson)}>
    <LessonCardImageDiv image={getImage(DOMPurify.sanitize(props.lesson.ThumbnailUrl))} />
    <LessonCardInfoDiv>
      <TooltipHost
        key={'lesson'}
        content={DOMPurify.sanitize(props.lesson.Title)}
        directionalHint={DirectionalHint.bottomLeftEdge}
        calloutProps={{ gapSpace: 0 }}
      >
        <LessonCardTitle>{DOMPurify.sanitize(props.lesson.Title)}</LessonCardTitle>
      </TooltipHost>
    </LessonCardInfoDiv>
  </LessonCardContainerDiv>
);

export default LessonCard;