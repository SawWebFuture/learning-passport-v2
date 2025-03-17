import * as React from 'react';
import DOMPurify from 'dompurify';
import { ResponsiveEmbed } from './styles';
import { ILessonItem } from '../../redux/lesson/models';

interface IProps {
  updateCourseModule: (lesson: ILessonItem, status: string) => void;
  lesson: ILessonItem;
  src: string;
}

class Embed extends React.Component<IProps> {

  public componentDidMount(): void {
    if (this.props.lesson) {
      this.props.updateCourseModule(this.props.lesson, 'completed');
    }
  }

  public componentDidUpdate(prevProps: IProps): void {
    if (prevProps.lesson.Data.Id !== this.props.lesson.Data.Id) {
      this.forceUpdate();
      this.props.updateCourseModule(this.props.lesson, 'completed');
    }
  }

  public render(): JSX.Element {
    return (
      <ResponsiveEmbed src={DOMPurify.sanitize(this.props.src)} key={DOMPurify.sanitize(this.props.src)} role="main" id="content-embedded-link" />
    );
  }
}

export default Embed;