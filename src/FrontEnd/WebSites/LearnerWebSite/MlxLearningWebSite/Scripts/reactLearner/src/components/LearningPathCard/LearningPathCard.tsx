import * as React from 'react';
import DOMPurify from 'dompurify';
import { Trans as Translate } from 'react-i18next';
import {
  CardContainerDiv,
  LearningPathCardTitle,
  CardInfoDiv,
  PriorityInfoDiv,
  CardImageDiv,
  CompleteIconStyle,
  LearningPathPicture,
  LearningPathImage,
  LearningPathImageWebp
} from './styles';
import { ILearningPath } from '../../redux/learningpath/models';
import { AppConfig } from '../../config/appConfig';
import { Icon } from 'office-ui-fabric-react/lib/components/Icon';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/components/Tooltip';
import LazyLoad from 'react-lazy-load';
import ImageURLParse from '../../utils/ImageURLParse';
import LearningPathCardProgress from './LearningPathCardProgress';

interface IProps {
  learningPath: ILearningPath;
  onClick: (item: ILearningPath) => void;
  showProgress: boolean;
  completed?: boolean;
}

interface IState {
  imageError: boolean;
  isMobile: boolean;
}

class LearningPathCard extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia('screen and (max-width: 481px)');
  public state: IState = {
    imageError: false,
    isMobile: this._mqMobile.matches
  };

  constructor(props: IProps) {
    super(props);
    this._RenderPictureTag = this._RenderPictureTag.bind(this);
    this._OnImageError = this._OnImageError.bind(this);
    window.addEventListener('resize', this._HandleMediaQuery.bind(this));
  }
  
  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleMediaQuery, false);
  }
  
  /**
  * Media query change listner
  *
  * @private
  * @memberof QuizPage
  */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches
    });
  }

  public render(): JSX.Element {
    const { learningPath, completed, showProgress } = this.props;
    const { isMobile } = this.state;
    return (
      <CardContainerDiv
        aria-label={DOMPurify.sanitize(`${learningPath.name} ${learningPath.priority.toLowerCase() != "default" ? learningPath.priority : ''} ${Math.round(learningPath.completionPercentage)}% completed`)}
        role="link"
        tabIndex={0}
        onClick={() => this.props.onClick(learningPath)}
        onKeyPress={() => this.props.onClick(learningPath)}
      >
          <CardImageDiv aria-hidden="true">
              {learningPath.priority != "Default" && AppConfig.isPriorityViewForLearnerEnabled && 
                (<PriorityInfoDiv className= {learningPath.priority + "PriorityBGColor"}><Translate i18nKey={learningPath.priority + 'Priority'} /></PriorityInfoDiv>)}
              <LazyLoad offset={100} height={isMobile ? undefined: 100} width={isMobile ? undefined : 180}>
                {this._RenderPictureTag(DOMPurify.sanitize(learningPath.logo))}
              </LazyLoad>       
              {completed && <Icon styles={CompleteIconStyle} iconName="Accept" />}
            </CardImageDiv>   
        <CardInfoDiv aria-hidden="true">
          <LearningPathCardTitle><TooltipHost
            key={'course'}
            content={DOMPurify.sanitize(learningPath.name)}
            directionalHint={DirectionalHint.bottomLeftEdge}
            calloutProps={{ gapSpace: 0 }}
          >{DOMPurify.sanitize(learningPath.name)}</TooltipHost></LearningPathCardTitle>
          {showProgress &&
            <LearningPathCardProgress progressValue={learningPath.completionPercentage} />
          }
        </CardInfoDiv>
        {/* {isMobile && showProgress && 
          <LearningPathCardProgress progressValue={learningPath.completionPercentage} />
        } */}
      </CardContainerDiv>
    );
  }

  /**
   * Creates the picture component to render Course Image
   *
   * @param {string} image
   * @returns
  */
  private _RenderPictureTag(image: string): JSX.Element {
    const { imageError } = this.state;
    const imageDict = image && ImageURLParse(image);
    const defaultImage = image ? image : AppConfig.defaultCourseIcon;
    return !imageError && imageDict ? (
      <LearningPathPicture onError={this._OnImageError}>
        <LearningPathImageWebp srcSet={imageDict.webp} type="image/webp" />
        <LearningPathImage src={imageDict.compressed} aria-label={this.props.learningPath.name} alt={this.props.learningPath.name}/>
      </LearningPathPicture>
    ) : (
      <LearningPathPicture>
        <LearningPathImage src={defaultImage} aria-label={this.props.learningPath.name} alt={this.props.learningPath.name}/>
      </LearningPathPicture>
    );
  }

  private _OnImageError(event: React.SyntheticEvent<HTMLElement>): void {
    if(event) {
      this.setState({ imageError: true });
    }
  }
}

export default LearningPathCard;