import * as React from 'react';
import DOMPurify from 'dompurify';
import { ResponsiveIframe } from '../DocumentViewer/styles';
import { ILessonItem } from '../../redux/lesson/models';
import { checkLocalMediaExists } from '../../offline/lesson/OfflineLessonManager';
import { NetworkConnectivityStatus } from '../../redux/ui/models';
import { connect } from "react-redux";
import { IAppState } from '../../redux/models';
import { RouteComponentProps, withRouter } from 'react-router';


interface IRouteParams {
  lessonId: string;
}
interface IProps extends RouteComponentProps<IRouteParams> {
  updateCourseModule: (lesson: ILessonItem, status: string) => void;
  lesson: ILessonItem;
  src: string;
  networkStatus: NetworkConnectivityStatus;
  isLocked: boolean;
}
interface IState {
  finalRenderSrc: string;
}
class EmbedHTML extends React.Component<IProps, IState> {

  public blobUrl: string = "";

  constructor(props: IProps) {
    super(props);
    this._CheckForOfflineLesson = this._CheckForOfflineLesson.bind(this);
    this._UpdateLessonCompletionState = this._UpdateLessonCompletionState.bind(this);

    this.state = {
      finalRenderSrc : ''
    };
  }

  private async _CheckForOfflineLesson(): Promise<void> {
    const { networkStatus } = this.props;
    if (networkStatus === NetworkConnectivityStatus.Offline) {
      const { lessonContent } = await checkLocalMediaExists(
        this.props.lesson.CourseItemId
      );    
      if (lessonContent?.data) {
        const blob = new Blob([lessonContent.data], {type:'text/html'})
        this.blobUrl = URL.createObjectURL(blob)
        this.setState({ finalRenderSrc: this.blobUrl })
      } else {
        this.setState({ finalRenderSrc: this.props.src })
      }
    } else {
      this.setState({ finalRenderSrc: this.props.src })
    }
  };
 
  public componentWillUnmount(): void {
    URL.revokeObjectURL(this.blobUrl);
  }

  private async _UpdateLessonCompletionState(): Promise<void> {
    const { lessonId } = this.props.match.params;
    const isActive = parseInt(lessonId, 10) === this.props.lesson.CourseItemId;
    if (!this.props.isLocked && this.props.lesson && isActive) {
      if (this.props.networkStatus === NetworkConnectivityStatus.Offline) {
        // if user is offline but course is downloaded, 
        // then only update the state
        const { lessonContent } = await checkLocalMediaExists(
          this.props.lesson.CourseItemId
        );    
        if (lessonContent?.data) {
          this.props.updateCourseModule(this.props.lesson, 'completed');
        }
      } else {
        // if user is online, update the state
        this.props.updateCourseModule(this.props.lesson, 'completed');
      }      
    }
  }

  public componentDidMount(): void {
    this._CheckForOfflineLesson()
    this._UpdateLessonCompletionState()
  }

  public componentDidUpdate(prevProps: IProps): void {
    if (prevProps.lesson.Data.Id !== this.props.lesson.Data.Id) {
      this._CheckForOfflineLesson()
      this._UpdateLessonCompletionState()
    }
  }

  public render(): JSX.Element {
    return (
      <ResponsiveIframe
        src={DOMPurify.sanitize(this.state.finalRenderSrc)}
        role={"main"}
        id="content-embedded-link"
      />
    );
  }
}

const mapStateToProps = (state: IAppState) => ({
  networkStatus: state.ui.networkStatus,
});

export default withRouter(connect(mapStateToProps)(EmbedHTML));
